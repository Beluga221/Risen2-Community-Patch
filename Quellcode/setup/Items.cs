using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace CommunityPatch
{
    internal static class Items
    {
        internal static readonly byte[] StandInId = new Guid("97291de8-11bb-4858-9d8b-efc7e71cdcb9").ToByteArray();

        static KeyValuePair<string,byte[]> Item(string path,byte[] content)
        {
            return new KeyValuePair<string,byte[]>("Items/"+path+".tple",content);
        }

        internal static byte[] Templates(string root,bool trees=false)
        {
            var game = new Archive(Path.Combine(root,@"data\common\templates.pak"));
            var update = new Archive(Path.Combine(root,@"data\common\templates.p00"));

            // Keep the quest spear out of the ordinary throwing weapon and trade lists.
            var spear=game.Read("It_Thr_Spear_Kusko.tple");
            Data.Change(spear,648,75,0);Data.Change(spear,664,25,0);
            Data.Hex("1e0d25a700000000").CopyTo(spear,920);

            // The summoned bird must not yield an inventory stack or run the magic pickup script.
            var bird=game.Read("It_Parrot.tple");
            Data.Change(bird,1628,1,0);
            Data.Change(bird,3986,26,4);
            var take=Data.Str("Interact_Player_TakeItem");
            var callbacks=Data.Join(new byte[2],Data.Cut(bird,4016,8),BitConverter.GetBytes(2+take.Length),new byte[]{1,0},take);
            int delta=callbacks.Length-(4048-3992);
            foreach(int pos in new[]{34,115,184,265,2358,3227,3235,3726,3906,3914})
                Data.Put(bird,pos,Data.Int(bird,pos)+delta);
            bird=Data.Join(Data.Cut(bird,0,3992),callbacks,Data.Cut(bird,4048,bird.Length-4048));

            // Keep one genuine artifact. Use a separate, valueless prop for Slayne's sequence.
            var prop=game.Read("It_Dagger_Sacrifice.tple");
            const string propName="It_Dagger_CP_Decoy1";
            new Guid("9eb072fe-7c47-43d6-b069-d938188adc56").ToByteArray().CopyTo(prop,119);
            StandInId.CopyTo(prop,279);
            Data.Ascii(propName).CopyTo(prop,137);Data.Ascii(propName).CopyTo(prop,297);
            Data.Change(prop,808,1,0);Data.Change(prop,824,1,0);Data.Change(prop,840,690,0);
            Data.Hex("0db498a400000000").CopyTo(prop,856);

            // Repair the permanent cunning potion on top of the official Steam update.
            var potion=update.Read("It_Po_Perm_Cunning.tple");
            var icon=Data.Str("IC_Po_Perm_Cunning");
            Data.Change(potion,682,0,300);Data.Change(potion,698,0,100);Data.Change(potion,746,0,655);
            foreach(int pos in new[]{34,115,193,274,575,583,778})
                Data.Put(potion,pos,Data.Int(potion,pos)+icon.Length-2);
            potion=Data.Join(Data.Cut(potion,0,784),icon,Data.Cut(potion,786,potion.Length-786));
            var result=new List<KeyValuePair<string,byte[]>> {Item("Weapon_Tricks_Story/"+propName,prop),
                Item("Weapon_Tricks/It_Parrot",bird),Item("Weapon_Throwing_Story/It_Thr_Spear_Kusko",spear),
                Item("Consume_Potion/It_Po_Perm_Cunning",potion)};
            new Equipment(game,result).Apply();
            if(trees) World.TreeTemplates(game,result);
            return Archive.Make(result.ToArray());
        }

        static string ReadCell(BinaryReader r)
        {
            return Encoding.Unicode.GetString(r.ReadBytes(2*r.ReadUInt16()));
        }
        // All Steam text languages live in one table. The Russian original
        // already describes the hero receiving the stone from Akando.
        static readonly Dictionary<string,string> Diamond=new Dictionary<string,string>(StringComparer.Ordinal) {
            {"German_Text","Ich habe Akando diesen Diamanten im Totenreich gestohlen."},
            {"English_Text","In the Underworld, I stole this diamond from Akando."},
            {"French_Text","Dans le Monde souterrain, j’ai dérobé ce diamant à Akando."},
            {"Italian_Text","Ho rubato questo diamante ad Akando nel Regno dei morti."},
            {"Spanish_Text","Le robé este diamante a Akando en el Inframundo."},
            {"Polish_Text","Ukradłem ten diament Akandowi w Zaświatach."},
            {"Czech_Text","Tenhle diamant jsem ukradl Akandovi v podsvětí."}
        };
        internal static byte[] Strings(string root)
        {
            var arc=new Archive(Path.Combine(root,@"data\compiled\strings.pak"));
            var table=arc.Read("items.tab");
            using(var r=new BinaryReader(new MemoryStream(table)))
            using(var output=new MemoryStream())
            using(var w=new BinaryWriter(output))
            {
                w.Write(r.ReadBytes(20));
                int target=-1;
                var edited=new HashSet<string>(StringComparer.Ordinal);
                for(int c=0;c<Data.Int(table,16);c++)
                {
                    long start=r.BaseStream.Position;
                    r.ReadBytes(3);
                    string column=ReadCell(r);
                    int rows=r.ReadInt32();
                    w.Write(table,(int)start,(int)(r.BaseStream.Position-start));
                    for(int i=0;i<rows;i++)
                    {
                        string text=ReadCell(r);
                        if(c==0 && text=="ITEMDESC_It_Diamond_Akando") target=i;
                        string replacement;
                        if(i==target && Diamond.TryGetValue(column,out replacement))
                        {
                            Data.Check(edited.Add(column),"items.tab");
                            text=replacement;
                        }
                        w.Write(checked((ushort)text.Length));w.Write(Encoding.Unicode.GetBytes(text));
                    }
                }
                Data.Check(edited.Count==Diamond.Count && r.BaseStream.Position==table.Length,"items.tab");
                return Archive.Make(new KeyValuePair<string,byte[]>("items.tab",output.ToArray()));
            }
        }
    }
}
