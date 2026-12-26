using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Reflection;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace CommunityPatch
{
    public static class Engine
    {
        internal const string Release = "0.5.1";
        public const int Counter = 1, Fixes = 2, All = 3;
        public const int Sneak = Rules.Sneak, Theft = Rules.Theft, Trees = 4;
        const string Exe = @"system\Risen2.exe";
        const string GameHash = "8522D0335A37ACEE772A9BEE82B8B703A0604D7C87818627C1F62C064A4D3BFD";
        const string Counter401 = "366E1F5322BBCA7D1B78EBA8ED7B799E6CEB867535FC5B4D0C4D44363BCA3BD3";
        const string Counter402 = "DB6AD558CB43C4BC90E2C75CF4AD4B6F74976BFB49D35BF35F48F5FD32817071";
        const string Counter403 = "E6FF0B72BB0CBB25C50D061ADB4C7FF2BBBCFCC015461D0502D8DA5244CC15B5";
        // Same 0.5.0 sources, two Windows SDK builds. Keep an existing copy
        // in place. Never accept arbitrary binaries by name or version alone.
        const string Counter050Release = "1A2E9597F47830AB05DA85B3B53EA5B781A7D510D1BA8839F69C37EC85E5DAB8";
        const string Counter050GitHub = "432D2F990E6EA7C7F9EE0E0A3946E0963041FE437E1F1FEAD3C9E7BD161A50BB";
        class Part
        {
            public int Group;
            public string Name, Source, Legacy;
            public string[] Hashes;
            // Each previous set uses the same option order as Hashes.
            // Old archives can be recognised,
            // removed and upgraded, but never selected by Target().
            public string[] PreviousArchives = new string[0];
            public Part(int group,string name,string src,string hash,string legacy=null,params string[] extra)
            {
                Group=group; Name=name; Source=src; Legacy=legacy;
                Hashes=new[]{hash}.Concat(extra).ToArray();
            }
            public string Target(int options)
            {
                if(Source=="library") return Hashes[options & (Sneak|Theft)];
                if(Source=="projects" || Source=="templates") return Hashes[(options&Trees)!=0 ? 1 : 0];
                return Hashes[0];
            }
            public bool AlternateBuild(string installed)
            {
                return Source=="counter.asi" &&
                    ((Hashes[0]==Counter050Release && installed==Counter050GitHub) ||
                     (Hashes[0]==Counter050GitHub && installed==Counter050Release));
            }
        }
        static readonly Part[] Files = {
            new Part(Fixes,@"data\common\templates.p01","templates",
                "7DCFDAFEC3A0DFD90FCBB3064E5CC1498BBC704397E4A5ED5C5C5B54E37DE6FC",
                "7AAB55226CBA0DC3EDAFC78C982C079E977DF93BC089AEF5D81ABE9EC87636CA",
                "60FAA4C6F83099E70D623516B4CF466CB86FFD0F516BC5E25886BC5DAC7A9B7D"),
            new Part(Fixes,@"data\common\projects.p01","projects",
                "43C2B9D55AE2F5CEDF340980BE7337844A41A1A5E7EF1D8F135DF79B6FD7CC0A",null,
                "BAA5392C2125F58E28BA37C9853680F3BDCD7EE449EF9D05A6AEF9723283D9FD")
                { PreviousArchives=new[]{
                    "0765B37C270D80F5FD885C6211415C6D97AB48C0308DA7451DE492C010CF98C6",
                    "0E3B5AAC8E876B24B14CF1ED88A154C5206E569B2CCEF6C7657345CC1BBFBF02"} },
            new Part(Fixes,@"data\compiled\library.p01","library",
                "957348FCDDA56F1E336F19EDC1EA1A0DCB450EB992BD01538812B61B9689A918",
                "C1FADDE6D748D3DEDFFD35059053BD16712F31A18773E9C3894C7E5C7AFEB253",
                "0E79EF956A05FB7B5A5CFEA911A85AAFF855C5E78EA03BCC61709420D61EBF0E",
                "1CD64F4B586B8D8697552FDAA54E488255D823E6490267D964139DEB8B1ABCD1",
                "F125E01CB4B803576FECE0A2298F98E8A5B113713236FB71841C55705D5BDF72")
                { PreviousArchives=new[]{
                    "BD5C5C72650DA5B8FD5A428AFE2A800B077E833FF0ED3FDDB685845FB602D4DB",
                    "48808B3C1C8E4A2D1FE026F4B2C54B625558D3D3C342545FD5D5C89EDF4E44B2",
                    "6DA96CECAB79A3ED31480C7E7C5B9894BFC866D6AEE7C080209360A428C4A1BA",
                    "F0B7A20E2B1EAF065492A4B5D5374BE258958708C2FA8E6CD7C9B671C454A007",
                    "D49F6A96ED1A52654BBB32A7F2F907CA9B3F0BD21BAEDA5E93A1E6C6EF4EE8B9",
                    "6213C5AE96BBD79F238DDE019E7B233D9A8AD7329F80F6ADB4C55AF11B151000",
                    "89A73513A033255DA57451A278B9D0533574DAFD7F9C8F057AC77C8D9FEAE8E1",
                    "C954B1F48129506E1AFE5B310EFCE85D2038EAD8C19D78E035B18F4D8F0C127B",
                    "823B4E5336FA887F9B4E09719F349EA21D1A695391CEFF8215DF230EC07B68C8",
                    "89627E214C3EA6A4E3144A4B90B1C1F368E54D117E012720372132DEF3F480DB",
                    "99CEE485D74EA62253533422EAD34452D7346842FDB9032BD940426E538E967D",
                    "AB44CA20AC5E20D0C8C7DFAA0679A66378EE81BDD485740B3CBDDEC39F950C91"} },
            new Part(Fixes,@"data\compiled\strings.p00","strings",
                "1822D6B19198D8DBE79524825A4BF74DBF0DF0BB6C088D8A03D944393B60D1A7")
                { PreviousArchives=new[]{
                    "5DCED18B23B0DA165B7D96C6280F5FF85DBE497B6872AEF8E81BBE723ADEAA9C",
                    "EAFBB8AEA722CD6CCAAD440A55EBE3E259E175371987348D2B0CACD2328DC71E"} },
            new Part(Counter,@"system\scripts\Risen2-Erfolgsfortschritt.asi","counter.asi","@ASI_HASH@",
                "419D4DDEFA1ABF51A84AADD602E40FC454C29DA5A017D7B8B0A5701655582CBA",Counter401,Counter402,Counter403),
            new Part(Counter,@"system\version.ini","version.ini","@INI_HASH@"),
            new Part(Counter,@"system\version.dll","version.dll","7212BAAB459E5BD9B648F03AFA11D29869A71D8A1578E679F7479CA0BCBD83FA")
        };
        static readonly Dictionary<string,string> Bases = new Dictionary<string,string> {
            { @"data\common\projects.pak","44E5DF07E45DCDB6BED77172D5CB98CA32B7FC72C0E7461F9A28D4A6AB0211F5" },
            { @"data\common\projects.p00","5328EF72C09D17C5E3CBC27E0511090B17227A2D8F883B71D901470AA431BA5A" },
            { @"data\common\templates.pak","D3AE54EC29A3B02685A1AD5E9FA2CD42C5E61C5B777E8A880F48757AEF15103F" },
            { @"data\common\templates.p00","131BF3EC5ED947B6476CC6CF002E36B69B3D880B6BDA524FB2CD767E508516F2" },
            { @"data\compiled\library.pak","C0F7379C8E12408BBC4DA15136373BACFFC0F02B4ADFF42DA06037D3FF526375" },
            { @"data\compiled\library.p00","22FD1686C117CCF6C9469F5A2E25C5B73717B99CF4EF5B42CBB937B180FED751" },
            { @"data\compiled\strings.pak","3CFFC77F6E337BB1C01A76B1D2585B1953E7E0DA3092AEDF32914530AE3660E6" }
        };

        public static string FindGame()
        {
            var roots = new List<string>();
            foreach (var key in new[] { @"HKEY_CURRENT_USER\Software\Valve\Steam", @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", @"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam" })
            {
                try {
                    string p = Registry.GetValue(key,key.StartsWith("HKEY_CURRENT_USER") ? "SteamPath" : "InstallPath",null) as string;
                    if (!String.IsNullOrEmpty(p)) roots.Add(p.Replace('/','\\'));
                } catch (System.Security.SecurityException) {} catch (UnauthorizedAccessException) {}
            }
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam"));
            foreach (var root in roots.Distinct(StringComparer.OrdinalIgnoreCase).ToArray())
            {
                string file = Path.Combine(root,@"steamapps\libraryfolders.vdf");
                if (!File.Exists(file)) continue;
                try {
                    foreach (Match m in Regex.Matches(File.ReadAllText(file),"\"path\"\\s*\"([^\"]+)\"",RegexOptions.IgnoreCase))
                        roots.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
                } catch (IOException) {} catch (UnauthorizedAccessException) {}
            }
            foreach (var root in roots.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                string manifest = Path.Combine(root,@"steamapps\appmanifest_40390.acf");
                if (!File.Exists(manifest)) continue;
                try {
                    var m=Regex.Match(File.ReadAllText(manifest),"\"installdir\"\\s*\"([^\"/\\\\:]+)\"",RegexOptions.IgnoreCase);
                    if (!m.Success || m.Groups[1].Value == "..") continue;
                    string path=Path.Combine(root,@"steamapps\common",m.Groups[1].Value);
                    if (File.Exists(Path.Combine(path,Exe))) return Path.GetFullPath(path);
                } catch (IOException) {} catch (UnauthorizedAccessException) {}
            }
            return "";
        }

        internal static string CheckedPath(string root, string name)
        {
            string p=root;
            foreach (string item in new[]{""}.Concat(name.Split('\\')))
            {
                if (item.Length > 0) p=Path.Combine(p,item);
                try {
                    if ((File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)
                        throw new IOException("Umgeleitete Datei oder Ordner im Spielverzeichnis. Bitte prüfen.\n"+p);
                } catch (FileNotFoundException) {} catch (DirectoryNotFoundException) {}
            }
            return p;
        }
        internal static void Closed()
        {
            foreach (string app in new[] {"Risen2","Risen2-Fortschritt"})
            {
                var running=Process.GetProcessesByName(app);
                foreach(var process in running) process.Dispose();
                if(running.Length>0)
                    throw new IOException("Bitte beende "+(app=="Risen2"?"Risen 2":app)+", bevor du Änderungen übernimmst.");
            }
        }
        static void CheckLoader(string root)
        {
            if (File.Exists(CheckedPath(root,@"system\global.ini")))
                throw new IOException("Vorhandene Mod-Konfiguration in system. Bitte Kompatibilität prüfen.");
            foreach (string sub in new[]{"scripts","plugins","update"})
            {
                string dir=CheckedPath(root,@"system\"+sub);
                if (!Directory.Exists(dir)) continue;
                foreach (string path in Directory.EnumerateFiles(dir))
                {
                    if (String.Equals(path,Path.Combine(root,@"system\scripts\Risen2-Erfolgsfortschritt.asi"),StringComparison.OrdinalIgnoreCase)) continue;
                    if (Regex.IsMatch(Path.GetFileName(path),@"^((global|version)\.ini|.+\.(asi|cxx))$",RegexOptions.IgnoreCase))
                        throw new IOException("Andere Erweiterung gefunden. Der gemeinsame Loader bleibt unverändert.\n"+path);
                }
            }
        }
        static void CheckArchives(string root)
        {
            foreach (var entry in Bases)
            {
                string file=CheckedPath(root,entry.Key);
                if (!File.Exists(file) || HashFile(file)!=entry.Value)
                    throw new IOException("Originaldatei fehlt oder wurde geändert. Bitte die Spielversion und weitere Mods prüfen.\n"+entry.Key);
            }
            foreach (var part in Files.Where(p=>p.Group==Fixes))
            {
                var dir=Path.GetDirectoryName(Path.Combine(root,part.Name));
                var prefix=Path.GetFileNameWithoutExtension(part.Name);
                foreach (var path in Directory.EnumerateFiles(dir,prefix+".*"))
                {
                    if (!Regex.IsMatch(Path.GetExtension(path),@"^\.p\d\d$",RegexOptions.IgnoreCase)) continue;
                    var rel=Path.Combine(Path.GetDirectoryName(part.Name),Path.GetFileName(path));
                    if (!Bases.Keys.Contains(rel,StringComparer.OrdinalIgnoreCase) && !String.Equals(rel,part.Name,StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Zusätzliches Spielarchiv gefunden. Reihenfolge der Mods prüfen.\n"+rel);
                }
            }
        }

        static string Hash(Stream stream)
        {
            using (var sha=SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");
        }
        internal static string HashFile(string path)
        {
            using (var input=File.OpenRead(path)) return Hash(input);
        }
        internal static string HashBytes(byte[] data)
        {
            using(var stream=new MemoryStream(data)) return Hash(stream);
        }
        static byte[] Prepare(Part part,string root,int options)
        {
            switch(part.Source)
            {
                case "library": return Rules.Library(root,options);
                case "strings": return Items.Strings(root);
                case "templates": return Items.Templates(root,(options&Trees)!=0);
                case "projects": return World.Projects(root,(options&Trees)!=0);
            }
            using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream(part.Source))
            using(var ms=new MemoryStream())
            {
                if(input==null) throw new InvalidDataException("Im Setup fehlt eine Datei.\n"+part.Source);
                input.CopyTo(ms);return ms.ToArray();
            }
        }
        internal static void WriteFile(string path,byte[] content,string existing=null)
        {
            string target=Path.GetDirectoryName(path);
            Directory.CreateDirectory(target);
            string staging=Path.Combine(target,"R2CP-"+Guid.NewGuid().ToString("N")+".tmp");
            using(var file=new FileStream(staging,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            {
                try { file.Write(content,0,content.Length);file.Flush(true); }
                catch {file.Close();File.Delete(staging);throw;}
            }
            try {
                if(existing==null) File.Move(staging,path);
                else {
                    if(HashFile(path)!=existing) throw new IOException("Datei wurde zwischenzeitlich geändert.\n"+path);
                    File.Replace(staging,path,null);
                }
            }
            finally {if(File.Exists(staging)) File.Delete(staging);}
        }
        static string Display(Part item){return item.Group==Counter ? "Erfolgszähler" : "Spielkorrekturen";}
        public static int GetOptions(string folder)
        {
            if(String.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return 0;
            int result=0;
            foreach(var part in Files.Where(p=>p.Group==Fixes && p.Hashes.Length>1))
            {
                string path=CheckedPath(Path.GetFullPath(folder),part.Name);
                if(!File.Exists(path)) continue;
                string hash=HashFile(path);
                int n=Array.IndexOf(part.Hashes,hash);
                if(n<0) n=Array.IndexOf(part.PreviousArchives,hash)%part.Hashes.Length;
                if(n>0) result|=part.Source=="library"?n:Trees;
            }
            return result;
        }
        public static string Run(string folder,string action,int selected)
        {
            return RunWithOptions(folder,action,selected,(selected&Fixes)==0 ? 0 : GetOptions(folder));
        }
        static string GameFolder(string folder,bool remove)
        {
            if(String.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) throw new IOException("Bitte den Installationsordner von Risen 2 wählen.");
            string root=Path.GetFullPath(folder);
            string exe=CheckedPath(root,Exe);
            if(!File.Exists(exe)) throw new IOException("Im gewählten Ordner fehlt system\\Risen2.exe.");
            if(!remove && HashFile(exe)!=GameHash)
                throw new IOException("Die Spielversion passt nicht. Unterstützt wird die Steam-Version 1.0.1210.0, Build 11478.");
            return root;
        }
        // Check the installed files, not the pending selection in the setup UI.
        // Even when the game has been removed the user can still reset settings.
        public static bool HasLimiter(string folder)
        {
            try {
                string root=GameFolder(folder,false);
                CheckLoader(root);
                foreach(var part in Files.Where(p=>p.Group==Counter))
                {
                    string path=CheckedPath(root,part.Name);
                    // The 0.4.1 ASI already supports the limiter. The legacy
                    // 0.3.0/0.4.0 ASI is accepted only for removal and upgrade.
                    if(!File.Exists(path)) return false;
                    string installed=HashFile(path);
                    if(!part.Hashes.Contains(installed) && !part.AlternateBuild(installed)) return false;
                }
                return true;
            }
            catch(IOException) {return false;}
            catch(UnauthorizedAccessException) {return false;}
            catch(System.Security.SecurityException) {return false;}
        }
        // The installer can show a compact status without parsing translated messages.
        internal sealed class Inspection
        {
            public int Required, Present, Pending;
            public bool Older, Different;
        }
        internal static Inspection Inspect(string folder,int selected,int options,bool forRemoval=false)
        {
            var report=new Inspection();
            Execute(folder,forRemoval?"Entfernen":"Pruefen",selected,options,report);
            return report;
        }
        public static string RunWithOptions(string folder,string action,int selected,int options)
        {
            return Execute(folder,action,selected,options,null);
        }
        static string Execute(string folder,string action,int selected,int options,Inspection report)
        {
            if(options<0 || options>7) throw new ArgumentException("Ungültige Spieloptionen.");
            bool remove=action=="Entfernen", check=action=="Pruefen";
            if(!check && !remove && action!="Installieren") throw new ArgumentException("Unbekannte Aktion.");
            if(selected<1 || selected>3) throw new ArgumentException("Bitte einen Bestandteil auswählen.");
            if(!check && report==null) Closed();
            string root=GameFolder(folder,remove);
            if((selected&Fixes)!=0 && !remove) CheckArchives(root);
            if((selected&Counter)!=0) CheckLoader(root);
            var active=Files.Where(f=>(f.Group&selected)!=0).ToArray();
            var todo=new List<Part>();
            var prior=new Dictionary<Part,string>();
            bool archives030=false, olderArchives=false, oldCounter=false, counter401=false, counter402=false, counter403=false;
            foreach(Part item in active)
            {
                string path=CheckedPath(root,item.Name);
                bool present=File.Exists(path);
                string old=present?HashFile(path):null;
                bool previous=present && item.PreviousArchives.Contains(old);
                bool alternate=item.AlternateBuild(old);
                if(Directory.Exists(path) || (present && !previous && !alternate && old!=item.Legacy && !item.Hashes.Contains(old)))
                    throw new IOException("Fremde oder veränderte Datei bleibt erhalten.\n"+item.Name);
                prior.Add(item,old);
                if(previous) olderArchives=true;
                if(item.Source=="counter.asi" && old==Counter401 && old!=item.Target(options)) counter401=true;
                if(item.Source=="counter.asi" && old==Counter402 && old!=item.Target(options)) counter402=true;
                if(item.Source=="counter.asi" && old==Counter403 && old!=item.Target(options)) counter403=true;
                if(present && old==item.Legacy && old!=item.Target(options))
                {
                    if(item.Group==Fixes) archives030=true;
                    else oldCounter=true;
                }
                if(remove ? present : !alternate && old!=item.Target(options)) todo.Add(item);
            }
            if(check || report!=null)
            {
                if(report!=null)
                {
                    report.Required=active.Length;
                    report.Present=prior.Values.Count(v=>v!=null);
                    report.Pending=todo.Count;
                    report.Older=archives030 || olderArchives || oldCounter || counter401 || counter402 || counter403;
                    report.Different=todo.Any(p=>prior[p]!=null);
                    return null;
                }
                if(counter403 && !archives030)
                    return "Community-Patch 0.4.3 erkannt. Mit „Einrichten“ auf "+Release+" aktualisieren. Für die ursprüngliche Beute und das Händlerangebot auch „Spielkorrekturen“ auswählen. Die Zähler bleiben erhalten.";
                if(counter402 && !archives030)
                    return "Community-Patch 0.4.2 erkannt. Für die automatische Korrektur von „Affentrainer“ mit „Einrichten“ auf "+Release+" aktualisieren. Die Zähler bleiben erhalten.";
                if(counter401 && !archives030)
                    return "Community-Patch 0.4.1 erkannt. Für die automatische Pistolenreparatur mit „Einrichten“ auf "+Release+" aktualisieren. Die Zähler bleiben erhalten.";
                // 0.3.0 and 0.4.0 share the same ASI. Only the archives
                // distinguish them when both components have been checked.
                if(archives030 || olderArchives || oldCounter)
                {
                    string version=archives030 ? "Community-Patch 0.3.0" :
                        olderArchives && oldCounter ? "Community-Patch 0.4.0" :
                        olderArchives ? "Ältere Spielkorrekturen" : "Älterer Erfolgszähler";
                    return version+" erkannt. Mit „Einrichten“ auf "+Release+" aktualisieren. Die Zähler bleiben erhalten.";
                }
                if(todo.Any(p=>prior[p]!=null)) return "Die Auswahl weicht von den installierten Spieloptionen ab. Mit „Einrichten“ übernehmen.";
                if(todo.Count>0) return "Es fehlen "+todo.Count+" Dateien für "+String.Join(" und ",todo.Select(Display).Distinct())+". Mit „Einrichten“ ergänzen.";
                return "Alles geprüft. "+active.Length+" von "+active.Length+" Dateien stimmen mit Community-Patch "+Release+" überein.";
            }
            if(todo.Count==0) return remove ? "Die Auswahl ist bereits entfernt." : "Die Auswahl ist schon vollständig installiert.";
            var data=new Dictionary<Part,byte[]>();
            var backups=new Dictionary<Part,byte[]>();
            foreach(var item in todo)
            {
                if(prior[item]!=null)
                {
                    byte[] old=File.ReadAllBytes(CheckedPath(root,item.Name));
                    if(HashBytes(old)!=prior[item]) throw new IOException("Datei wurde zwischenzeitlich geändert.\n"+item.Name);
                    backups.Add(item,old);
                }
                if(!remove)
                {
                    byte[] contents=Prepare(item,root,options);
                    if(HashBytes(contents)!=item.Target(options)) throw new InvalidDataException("Prüfsumme stimmt nicht.\n"+item.Name);
                    data.Add(item,contents);
                }
            }
            Closed();
            var done=new Stack<Part>();
            try
            {
                foreach(var item in todo)
                {
                    string path=CheckedPath(root,item.Name);
                    if(remove)
                    {
                        if(HashFile(path)!=prior[item]) throw new IOException("Datei wurde zwischenzeitlich geändert.\n"+item.Name);
                        File.Delete(path);
                    }
                    else WriteFile(path,data[item],prior[item]);
                    done.Push(item);
                    if(!remove && HashFile(path)!=item.Target(options)) throw new IOException("Kopierfehler.\n"+item.Name);
                }
            }
            catch(Exception original)
            {
                var problems=new List<string>();
                foreach(var item in done)
                {
                    try {
                        string path=CheckedPath(root,item.Name);
                        if(remove) WriteFile(path,backups[item]);
                        else if(backups.ContainsKey(item)) WriteFile(path,backups[item],item.Target(options));
                        else if(File.Exists(path) && HashFile(path)==item.Target(options)) File.Delete(path);
                        else problems.Add(item.Name);
                    } catch {problems.Add(item.Name);}
                }
                if(problems.Count>0) throw new IOException("Rücknahme unvollständig. Bitte prüfen.\n"+String.Join("\n",problems),original);
                throw;
            }
            return remove ? "Auswahl entfernt. Spielstände und Erfolgsprofil bleiben erhalten." :
                "Fertig. Du kannst Risen 2 jetzt wie gewohnt über Steam starten.";
        }
    }
}
