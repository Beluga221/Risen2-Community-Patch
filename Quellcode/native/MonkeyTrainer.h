#pragma once
#include "Counters.h"
#include <atomic>

namespace r2::trainer {
// Skill 78 exists in the live skill array, but the Steam game's serializer
// registers only 77 and 79 around it. Each non-repeatable lesson, in
// contrast, has its own persistent InfoGiven bit in the loaded world.
inline constexpr unsigned skill=78;
inline constexpr unsigned baseOffset=0x14+4*skill;
inline constexpr unsigned modifierOffset=0x198+4*skill;
struct Lesson {const char* name; const char* owner;};
inline constexpr Lesson flannigan{"KALVERAMX2B_00025","Flannigan"};
inline constexpr Lesson quinn{"KALVERAMX2B_00026","Quinn"};

enum class State { Waiting, Inactive, Unavailable, Untrained, Present, Restored, Conflict };
inline std::atomic<State> state{State::Waiting};
inline std::atomic<unsigned> repairs{0};
inline const char* message(State current) noexcept {
    switch(current) {
        case State::Waiting:return "Warte auf den geladenen Spielstand.";
        case State::Inactive:return "Pausiert.";
        case State::Unavailable:return "Lektion oder Faehigkeit nicht sicher lesbar. Kein Eingriff.";
        case State::Untrained:return "Keine abgeschlossene Lektion. Kein Eingriff.";
        case State::Present:return "Gelernt. Faehigkeit vorhanden.";
        case State::Restored:return "Gelernt. Faehigkeit wiederhergestellt.";
        default:return "Abweichender Zustand. Kein Eingriff.";
    }
}

struct LessonState {
    uintptr_t hero=0,skills=0,system=0,first=0,second=0;
    unsigned learned=0,base=0,modifier=0;
    bool sameProof(const LessonState& other) const noexcept {
        return hero==other.hero && skills==other.skills && system==other.system &&
            first==other.first && second==other.second && learned==other.learned;
    }
};

// No state is carried across saves. Check the same hero, world, lesson and
// skill again immediately before restoring the missing 0 -> 1 base value.
template<class World>
State check(World& world) noexcept {
    LessonState current;
    if(!world.read(current)) return State::Unavailable;
    if(!current.learned) return current.base ? State::Conflict : State::Untrained;
    if(current.base==1) return State::Present;
    if(current.base || current.modifier) return State::Conflict;
    LessonState fresh;
    if(!world.read(fresh) || !current.sameProof(fresh) || fresh.base || fresh.modifier ||
       !world.restore(fresh)) return State::Conflict;
    return State::Restored;
}

// Build 11478 only. The caller has already checked the game executable.
// The two record lookups run on the game's own HUD thread. No bCString,
// inventory, journal, payment or Steam achievement commands are issued.
struct WorldView {
    uintptr_t image;
    static unsigned char byteAt(uintptr_t p) noexcept {
        return *reinterpret_cast<volatile const unsigned char*>(p);
    }
    static bool equal(uintptr_t p,const char* expected) noexcept {
        if(!aligned(p)) return false;
        for(unsigned i=0;;++i) {
            if(byteAt(p+i)!=static_cast<unsigned char>(expected[i])) return false;
            if(!expected[i]) return true;
        }
    }
    static unsigned indexFor(const char* name,unsigned capacity,bool lower) noexcept {
        unsigned value=5381;
        for(;*name;++name) {
            unsigned c=static_cast<unsigned char>(*name);
            if(lower && c>='A' && c<='Z') c+='a'-'A';
            value=value*33+c;
        }
        return value%capacity;
    }
    // The info system indexes names case-insensitively. Check the original
    // case-sensitive name inside the object as well as the expected owner.
    bool lesson(uintptr_t system,const Lesson& key,uintptr_t& record,unsigned& given) const noexcept {
        const auto buckets=word(system+0x14),capacity=word(system+0x18);
        if(!aligned(buckets) || !capacity || capacity>65536) return false;
        for(unsigned pass=0;pass<2;++pass) {
            auto node=word(buckets+4*indexFor(key.name,capacity,pass==0));
            for(unsigned count=0;node && count<64;++count,node=word(node+12)) {
                if(!aligned(node)) return false;
                const auto candidate=word(node+4);
                if(!aligned(candidate) || word(candidate)!=image+0x74475c ||
                   !equal(word(candidate+0x10),key.name)) continue;
                // Require a finished, non-repeatable 1000 gold lesson. The
                // mere presence of its name in a save means nothing.
                if(!equal(word(candidate+0x1c),key.owner) || word(candidate+0x40)!=1000 ||
                   byteAt(candidate+0x51) || byteAt(candidate+0x5c) || word(candidate+0x58)) return false;
                record=candidate;
                given=byteAt(candidate+0x28);
                return given<=1;
            }
        }
        return false;
    }
    bool records(LessonState& s) const noexcept {
        if(!aligned(s.system) || word(s.system)!=image+0x7763e4 ||
           word(s.system+0x10)!=image+0x7763c8 || !word(s.system+0x20) ||
           word(s.system+0x40)) return false;
        unsigned a=0,b=0;
        if(!lesson(s.system,flannigan,s.first,a) || !lesson(s.system,quinn,s.second,b)) return false;
        s.learned=a | (b<<1);
        return true;
    }
    bool values(LessonState& s) const noexcept {
        if(!aligned(s.skills) || word(s.skills)!=image+0x75527c || word(s.skills+0xc)!=s.hero) return false;
        s.base=word(s.skills+baseOffset);
        s.modifier=word(s.skills+modifierOffset);
        return true;
    }
    bool read(LessonState& s) const noexcept {
        using Player=uintptr_t* (__cdecl *)(uintptr_t*);
        using GetProperty=uintptr_t (__thiscall *)(uintptr_t,unsigned);
        uintptr_t controlled=0;
        reinterpret_cast<Player>(image+0x607f50)(&s.hero);
        reinterpret_cast<Player>(image+0x607f70)(&controlled);
        if(!aligned(s.hero) || s.hero!=controlled || !(word(image+0xbbbf44)&1)) return false;
        s.system=word(image+0xbbbf38);
        if(!records(s)) return false;
        const auto table=word(s.hero);
        if(!aligned(table)) return false;
        const auto get=word(table+0x70);
        if(get<image+0x1000 || get>=image+0x6e2530) return false;
        // eEPropertySetType_Skills (0x4e) belongs to PC_Hero only.
        s.skills=reinterpret_cast<GetProperty>(get)(s.hero,0x4e);
        return values(s);
    }
    static bool restore(const LessonState& s) noexcept {
        // The usual Teach/SetBase path fires OnPlayer_Change_SkillBase.
        // This is a load repair, never a new lesson or achievement event.
        auto* base=reinterpret_cast<volatile LONG*>(s.skills+baseOffset);
        return InterlockedCompareExchange(base,1,0)==0 && *base==1;
    }
};

inline State inspect(uintptr_t image) noexcept {
    __try {
        WorldView view{image};
        return check(view);
    } __except(GetExceptionCode()==EXCEPTION_ACCESS_VIOLATION ?
        EXCEPTION_EXECUTE_HANDLER : EXCEPTION_CONTINUE_SEARCH) {return State::Unavailable;}
}
inline void tick(uintptr_t image,bool controlled) noexcept {
    const auto result=controlled ? inspect(image) : State::Inactive;
    if(result==State::Restored) ++repairs;
    state.store(result);
}
}
