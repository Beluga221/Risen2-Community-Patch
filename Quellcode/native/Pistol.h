#pragma once
#include "Profile.h"

namespace r2::pistol {
// Serialized template IDs, in the order in which the game stores the bytes.
using Id=std::array<BYTE,16>;
constexpr Id id(const char (&hex)[33]) {
    Id bytes{};
    for(unsigned i=0;i<32;++i) {
        int n=hex[i]<='9'?hex[i]-'0':hex[i]-'a'+10;
        bytes[i/2]=static_cast<BYTE>(bytes[i/2]*16+n);
    }
    return bytes;
}
constexpr Id bullet=id("4cd2d477ae20b1439a3061fc0355fe2a");
constexpr Id shot=id("ed80f06cc7ccbb4a842a5a910c165268");
constexpr Id guns[]={
    id("3679af444c8fe949a4d2e4a25e4ff0a2"),id("219f8c887a68d845977658d98f80dcae"),
    id("9f561f20f7603d4b9acc647ce67fa593"),id("da88e5b360cd5743a39a253711f9da06"),
    id("00aa5f79300dc3498a94b2c9fd244186"),id("5027abc6e9247e4a92682afe16f47878"),
    id("391f3cb8e1638c499194b9e5872ec2ad"),id("82ca261f8fbc92489d9571104cfdb8ce"),
    id("d93bfb772343b5499ca38c058bb68207"),id("244f7a35d0f56f4b9efb6b68e6b86106"),
    id("b802f03779388a48a5e920b5dd2f5906"),id("19fca22369522042b2dbec1c34742e73"),
    id("d89117b40b36d84b924ed71658a668a4")
};
inline const Id* ammo(const Id& gun) noexcept {
    for(unsigned i=0;i<std::size(guns);++i)
        if(guns[i]==gun) return i<8 ? &bullet : &shot;
    return nullptr;
}

// EquipSlot (persistent selection) and Slot (temporary attachment) are
// distinct. Only reattach a holstered gun. Hands and QuickSlot are off limits.
struct Selection {
    uintptr_t owner=0,inventory=0,stack=0;
    Id gun{};
    int index=-1,slot=-1,quantity=0;
    bool same(const Selection& b) const noexcept {
        return owner==b.owner && inventory==b.inventory && stack==b.stack &&
            gun==b.gun && index==b.index && slot==b.slot && quantity==b.quantity;
    }
};
enum class State { Waiting, Registered, Inactive, NoGun, NoAmmo, Healthy, Pending,
    Restored, Unresolved, Unsupported };
struct Watch {
    Selection candidate{};
    ULONGLONG since=0,last=0;
    bool attempted=false;
    void reset() noexcept {*this=Watch{};}
    template<class Inventory>
    State check(Inventory& view,ULONGLONG now) noexcept {
        Selection current;
        if(!view.controlled()) {reset();return State::Inactive;}
        if(!view.selected(current) || !ammo(current.gun)) {reset();return State::NoGun;}
        if(!view.stock(current,*ammo(current.gun)) || current.quantity<=0) {reset();return State::NoAmmo;}
        if(view.canUse()) {reset();return State::Healthy;}
        if((current.slot!=0 && current.slot!=4) || !view.safe(current)) {reset();return State::Inactive;}
        if(!candidate.same(current) || now<last || (!attempted && now-last>1500)) {
            candidate=current; since=last=now; attempted=false;
            return State::Pending;
        }
        last=now;
        if(attempted) return State::Unresolved;
        if(now-since<900) return State::Pending;
        attempted=true;
        // Recheck identity, ammunition and the game's own failure on the game
        // thread. Never queue a stack pointer for later use.
        Selection fresh;
        if(!view.controlled() || !view.selected(fresh) || !view.stock(fresh,*ammo(current.gun)) ||
           !fresh.same(current) || !view.safe(fresh) || view.canUse()) {reset();return State::Inactive;}
        if(!view.reattach(fresh)) return State::Unresolved;
        Selection after;
        if(!view.controlled() || !view.selected(after) || after.gun!=current.gun ||
           after.owner!=current.owner || after.inventory!=current.inventory ||
           after.stack!=current.stack || after.index!=current.index || after.slot!=4 ||
            !view.stock(after,*ammo(current.gun)) || after.quantity!=current.quantity || !view.canUse())
            return State::Unresolved;
        reset();
        return State::Restored;
    }
};
}
