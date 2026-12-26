#pragma once
#include "MonkeyTrainer.h"

namespace trainerTests {
using namespace r2::trainer;

// 32-bit stand-ins for the exact fields consumed in the game. Use real
// lookups, guards and compare/exchange, without touching an installed game.
struct Fixture : WorldView {
    static constexpr uintptr_t origin=0x400000;
    using Info=std::array<uint32_t,40>;
    using Node=std::array<uint32_t,4>;
    std::array<uint32_t,201> skills{};
    std::array<uint32_t,40> system{};
    std::array<uint32_t,17> buckets{};
    Info first{},second{};
    Node left{},right{};
    unsigned reads=0;
    bool controlled=true;
    void (*change)(Fixture&)=nullptr;
    static uintptr_t addr(const void* p) {return reinterpret_cast<uintptr_t>(p);}
    Fixture() : WorldView{origin} {
        alignas(4) static constexpr char name1[]="KALVERAMX2B_00025",name2[]="KALVERAMX2B_00026";
        alignas(4) static constexpr char npc1[]="Flannigan",npc2[]="Quinn";
        skills[0]=0xb5527c;
        skills[3]=addr(this);
        skills[5+77]=1;   // Pickpocket
        skills[5+79]=1;   // Pick lock
        skills[5+80]=1;   // Parrot trainer
        system[0]=0xb763e4;
        system[4]=0xb763c8;
        system[5]=addr(buckets.data());
        system[6]=17;
        system[8]=2;
        first[0]=second[0]=0xb4475c;
        first[4]=addr(name1); second[4]=addr(name2);
        first[7]=addr(npc1); second[7]=addr(npc2);
        first[0x40/4]=second[0x40/4]=1000;
        left[1]=addr(first.data()); right[1]=addr(second.data());
        buckets[1]=addr(left.data()); buckets[2]=addr(right.data());
    }
    Fixture(const Fixture&)=delete;
    Fixture& operator=(const Fixture&)=delete;
    bool read(LessonState& s) noexcept {
        if(++reads==2 && change) change(*this);
        s.hero=addr(this);
        s.system=addr(system.data());
        s.skills=addr(skills.data());
        return controlled && records(s) && values(s);
    }
    void lessons(unsigned mask) {
        first[0x28/4]=mask&1;
        second[0x28/4]=(mask>>1)&1;
    }
};

inline bool load(unsigned mask,bool upper=false) {
    Fixture f;
    if(upper) {
        f.buckets[6]=f.buckets[1]; f.buckets[7]=f.buckets[2];
        f.buckets[1]=f.buckets[2]=0;
    }
    f.lessons(mask);
    const auto first=f.first,second=f.second;
    const auto system=f.system;
    auto expected=f.skills;
    if(mask) expected[5+78]=1;
    return check(f)==(mask ? State::Restored : State::Untrained) &&
        check(f)==(mask ? State::Present : State::Untrained) &&
        f.skills==expected && f.first==first && f.second==second && f.system==system;
}
template<class Damage>
bool skip(Damage damage) {
    Fixture f;
    f.lessons(1);
    damage(f);
    auto before=f.skills;
    const auto result=check(f);
    return (result==State::Conflict || result==State::Unavailable) && f.skills==before;
}
inline bool switching() {
    Fixture f;
    const auto empty=f.skills;
    for(unsigned mask : {0u,2u,0u,1u,3u,1u,0u}) {
        f.skills=empty; // game reads the skill properties in a different save
        f.lessons(mask);
        if(check(f)!=(mask?State::Restored:State::Untrained)) return false;
        if(!mask && f.skills!=empty) return false;
    }
    return true;
}
inline bool changed(void (*fn)(Fixture&)) {
    Fixture f;
    f.lessons(2);
    f.change=fn;
    return check(f)==State::Conflict && f.skills[5+78]==0;
}
}

inline void testMonkeyTrainer() {
    using namespace trainerTests;
    verify(load(0),"neither lesson completed: no grant even with other perks");
    verify(load(1),"Flannigan lesson restores only Monkey Trainer, once");
    verify(load(2),"Quinn lesson restores only Monkey Trainer, once");
    verify(load(3),"both old lessons still give one skill");
    verify(load(1,true) && load(2,true),"original and normalized dialogue table keys");
    verify(switching(),"reloads and older saves never inherit another save's proof");
    {
        Fixture f;
        f.skills[5+78]=1;
        const auto before=f.skills;
        verify(check(f)==State::Conflict && f.skills==before,"no removal of an existing skill without lesson data");
        f.lessons(2);
        verify(check(f)==State::Present && f.skills==before,"healthy skill stays unchanged");
    }
    verify(skip([](Fixture& f){f.controlled=false;}),"no intervention while controlling another actor");
    verify(skip([](Fixture& f){f.system[0x40/4]=1;}),"never run during dialogue");
    verify(skip([](Fixture& f){f.first[0x5c/4]=1;}) &&
           skip([](Fixture& f){f.first[0x58/4]=7;}),"reject running and interrupted lessons");
    verify(skip([](Fixture& f){f.first[0x28/4]=2;}) &&
           skip([](Fixture& f){f.first[0x40/4]=0;}) &&
           skip([](Fixture& f){f.first[0x50/4]=0x100;}),"reject unknown flags, prices and repeatable lessons");
    verify(skip([](Fixture& f){f.first[7]=f.second[7];}) &&
           skip([](Fixture& f){f.first[4]=f.second[4];}),"lesson ID and owner must both match");
    verify(skip([](Fixture& f){f.skills[3]+=4;}) &&
           skip([](Fixture& f){f.skills[0]=0;}) &&
           skip([](Fixture& f){f.system[0]=0;}),"wrong owner and unknown game objects refused");
    verify(skip([](Fixture& f){f.system[6]=0;}) &&
           skip([](Fixture& f){f.buckets[2]=0;}) &&
           skip([](Fixture& f){f.right[1]=0; f.right[3]=f.buckets[2];}),"missing and cyclic lesson data refused");
    verify(skip([](Fixture& f){f.skills[5+78]=2;}) &&
           skip([](Fixture& f){f.skills[0x198/4+78]=1;}),"unexpected skill or equipment modifier left intact");
    verify(changed([](Fixture& f){f.lessons(0);}) &&
           changed([](Fixture& f){f.lessons(1);}) &&
           changed([](Fixture& f){f.controlled=false;}),"last-moment save, proof and control changes cancel recovery");
    {
        Fixture f;
        f.lessons(1);
        LessonState s;
        const bool ok=f.read(s);
        f.skills[5+78]=2;
        verify(ok && !f.restore(s) && f.skills[5+78]==2,"compare/exchange never overwrites a late skill change");
    }
}
