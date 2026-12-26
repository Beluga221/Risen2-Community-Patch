#pragma once
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <bcrypt.h>
#include <cstdint>
#include <cstring>
#include <cstdio>
#include <string>
#include <array>
#include <algorithm>
#pragma comment(lib,"bcrypt.lib")

namespace r2 {
using std::wstring;
using Values = std::array<uint64_t,18>;
using Digest = std::array<BYTE,32>;
constexpr int active[] = {1,2,3,4,5,7,8,9,10,11,12,13,14,15,16,17};
constexpr const char* names[] = {nullptr, "KILLMONSTERS","LOCKS","GOLD","ALLQUESTS",
    "TRAVELBYSHIP","PARROT","MONKEY","DRINKMINIGAME","TREASURES","OPENEDSTAHLBARTRAMSAY",
    "OPENEDSTAHLBARTSTUBBINGS","OPENEDSTAHLBARTWALLACE","KILLGIANTCRAB","KILLAMBIENT",
    "KILLABYSS","ALLPERKS_LOW","ALLPERKS_HIGH"};
inline bool valid(int i, uint64_t n) {
    return i>=16 || (n<=INT32_MAX && (i<10 || i>12 || n<=1));
}
inline bool includes(const Values& cur, const Values& old) {
    for (int i:active)
        if (i<16 ? cur[i]<old[i] : (cur[i]&old[i])!=old[i]) return false;
    return true;
}
inline bool same(const Values& a, const Values& b) {
    for(int i:active) if(a[i]!=b[i]) return false;
    return true;
}
struct Handle {
    HANDLE h;
    explicit Handle(HANDLE value):h(value){}
    Handle(const Handle&)=delete;
    Handle& operator=(const Handle&)=delete;
    explicit operator bool() const { return h && h!=INVALID_HANDLE_VALUE; }
    ~Handle(){if(*this) CloseHandle(h);}
};
inline bool sha256(const void* data, ULONG size, Digest& result) {
    BCRYPT_ALG_HANDLE alg=nullptr;
    BCRYPT_HASH_HANDLE hash=nullptr;
    if(BCryptOpenAlgorithmProvider(&alg,BCRYPT_SHA256_ALGORITHM,nullptr,0)<0) return false;
    bool ok=BCryptCreateHash(alg,&hash,nullptr,0,nullptr,0,0)>=0 &&
        BCryptHashData(hash,(PUCHAR)data,size,0)>=0 &&
        BCryptFinishHash(hash,result.data(),32,0)>=0;
    if(hash) BCryptDestroyHash(hash);
    BCryptCloseAlgorithmProvider(alg,0);
    return ok;
}

// Binary compatibility with 0.1.0, including little-endian UTC DateTime ticks.
#pragma pack(push,1)
struct Record {
    char magic[8]={'R','2','P','R','G','0','0','1'};
    uint32_t account=0;
    uint64_t started=0;
    uint64_t counters[16]={};
    Digest digest{};
};
#pragma pack(pop)
static_assert(sizeof(Record)==180 && offsetof(Record,digest)==148);
struct Profile {
    wstring file;
    DWORD account;
    uint64_t started;
    bool load(Values& out, uint64_t& previous) const {
        Handle f(CreateFileW(file.c_str(),GENERIC_READ,FILE_SHARE_READ|FILE_SHARE_DELETE,
            nullptr,OPEN_EXISTING,FILE_ATTRIBUTE_NORMAL,nullptr));
        if(!f) {
            if(GetLastError()!=ERROR_FILE_NOT_FOUND) return false;
            if(GetFileAttributesW((file+L".bak").c_str())!=INVALID_FILE_ATTRIBUTES ||
                GetLastError()!=ERROR_FILE_NOT_FOUND) return false;
            out={}; previous=0;
            return true;
        }
        Record r; DWORD bytes=0;
        LARGE_INTEGER size{};
        Digest check;
        if(!GetFileSizeEx(f.h,&size) || size.QuadPart!=sizeof r ||
           !ReadFile(f.h,&r,sizeof r,&bytes,nullptr) || bytes!=sizeof r ||
           memcmp(r.magic,"R2PRG001",8) || r.account!=account ||
           !sha256(&r,offsetof(Record,digest),check) || check!=r.digest) return false;
        Values candidate{};
        int j=0;
        for(int i:active) {
            candidate[i]=r.counters[j++];
            if(!valid(i,candidate[i])) return false;
        }
        out=candidate; previous=r.started;
        return true;
    }
    bool save(const Values& values) const {
        Record r;
        r.account=account; r.started=started;
        int j=0;
        for(int i:active) {
            if(!valid(i,values[i])) return false;
            r.counters[j++]=values[i];
        }
        if(!sha256(&r,offsetof(Record,digest),r.digest)) return false;
        const wstring tmp=file+L".new."+std::to_wstring(GetCurrentProcessId());
        bool ok=false;
        {
            Handle f(CreateFileW(tmp.c_str(),GENERIC_WRITE,0,nullptr,CREATE_NEW,
                FILE_ATTRIBUTE_NORMAL,nullptr));
            if(!f) return false;
            DWORD bytes=0;
            ok=WriteFile(f.h,&r,sizeof r,&bytes,nullptr) && bytes==sizeof r && FlushFileBuffers(f.h);
        }
        if(ok) {
            if(GetFileAttributesW(file.c_str())!=INVALID_FILE_ATTRIBUTES)
                ok=ReplaceFileW(file.c_str(),tmp.c_str(),(file+L".bak").c_str(),0,nullptr,nullptr)!=0;
            else ok=MoveFileExW(tmp.c_str(),file.c_str(),MOVEFILE_WRITE_THROUGH)!=0;
        }
        if(!ok) DeleteFileW(tmp.c_str());
        return ok;
    }
};
}
