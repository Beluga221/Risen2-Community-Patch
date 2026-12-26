using System;
using System.IO;
using System.Xml;
using System.Text;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;

namespace CommunityPatch
{
    // Per-user settings are deliberately separate from installation. No
    // ConfigDefault.xml edit, no change to the signed application or saves.
    internal sealed class Preferences
    {
        internal const int Cache=1, Window=2, Rate=4, Limit60=8;
        static bool Valid(int flags)
        {
            return (flags & ~(Cache|Window|Rate|Limit60))==0 && (flags & (Rate|Limit60))!=(Rate|Limit60);
        }
        internal const string Config="ConfigUser.xml", Backup="R2CP-Einstellungen.xml";
        static readonly string[] Fields={
            "Cache/Preset","Window/FullScreen","Window/Center","Window/Left","Window/Top",
            "Window/Right","Window/Bottom","Window/RefreshRate","Timer/MaxFPS"
        };
        static readonly UTF8Encoding Utf8=new UTF8Encoding(false);
        readonly string dir;
        internal Preferences(string directory) {dir=Path.GetFullPath(directory);}
        internal static Preferences Current()
        {
            return new Preferences(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Risen2\Config"));
        }
        string PathOf(string name) {return Engine.CheckedPath(dir,name);}
        // Text and speech can use different languages. Neither file needs
        // to be present for setup, and detection never writes to either.
        static int Subtitle(string folder,string file,string root)
        {
            if(String.IsNullOrWhiteSpace(folder))return -1;
            try
            {
                var data=Load(Engine.CheckedPath(folder,file));
                if(data==null)return -1;
                var attr=Read(data,root).SelectSingleNode("/"+root+"/Game/Language/@SubtitleLanguage");
                return attr==null?-1:Catalog.Index(attr.Value);
            }
            catch(IOException) {}
            catch(InvalidDataException) {}
            catch(XmlException) {}
            catch(UnauthorizedAccessException) {}
            catch(System.Security.SecurityException) {}
            return -1;
        }
        internal int TextLanguage(string folder)
        {
            int i=Subtitle(dir,Config,"options");
            if(i<0)i=Subtitle(folder,@"data\ini\ConfigDefault.xml","global");
            return i;
        }
        static XmlDocument Read(byte[] data,string expected)
        {
            var doc=new XmlDocument{PreserveWhitespace=true,XmlResolver=null};
            using(var stream=new MemoryStream(data))
            using(var reader=XmlReader.Create(stream,new XmlReaderSettings{
                DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=4000000}))
                doc.Load(reader);
            if(doc.DocumentElement==null || doc.DocumentElement.Name!=expected)
                throw new InvalidDataException("Unerwartetes Format der Einstellungen. Die Datei bleibt unverändert.");
            return doc;
        }
        static byte[] Serialize(XmlDocument doc)
        {
            using(var s=new MemoryStream())
            {
                using(var writer=XmlWriter.Create(s,new XmlWriterSettings{Encoding=Utf8,
                    OmitXmlDeclaration=!(doc.FirstChild is XmlDeclaration),NewLineHandling=NewLineHandling.None}))
                    doc.Save(writer);
                return s.ToArray();
            }
        }
        static byte[] Load(string file)
        {
            if(!File.Exists(file)) return null;
            if(new FileInfo(file).Length>4000000)
                throw new InvalidDataException("Unerwartete Größe der Einstellungsdatei.\n"+file);
            return File.ReadAllBytes(file);
        }
        static XmlDocument User(byte[] data)
        {
            return Read(data??Utf8.GetBytes("<options><Engine/></options>"),"options");
        }
        static XmlElement Element(XmlDocument doc,string name,bool add)
        {
            var engine=doc.DocumentElement["Engine"];
            if(engine==null && add) engine=(XmlElement)doc.DocumentElement.AppendChild(doc.CreateElement("Engine"));
            if(engine==null) return null;
            var node=engine[name];
            if(node==null && add) node=(XmlElement)engine.AppendChild(doc.CreateElement(name));
            return node;
        }
        static string Value(XmlDocument doc,string field)
        {
            string[] key=field.Split('/');
            var e=Element(doc,key[0],false);
            return e!=null && e.HasAttribute(key[1]) ? e.GetAttribute(key[1]) : null;
        }
        static void Set(XmlDocument doc,string field,string value)
        {
            string[] key=field.Split('/');
            var e=Element(doc,key[0],value!=null);
            if(value!=null) e.SetAttribute(key[1],value);
            else if(e!=null) e.RemoveAttribute(key[1]);
        }
        static bool TryRate(string value,out double rate)
        {
            return Double.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out rate)
                && rate>=1 && rate<=500;
        }
        static bool SameField(string field,string current,string applied)
        {
            if(current==applied) return true;
            double a,b;
            return field=="Timer/MaxFPS" && TryRate(current,out a) && TryRate(applied,out b) && a==b;
        }
        // The game can reorder attributes, indent nodes and expand <Timer/>.
        // Compare structure and content before returning the original bytes.
        static IEnumerable<string> Contents(XmlDocument doc)
        {
            using(var reader=new XmlNodeReader(doc))
                while(reader.Read())
                {
                    if(reader.NodeType==XmlNodeType.Whitespace || reader.NodeType==XmlNodeType.EndElement) continue;
                    yield return reader.Depth.ToString(CultureInfo.InvariantCulture);
                    yield return reader.NodeType.ToString();
                    yield return reader.Name;
                    yield return reader.Value;
                    yield return reader.AttributeCount.ToString(CultureInfo.InvariantCulture);
                    if(reader.HasAttributes)
                    {
                        var attributes=new SortedDictionary<string,string>(StringComparer.Ordinal);
                        while(reader.MoveToNextAttribute()) attributes.Add(reader.Name,reader.Value);
                        reader.MoveToElement();
                        foreach(var pair in attributes) {yield return pair.Key;yield return pair.Value;}
                    }
                }
        }
        sealed class Snapshot
        {
            internal int Options;
            internal byte[] Before, Applied;
            internal Snapshot(int flags,byte[] before,byte[] applied)
            {Options=flags;Before=before;Applied=applied;}
            internal byte[] Encode()
            {
                string a=Before==null?"-":Convert.ToBase64String(Before);
                return Utf8.GetBytes("<R2CP v=\"1\" flags=\""+Options+"\"><Vorher>"+a+
                    "</Vorher><Angewendet>"+Convert.ToBase64String(Applied)+"</Angewendet></R2CP>");
            }
            internal static Snapshot Parse(byte[] data)
            {
                if(data==null) return null;
                var e=Read(data,"R2CP").DocumentElement;
                int flags;
                if(e.GetAttribute("v")!="1" || !Int32.TryParse(e.GetAttribute("flags"),out flags) ||
                    flags==0 || !Valid(flags) || e["Vorher"]==null || e["Angewendet"]==null)
                    throw new InvalidDataException("Die Sicherungsdatei der Einstellungen ist unbekannt. Bitte prüfen.");
                string raw=e["Vorher"].InnerText;
                var s=new Snapshot(flags,raw=="-"?null:Convert.FromBase64String(raw),
                    Convert.FromBase64String(e["Angewendet"].InnerText));
                User(s.Before);User(s.Applied);
                return s;
            }
            internal byte[] Undo(byte[] current)
            {
                if(current==null) return null;
                if(current.SequenceEqual(Applied)) return Before;
                // Risen writes its configuration on exit. Restore individual
                // fields only while they still have our values. Preserve the
                // user's later graphics, audio, input and gameplay edits.
                var now=User(current);
                var old=User(Before);
                var last=User(Applied);
                bool any=false;
                foreach(string field in Fields)
                {
                    string value=Value(now,field);
                    string applied=Value(last,field), original=Value(old,field);
                    if(applied!=original && SameField(field,value,applied))
                    {
                        Set(now,field,original);any=true;
                    }
                }
                foreach(string name in new[]{"Timer","Window","Cache"})
                {
                    var e=Element(now,name,false);
                    if(e!=null && Element(old,name,false)==null && Element(last,name,false)!=null &&
                        e.Attributes.Count==0 && e.ChildNodes.Cast<XmlNode>().All(n=>n.NodeType==XmlNodeType.Whitespace))
                    {
                        e.ParentNode.RemoveChild(e);any=true;
                    }
                }
                if(Before!=null && Contents(now).SequenceEqual(Contents(old))) return Before;
                return any ? Serialize(now) : current;
            }
        }
        internal int Active
        {
            get {
                var old=Snapshot.Parse(Load(PathOf(Backup)));
                return old==null?0:old.Options;
            }
        }
        static void Store(string path,byte[] before,byte[] after)
        {
            if(before==null && after==null) return;
            if(before!=null && after!=null && before.SequenceEqual(after)) return;
            string hash=before==null ? null : Engine.HashBytes(before);
            if(after==null)
            {
                if(Engine.HashFile(path)!=hash) throw new IOException("Einstellungsdatei wurde zwischenzeitlich geändert.");
                File.Delete(path);
            }
            else Engine.WriteFile(path,after,hash);
        }
        internal void Apply(int flags,int hz,int width,int height)
        {
            if(!Valid(flags)) throw new ArgumentOutOfRangeException("flags");
            if((flags&Rate)!=0 && (hz<30 || hz>500))
                throw new IOException("Bildwiederholrate konnte nicht ermittelt werden. Bitte die Option deaktivieren.");
            Engine.Closed();
            string profile=PathOf(Backup), config=PathOf(Config);
            byte[] history=Load(profile);
            var prior=Snapshot.Parse(history);
            if(prior==null && flags==0) return;
            byte[] current=Load(config);
            if(current!=null && current.Length>1000000) throw new InvalidDataException("ConfigUser.xml ist unerwartet groß.");
            byte[] original=prior==null ? current : prior.Undo(current);
            if(flags==0)
            {
                Store(config,current,original);
                Store(profile,history,null);
                return;
            }
            var doc=User(original);
            // 18. On low settings avoid raising memory use.
            if((flags&Cache)!=0 && !String.Equals(Value(doc,"Cache/Preset"),"Low",StringComparison.OrdinalIgnoreCase))
                Set(doc,"Cache/Preset","Medium");
            // 20. Use a standard size supported by the shipped window tests.
            if((flags&Window)!=0)
            {
                bool full=width>=1300 && height>=760;
                bool wide=width>=1044 && height>=616;
                Set(doc,"Window/FullScreen","false");
                Set(doc,"Window/Center","true");
                Set(doc,"Window/Left","0");Set(doc,"Window/Top","0");
                Set(doc,"Window/Right",full?"1280":wide?"1024":"800");
                Set(doc,"Window/Bottom",full?"720":wide?"576":"600");
                Set(doc,"Window/RefreshRate","0");
            }
            // 21. Windowed mode uses the desktop rate. Keep a configured
            // full-screen refresh rate. The desktop and game resolutions
            // may have different sets of supported modes.
            if((flags&Rate)!=0)
            {
                int fullRate;
                if(String.Equals(Value(doc,"Window/FullScreen"),"true",StringComparison.OrdinalIgnoreCase) &&
                    Int32.TryParse(Value(doc,"Window/RefreshRate"),out fullRate) && fullRate>=30 && fullRate<=500)
                    hz=fullRate;
                string rate=hz.ToString(CultureInfo.InvariantCulture);
                Set(doc,"Timer/MaxFPS",rate+".00");
            }
            // 17. A separate frame-rate workaround for high-refresh systems.
            if((flags&Limit60)!=0)
            {
                double cap;
                if(!TryRate(Value(doc,"Timer/MaxFPS"),out cap) || cap>60)
                    Set(doc,"Timer/MaxFPS","60.00");
            }
            byte[] applied=Serialize(doc);
            byte[] saved=new Snapshot(flags,original,applied).Encode();
            Engine.Closed();
            Store(profile,history,saved);
            try {Store(config,current,applied);}
            catch {Store(profile,saved,history);throw;}
        }
    }
}
