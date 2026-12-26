using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace CommunityPatch
{
    // All coordinates refer to the checked 1.0.1210.0 files. The official SWC
    // layer is taken from projects.p00, never replaced with the older base.
    internal static partial class World
    {
        internal sealed class Layer
        {
            internal readonly string Name;
            internal byte[] Bytes;
            int ceiling;
            internal Layer(Archive input,string name)
            {
                Name=name+".lrent";
                Bytes=input.Read(Name);
                ceiling=Bytes.Length;
                Data.Expect(Bytes,0,Data.Ascii("GAR3"),Name);
                CheckRoot();
            }
            void CheckRoot()
            {
                Data.Check(ObjectData.Size(Bytes,8)+8==Bytes.Length &&
                    ObjectData.Size(Bytes,92)+92+30==Bytes.Length &&
                    ObjectData.Size(Bytes,194)+194+50==Bytes.Length &&
                    Data.Int(Bytes,88)==Bytes.Length-122 &&
                    Data.Int(Bytes,186)==Bytes.Length-240 &&
                    Data.Int(Bytes,487)==Bytes.Length-561,Name);
            }
            internal void Entity(int pos,string name)
            {
                Data.Expect(Bytes,pos,Data.Str(name),Name+" / "+name);
                Data.Expect(Bytes,pos-313,Data.Hex("47454330052d1836"),Name+" / "+name);
                Data.Check(Data.Int(Bytes,pos-299)==Data.Int(Bytes,pos-20)+293,Name+" / "+name);
            }
            internal ObjectData Record(int offset,string type)
            {
                Data.Expect(Bytes,offset,Data.Join(Data.Ascii("GEC0"),Data.Hex(type)),Name);
                byte[] raw=Data.Cut(Bytes,offset,ObjectData.Size(Bytes,offset));
                var obj=new ObjectData(raw);
                Data.Check(obj.Encode().SequenceEqual(raw),Name);
                return obj;
            }
            // Replace one component in a world entity. Edits are applied from
            // the back so that original offsets before the edit remain valid.
            internal void Replace(int entity,int offset,ObjectData component,params int[] ancestors)
            {
                int old=ObjectData.Size(Bytes,offset);
                byte[] updated=component.Encode();
                int delta=updated.Length-old;
                Data.Check(offset+old<=ceiling && offset>entity &&
                    offset+old<=entity+Data.Int(Bytes,entity-20)-16,Name);
                ceiling=offset;
                var sizes=new List<int>{22,88,106,186,208,487,entity-299,entity-20};
                foreach(int parent in ancestors)
                {
                    Data.Expect(Bytes,parent,Data.Hex("47454330052d1836"),Name);
                    Data.Check(parent<entity-313 && parent+ObjectData.Size(Bytes,parent)>=offset+old,Name);
                    sizes.Add(parent+14);
                    sizes.Add(parent+293);
                }
                foreach(int q in sizes) Data.Put(Bytes,q,checked(Data.Int(Bytes,q)+delta));
                Bytes=Data.Join(Data.Cut(Bytes,0,offset),updated,Data.Cut(Bytes,offset+old,Bytes.Length-offset-old));
                CheckRoot();
            }
            internal KeyValuePair<string,byte[]> Entry()
            {
                CheckRoot();
                return new KeyValuePair<string,byte[]>("World/"+Name,Bytes);
            }
        }

        static byte[] EnumKey(string text,int id)
        {
            uint key=5381;
            foreach(byte b in Data.Ascii(text)) key=unchecked(key*33+b);
            return Data.Join(BitConverter.GetBytes(key),BitConverter.GetBytes(id));
        }
        static void Marker(Layer layer,int entity,string name,int offset,bool teacher=false)
        {
            layer.Entity(entity,name);
            var expected=teacher ? EnumKey("gETeacherType_None",-1) : EnumKey("gETraderType_Blade",0);
            var target=teacher ? EnumKey("gETeacherType_Brandyman",11) : EnumKey("gETraderType_Firearm",1);
            Data.Check(offset>entity && offset+8<entity+Data.Int(layer.Bytes,entity-20)-16,name);
            Data.Swap(layer.Bytes,offset,expected,target,name);
        }
        static void Daggers(Layer layer,params int[] places)
        {
            foreach(int pos in places)
            {
                layer.Entity(pos,"It_Dagger_Large");
                Data.Swap(layer.Bytes,pos+684,Data.Hex("5c1bb430e8ded2438b9b456e01f72017"),new byte[16],"Piratendolch");
            }
        }
        static void Maracai(Layer people,Layer events)
        {
            // 26. The three expedition casualties have dialogue interactions.
            // Reuse the native loot action of the dead pirate on this island.
            people.Entity(270608,"Pirate_MAB_TempleDead_Pirate_01");
            byte[] loot=people.Record(270608+4000,"47651b92").Values[23];
            Data.Check(Data.Int(loot,0)==1 && Data.Find(loot,Data.Str("CanInteract_Player_Loot"))>0 &&
                Data.Find(loot,Data.Str("Interact_Player_AutoLoot"))>0,"Beute");
            int[] bodies={256289,261061,265836};
            for(int i=2;i>=0;i--)
            {
                int pos=bodies[i],offset=pos+3583+(i==1 ? 3 : 0);
                people.Entity(pos,"Protektor_MAB_INQDead_0"+(i+1));
                var obj=people.Record(offset,"47651b92");
                Data.Check(Data.Int(obj.Values[23],0)==1 &&
                    Data.Find(obj.Values[23],Data.Str("Interact_Player_Misc_Talk"))>0,"Protektor");
                people.Replace(pos,offset,obj.Set(23,loot));
            }

            // 25. Only the elevated switch at the shortcut near the firewall.
            // Retain the complete magic interaction and its preconditions.
            const int button=233647;
            events.Entity(button,"Obj_Evt_Button_1_L1");
            var component=events.Record(button+3049,"47651b92");
            var array=component.Values[23];
            int second=4+ObjectData.Size(array,4);
            Data.Check(Data.Int(array,0)==2 && second+ObjectData.Size(array,second)==array.Length &&
                Data.Find(array,Data.Str("Interact_Player_Button"))>0 &&
                Data.Find(array,Data.Str("Telekinesis_Button"))>second,"Fernschalter");
            component.Set(23,Data.Join(BitConverter.GetBytes(1),Data.Cut(array,second,array.Length-second)));
            events.Replace(button,button+3049,component);
            // 10. The first mask is embedded in the altar as a child entity.
            const int mask=152910;
            events.Entity(mask,"It_Mask_MAB_Ghost_01");
            var mesh=events.Record(mask+37,"b252b61c");
            mesh.Change(0,Equipment.IdolModel,Equipment.MaskModel);
            events.Replace(mask,mask+37,mesh,148155);

        }

        internal static byte[] Projects(string root,bool trees=false)
        {
            var game=new Archive(Path.Combine(root,@"data\common\projects.pak"));
            var update=new Archive(Path.Combine(root,@"data\common\projects.p00"));
            var layers=new List<Layer>();
            Func<string,Layer> load=name=>{
                var l=new Layer(name=="SWC_NPC" ? update : game,name);layers.Add(l);return l;
            };
            var tak=load("TAK_NPC");
            var swc=load("SWC_NPC");
            var ant=load("ANT_NPC");
            var cry=load("CRY_NPC");
            Marker(tak,50167,"Alister",53355,true);
            Marker(tak,145521,"Thompkins",148192);
            Marker(swc,25966,"Webster",29538);
            Marker(ant,67704,"Donovan",70473);
            Marker(cry,35857,"Fernando",38212);
            Daggers(load("CRY_Item"),83471,95256,147086);
            Daggers(load("IOT_Item"),310271);
            Daggers(load("IOD_Story_Item_On"),76308);
            Maracai(load("MAB_NPC"),load("MAB_Events"));
            if(trees) TreeLayers(layers,load);
            return Archive.Make(layers.Select(l=>l.Entry()).ToArray());
        }
    }
}
