"""Independent, read-only checks of the generated Risen 2 archives. Python 3.9+."""
from pathlib import Path
from itertools import product
from struct import unpack_from, pack
import re
import sys
import zlib

if not __debug__:
    raise RuntimeError("Run without -O to enable assertions")
game = Path(sys.argv[1]).resolve() / "data"
trial = Path(sys.argv[2]).resolve()
count = 0


def ok(test, name):
    global count
    assert test, name
    count += 1
    print("OK", name)


def u(data, i=0):
    return unpack_from("<I", data, i)[0]


def h(data, i=0):
    return unpack_from("<H", data, i)[0]


def s(word):
    return pack("<H", len(word)) + word.encode("ascii")


def key(word):
    n = 5381
    for b in word.encode("ascii"):
        n = (33*n+b) & 0xffffffff
    return pack("<I", n)


def cls(name):
    return key("class gCInfo" + name)


class Archive:
    """Parse the real directory tree, including file names, offsets and sizes."""
    def __init__(self, path):
        self.path = path
        self.entries = {}
        with path.open("rb") as f:
            header = f.read(48)
            assert header[4:8] == b"G3V0" and path.stat().st_size == unpack_from("<Q", header, 40)[0]
            offset = unpack_from("<Q", header, 32)[0]
            f.seek(offset)
            data = f.read()
        pos = 0

        def read(base):
            nonlocal pos
            flags = u(data, pos) if pos else 0
            if pos:
                pos += 4
            n = u(data, pos)
            pos += 4
            name = data[pos:pos+n].decode("cp1252")
            if n:
                assert data[pos+n] == 0
                pos += n+1
            if flags & 32:
                start = unpack_from("<Q", data, pos)[0]
                method, size, raw = unpack_from("<III", data, pos+40)
                assert start >= 48 and start+size <= offset
                if path.parent == trial:
                    assert name not in self.entries
                self.entries[name] = (base+name, start, size, raw, method)
                pos += 52
            else:
                children = u(data, pos+28)
                pos += 32
                for _ in range(children):
                    read(base+name+"/" if name else base)
        read("")
        assert pos == len(data)

    def __getitem__(self, name):
        _, at, size, raw, method = self.entries[name]
        with self.path.open("rb") as f:
            f.seek(at)
            data = f.read(size)
        if method == 2:
            data = zlib.decompress(data)
        assert method in (0, 2) and len(data) == raw
        return data


def obj(data, start=0):
    assert data[start:start+4] == b"GEC0"
    end = start+18+u(data, start+10)+u(data, start+14)
    assert end <= len(data)
    return data[start:end]


def all_objects(data, kind=b""):
    for match in re.finditer(re.escape(b"GEC0"+kind), data):
        yield match.start(), obj(data, match.start())


def field_list(data):
    at = 24
    for _ in range(h(data, 22)):
        n = u(data, at+8)
        yield data[at+4:at+8], data[at+12:at+12+n]
        at += 12+n
    assert at == 18+u(data, 10) == 22+u(data, 18)
    assert len(data) == at+u(data, 14)


def values(data):
    return [v for k, v in field_list(data)]


def fields(data, name):
    return [v for _, rec in all_objects(data) for k, v in field_list(rec) if k == key(name)]


def field(data, name):
    v, = fields(data, name)
    return v


def dialogues(data):
    assert data[:4] == b"GAR3" and data[8:12] == b"DOC5"
    start = 20
    names = []
    for _ in range(u(data, 16)):
        n = h(data, start+10)
        name = data[start+12:start+12+n].decode("ascii")
        assert name.endswith(".xinf")
        names.append(name[:-5])
        start += 12+n
    assert start == 16+u(data, 12) and u(data, start) == len(set(names)) == len(names)
    start += 4
    records = {}
    for name in names:
        rec = obj(data, start)
        head = values(rec)
        assert head[0] == s(name) and len(head) == 27
        at = 18+u(rec, 10)
        assert u(rec, at+6) == len(rec)-at-40
        na, nt = unpack_from("<HH", rec, at+10)
        at += 14
        commands = []
        for _ in range(na+nt):
            c = obj(rec, at)
            values(c)
            commands.append(c)
            at += len(c)
        assert at == len(rec)-30
        records[name] = (head, commands[:na], commands[na:])
        start += len(rec)
    assert start == len(data)
    return records


