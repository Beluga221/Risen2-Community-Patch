using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;

namespace CommunityPatch
{
    // A DOC5 file contains a directory, then one GEC0 object per dialogue.
    // Unknown fields and untouched objects are retained byte-for-byte.
    internal class ObjectData
    {
        readonly byte[] header;
        readonly List<byte[]> keys=new List<byte[]>();
        internal readonly List<byte[]> Values=new List<byte[]>();
        internal byte[] Body;
        internal ObjectData(byte[] data)
        {
            Data.Check(Data.Int(data,0)==0x30434547,"GEC0");
            header=Data.Cut(data,0,24);
            int p=24;
            for(int i=0;i<Data.Short(data,22);i++)
            {
                keys.Add(Data.Cut(data,p,8));int n=Data.Int(data,p+8);
                Values.Add(Data.Cut(data,p+12,n));p+=12+n;
            }
            Data.Check(p==18+Data.Int(data,10) && p+Data.Int(data,14)==data.Length,"GEC0-Felder");
            Body=Data.Cut(data,p,data.Length-p);
        }
        internal byte[] Encode()
        {
            int length=6+Values.Sum(v=>v.Length+12);
            Data.Put(header,10,length);Data.Put(header,14,Body.Length);Data.Put(header,18,length-4);
            using(var output=new MemoryStream())
            using(var w=new BinaryWriter(output))
            {
                w.Write(header);
                for(int i=0;i<keys.Count;i++){w.Write(keys[i]);w.Write(Values[i].Length);w.Write(Values[i]);}
                w.Write(Body);
                return output.ToArray();
            }
        }
        internal ObjectData Set(int index,object value)
        {
            if(value is int) Values[index]=BitConverter.GetBytes((int)value);
            else if(value is string) Values[index]=Data.Str((string)value);
            else Values[index]=(byte[])value;
            return this;
        }
        internal ObjectData Copy() {return new ObjectData(Encode());}
        internal ObjectData Change(int index,object from,object to)
        {
            byte[] expected=from is string ? Data.Str((string)from) :
                (from is int ? BitConverter.GetBytes((int)from) : (byte[])from);
            Data.Check(Values[index].SequenceEqual(expected),"Feld "+index+" im Spielobjekt");
            return Set(index,to);
        }
        public static int Size(byte[] blob,int p) {return 18+Data.Int(blob,p+10)+Data.Int(blob,p+14);}
        internal ObjectData If(params ObjectData[] tests)
        {
            // A SwitchCase contains an AND list, followed by its base classes.
            int p=12;
            for(int i=0;i<Data.Short(Body,10);i++) p+=Size(Body,p);
            Data.Check(tests.Length>=1 && tests.Length<=3 && Body.Length==p+30,"Bedingung");
            var code=Data.Join(tests.Select(t=>t.Encode()).ToArray());
            Body=Data.Join(Data.Cut(Body,0,10),BitConverter.GetBytes((ushort)tests.Length),code,Data.Cut(Body,p,30));
            Data.Put(Body,6,Body.Length-40);
            return this;
        }
    }

    internal class Info
    {
        internal readonly ObjectData Header;
        internal readonly List<ObjectData> Actions=new List<ObjectData>(), Tests=new List<ObjectData>();
        internal Info(byte[] record)
        {
            Header=new ObjectData(record);
            byte[] body=Header.Body;
            int pos=14;
            for(int i=0;i<2;i++)
            {
                int count=Data.Short(body,10+i*2);
                for(int n=0;n<count;n++)
                {
                    int size=ObjectData.Size(body,pos);
                    (i==0 ? Actions : Tests).Add(new ObjectData(Data.Cut(body,pos,size)));
                    pos+=size;
                }
            }
            Data.Check(pos==body.Length-30 && Data.Int(body,6)==body.Length-40 && Header.Values.Count==27,"Dialog");
        }
        internal byte[] Encode()
        {
            var old=Header.Body;
            using(var s=new MemoryStream())
            using(var w=new BinaryWriter(s))
            {
                w.Write(old,0,10);w.Write((ushort)Actions.Count);w.Write((ushort)Tests.Count);
                foreach(var obj in Actions.Concat(Tests)) w.Write(obj.Encode());
                w.Write(old,old.Length-30,30);
                Header.Body=s.ToArray(); Data.Put(Header.Body,6,Header.Body.Length-40);
            }
            return Header.Encode();
        }
    }
    internal class Dialogue
    {
        readonly List<string> order=new List<string>();
        readonly Dictionary<string,byte[]> directory=new Dictionary<string,byte[]>();
        readonly Dictionary<string,byte[]> raw=new Dictionary<string,byte[]>();
        readonly Dictionary<string,Info> touched=new Dictionary<string,Info>();
        readonly byte[] original;
        internal Dialogue(byte[] bytes)
        {
            original=bytes;
            int count=Data.Int(bytes,16),pos=20;
            Data.Check(count==5528 && Encoding.ASCII.GetString(bytes,8,4)=="DOC5","DOC5");
            for(int i=0;i<count;i++)
            {
                int len=Data.Short(bytes,pos+10);
                string name=Encoding.ASCII.GetString(bytes,pos+12,len-5);
                order.Add(name);directory.Add(name,Data.Cut(bytes,pos,12+len));pos+=len+12;
            }
            Data.Check(pos==16+Data.Int(bytes,12) && Data.Int(bytes,pos)==count,"Dialogindex");
            pos+=4;
            foreach(string name in order)
            {
                int len=ObjectData.Size(bytes,pos);
                Data.Check(Encoding.ASCII.GetString(bytes,pos+38,Data.Short(bytes,pos+36))==name,name);
                raw.Add(name,Data.Cut(bytes,pos,len));pos+=len;
            }
            Data.Check(pos==bytes.Length,"Dialoglänge");
        }
        internal Info Edit(string id)
        {
            if(!touched.ContainsKey(id)) touched.Add(id,Original(id));
            return touched[id];
        }
        internal Info Original(string id)
        {
            var info=new Info(raw[id]);
            Data.Check(info.Encode().SequenceEqual(raw[id]),id);
            return info;
        }
        internal Info Add(string id,string source,int sort)
        {
            Info item=Original(source);
            item.Header.Set(0,id).Set(2,sort);
            order.Add(id);
            directory.Add(id,Data.Join(Data.Cut(directory[source],0,10),Data.Str(id+".xinf")));
            touched.Add(id,item);
            return item;
        }
        internal byte[] Encode()
        {
            using(var stream=new MemoryStream())
            using(var w=new BinaryWriter(stream))
            {
                w.Write(original,0,16);w.Write(order.Count);
                foreach(string id in order) w.Write(directory[id]);
                int directorySize=(int)stream.Position-16;
                w.Write(order.Count);
                foreach(string id in order) w.Write(touched.ContainsKey(id)?touched[id].Encode():raw[id]);
                stream.Position=12;w.Write(directorySize);
                return stream.ToArray();
            }
        }
    }
}
