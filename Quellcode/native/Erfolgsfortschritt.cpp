#include "Counters.h"
#include "FrameOptions.h"
#include "FramePacer.h"
#include "PistolGame.h"
#include <shlobj.h>
#include <process.h>
#pragma comment(lib,"shell32.lib")
#pragma comment(lib,"advapi32.lib")

namespace r2 {
DWORD steamAccount() {
    DWORD user=0, size=sizeof(user);
    if(RegGetValueW(HKEY_CURRENT_USER,LR"(Software\Valve\Steam\ActiveProcess)",L"ActiveUser",
        RRF_RT_REG_DWORD,nullptr,&user,&size)!=ERROR_SUCCESS) return 0;
    return user;
}
bool isRisen2(uintptr_t image) {
    wchar_t path[MAX_PATH];
    DWORD length=GetModuleFileNameW(nullptr,path,MAX_PATH);
    if(!length || length>=MAX_PATH || !wcsrchr(path,L'\\') ||
        _wcsicmp(wcsrchr(path,L'\\')+1,L"Risen2.exe")) return false;
    auto dos=reinterpret_cast<const IMAGE_DOS_HEADER*>(image);
    auto nt=reinterpret_cast<const IMAGE_NT_HEADERS*>(image+dos->e_lfanew);
    if(nt->OptionalHeader.SizeOfImage!=0xf20000u) return false;
    Handle f(CreateFileW(path,GENERIC_READ,FILE_SHARE_READ|FILE_SHARE_DELETE,nullptr,
        OPEN_EXISTING,FILE_ATTRIBUTE_NORMAL,nullptr));
    LARGE_INTEGER size{};
    if(!f || !GetFileSizeEx(f.h,&size) || size.QuadPart!=11318840) return false;
    Handle mapping(CreateFileMappingW(f.h,nullptr,PAGE_READONLY,0,0,nullptr));
    if(!mapping) return false;
    const void* data=MapViewOfFile(mapping.h,FILE_MAP_READ,0,0,0);
    if(!data) return false;
    const Digest expected={0x85,0x22,0xd0,0x33,0x5a,0x37,0xac,0xee,0x77,0x2a,0x9b,0xee,
        0x82,0xb8,0xb7,0x03,0xa0,0x60,0x4d,0x7c,0x87,0x81,0x86,0x27,0xc1,0xf6,0x2c,0x06,
        0x4a,0x4d,0x3b,0xfd};
    Digest actual;
    bool ok=sha256(data,size.LowPart,actual) && actual==expected;
    UnmapViewOfFile(data);
    return ok;
}
bool directory(const wstring& path) {
    if(!CreateDirectoryW(path.c_str(),nullptr) && GetLastError()!=ERROR_ALREADY_EXISTS) return false;
    DWORD a=GetFileAttributesW(path.c_str());
    return a!=INVALID_FILE_ATTRIBUTES && (a&FILE_ATTRIBUTE_DIRECTORY) && !(a&FILE_ATTRIBUTE_REPARSE_POINT);
}
struct Status {
    wstring file;
    double limit=0;
    bool configured=false;
    void write(const char* line,const Values& v={},bool ready=false) const {
        SYSTEMTIME t; GetLocalTime(&t);
        char text[1200];
        int n=sprintf_s(text,
            "Risen 2 - Community-Patch 0.5.0 | %04d-%02d-%02d %02d:%02d:%02d | PID %lu\r\n%s\r\n",
            t.wYear,t.wMonth,t.wDay,t.wHour,t.wMinute,t.wSecond,GetCurrentProcessId(),line);
        if(ready) n+=sprintf_s(text+n,sizeof(text)-n,
            "Ambienttiere: %llu / 20\r\nErhaltenes Gold: %llu\r\nQuests: %llu / 250\r\n"
            "Monster: %llu\r\nRiesenkrabben: %llu / 10\r\nMeeresmonster: %llu / 50\r\n"
            "Schloesser: %llu / 100\r\nSchaetze: %llu / 50\r\nSchiffsreisen: %llu / 20\r\n"
            "Affeneinsaetze: %llu / 20\r\nTrinkduelle: %llu / 10\r\n",
            v[14],v[3],v[4],v[1],v[13],v[15],v[2],v[9],v[5],v[7],v[8]);
        if(limit>0) {
            const unsigned rate=frameSample();
            n+=sprintf_s(text+n,sizeof(text)-n,"FPS-Limit: %.2f. ",limit);
            if(rate) n+=sprintf_s(text+n,sizeof(text)-n,
                "Stichprobe ueber 120 Bildabstaende: %u.%02u FPS.\r\n",rate/100,rate%100);
            else n+=sprintf_s(text+n,sizeof(text)-n,"%s\r\n",
                configured ? "Warte auf Bildausgabe." : "Direct3D 9 nicht verfuegbar.");
        }
        n+=sprintf_s(text+n,sizeof(text)-n,"Pistole: %s Reparaturen in dieser Sitzung: %u\r\n",
            pistol::message(pistol::state.load()),pistol::repairs.load());
        n+=sprintf_s(text+n,sizeof(text)-n,"Affentrainer: %s Wiederherstellungen in dieser Sitzung: %u\r\n",
            trainer::message(trainer::state.load()),trainer::repairs.load());
        Handle f(CreateFileW(file.c_str(),GENERIC_WRITE,FILE_SHARE_READ|FILE_SHARE_DELETE,
            nullptr,CREATE_ALWAYS,FILE_ATTRIBUTE_NORMAL,nullptr));
        DWORD written=0;
        if(f) WriteFile(f.h,text,static_cast<DWORD>(n),&written,nullptr);
    }
};
void run() {
    wchar_t path[MAX_PATH];
    if(FAILED(SHGetFolderPathW(nullptr,CSIDL_LOCAL_APPDATA,nullptr,SHGFP_TYPE_CURRENT,path))) return;
    wstring root=wstring(path)+L"\\Risen2";
    if(!directory(root)) return;
    root+=L"\\Erfolgsfortschritt";
    if(!directory(root)) return;
    Status status{root+L"\\Status.txt"};
    uintptr_t image=reinterpret_cast<uintptr_t>(GetModuleHandleW(nullptr));
    if(!isRisen2(image)) return status.write("Inaktiv. Diese Spielversion wird nicht unterstuetzt.");
    status.limit=frameLimit(wstring(path)+L"\\Risen2\\Config");
    if(status.limit>0) status.configured=startFrameLimit(status.limit);
    Handle guard(CreateMutexW(nullptr,FALSE,LR"(Local\Risen2.Counter.Companion.40390)"));
    if(!guard || GetLastError()==ERROR_ALREADY_EXISTS)
        return status.write("Inaktiv. Anderer Zaehler aktiv. Beide schliessen und nur das Spiel starten.");
    status.write("Warte auf die Spielzaehler und Steam.");
    FILETIME creation,exit,kernel,user;
    if(!GetProcessTimes(GetCurrentProcess(),&creation,&exit,&kernel,&user)) return;
    const uint64_t ticks=(uint64_t(creation.dwHighDateTime)<<32)+creation.dwLowDateTime+504911232000000000ULL;
    GameTable game{image+0xbb3f18u,image+0x7210ccu};
    Snapshot current,check;
    DWORD account=0;
    const ULONGLONG deadline=GetTickCount64()+120000;
    for(;;) {
        if(GetTickCount64()>=deadline) return status.write("Inaktiv. Spiel oder Steam-Konto nicht erkannt.");
        Sleep(100);
        if(!game.read(current) || (account=steamAccount())==0) continue;
        Sleep(150);
        if(game.read(check) && current.matches(check) && steamAccount()==account) break;
    }
    const auto folder=root+L"\\"+std::to_wstring(account);
    pistol::registerHud(image);
    if(!directory(folder)) return status.write("Inaktiv. Profilordner nicht erreichbar.");
    Profile profile{folder+L"\\Fortschritt.dat",account,ticks};
    Values saved{};
    uint64_t previous=0;
    if(!profile.load(saved,previous)) return status.write("Inaktiv. Profil nicht lesbar oder beschaedigt. Sicherung pruefen.");
    if(steamAccount()!=account) return status.write("Inaktiv. Steam-Konto hat sich geaendert.");
    if(previous==ticks) {
        if(!includes(current.values,saved)) return status.write("Inaktiv. Widerspruch in derselben Spielsitzung.");
    } else if(!game.restore(current,saved)) {
        return status.write("Inaktiv. Spielzaehler waren nicht leer oder stabil. Bitte Spiel neu starten.");
    }
    if(!game.read(check) || !current.matches(check) || steamAccount()!=account)
        return status.write("Inaktiv. Wiederherstellung konnte nicht bestaetigt werden.");
    // Unchanged values need no new file. Preserve the last backup across launches.
    bool dirty=!same(current.values,saved) || previous==0;
    status.write(dirty ? "Spiel erkannt. Speichere Profil." : "Aktiv. Gesicherten Stand im Spiel bestaetigt.",current.values,true);
    unsigned failed=0, saving=0;
    bool measured=false;
    auto lastPistol=pistol::state.load();
    auto lastLesson=trainer::state.load();
    unsigned lastRepairs=0,lastLessons=0;
    ULONGLONG nextStatus=0;
    for(;;) {
        if(steamAccount()!=account) return status.write("Pausiert. Steam-Konto gewechselt.");
        if(!game.read(check) || !current.layout(check) || !includes(check.values,current.values)) {
            if(++failed>=15) return status.write("Pausiert. Spielzaehler nicht mehr stabil. Sicherung bleibt erhalten.");
            Sleep(100);
            continue;
        }
        failed=0;
        if(!same(check.values,current.values)) {
            // Confirm a coherent sample, including the two 64-bit masks.
            Snapshot second;
            Sleep(12);
            if(!game.read(second) || !check.matches(second)) continue;
            current=second; dirty=true;
        }
        pistol::registerHud(image);
        auto currentPistol=pistol::state.load();
        unsigned repaired=pistol::repairs.load();
        auto currentLesson=trainer::state.load();
        unsigned lessons=trainer::repairs.load();
        if(!dirty && GetTickCount64()>=nextStatus && (lastPistol!=currentPistol ||
           lastRepairs!=repaired || lastLesson!=currentLesson || lastLessons!=lessons ||
           (!measured && status.configured && frameSample()))) {
            status.write("Aktiv. Gesicherten Stand im Spiel bestaetigt.",current.values,true);
            measured=frameSample()!=0;
            lastPistol=currentPistol;
            lastRepairs=repaired;
            lastLesson=currentLesson;
            lastLessons=lessons;
            nextStatus=GetTickCount64()+1000;
        }
        if(dirty) {
            if(steamAccount()!=account) return status.write("Pausiert. Steam-Konto gewechselt.");
            if(profile.save(current.values)) {
                dirty=false; saving=0;
                status.write("Aktiv. Fortschritt gespeichert.",current.values,true);
            } else {
                if(++saving==1) status.write("Speichern fehlgeschlagen. Wiederhole Versuch.");
                Sleep(700);
            }
        }
        Sleep(100);
    }
}
unsigned __stdcall worker(void*) noexcept {
    try {run();} catch(...) {return 1;}
    return 0;
}
}

// Standard Ultimate ASI Loader entry point. No work under the DLL loader lock.
#pragma comment(linker, "/EXPORT:InitializeASI=_InitializeASI")
extern "C" void __cdecl InitializeASI() {
    static LONG once=0;
    if(InterlockedCompareExchange(&once,1,0)!=0) return;
    const uintptr_t thread=_beginthreadex(nullptr,0,r2::worker,nullptr,0,nullptr);
    if(thread) CloseHandle(reinterpret_cast<HANDLE>(thread));
}