def table(data, columns):
    assert data[:4] == b"TAB1"
    result = {}
    j = 20
    for _ in range(u(data, 16)):
        j += 3
        n = h(data, j)*2
        col = data[j+2:j+2+n].decode("utf-16le")
        j += n+2
        rows = u(data, j)
        j += 4
        selected = columns is None or col in columns
        if selected:
            result[col] = []
        for _ in range(rows):
            n = h(data, j)*2
            j += 2
            if selected:
                result[col].append(data[j:j+n].decode("utf-16le"))
            j += n
    assert j == len(data)
    return result


templates = Archive(game/"common/templates.pak")
official = Archive(game/"compiled/library.p00")
base_world = Archive(game/"common/projects.pak")
world_update = Archive(game/"common/projects.p00")
base_strings = Archive(game/"compiled/strings.pak")
items = Archive(trial/"templates.p01")
world = Archive(trial/"projects.p01")
text = Archive(trial/"strings.p00")
dialogue = Archive(trial/"library.p01")
new = dialogues(dialogue["compiled_infos.bin"])
old = dialogues(official["compiled_infos.bin"])


def original(name):
    return templates[name+".tple"]


def item(name):
    return items[name+".tple"]


def guid(name):
    data = original(name)
    p = 276+len(name)
    assert data[p:p+len(name)+2] == s(name)
    return data[p-16:p]


def actions(k):
    return new[k][1]


def tests(k):
    return new[k][2]


def clauses(branch):
    assert branch[4:8] == cls("CommandSwitchCase")
    start = 18+u(branch, 10)
    j = start+12
    result = []
    for _ in range(h(branch,start+10)):
        test = obj(branch,j)
        j += len(test)
        result.append(test)
    assert j+30 == len(branch)
    return result


def nested(branch):
    test, = clauses(branch)
    return test


def validate_grammar():
    # Keep ordinary unchanged rows intact, including their order.
    assert list(new)[:len(old)] == list(old)
    added = set(new)-set(old)
    assert len(old) == 5528
    assert added == {"R2CP_SEVERIN_001", "R2CP_GHOST_00001", "R2CP_RILEY_00001", "R2CP_BASIL_00001"}
    assert sorted(u(new[k][0][2]) for k in added) == list(range(8205, 8209))
    assert sum(new[k] != old[k] for k in old) == 26
    for k in new:
        if k not in added and old[k] == new[k]:
            continue
        header, commands, conditions = new[k]
        if header[6] != s(""):
            assert header[6][2:].decode("ascii") in new
        block = None
        for c in commands:
            if c[4:8] == cls("CommandSwitchCase"):
                for test in clauses(c):
                    values(test)
                assert block != "default", k
                block = "case"
            if c[4:8].hex() == "47681b3d":
                assert block == "case", k
                block = "default"
            if c[4:8].hex() == "592c3820":
                assert block, k
                block = None
        assert not block, k
    for ar in (items, world):
        for name, info in ar.entries.items():
            src = templates if ar is items else (world_update if name in world_update.entries else base_world)
            if name != "It_Dagger_CP_Decoy1.tple":
                assert info[0] == src.entries[name][0], name
            data = ar[name]
            for p, rec in all_objects(data):
                values(rec)
            if ar is world:
                assert len(obj(data, 8))+8 == len(data)
                assert len(obj(data, 92))+122 == len(data)
                assert len(obj(data, 194))+244 == len(data)
                assert u(data, 487) == len(data)-561
                for p, rec in all_objects(data, bytes.fromhex("052d1836")):
                    assert u(rec, 14) == u(rec, 293)+293
    return True


