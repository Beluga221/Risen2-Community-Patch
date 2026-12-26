#pragma once
#include "Pistol.h"

namespace pistolTests {
using namespace r2::pistol;

struct Observation {
    Selection gun{101,202,303,guns[2],1,4,20};
    Id ammunition=bullet;
    bool hero=true, equipped=true, stable=true, usable=false;
};

struct Inventory {
    Observation live;
    // Optional changes between the last regular observation and the final
    // check, or immediately after the simulated game command.
    const Observation* before=nullptr;
    const Observation* after=nullptr;
    int calls=0;
    bool succeeds=true;
    bool controlled() const {return live.hero;}
    bool selected(Selection& out) const {
        if(!live.equipped) return false;
        out=live.gun;
        out.quantity=0;
        return true;
    }
    bool stock(Selection& out,const Id& required) const {
        if(live.ammunition!=required) return false;
        out.quantity=live.gun.quantity;
        return true;
    }
    bool canUse() const {return live.usable;}
    bool safe(const Selection& check) {
        bool ok=live.stable && live.gun.same(check);
        if(before) {live=*before;before=nullptr;}
        return ok;
    }
    bool reattach(const Selection& check) {
        ++calls;
        if(!succeeds || !live.gun.same(check)) return false;
        if(after) live=*after;
        else {live.usable=true;live.gun.slot=4;}
        return true;
    }
};

inline bool mappings() {
    // Independent grouping by original template, including patched Wilson.
    const Id bullets[]={
        id("3679af444c8fe949a4d2e4a25e4ff0a2"),id("219f8c887a68d845977658d98f80dcae"),
        id("9f561f20f7603d4b9acc647ce67fa593"),id("da88e5b360cd5743a39a253711f9da06"),
        id("00aa5f79300dc3498a94b2c9fd244186"),id("5027abc6e9247e4a92682afe16f47878"),
        id("391f3cb8e1638c499194b9e5872ec2ad"),id("82ca261f8fbc92489d9571104cfdb8ce")
    };
    const Id pellets[]={
        id("d93bfb772343b5499ca38c058bb68207"),id("244f7a35d0f56f4b9efb6b68e6b86106"),
        id("b802f03779388a48a5e920b5dd2f5906"),id("19fca22369522042b2dbec1c34742e73"),
        id("d89117b40b36d84b924ed71658a668a4")
    };
    const auto test=[](const Id& gun,const Id& expected) {
        const auto found=ammo(gun);
        if(!found || *found!=expected) return false;
        Inventory view;
        view.live.gun.gun=gun;
        view.live.ammunition=expected;
        Watch watch;
        return watch.check(view,10)==State::Pending && watch.check(view,910)==State::Restored &&
               view.calls==1 && view.live.gun.quantity==20 && view.live.gun.gun==gun;
    };
    for(auto& gun:bullets) if(!test(gun,id("4cd2d477ae20b1439a3061fc0355fe2a"))) return false;
    for(auto& gun:pellets) if(!test(gun,id("ed80f06cc7ccbb4a842a5a910c165268"))) return false;
    return std::size(guns)==13 && !ammo(Id{}) && !ammo(shot) && !ammo(bullet);
}

template<class Change>
bool race(Change change,bool post=false) {
    Inventory view;
    Watch watch;
    if(watch.check(view,100)!=State::Pending) return false;
    Observation shifted=view.live;
    shifted.usable=post;
    change(shifted);
    if(post) view.after=&shifted;
    else view.before=&shifted;
    auto result=watch.check(view,1000);
    return post ? view.calls==1 && result==State::Unresolved :
                  view.calls==0 && result==State::Inactive;
}

inline void run() {
    verify(mappings(),"13 pistols select the correct ammunition without consuming it");
    {
        Watch watch;
        Inventory view;
        auto& v=view.live;
        v.usable=true;
        verify(watch.check(view,100)==State::Healthy && !view.calls,"healthy pistol unchanged");
        v.usable=false;v.equipped=false;
        verify(watch.check(view,1100)==State::NoGun && !view.calls,"carried but unequipped pistol ignored");
        v.equipped=true;v.gun.gun={};
        verify(watch.check(view,2100)==State::NoGun && !view.calls,"other trick item ignored");
        v.gun.gun=guns[2];v.gun.quantity=0;
        verify(watch.check(view,3100)==State::NoAmmo && !view.calls,"empty stack stays empty");
        v.gun.quantity=20;v.ammunition=shot;
        verify(watch.check(view,4100)==State::NoAmmo && !view.calls,"buckshot cannot feed bullet pistol");
        v.ammunition=bullet;v.gun.gun=guns[10];
        verify(watch.check(view,5100)==State::NoAmmo && !view.calls,"bullets cannot feed shotgun pistol");
    }
    {
        Watch watch;
        Inventory view;
        auto& v=view.live;
        bool ok=watch.check(view,100)==State::Pending;
        v.hero=false;
        ok=ok && watch.check(view,1100)==State::Inactive;
        v.hero=true;
        ok=ok && watch.check(view,1300)==State::Pending;
        ++v.gun.owner;
        ok=ok && watch.check(view,2300)==State::Pending;
        v.gun.slot=2;
        ok=ok && watch.check(view,3300)==State::Inactive;
        v.gun.slot=4;v.stable=false;
        ok=ok && watch.check(view,4300)==State::Inactive;
        v.stable=true;
        ok=ok && watch.check(view,5300)==State::Pending;
        v.gun.slot=0;
        verify(ok && watch.check(view,6300)==State::Pending && !view.calls,
            "monkey, player change, held gun and attachment changes cancel pending work");
        verify(watch.check(view,8200)==State::Pending && watch.check(view,100)==State::Pending &&
            watch.check(view,999)==State::Pending && !view.calls,"gaps and clock reset restart grace period");
        v.usable=true;
        verify(watch.check(view,1000)==State::Healthy && !view.calls,"temporary cooldown resolves unaided");
        v.usable=false;
        verify(watch.check(view,2000)==State::Pending && watch.check(view,2900)==State::Restored &&
            watch.check(view,3900)==State::Healthy && view.calls==1,"one verified repair after stable failure");
    }
    verify(race([](Observation& v){v.hero=false;}) && race([](Observation& v){v.equipped=false;}) &&
        race([](Observation& v){++v.gun.owner;}) && race([](Observation& v){++v.gun.inventory;}) &&
        race([](Observation& v){++v.gun.stack;}),"late control or inventory change cancels command");
    verify(race([](Observation& v){v.gun.gun=guns[1];}) && race([](Observation& v){++v.gun.index;}) &&
        race([](Observation& v){v.gun.slot=0;}) && race([](Observation& v){v.stable=false;}),
        "late weapon, index, attachment or safety change cancels command");
    verify(race([](Observation& v){--v.gun.quantity;}) && race([](Observation& v){v.ammunition=shot;}) &&
        race([](Observation& v){v.usable=true;}),"late stock change or recovered gun cancels command");
    verify(race([](Observation& v){v.equipped=false;},true) && race([](Observation& v){++v.gun.index;},true) &&
        race([](Observation& v){v.gun.gun=guns[1];},true),"postcheck verifies selected pistol");
    verify(race([](Observation& v){v.hero=false;},true) && race([](Observation& v){++v.gun.owner;},true) &&
        race([](Observation& v){++v.gun.inventory;},true) && race([](Observation& v){++v.gun.stack;},true) &&
        race([](Observation& v){v.gun.slot=0;},true),"postcheck verifies control, ownership and holster");
    verify(race([](Observation& v){--v.gun.quantity;},true) && race([](Observation& v){v.ammunition=shot;},true) &&
        race([](Observation& v){v.usable=false;},true),"postcheck verifies ammunition and usability");
    for(bool commandSucceeded:{false,true}) {
        Watch watch;
        Inventory view;
        view.succeeds=commandSucceeded;
        Observation failed=view.live;
        view.after=&failed;
        verify(watch.check(view,100)==State::Pending && watch.check(view,1000)==State::Unresolved &&
            watch.check(view,2100)==State::Unresolved && watch.check(view,9800)==State::Unresolved &&
            view.calls==1,"unresolved failure never loops, even across a pause");
    }
}
}

static void testPistols() {pistolTests::run();}
