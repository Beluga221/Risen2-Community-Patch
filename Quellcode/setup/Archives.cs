using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace CommunityPatch
{
    internal static class Data
    {
        public static byte[] Ascii(string text) { return Encoding.ASCII.GetBytes(text); }
        public static int Int(byte[] b,int at) { return BitConverter.ToInt32(b,at); }
        public static int Short(byte[] b,int at) { return BitConverter.ToUInt16(b,at); }
        public static void Check(bool ok,string name) { if (!ok) throw new InvalidDataException("Unerwartete Spieldaten in "+name); }
        public static byte[] Hex(string text)
        {
            var bytes=new byte[text.Length/2];
            for(int i=0;i<bytes.Length;i++) bytes[i]=Convert.ToByte(text.Substring(i*2,2),16);
            return bytes;
        }
        public static byte[] Cut(byte[] source,int start,int length)
        {
            var result=new byte[length];
            Buffer.BlockCopy(source,start,result,0,length);
            return result;
        }
        public static void Put(byte[] b,int at,int number) { BitConverter.GetBytes(number).CopyTo(b,at); }
        public static void Change(byte[] b,int at,int old,int value)
        {
            Check(Int(b,at)==old,"Feld "+at);
            Put(b,at,value);
        }
        public static byte[] Str(string text)
        {
            return BitConverter.GetBytes(checked((ushort)text.Length)).Concat(Ascii(text)).ToArray();
        }
        public static void Expect(byte[] data,int pos,byte[] expected,string name)
        {
            Check(pos>=0 && pos<=data.Length-expected.Length && Cut(data,pos,expected.Length).SequenceEqual(expected),name);
        }
        public static void Swap(byte[] data,int pos,byte[] expected,byte[] replacement,string name)
        {
            Check(expected.Length==replacement.Length,name);
            Expect(data,pos,expected,name);
            replacement.CopyTo(data,pos);
        }
        public static int Find(byte[] bytes,byte[] needle,int start=0)
        {
            for(int i=start;i<=bytes.Length-needle.Length;++i)
                if(bytes[i]==needle[0] && Cut(bytes,i,needle.Length).SequenceEqual(needle)) return i;
            return -1;
        }
        public static int Unique(byte[] bytes,byte[] needle,string name)
        {
            int i=Find(bytes,needle);
            Check(i>=0 && Find(bytes,needle,i+1)<0,name);
            return i;
        }
        public static byte[] Join(params byte[][] pieces)
        {
            var bytes=new byte[pieces.Sum(s=>s.Length)];int i=0;
            foreach(var s in pieces) {s.CopyTo(bytes,i);i+=s.Length;}
            return bytes;
        }
    }

    // Only read selected, named entries from the verified original G3V0 archives.
    internal class Archive
    {
        readonly byte[] data;
        readonly int index;
        internal Archive(string path)
        {
            data=File.ReadAllBytes(path);
            index=checked((int)BitConverter.ToInt64(data,32));
            Data.Check(Data.Int(data,4)==0x30563347 && index>=48 && BitConverter.ToInt64(data,40)==data.Length,path);
        }
        internal string[] TreeNames()
        {
            string directory=Encoding.ASCII.GetString(data,index,data.Length-index);
            var matches=System.Text.RegularExpressions.Regex.Matches(directory,@"ST_[a-zA-Z0-9_]+\.tple(?=\x00)");
            var names=matches.Cast<System.Text.RegularExpressions.Match>().Select(m=>m.Value)
                .OrderBy(x=>x,StringComparer.Ordinal).ToArray();
            Data.Check(names.Length==101 && names.Distinct().Count()==101,"SpeedTree");
            return names;
        }
        internal byte[] Read(string name)
        {
            byte[] needle=Data.Ascii(name+"\0");
            for(int i=index+8;i+needle.Length+52<=data.Length;i++)
            {
                if(data[i]!=needle[0] || Data.Int(data,i-4)!=name.Length || !Data.Cut(data,i,needle.Length).SequenceEqual(needle)) continue;
                int p=i+needle.Length, at=checked((int)BitConverter.ToInt64(data,p));
                int method=Data.Int(data,p+40), packed=Data.Int(data,p+44), length=Data.Int(data,p+48);
                int limit=name=="infos.tab" ? 34000000 : 10000000;
                Data.Check(at>=48 && packed>0 && packed<=index-at && length>0 && length<limit,name);
                if(method==0 && packed==length) return Data.Cut(data,at,length);
                Data.Check(method==2 && packed>6,name);
                using(var stream=new MemoryStream(data,at+2,packed-6))
                using(var inflater=new DeflateStream(stream,CompressionMode.Decompress))
                using(var result=new MemoryStream(length))
                {
                    inflater.CopyTo(result);
                    Data.Check(result.Length==length,name);
                    return result.ToArray();
                }
            }
            throw new InvalidDataException("Spielinhalt fehlt. "+name);
        }
        // Uncompressed entries keep output reproducible across .NET / Windows versions.
        sealed class Node
        {
            public string Name;
            public readonly List<Node> Children=new List<Node>();
            public long Offset;
            public int Size;
            public Node(string name) { Name=name; }
            public void Write(BinaryWriter w)
            {
                const long stamp=133801632000000000L;
                int flags=Size==0 ? 0x20010 : 0x20020;
                if(Name!="") w.Write(flags);
                w.Write(Name.Length);
                if(Name!=""){w.Write(Data.Ascii(Name));w.Write((byte)0);}
                if(Size!=0) w.Write(Offset);
                w.Write(stamp);w.Write(stamp);w.Write(stamp);w.Write(flags);
                if(Size!=0){w.Write(0);w.Write(0);w.Write(Size);w.Write(Size);}
                else {w.Write(Children.Count);foreach(Node child in Children) child.Write(w);}
            }
        }
        internal static byte[] Make(params KeyValuePair<string,byte[]>[] entries)
        {
            var root=new Node("");
            using(var output=new MemoryStream())
            using(var w=new BinaryWriter(output))
            {
                w.Write(1);w.Write(Data.Ascii("G3V0"));w.Write(0L);w.Write(1);w.Write(0);
                w.Write(48L);w.Write(0L);w.Write(0L);
                foreach(var item in entries)
                {
                    Node node=root;
                    foreach(string part in item.Key.Split('/'))
                    {
                        Node child=node.Children.Find(n=>n.Name==part);
                        if(child==null){child=new Node(part);node.Children.Add(child);}
                        node=child;
                    }
                    Data.Check(node.Size==0 && item.Value.Length>0,item.Key);
                    node.Offset=output.Position; node.Size=item.Value.Length;w.Write(item.Value);
                }
                long index=output.Position;
                root.Write(w);
                output.Position=32;w.Write(index);w.Write(output.Length);
                return output.ToArray();
            }
        }
    }
}