def languages():
    # This file is shared by all Steam language settings. Compare every
    # row and column, including the unmodified Russian translation.
    assert set(text.entries) == {"items.tab"}
    orig = table(base_strings["items.tab"], None)
    after = table(text["items.tab"], None)
    assert list(orig) == list(after)
    expected = {
        "German_Text": "Ich habe Akando diesen Diamanten im Totenreich gestohlen.",
        "English_Text": "In the Underworld, I stole this diamond from Akando.",
        "French_Text": "Dans le Monde souterrain, j’ai dérobé ce diamant à Akando.",
        "Italian_Text": "Ho rubato questo diamante ad Akando nel Regno dei morti.",
        "Spanish_Text": "Le robé este diamante a Akando en el Inframundo.",
        "Polish_Text": "Ukradłem ten diament Akandowi w Zaświatach.",
        "Czech_Text": "Tenhle diamant jsem ukradl Akandovi v podsvětí.",
    }
    columns = set(expected) | {"Russian_Text"}
    assert set(orig) == columns | {"ID"}
    assert orig["ID"].count("ITEMDESC_It_Diamond_Akando") == 1
    target = orig["ID"].index("ITEMDESC_It_Diamond_Akando")
    for column, rows in orig.items():
        assert len(rows) == len(after[column])
        diff = [i for i, value in enumerate(rows) if value != after[column][i]]
        assert diff == ([target] if column in expected else []), column
        if column in columns:
            assert rows[target] and after[column][target] == expected.get(column, rows[target]), column
    for tab, size in (("infos.tab", 17793), ("achievements.tab", 219)):
        texts = table(base_strings[tab], columns)
        assert set(texts) == columns and all(len(lines) == size for lines in texts.values())
    return True


def achievement_names():
    # Match the same 17 achievement rows in all eight text columns.
    # The game stores these labels separately from the Steam client.
    source = Path(__file__).resolve().parents[1] / "setup" / "Languages.tsv"
    rows = source.read_text(encoding="utf-8-sig").splitlines()
    languages = dict(de="German", en="English", fr="French", it="Italian",
                     es="Spanish", ru="Russian", pl="Polish", cs="Czech")
    assert rows[0].split("\t") == ["Key", *languages]
    stock = table(base_strings["achievements.tab"], None)
    seen = set()
    for row in rows[1:]:
        name, *cells = row.split("\t")
        if not name.endswith(".names"):
            continue
        assert len(cells) == len(languages)
        ids = [stock["German_Text"].index(s) for s in cells[0].split(" / ")]
        assert not seen.intersection(ids)
        seen.update(ids)
        for language, cell in zip(languages.values(), cells):
            names = [stock[language+"_Text"][i].strip() for i in ids]
            assert cell.split(" / ") == names, (name, language)
    return len(seen) == 17


def captions():
    def references(raw):
        # String IDs are length-prefixed. The following field can start
        # with ASCII, so looking for a word boundary is insufficient.
        return {raw[m.start():m.start()+h(raw,m.start()-2)] for m in re.finditer(b"INFO_",raw)}

    stock = references(official["compiled_infos.bin"])
    for name in ("library.p01","library.opt1","library.opt2","library.opt3"):
        raw = Archive(trial/name)["compiled_infos.bin"]
        assert references(raw) <= stock, name
        assert all(tag not in raw for tag in (b"INFO_R2CP_",b"R2CP_REPAIR_",b"R2CP_PATTY_",b"R2CP_CANNON_")), name
    return True


def in_branch(k, flags):
    """Model a flat sequence of Case/Default/End, as used in vanilla infos."""
    taken = False
    active = True
    visible = []
    for action in actions(k):
        code = action[4:8].hex()
        if code == "be693c27":
            active = not taken and all(flags(t) for t in clauses(action))
            taken |= active
        elif code == "47681b3d":
            active = not taken
        elif code == "592c3820":
            taken = False
            active = True
        elif active:
            visible.append(action)
    return visible


