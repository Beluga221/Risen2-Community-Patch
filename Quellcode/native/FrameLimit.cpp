// Only the opt-in Risen 2 renderer uses the limiter. Use the SDK's named
// Direct3D 9 interface entries, leaving code, game files and clocks intact.
#define CINTERFACE
#include "FramePacer.h"
#include <d3d9.h>
#include <atomic>
#pragma comment(lib,"d3d9.lib")
#pragma comment(lib,"user32.lib")

namespace r2 {
namespace {
using CreateDeviceFn=decltype(IDirect3D9Vtbl::CreateDevice);
using PresentFn=decltype(IDirect3DDevice9Vtbl::Present);
std::atomic<CreateDeviceFn> createDevice{nullptr};
std::atomic<PresentFn> present{nullptr};
std::atomic<IDirect3DDevice9*> renderer{nullptr};
std::atomic<unsigned> sample{0};
FramePacer pacer;
SRWLOCK drawLock=SRWLOCK_INIT;
SRWLOCK deviceLock=SRWLOCK_INIT;

// Register once on the D3D runtime's shared interface in this process only.
// Keep the previous callback (including overlays) and decline a racing change.
template<typename Fn>
bool bindMethod(Fn& slot,Fn callback,std::atomic<Fn>& previous) noexcept {
    Fn current=slot;
    if(current==callback) return previous.load()!=nullptr;
    if(!current || previous.load()) return false;
    MEMORY_BASIC_INFORMATION info{};
    if(!VirtualQuery(&slot,&info,sizeof info) ||
       (info.Protect!=PAGE_READONLY && info.Protect!=PAGE_READWRITE)) return false;
    DWORD old=0;
    if(!VirtualProtect(&slot,sizeof slot,PAGE_READWRITE,&old)) return false;
    previous.store(current);
    auto address=reinterpret_cast<void* volatile*>(&slot);
    const bool success=InterlockedCompareExchangePointer(address,reinterpret_cast<void*>(callback),
        reinterpret_cast<void*>(current))==reinterpret_cast<void*>(current);
    DWORD unused=0;
    VirtualProtect(&slot,sizeof slot,old,&unused);
    if(!success) previous.store(nullptr);
    return success;
}

HRESULT WINAPI draw(IDirect3DDevice9* device,const RECT* source,const RECT* destination,
                    HWND window,const RGNDATA* dirty) {
    const auto next=present.load();
    if(device==renderer.load()) {
        AcquireSRWLockExclusive(&drawLock);
        const auto now=pacer.pace();
        // A rolling sample of 120 intervals for the existing status display.
        // No allocation, disk access or logging on the render thread.
        static LONGLONG start=0;
        static unsigned frames=0;
        if(!start || now<=start) {start=now; frames=0;}
        else if(++frames==120) {
            sample.store(static_cast<unsigned>((12000*pacer.frequency+(now-start)/2)/(now-start)));
            start=now; frames=0;
        }
        ReleaseSRWLockExclusive(&drawLock);
    }
    return next(device,source,destination,window,dirty);
}

HRESULT WINAPI created(IDirect3D9* api,UINT adapter,D3DDEVTYPE type,HWND focus,DWORD flags,
                       D3DPRESENT_PARAMETERS* params,IDirect3DDevice9** result) {
    const HRESULT hr=createDevice.load()(api,adapter,type,focus,flags,params,result);
    if(SUCCEEDED(hr) && result && *result && type==D3DDEVTYPE_HAL && params) {
        HWND target=params->hDeviceWindow ? params->hDeviceWindow : focus;
        DWORD owner=0;
        RECT area{};
        if(target && GetWindowThreadProcessId(target,&owner) && owner==GetCurrentProcessId() &&
           GetClientRect(target,&area) && area.right>=320 && area.bottom>=200) {
            AcquireSRWLockExclusive(&deviceLock);
            if(bindMethod((*result)->lpVtbl->Present,&draw,present)) renderer.store(*result);
            ReleaseSRWLockExclusive(&deviceLock);
        }
    }
    return hr;
}
}

bool startFrameLimit(double rate) noexcept {
    if(!pacer.configure(rate)) return false;
    auto api=Direct3DCreate9(D3D_SDK_VERSION);
    if(!api) return false;
    const bool ready=bindMethod(api->lpVtbl->CreateDevice,&created,createDevice);
    api->lpVtbl->Release(api);
    return ready;
}
unsigned frameSample() noexcept {return sample.load();}
}
