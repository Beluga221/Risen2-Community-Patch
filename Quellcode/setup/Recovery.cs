using System.Linq;

namespace CommunityPatch
{
    internal sealed partial class Rules
    {
        // 17. Opt-in. Use the existing terrain adjustment for the two human
        // stealth modes only. Leave the walking controller, step height, speed,
        // AI detection, physical blocking and room ownership untouched.
        static void Thresholds(byte[] data)
        {
            foreach(int p in new[]{121246,121784})
            {
                string name=p==121246 ? "Sneak" : "SneakNav";
                Data.Expect(data,p,Data.Hex("47454330c45e3630"),name);
                var obj=new ObjectData(Data.Cut(data,p,ObjectData.Size(data,p)));
                Data.Check(obj.Values.Count==28 && obj.Values[21].SequenceEqual(Data.Str(name)),name);
                obj.Change(26,0,1);
                var body=obj.Encode();
                Data.Check(body.Length==ObjectData.Size(data,p),name);
                body.CopyTo(data,p);
            }
        }

        // 19. Opt-in workaround. Only remove the drink gesture and the short
        // treasure barks, never skip the exchange, reward, checks or completion.
        void ShortTheft()
        {
            var a=book.Edit("HOGEX4_00057").Actions;
            Data.Expect(a[6].Encode(),4,Data.Hex("bd8f42c8"),"Carter");
            Data.Check(a[6].Values[0].SequenceEqual(Data.Str("Carter")) &&
                a[6].Values[1].SequenceEqual(Data.Str("DialogDrink")),"Carter");
            a.RemoveAt(6);
            foreach(string num in new[]{"00733","00738","00913","01321","01299","00740","01413",
                "00717","00714","00732","00247","01353","01412","01369","00788","00734","00739",
                "00713","01414","00665","01007","01411"})
            {
                var lines=book.Edit("FILLERP24_"+num).Actions;
                Data.Check(lines.Count==5 &&
                    lines[0].Values[0].SequenceEqual(Data.Str("INFO_KALVERAMX2B_00001682")) &&
                    lines[2].Values[0].SequenceEqual(Data.Str("Player")) &&
                    new[]{"FoundOre00","FoundOre01","FoundOre02"}.Any(s=>lines[2].Values[2].SequenceEqual(Data.Str(s))),
                    "Taschendiebstahl "+num);
                Data.Expect(lines[2].Encode(),4,Data.Hex("532cf041"),num);
                lines.RemoveAt(2);
            }
        }
    }
}