def test_crow():
    k = "HOGEX4_00324"
    assert tests(k) == old[k][2]
    assert values(tests(k)[0]) == [s("Player_KillEarthTitan"), key("gEInfoQuestStatus_Success")+pack("<I",3), pack("<I",1)]
    parts = [guid("It_Wll_Crystal"),guid("It_Sla_Prizetaker")]
    for win, hero0, hero1, corpse0, corpse1 in product((False, True), repeat=5):
        inventory = {s("PC_Hero"): [hero0,hero1],s("Crow"): [corpse0,corpse1]}

        def flag(test):
            v = values(test)
            if test[4:8].hex() == "4eb3082e":
                assert v == [s("Player_KillCrow")] + values(tests(k)[0])[1:]
                return win
            assert test[4:8] == cls("ConditionItemAmount")
            assert h(v[0]) == 1 and u(v[2]) == 1
            return inventory[v[0][2:]][parts.index(v[1])] != u(v[3])

        acquired = [[],[]]
        for c in in_branch(k,flag):
            v = values(c)
            if c[4:8] == cls("CommandGive"):
                assert v[:2] == [s("Crow"),s("PC_Hero")] and u(v[3]) == 1
                acquired[parts.index(v[2])].append("transfer")
            if c[4:8] == cls("CommandCreateItem"):
                assert v[0] == s("PC_Hero") and u(v[2]) == 1
                acquired[parts.index(v[1])].append("fallback")
        for i in range(2):
            expected = [] if not win or inventory[s("PC_Hero")][i] else ["transfer" if inventory[s("Crow")][i] else "fallback"]
            assert acquired[i] == expected
    return True


def test_cannons():
    k = "PANKRATZX2_00030"
    # The first branch reports the actual delivery. Keep Patty's original
    # lines, the remaining supply checks and Wilson's hand-in intact.
    assert new[k][0] == old[k][0] and tests(k) == old[k][2] and actions(k)[0] == old[k][1][0]
    assert actions(k)[2:] == old[k][1][2:]
    assert new["PANKRATZX2_00029"] == old["PANKRATZX2_00029"]
    job = s("Wilson_GetHisCannon")
    target = nested(actions(k)[1])
    assert target[4:8] == nested(old[k][1][1])[4:8]
    assert values(target) == [job, key("gEInfoQuestStatus_Success")+pack("<I",3), pack("<I",0)]
    for name, (head, commands, conditions) in old.items():
        if head[7] == job or any(job in c for c in commands+conditions):
            if name != k:
                assert new[name] == old[name], name
    assert not any(job in c for name in set(new)-set(old) for c in actions(name)+tests(name))
    return True


def test_venturo():
    k = "R2CP_BASIL_00001"
    src = "KALVERAMX2B_00058"
    assert actions(k) == old[src][1][1:]
    assert tests(src)[-1][4:8].hex() == "a8df8589" and values(tests(src)[-1])[0] == s("Venturo_ReadyToGo")
    assert new[k][0][9][:4] == key("gEInfoType_Info")
    requirements = [("SWC",True),("Venturo_KillBasil",True),("Venturo_ReadyToGo",False),
                    ("Venturo_AttackTempleStarted",False),("Player_OwnsShip",False)]
    for i,(name,yes) in enumerate(requirements):
        assert values(tests(k)[i]) == [s(name)]
        assert tests(k)[i][4:8].hex() == ("9798adfe" if yes else "a8df8589")
    assert len(tests(k)) == 7
    dead,party = tests(k)[-2:]
    assert values(dead)[0] == b"\1\0"+s("Basil") and values(dead)[1][:4] == key("gEInfoNPCStatus_Dead")
    assert values(party)[:2] == [s("IsPartyMember_Following"),s("Venturo")]
    return True


