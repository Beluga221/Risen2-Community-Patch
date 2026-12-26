#pragma once
#include "Profile.h"

namespace r2 {
static_assert(sizeof(void*)==4,"The Steam version of Risen 2 is 32 bit.");
struct Snapshot {
    uintptr_t table=0;
    std::array<uintptr_t,18> nodes{};
    Values values{};
    bool layout(const Snapshot& other) const {return table==other.table && nodes==other.nodes;}
    bool matches(const Snapshot& other) const {return layout(other) && same(values,other.values);}
};
inline bool aligned(uintptr_t p) {return p>=0x10000 && p<0x7fff0000 && (p&3)==0;}
inline uint32_t word(uintptr_t p) {return *reinterpret_cast<volatile const uint32_t*>(p);}

// Only the checked game's in-process table. A table being torn down is not a new game.
inline bool readTable(uintptr_t admin,uintptr_t vtable,Snapshot& s) {
    __try {
        if(word(admin)!=vtable || word(admin+0x74)!=43 || word(admin+0x78)!=43 ||
           word(admin+0x7c)!=17) return false;
        s.table=word(admin+0x70);
        if(!aligned(s.table)) return false;
        s.nodes.fill(0);
        unsigned count=0;
        for(unsigned bucket=0;bucket<43;++bucket) {
            for(uintptr_t node=word(s.table+bucket*4);node;node=word(node+0x24)) {
                if(!aligned(node) || ++count>17) return false;
                const uint32_t key=word(node);
                const unsigned i=key&0xff;
                if(i==0 || i>17 || key!=(i<16?0x10000000u:0x20000000u)+i ||
                   s.nodes[i] || (key>>4)%43!=bucket || word(node+0x20)!=bucket ||
                   word(node+12)!=key || word(node+8)!=(i<16?0u:1u)) return false;
                auto name=reinterpret_cast<const char*>(word(node+16));
                if(!name || memcmp(name,names[i],strlen(names[i])+1)!=0) return false;
                s.nodes[i]=node;
                uint64_t value=word(node+24);
                if(i>=16) value|=uint64_t(word(node+28))<<32;
                if(!valid(i,value)) return false;
                s.values[i]=value;
            }
        }
        return count==17 && word(admin+0x70)==s.table && word(admin+0x7c)==17;
    } __except(GetExceptionCode()==EXCEPTION_ACCESS_VIOLATION ?
        EXCEPTION_EXECUTE_HANDLER : EXCEPTION_CONTINUE_SEARCH) {return false;}
}
inline bool restoreOne(uintptr_t node,int i,uint64_t value) {
    __try {
        const uintptr_t address=node+24;
        if(i>=16) {
            if(address%8) return false;
            return InterlockedCompareExchange64(reinterpret_cast<volatile LONG64*>(address),
                static_cast<LONG64>(value),0)==0;
        }
        return InterlockedCompareExchange(reinterpret_cast<volatile LONG*>(address),
            static_cast<LONG>(value),0)==0;
    } __except(GetExceptionCode()==EXCEPTION_ACCESS_VIOLATION ?
        EXCEPTION_EXECUTE_HANDLER : EXCEPTION_CONTINUE_SEARCH) {return false;}
}
struct GameTable {
    uintptr_t admin,vtable;
    bool read(Snapshot& s) const {return readTable(admin,vtable,s);}
    bool restore(Snapshot& initial, const Values& saved) const {
        Snapshot latest;
        if(!read(latest) || !latest.matches(initial)) return false;
        if(same(saved,Values{})) return true;
        if(!same(initial.values,Values{})) return false;
        for(int i:active) {
            if(saved[i] && (i>=16 && (initial.nodes[i]+24)%8)) return false;
            if(!valid(i,saved[i])) return false;
        }
        for(int i:active) {
            if(!saved[i]) continue;
            if(!read(latest) || !latest.matches(initial) ||
               !restoreOne(initial.nodes[i],i,saved[i])) return false;
            initial.values[i]=saved[i];
        }
        return read(latest) && latest.matches(initial);
    }
};
}
