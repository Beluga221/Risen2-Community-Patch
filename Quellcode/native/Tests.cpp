#include "Counters.h"
#include "FramePacer.h"
#include <stdexcept>
using namespace r2;

static int passed=0;
void verify(bool ok,const char* label) {
    if(!ok) throw std::runtime_error(label);
    ++passed; puts(label);
}
#include "FrameOptionsTests.h"
#include "PistolTests.h"
#include "MonkeyTrainerTests.h"

static void testFrameTiming() {
    FramePacer clock;
    verify(!clock.configure(0) && !clock.configure(61) && !clock.configure(-1),"invalid caps rejected");
    verify(clock.configure(60) && clock.period*60>=clock.frequency &&
        (clock.period-1)*60<clock.frequency,"60 FPS rounds up to whole ticks");
    verify(!clock.remaining(1234),"first frame never blocked");
    clock.previous=5000;
    verify(clock.remaining(5001)==clock.period-1 && !clock.remaining(5000+clock.period) &&
        !clock.remaining(5000+clock.frequency) && !clock.remaining(1),"early, on time, late, reset");
    verify(clock.configure(48) && clock.period*48>=clock.frequency && clock.previous==0,
        "lower cap respected");
    if(!clock.configure(60)) throw std::runtime_error("clock unavailable");
    auto last=clock.pace();
    const auto first=last;
    for(unsigned i=0;i<60;++i) {
        const auto now=clock.pace();
        if(now-last<clock.period) throw std::runtime_error("frame submitted too early");
        last=now;
    }
    verify(last-first>=clock.frequency,"60 real frame intervals take at least one second");
    printf("Measured %.3f FPS\n",60.0*static_cast<double>(clock.frequency)/static_cast<double>(last-first));
}
struct Fixture {
    DWORD admin[32]={},heads[44]={}; // one padding word before 64-bit counters
    alignas(8) DWORD nodes[18][10]={};
    GameTable game{reinterpret_cast<uintptr_t>(admin),0x1234};
    Fixture() {
        admin[0]=0x1234; admin[28]=reinterpret_cast<DWORD>(heads);
        admin[29]=admin[30]=43; admin[31]=17;
        for(unsigned i=1;i<=17;++i) {
            DWORD* node=nodes[i];
            node[0]=node[3]=(i<16?0x10000000u:0x20000000u)+i;
            node[2]=i>=16;
            node[4]=reinterpret_cast<DWORD>(names[i]);
            node[8]=(node[0]>>4)%43;
            node[9]=heads[node[8]];
            heads[node[8]]=reinterpret_cast<DWORD>(node);
        }
    }
};
int wmain(int argc, wchar_t** argv) {
    if(argc!=2) return 2;
    try {
        const wstring folder=argv[1];
        testFrameTiming();
        testFrameOptions(folder);
        testPistols();
        testMonkeyTrainer();
        Profile p{folder+L"\\fixture.dat",123,789};
        Values test{},read{};
        uint64_t stamp=0;
        verify(p.load(read,stamp) && stamp==0 && same(read,test),"empty profile");
        test[14]=17; test[3]=500; test[4]=2;
        verify(p.save(test) && p.load(read,stamp) && read==test && stamp==789,"round trip 17, 500, 2");
        auto wrong=p; wrong.account=345;
        verify(!wrong.load(read,stamp),"other account rejected");
        Fixture a; Snapshot s;
        verify(a.game.read(s) && a.game.restore(s,test) && same(s.values,test),"17 ambient restored");
        verify(!a.game.restore(s,test),"cannot add a second time");
        for(int count=18;count<=20;count++) {
            Snapshot t;
            a.nodes[14][6]++;
            verify(a.game.read(t) && t.layout(s) && includes(t.values,s.values) &&
                p.save(t.values) && p.load(read,stamp) && read[14]==static_cast<unsigned>(count) &&
                read[4]==2 && read[3]==500,"one more ambient saved");
            s=t;
        }
        // Simulate distinct starts with an empty in-game table, using only the fixture.
        // Recreate the 17 -> 18 transition and keep the previous save intact on a quiet start.
        {
            Profile first{folder+L"\\restart.dat",123,1001};
            Profile next{first.file,123,1002};
            Profile last{first.file,123,1003};
            auto prior=first;
            prior.file+=L".bak";
            Values before=test,after=test,loaded{};
            after[14]=18;
            uint64_t origin=0;
            verify(first.save(before) && first.save(after) && prior.load(loaded,origin) &&
                loaded==before && origin==first.started,"18 saved, backup still holds 17");
            Fixture restarted;
            Snapshot state;
            verify(next.load(loaded,origin) && origin==first.started && origin!=next.started &&
                restarted.game.read(state) && restarted.game.restore(state,loaded) &&
                state.values==after,"fresh session restores 18 ambient, 500 gold, 2 quests");
            verify(!restarted.game.restore(state,loaded) && restarted.nodes[14][6]==18 &&
                prior.load(loaded,origin) && loaded==before,"no double counting or backup rotation on restart");
            ++restarted.nodes[14][6];
            verify(restarted.game.read(state) && state.values[14]==19 && next.save(state.values) &&
                prior.load(loaded,origin) && loaded==after && origin==first.started,
                "new increment to 19 keeps previous 18 as backup");
            Fixture finalSession;
            verify(last.load(loaded,origin) && origin==next.started && finalSession.game.read(state) &&
                finalSession.game.restore(state,loaded) && state.values[14]==19 &&
                state.values[3]==500 && state.values[4]==2,"second restart restores 19 unchanged");
            ++finalSession.nodes[14][6];
            verify(finalSession.game.read(state) && state.values[14]==20 && last.save(state.values) &&
                last.load(loaded,origin) && loaded==state.values && origin==last.started,
                "threshold of 20 after multiple restarts");
            if(!DeleteFileW(first.file.c_str()) || !DeleteFileW(prior.file.c_str())) return 6;
        }
        Fixture b;
        verify(b.game.read(s) && b.game.restore(s,read) && s.values[14]==20,"20 after restart");
        auto backup=p; backup.file+=L".bak";
        verify(backup.load(read,stamp) && read[14]==19,"backup contains 19");
        verify(!includes(read,s.values),"rollback refused");
        Fixture c;
        c.nodes[6][6]=7;
        Values many{};
        for(int i:active) many[i]=1;
        many[16]=0x8000000000000001ULL; many[17]=0x1122334455667788ULL;
        verify(c.game.read(s) && c.game.restore(s,many) && same(s.values,many) &&
            s.values[6]==7 && c.nodes[17][7]==0x11223344,"all 16 fields and retired field");
        c.nodes[7][4]=c.nodes[5][4];
        verify(!c.game.read(s),"changed name refused");
        Fixture d;
        d.nodes[1][9]=reinterpret_cast<DWORD>(d.nodes[1]);
        verify(!d.game.read(s),"cycle refused");
        Fixture e;
        e.game.read(s); e.nodes[2][6]=1;
        verify(!e.game.restore(s,test) && e.nodes[14][6]==0,"concurrent change refused");
        e.admin[28]=0x20000;
        verify(!e.game.read(s),"unavailable table refused");
        test[10]=2;
        verify(!p.save(test),"invalid DLC flag refused");
        {
            Handle f(CreateFileW(p.file.c_str(),GENERIC_WRITE,0,nullptr,OPEN_EXISTING,0,nullptr));
            const BYTE n=1; DWORD written;
            SetFilePointer(f.h,25,nullptr,FILE_BEGIN);
            if(!WriteFile(f.h,&n,1,&written,nullptr)) return 3;
        }
        verify(!p.load(read,stamp),"corrupted profile refused");
        if(!DeleteFileW(p.file.c_str())) return 4;
        verify(!p.load(read,stamp),"missing main with valid backup refused");
        auto legacy=folder+L"\\import.dat";
        if(GetFileAttributesW(legacy.c_str())!=INVALID_FILE_ATTRIBUTES) {
            Record r;
            Handle f(CreateFileW(legacy.c_str(),GENERIC_READ,FILE_SHARE_READ,nullptr,OPEN_EXISTING,0,nullptr));
            DWORD n=0;
            if(!f || !ReadFile(f.h,&r,sizeof(r),&n,nullptr) || n!=sizeof r) return 5;
            Profile old{legacy,r.account,0};
            verify(old.load(read,stamp) && stamp==r.started && read[14]==17 && read[4]==2 &&
                read[3]==500,"legacy file 17 ambient, 2 quests, 500 gold");
            Fixture z;
            verify(z.game.read(s) && z.game.restore(s,read) && same(read,s.values),"legacy counters restored in fixture");
        }
        printf("PASS %d\n",passed);
        return 0;
    } catch(const std::exception& e) {fprintf(stderr,"FAIL %s\n",e.what());return 1;}
}