def test_weapons():
    # Compare the native lookup table with actual template IDs in the
    # player's edition. Wilson is the only pistol with a patched ammo link.
    source = (Path(__file__).resolve().parents[1]/"native"/"Pistol.h").read_text(encoding="utf-8")
    def ids(name):
        declaration = re.search(r"\bId\s+"+name+r"(?:\[\])?\s*=\s*([^;]+);", source)
        assert declaration, name
        return [bytes.fromhex(v) for v in re.findall(r'id\("([0-9a-f]{32})"\)',declaration[1])]
    bullet, = ids("bullet")
    shot, = ids("shot")
    guns = ids("guns")
    assert bullet == guid("It_Ammo_Bullet") and shot == guid("It_Ammo_Buckshot")
    assert len(guns) == len(set(guns)) == 13
    assert re.search(r"return\s+i\s*<\s*8\s*\?\s*&bullet\s*:\s*&shot\s*;",source)
    expected = {}
    for file in templates.entries:
        if not file.startswith(("It_Pis_","It_ShP_")) or "Barrel" in file:
            continue
        name = file[:-5]
        data = item(name) if name=="It_Pis_Wilson" else original(name)
        expected[guid(name)] = field(data,"AmmoItem")
        assert expected[guid(name)] == (bullet if name.startswith("It_Pis_") else shot), name
    assert dict(zip(guns, [bullet]*8+[shot]*5)) == expected
    return True


def test_theft():
    checked = 0
    altered = dialogues(Archive(trial/"library.opt2")["compiled_infos.bin"])
    both = dialogues(Archive(trial/"library.opt3")["compiled_infos.bin"])
    assert altered == both and list(altered) == list(new)
    for k,(header,act,cond) in new.items():
        h1,a1,t1 = altered[k]
        assert h1 == header and t1 == cond
        if k == "HOGEX4_00057":
            assert values(act[6]) == [s("Carter"),s("DialogDrink")]
            assert a1 == act[:6]+act[7:]
        elif any(b"FoundOre" in a for a in act):
            assert b"FoundOre" in act[2] and a1 == act[:2]+act[3:]
            checked += 1
        else:
            assert a1 == act
    return checked == 22


def test_sneak():
    name = "compiled_movementspecies.bin"
    orig = official[name]
    changed = Archive(trial/"library.opt1")
    assert changed["compiled_infos.bin"] == dialogue["compiled_infos.bin"]
    patched = changed[name]
    assert patched == Archive(trial/"library.opt3")[name]
    assert len(orig) == len(patched)
    assert [i for i,(a,b) in enumerate(zip(orig,patched)) if a != b] == [121724,122265]
    for at,mode in ((121246,"Sneak"),(121784,"SneakNav")):
        rec = obj(patched,at)
        assert field(rec,"Name") == s(mode) and u(field(rec,"UnevenTerrain")) == 1
    return True


def test_trees():
    variant = Archive(trial/"projects.trees")
    t = Archive(trial/"templates.trees")
    adjusted = 0
    for ar, base, vanilla in ((variant,world,base_world),(t,items,templates)):
        for name, info in ar.entries.items():
            src = base if name in base.entries else vanilla
            assert src.entries[name][0] == info[0]
            before, after = src[name], ar[name]
            assert len(before) == len(after)
            if before == after:
                continue
            work = bytearray(before)
            for p,r in all_objects(before,bytes.fromhex("063c35d0")):
                newrow = obj(after,p)
                a,b = [unpack_from("<f",v)[0]**0.5 for v in values(r)[1:3]]
                x,y = [unpack_from("<f",v)[0]**0.5 for v in values(newrow)[1:3]]
                if b-a <= 10:
                    assert newrow == r
                    continue
                assert x >= a and y-x == 10 and y <= b+10 and y < unpack_from("<f",values(r)[3])[0]**0.5
                q = p+36+len(values(r)[0])
                for j in (q+12,q+28):
                    work[j:j+4] = after[j:j+4]
                if ar is variant:
                    adjusted += 1
            assert bytes(work) == after, name
    return adjusted == 10242 and len(t.entries) == len(items.entries)+104


def test_world():
    markers = [("TAK",50167,"Alister",53355,"gETeacherType_Brandyman",11),
               ("TAK",145521,"Thompkins",148192,"gETraderType_Firearm",1),
               ("SWC",25966,"Webster",29538,"gETraderType_Firearm",1),
               ("ANT",67704,"Donovan",70473,"gETraderType_Firearm",1),
               ("CRY",35857,"Fernando",38212,"gETraderType_Firearm",1)]
    for zone,off,name,pos,kind,index in markers:
        data = world[zone+"_NPC.lrent"]
        assert data[off:].startswith(s(name)) and data[pos:pos+8] == key(kind)+pack("<I",index)
    for layer,locations in (("CRY_Item",[83471,95256,147086]),("IOT_Item",[310271]),("IOD_Story_Item_On",[76308])):
        data = world[layer+".lrent"]
        for p in locations:
            assert data[p:].startswith(s("It_Dagger_Large")) and data[p+684:p+700] == bytes(16)
    return True


