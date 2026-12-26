using System;
using System.Collections.Generic;
using System.Linq;

namespace CommunityPatch
{
    internal static partial class World
    {
        static readonly byte[] SpeedTree=Data.Hex("47454330063c35d0");
        static readonly byte[] HighDetail=Data.Hex("9be1710fa3963ac804000000");
        static readonly byte[] LowDetail=Data.Hex("9be1710ff50bbf3a04000000");

        // 22. Distances are stored as squared centimetres. Use the short
        // 10 cm transition already found in several thousand original trees.
        // Leave the final fade and the culling ranges entirely unchanged.
        static int Trees(byte[] data,string name)
        {
            int changed=0;
            for(int p=Data.Find(data,SpeedTree);p!=-1;p=Data.Find(data,SpeedTree,p+8))
            {
                Data.Check(Data.Short(data,p+22)==5 && ObjectData.Size(data,p)<=data.Length-p,name);
                int high=p+36+Data.Int(data,p+32);
                Data.Expect(data,high,HighDetail,name);
                Data.Expect(data,high+16,LowDetail,name);
                int a=(int)Math.Round(Math.Sqrt(BitConverter.ToSingle(data,high+12)));
                int b=(int)Math.Round(Math.Sqrt(BitConverter.ToSingle(data,high+28)));
                Data.Check(a<b && b<=6010 && a>=500,name);
                if(b-a<=10) continue;
                int start;
                switch(b)
                {
                    case 2000:start=1500;break;
                    case 2500:start=1900;break;
                    case 4000:start=4000;break;
                    case 5000:start=4000;break;
                    case 6000:start=6000;break;
                    default:throw new System.IO.InvalidDataException("Unbekannte Sichtweite in "+name);
                }
                Data.Check(start>=a,name);
                Data.Swap(data,high+12,BitConverter.GetBytes((float)(a*a)),
                    BitConverter.GetBytes((float)(start*start)),name);
                Data.Swap(data,high+28,BitConverter.GetBytes((float)(b*b)),
                    BitConverter.GetBytes((float)((start+10)*(start+10))),name);
                changed++;
            }
            return changed;
        }
        internal static void TreeTemplates(Archive game,List<KeyValuePair<string,byte[]>> result)
        {
            foreach(var file in game.TreeNames().Concat(new[]{"It_Pl_Toughness.tple","It_Pl_Perm_Voodoo.tple","It_Pl_Maki.tple"}))
            {
                byte[] data=game.Read(file);
                Data.Check(Trees(data,file)==1,file);
                string path=file.StartsWith("ST_",StringComparison.Ordinal)?"Objects/Speedtrees/":"Items/Ingredience_Plant/";
                result.Add(new KeyValuePair<string,byte[]>(path+file,data));
            }
        }
        static void TreeLayers(List<Layer> layers,Func<string,Layer> load)
        {
            int total=0;
            foreach(string name in new[]{
                "TRI_Speedtree","TRI_Item","TOW_Speedtree","TAK_Speedtree","TAK_Item",
                "SWC_Story_GraveBushes_On","SWC_Speetree","SWC_Item","STI_Speedtree","STI_Item",
                "MG_ShootingRange","MAB_Speedtree","MAB_Item","IOT_Speedtree","IOT_Item",
                "IOD_Story_Speedtree_On","IOD_Story_Speedtree_Off","IOD_Story_Item_On",
                "CRY_Speedtree","ANT_Speedtree","ANT_Item"})
            {
                var layer=layers.SingleOrDefault(x=>x.Name==name+".lrent") ?? load(name);
                total+=Trees(layer.Bytes,name);
            }
            Data.Check(total==10242,"Sichtweiten der Vegetation");
        }
    }
}
