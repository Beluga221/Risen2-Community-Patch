#pragma once
#include "Profile.h"
#include <cmath>

namespace r2 {
// Space the submissions, not the simulation. A late frame (including a load
// or an Alt-Tab) starts a new period and never earns a burst of fast frames.
struct FramePacer {
    LONGLONG frequency=0, period=0, previous=0;
    Handle timer{nullptr};
    bool configure(double rate) noexcept {
        LARGE_INTEGER hz{};
        if(!(rate>=1 && rate<=60) || !QueryPerformanceFrequency(&hz) || hz.QuadPart<=0)
            return false;
        frequency=hz.QuadPart;
        period=static_cast<LONGLONG>(std::ceil(static_cast<double>(frequency)/rate));
        previous=0;
        if(!timer) timer.h=CreateWaitableTimerExW(nullptr,nullptr,CREATE_WAITABLE_TIMER_HIGH_RESOLUTION,
            TIMER_MODIFY_STATE|SYNCHRONIZE);
        return true;
    }
    LONGLONG remaining(LONGLONG now) const noexcept {
        if(!previous || now<previous || now-previous>=period) return 0;
        return period-(now-previous);
    }
    LONGLONG pace() noexcept {
        LARGE_INTEGER now{};
        while(QueryPerformanceCounter(&now)) {
            const LONGLONG ticks=remaining(now.QuadPart);
            if(!ticks) break;
            // Sleep for the bulk of the interval. No system timer resolution
            // changes. Keep the final precision wait under half a millisecond.
            const LONGLONG units=ticks*10000000/frequency;
            if(units>5000) {
                LARGE_INTEGER relative{};
                relative.QuadPart=-(units-4000);
                if(timer && SetWaitableTimer(timer.h,&relative,0,nullptr,nullptr,FALSE) &&
                   WaitForSingleObject(timer.h,static_cast<DWORD>(units/10000)+5)==WAIT_OBJECT_0)
                    continue;
                Sleep(1);
            } else YieldProcessor();
        }
        previous=now.QuadPart;
        return previous;
    }
};

// Called only for a verified Risen 2 installation with the option enabled.
bool startFrameLimit(double rate) noexcept;
unsigned frameSample() noexcept;
}