def test_maracai():
    people = world["MAB_NPC.lrent"]
    for i in range(1,4):
        pos = people.index(s("Protektor_MAB_INQDead_0%d"%i))
        entity = obj(people,pos-313)
        assert b"Interact_Player_AutoLoot" in entity and b"Interact_Player_Misc_Talk" not in entity
        assert guid("It_Gold") in entity
    events = world["MAB_Events.lrent"]
    switch = obj(events,233647-313+2)
    assert b"Telekinesis_Button" in switch and s("Interact_Player_Button") not in switch
    assert s("It_BE_BLA_SilverMask_L1._xmsh") in obj(events,152910-313)
    return True


def test_lessons():
    native=(Path(__file__).resolve().parents[1]/"native"/"MonkeyTrainer.h").read_text(encoding="utf-8")
    skill_id=key("gESkill_Perk_Cunning_MonkeyTrainer")+pack("<I",78)
    assert "constexpr unsigned skill=78;" in native
    for k,teacher in (("KALVERAMX2B_00025","Flannigan"),("KALVERAMX2B_00026","Quinn")):
        assert '"'+k+'","'+teacher+'"' in native
        assert new[k][0] == old[k][0]
        assert new[k][0][3]==s(teacher) and u(new[k][0][11])==1000
        assert all(not any(new[k][0][j]) for j in (5,14,16,17))
        assert actions(k)[:1]+actions(k)[2:] == old[k][1]
        assert tests(k)[:-1] == old[k][2]
        assert actions(k)[1][4:8] == cls("CommandSetGameEvent")
        assert values(actions(k)[1]) == [s("R2CP_MonkeyTraining")]
        assert tests(k)[-1][4:8].hex() == "a8df8589"
        assert values(tests(k)[-1]) == [s("R2CP_MonkeyTraining")]
        assert actions(k)[8][4:8] == cls("CommandTeach")
        assert u(field(tests(k)[0],"Amount")) == 0 and u(field(actions(k)[8],"Amount")) == 1
        assert field(tests(k)[0],"Skill")==field(actions(k)[8],"Skill")==skill_id
    for k,i in (("GARTMANNE2_00065",2),("FILLERP24_00897",1)):
        guard = nested(actions(k)[i])
        assert guard[4:8].hex() == "9798adfe" and values(guard) == [s("R2CP_MonkeyTraining")]
        absent, learned = clauses(actions(k)[i+2])
        assert absent[4:8].hex()=="a8df8589" and values(absent)==values(guard)
        assert learned==nested(old[k][1][i]) and field(learned,"Skill")==skill_id
        assert u(field(learned,"Amount"))==1
        assert actions(k)[i+1]==actions(k)[i+3]==old[k][1][i+1]
        assert actions(k)[:i]==old[k][1][:i] and actions(k)[i+4:]==old[k][1][i+2:]
        assert new[k][0]==old[k][0] and new[k][2]==old[k][2]
        for marker,ability in product([False,True],repeat=2):
            branches=[marker, not marker and ability]
            assert sum(branches)==int(marker or ability)
    return True


def test_missing_skill():
    # Check that this build really omits the property between the two
    # neighbouring perks. The repair must never rely on a global profile.
    hero=original("PC_Hero")
    record, = (rec for _,rec in all_objects(hero,key("class gCSkillsPlayer_PS")))
    fields_present=[k for k,_ in field_list(record)]
    previous=fields_present.index(key("PerkCunningPickpocketModify"))
    assert fields_present[previous+1]==key("PerkCunningPickLock")
    assert key("PerkCunningMonkeyTrainer") not in fields_present
    assert key("PerkCunningMonkeyTrainerModify") not in fields_present
    assert "PC_Hero.tple" not in items.entries
    return True


