using System;
using System.Collections.Generic;
using System.Linq;

namespace CommunityPatch
{
    // Change only a named property set. All four enclosing template records
    // have independent size fields, which also cover strings inside GEC0.
    internal sealed class Equipment
    {
        readonly Archive source;
        readonly List<KeyValuePair<string,byte[]>> output;
        internal Equipment(Archive a,List<KeyValuePair<string,byte[]>> entries)
        {
            source=a; output=entries;
        }
        void Edit(string folder,string name,string type,Action<ObjectData> update)
        {
            string file=name+".tple";
            byte[] data=source.Read(file);
            Data.Expect(data,135,Data.Str(file),file);
            Data.Expect(data,276+name.Length,Data.Str(name),file);
            int p=Data.Unique(data,Data.Join(Data.Ascii("GEC0"),Data.Hex(type)),file);
            int size=ObjectData.Size(data,p);
            byte[] old=Data.Cut(data,p,size);
            var obj=new ObjectData(old);
            Data.Check(obj.Encode().SequenceEqual(old),file);
            update(obj);
            byte[] patched=obj.Encode();
            int delta=patched.Length-size;
            int n=name.Length;
            foreach(int offset in new[]{34,115,175+n,256+n})
            {
                int expected=data.Length-offset-((offset==34 || offset==175+n) ? 10 : 24);
                // Inner entity records also have a 20 byte trailer outside their size.
                if(offset>=175+n) expected-=20;
                Data.Change(data,offset,expected,expected+delta);
            }
            byte[] result=Data.Join(Data.Cut(data,0,p),patched,Data.Cut(data,p+size,data.Length-p-size));
            output.Add(new KeyValuePair<string,byte[]>("Items/"+folder+"/"+file,result));
        }
        internal const string MaskModel="It_BE_BLA_SilverMask_L1._xmsh";
        internal const string IdolModel="It_Idol_Titan_Gold_L1._xmsh";
        internal const string Bullets="4cd2d477ae20b1439a3061fc0355fe2a";
        internal void Apply()
        {
            // 03. Retain the identity and original value of the diamond, but
            // protect it exactly as the game protects Stahlbart's quest hat.
            Edit("Valueables_Story","It_Diamond_Akando","f609c9f3",o=>o.Change(3,0,1));
            // 04. An empty inventory override keeps the picked-up dagger itself.
            Edit("Weapon_Tricks","It_Dagger_Large","b3dc2245",
                o=>o.Change(18,Data.Hex("5c1bb430e8ded2438b9b456e01f72017"),new byte[16]));
            // 09. Each key exists in the original compiled image list.
            foreach(string weapon in new[]{"King","SoulCaller"})
                Edit("Weapon_Pierce_Story","It_Pie_"+weapon,"45ca4ce6",
                    o=>o.Change(10,Data.Join(new byte[]{1,0},Data.Str("IC_Pie_Admiral")),
                        Data.Join(new byte[]{1,0},Data.Str("IC_Pie_"+weapon))));
            // 10. Use the same mesh as the other masks, preserving quest IDs.
            for(int i=1;i<=4;++i)
                Edit("Valueables_Story","It_Mask_MAB_Ghost_0"+i,"b252b61c",o=>o.Change(0,IdolModel,MaskModel));
            // 11, 12. Match the regular message-in-a-bottle and wine templates.
            foreach(string note in new[]{"Hill_STI","Graveyard_SWC","Crouse_SWC","Cave_MAB","Cave_IOT"})
                Edit("Misc_Story","It_MessageInABottle_"+note,"f609c9f3",o=>o.Change(21,"potion","package"));
            Edit("Misc_Story","It_Wine_Sophia","f609c9f3",o=>o.Change(21,"","potion"));
            // 24. Match the shot type AND ammo of regular pistols. Leave damage,
            // quest protection and the hand-in to Wilson unchanged.
            Edit("Weapon_Pistol_Story","It_Pis_Wilson","bfc111d9",o=>o
                .Change(0,Data.Hex("c4ff60e401000000"),Data.Hex("a9aec37900000000"))
                .Change(2,new byte[16],Data.Hex(Bullets)));
        }
    }
}
