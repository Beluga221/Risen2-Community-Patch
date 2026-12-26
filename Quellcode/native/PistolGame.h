#pragma once
#include "Counters.h"
#include "Pistol.h"
#include "MonkeyTrainer.h"
#include <atomic>

namespace r2::pistol {
// Risen 2 Steam Build 11478 only. The caller checks the full game checksum.
// The HUD script runs on the game's UI thread. The counter worker only
// registers the callback and reads its status, never a live inventory.
using Script=int (__stdcall *)(int,char*);
inline uintptr_t imageBase=0;
inline Script originalHud=nullptr,canUsePistol=nullptr;
inline std::atomic<State> state{State::Waiting};
inline std::atomic<unsigned> repairs{0};
inline std::atomic_flag checking=ATOMIC_FLAG_INIT;

struct Inventory {
    uintptr_t hero=0,inv=0;
    template<typename Fn> static Fn game(uintptr_t rva) noexcept {
        return reinterpret_cast<Fn>(imageBase+rva);
    }
    using QueryPlayer=uintptr_t* (__cdecl *)(uintptr_t*);
    using Query=uintptr_t (__thiscall *)(uintptr_t);
    using Find=uintptr_t (__thiscall *)(uintptr_t,int);
    bool controlled() noexcept {
        uintptr_t self=0,controlledActor=0;
        game<QueryPlayer>(0x607f50)(&self);
        game<QueryPlayer>(0x607f70)(&controlledActor);
        if(!aligned(self) || self!=controlledActor) return false;
        const auto inventory=game<Query>(0x60bdb0)(reinterpret_cast<uintptr_t>(&self));
        if(!aligned(inventory) || word(inventory+0xc)!=self) return false;
        hero=self; inv=inventory;
        return true;
    }
    static bool getId(uintptr_t stack,Id& idOut) noexcept {
        const auto name=game<Query>(0x390570)(stack+8);
        if(!aligned(name)) return false;
        memcpy(idOut.data(),reinterpret_cast<const void*>(name),idOut.size());
        return true;
    }
    bool selected(Selection& s) const noexcept {
        // gCInventory_PS::GetEquippedStack(Left). A carried or quickslotted
        // weapon by itself must never trigger automatic equipping.
        const auto stack=game<Find>(0x1cda80)(inv,2);
        if(!aligned(stack) || word(stack+0x20)!=2 || word(stack+0x1c)!=0 ||
           !word(stack+0x28) || !getId(stack,s.gun) || !ammo(s.gun)) return false;
        const auto first=word(inv+0x24), count=word(inv+0x28);
        if(!aligned(first) || !count || count>8192 || stack<first || (stack-first)%0x34 ||
           (stack-first)/0x34>=count) return false;
        s.owner=hero; s.inventory=inv; s.stack=stack;
        s.index=static_cast<int>((stack-first)/0x34);
        s.slot=static_cast<int>(word(stack+0x14));
        return true;
    }
    bool stock(Selection& s,const Id& expected) const noexcept {
        // The game's own ordinary, unattached stack lookup. A different
        // ammunition type in the inventory does not make the gun usable.
        using FindItem=int (__thiscall *)(uintptr_t,const Id*,int,int);
        const auto at=game<FindItem>(0x1cd8a0)(inv,&expected,0,-1);
        if(at<0) return false;
        const auto stack=game<Find>(0x1cda60)(inv,at);
        Id actual{};
        if(!aligned(stack) || !getId(stack,actual) || actual!=expected ||
           word(stack+0x1c)!=0 || word(stack+0x14)!=0 || word(stack+0x20)!=0) return false;
        s.quantity=static_cast<int>(word(stack+0x28));
        return s.quantity>0;
    }
    bool canUse() const noexcept {
        // This export only checks the equipped pistol and its ammo lookup.
        // No shot, reload, cooldown or inventory command is invoked.
        uintptr_t actors[2]={hero,0};
        return canUsePistol(sizeof actors,reinterpret_cast<char*>(actors))!=0;
    }
    bool safe(const Selection& s) const noexcept {
        if(game<Find>(0x1cda60)(inv,s.index)!=s.stack ||
           !game<Query>(0x390610)(s.stack+8)) return false;
        const auto other=game<Find>(0x1cdab0)(inv,4);
        if(other!=(s.slot==4?s.stack:0u)) return false;
        const auto first=word(inv+0x24),count=word(inv+0x28);
        if(!aligned(first) || count>8192) return false;
        for(unsigned i=0;i<count;++i) {
            const auto entry=first+0x34*i;
            const auto slot=word(entry+0x14);
            if(slot==1 || slot==2 || (entry!=s.stack && (word(entry+0x20)==2 || slot==4)))
                return false;
        }
        // Never reinterpret another item's attachment as a free holster.
        if(s.slot==0 && game<Query>(0x38bae0)(s.stack+0x0c)) return false;
        return true;
    }
    bool reattach(const Selection& s) const noexcept {
        // Recreate only the transient holster attachment as on a regular
        // load. No write to EquipSlot, QuickSlot, Amount or the save file.
        using Detach=int (__thiscall *)(uintptr_t,int);
        using Attach=bool (__thiscall *)(uintptr_t,int,int);
        if(s.slot==4 && game<Detach>(0x1ca7c0)(inv,4)!=s.index) return false;
        if(game<Find>(0x1cda80)(inv,2)!=s.stack || game<Find>(0x1cda60)(inv,s.index)!=s.stack ||
           word(s.stack+0x14)!=0 || game<Find>(0x1cdab0)(inv,4)) return false;
        return game<Attach>(0x1ca740)(inv,s.index,4);
    }
};

inline int __stdcall hudEvent(int size,char* data) {
    int result=originalHud(size,data);
    if(state.load()==State::Unsupported || checking.test_and_set()) return result;
    static ULONGLONG next=0;
    static Watch watch;
    const auto now=GetTickCount64();
    if(now>=next) {
        next=now+200;
        Inventory view;
        const auto observed=watch.check(view,now);
        // Share the ordinary HUD update with the lesson check. No extra
        // thread, secondary script registration or frame limit required.
        trainer::tick(imageBase,view.hero!=0);
        if(observed==State::Restored) ++repairs;
        state.store(observed);
    }
    checking.clear();
    return result;
}

// Use the typed script registry, not executable code. Decline an unknown
// version or an event another mod has already replaced. The game owns the
// proxy and the ASI remains loaded until this process terminates.
inline void registerHud(uintptr_t image) noexcept {
    if(state.load()!=State::Waiting) return;
    const auto proxy=image+0xcde83c;
    if(word(proxy)!=image+0x7c97f4) return;
    auto script=word(proxy+4);
    if(!aligned(script) || !word(script+0x10)) return;
    auto game=reinterpret_cast<HMODULE>(image);
    auto hud=GetProcAddress(game,"?GameHUD_EquipSlotsPanel_OnGameMsg@@YGHHPAD@Z");
    auto use=GetProcAddress(game,"?CanUseDirtyTrickPistole@@YGHHPAD@Z");
    if(reinterpret_cast<uintptr_t>(hud)!=image+0x511040 ||
       reinterpret_cast<uintptr_t>(use)!=image+0x45ba90 ||
       word(script+0x10)!=image+0x511040 || word(script+0x14)!=word(image+0xc13008)) {
        state.store(State::Unsupported);
        return;
    }
    imageBase=image;
    originalHud=Inventory::game<Script>(0x511040);
    canUsePistol=Inventory::game<Script>(0x45ba90);
    state.store(State::Registered);
    if(InterlockedCompareExchangePointer(reinterpret_cast<void* volatile*>(script+0x10),
        reinterpret_cast<void*>(&hudEvent),reinterpret_cast<void*>(originalHud))!=
        reinterpret_cast<void*>(originalHud)) state.store(State::Unsupported);
}
inline const char* message(State current) noexcept {
    switch(current) {
        case State::Waiting:return "Warte auf die Spieloberflaeche.";
        case State::Registered:return "Warte auf das Ausruestungsfenster im Spiel.";
        case State::Inactive:return "Pausiert.";
        case State::NoGun:return "Keine passende Pistole ausgeruestet.";
        case State::NoAmmo:return "Keine passende freie Munition.";
        case State::Healthy:return "Passende Munition erkannt. Kein Eingriff.";
        case State::Pending:return "Pruefe die Zuordnung erneut.";
        case State::Restored:return "Munition wieder erkannt.";
        case State::Unresolved:return "Zuordnung nicht bestaetigt. Im Inventar neu ausruesten.";
        default:return "Kein kompatibles Ausruestungsmenue.";
    }
}
}