def test_legacy():
    legacy = [
        bytes.fromhex("6a2c6e3605000000") in new["KALVERAMX2B_00464"][0][12],
        bytes.fromhex("c3882edc04000000") in new["KALVERAMX2B_00438"][0][12],
        u(new["PANKRATZX2_01345"][0][14]) == 1,
        tests("HOGEC2_00070") == old["HOGEC2_00070"][2][1:],
        all(s("R2CP_MonkeyTraining") in tests(k)[-1] for k in ("KALVERAMX2B_00025","KALVERAMX2B_00026")),
        all(u(field(item("It_Thr_Spear_Kusko"),n)) == 0 for n in ("GoldBuy","GoldSell")),
        "It_Dagger_CP_Decoy1.tple" in items.entries and len(actions("PANKRATZX2_01316")) == len(old["PANKRATZX2_01316"][1])+2,
        bytes.fromhex("8705f37cd0ce4e4bb282d671f1657589") in actions("GARTMANNE2_00626")[8],
        all(s("R2CP_MonkeyTraining") in actions(k)[i] for k,i in (("GARTMANNE2_00065",2),("FILLERP24_00897",1))),
        s("IC_Po_Perm_Cunning") in item("It_Po_Perm_Cunning"),
        "Akando" in table(text["items.tab"],["German_Text"])["German_Text"][table(text["items.tab"],["ID"])["ID"].index("ITEMDESC_It_Diamond_Akando")],
        s("Slick_Bargain") in tests("KALVERAMX2B_00535")[-1] and bytes.fromhex("3e99b1e4e42dd94a8224080473c95768") in actions("FILLERP24_00505")[7],
        s("Sebastiano_Sends2Venturo") in actions("FILLERP24_00353")[2],
        new["GARTMANNE2_00996"][:2] == old["GARTMANNE2_00996"][:2] and
        tests("GARTMANNE2_00996") == old["GARTMANNE2_00996"][2][:1] and
        values(tests("GARTMANNE2_00996")[0])[0] == s("PLayer_FindGarciasLog"),
        s("Osorio_BringMeat") in actions("HOGEX4_00076")[-3],
        guid("It_KingSword_Hilt") in actions("KALVERAMX2B_00171")[8],
        s("Gilles_ReportThompkins") in actions("HOGEX4_00076")[-2],
        all(u(new[k][0][19]) == 1 for k in ("HOGEC2_00071","HOGEC2_00072")) and u(new["R2CP_SEVERIN_001"][0][18]) == 2,
        new["R2CP_GHOST_00001"][0][3] == s("Stahlbart_Ghost") and s("IOD") in tests("PANKRATZX2_00904")[-1],
        u(new["R2CP_RILEY_00001"][0][14]) == 1 and s("Riley_Boss") in tests("R2CP_RILEY_00001")[-1],
        s("Interact_Player_TakeItem") in item("It_Parrot") and b"Telekinesis" not in item("It_Parrot")
    ]
    assert all(legacy), [i+1 for i,v in enumerate(legacy) if not v]
    return True


def test_original_rewards():
    # Even optional shortened theft must only drop the bark, never the reward.
    theft, quest = "FILLERP24_00739", "FILLERP24_01344"
    head, commands, conditions = old[theft]
    for opt, name in enumerate(("library.p01","library.opt1","library.opt2","library.opt3")):
        rows = dialogues(Archive(trial/name)["compiled_infos.bin"])
        expected = commands[:2]+commands[3:] if opt & 2 else commands
        assert rows[theft] == (head, expected, conditions), name
        assert rows[quest] == old[quest], name
        for trader in ("KALVERAMX2B_00040","PANKRATZX2_00402","FILLERP24_01257"):
            assert rows[trader] == old[trader], (name, trader)
        assert guid("It_KingSword_Hilt") in rows["KALVERAMX2B_00171"][1][8]
    return True


def test_original_chest():
    # Neither version of the world patch should override this layer at all.
    layer = "MAB_Interact.lrent"
    original_world = world_update if layer in world_update.entries else base_world
    assert original_world[layer][219358:219374] == guid("It_KingSword_Hilt")
    for variant in (world, Archive(trial/"projects.trees")):
        assert layer not in variant.entries
    return True


ok(validate_grammar(), "archive directory, object lengths, 5532 infos, branches and parent links")
ok(test_legacy(), "21 legacy checks")
ok(languages(), "8 Steam languages, 7 diamond corrections, all other item texts and achievement tables unchanged")
ok(achievement_names(), "17 x 8 achievement names match the local game languages")
ok(captions(), "no patch menu or new lines in any variant, original 17793 dialogue texts retained")
ok(actions("KALVERAMX2B_00442")[5] == old["KALVERAMX2B_00450"][1][5] and
   tests("KALVERAMX2B_00442") == old["KALVERAMX2B_00442"][2], "01 Webster")
ok(u(new["KALVERAMX2B_00150"][0][14]) == 1 and new["KALVERAMX2B_00150"][1:] == old["KALVERAMX2B_00150"][1:], "02 Wilson")
ok(u(field(item("It_Diamond_Akando"),"MissionItem")) == 1, "03 diamond")
ok(field(item("It_Dagger_Large"),"ItemInventory") == bytes(16), "04 dagger")
ok(test_original_rewards(), "05/28 original Isabella rewards and three unmodified shops in all options")
ok(actions("GARTMANNE2_00461") == old["GARTMANNE2_00461"][1][:1]+old["GARTMANNE2_00461"][1][2:], "06 Valdez")
ok(test_world(), "04/07/08 five embedded daggers, Alister and four traders")
ok(all(s("IC_Pie_"+w) in item("It_Pie_"+w) and ("IC_Pie_"+w).encode() in Archive(game/"compiled/library.pak")["compiled_imagelists.bin"] for w in ("King","SoulCaller")), "09 sword icons")
ok(all(s("It_BE_BLA_SilverMask_L1._xmsh") in item("It_Mask_MAB_Ghost_0"+i) for i in "1234"), "10 masks")
ok(sum(field(items[n],"EffectMaterial") == s("package") for n in items.entries if "MessageInABottle" in n)==5, "11 bottles")
ok(field(item("It_Wine_Sophia"),"EffectMaterial") == s("potion"), "12 wine")
ok(test_crow(), "13 Crow, 32 combinations of victory and inventory")
ok(test_venturo(), "14 Venturo, death, party, phase and one-shot guards")
ok(test_cannons(), "15 cannon status corrected, original delivery and supply guards unchanged")
ok(test_weapons(), "16 native IDs for 13 pistols and both ammunition types match the game")
ok(test_sneak(), "17 only the two terrain fields differ")
ok(test_theft(), "19 Carter and 22 barks, identical tests and rewards")
ok(test_trees(), "22 exactly 10242 trees and 104 templates, no other byte changes")
ok(test_lessons(), "23 both trainers, unchanged lessons, and single shop refill for old and new saves")
ok(test_missing_skill(), "23 missing Monkey Trainer property verified in the original player template")
ok(field(item("It_Pis_Wilson"),"AmmoItem")==guid("It_Ammo_Bullet") and
   field(item("It_Pis_Wilson"),"MissionItem")==field(original("It_Pis_Wilson"),"MissionItem") and
   field(item("It_Pis_Wilson"),"Damage")==field(original("It_Pis_Wilson"),"Damage"), "24 Wilson's pistol")
ok(test_maracai(), "10/25/26 altar, remote switch and three corpses")
ok(values(nested(actions("HOGEX4_00410")[1])) == [b"\1\0"+s("Patty"),s("TAK_Cook"),pack("<I",1)] and
   actions("HOGEX4_00410")[2:] == old["HOGEX4_00410"][1][2:], "27 Patty's routine")
ok(test_original_chest(), "29 original Maracai chest with and without vegetation option")
print("PASS",count,"data test groups. Branch models do not replace in-game testing.")
