using System;
using System.IO;
using System.Collections.Generic;

namespace CommunityPatch
{
    internal sealed partial class Rules
    {
        readonly Dialogue book;
        Rules(Dialogue source) {book=source;}
        ObjectData Mark(string name){return book.Original("HOGEC2_00070").Actions[3].Set(0,name);}
        ObjectData Flag(string name,bool present)
        {
            return book.Original("HOGEC2_00070").Tests[present?1:0].Set(0,name);
        }
        ObjectData Give(string from,string to,string item)
        {
            return book.Original("FILLERP24_00505").Actions[3].Set(0,from).Set(1,to).Set(2,Data.Hex(item));
        }
        ObjectData Say(string actor,string line)
        {
            return book.Original("HOGEX4_00233").Actions[0].Set(0,actor).Set(2,line);
        }
        ObjectData Finish(string quest){return book.Original("FILLERP24_00868").Actions[1].Set(0,quest);}
        void Prerequisite(string id,string attribute)
        {
            var requirement=book.Edit(id).Header.Values[12];
            Data.Check(requirement.Length==104 && Data.Int(requirement,0)==1,id);
            Data.Hex(attribute).CopyTo(requirement,40);
        }
        void TeacherAndShop(string lesson,string shop,int condition)
        {
            // Both trainers share one persistent training flag. Inventory restocks only after learning.
            const string token="R2CP_MonkeyTraining";
            var learn=book.Edit(lesson);
            learn.Actions.Insert(1,Mark(token));
            learn.Tests.Add(Flag(token,false));
            // Older saves can have a completed lesson but no patch event.
            // Retain the game's exact skill check for that case. The two
            // branches are mutually exclusive and only refill the shop.
            var trade=book.Edit(shop).Actions;
            var branch=trade[condition];
            var skill=new ObjectData(Data.Cut(branch.Body,12,ObjectData.Size(branch.Body,12)));
            Data.Expect(skill.Encode(),4,Data.Hex("146eeb6c"),"Affentrainer");
            Data.Expect(skill.Values[2],52,Data.Hex("59e0473e4e000000"),"Affentrainer");
            Data.Expect(skill.Values[2],36,BitConverter.GetBytes(1),"Affentrainer");
            branch.If(Flag(token,true));
            trade.Insert(condition+2,When(Flag(token,false),skill));
            trade.Insert(condition+3,trade[condition+1].Copy());
        }
        void Teachers()
        {
            Prerequisite("KALVERAMX2B_00464","6a2c6e3605000000"); // Booze
            Prerequisite("KALVERAMX2B_00438","c3882edc04000000"); // Webster
            var master=book.Edit("PANKRATZX2_01345");
            master.Header.Set(9,book.Original("HOGEC2_00070").Header.Values[9]).Set(14,1);
            master.Actions.Insert(0,Say("player","INFO_PANKRATZX2_00007059"));
            book.Edit("HOGEC2_00070").Tests.RemoveAt(0);
            TeacherAndShop("KALVERAMX2B_00026","GARTMANNE2_00065",2);
            TeacherAndShop("KALVERAMX2B_00025","FILLERP24_00897",1);
        }
        void Quests()
        {
            book.Edit("FILLERP24_00353").Actions.Insert(2,Finish("Sebastiano_Sends2Venturo"));
            book.Edit("KALVERAMX2B_00171").Actions[8].Set(2,Data.Hex("264b3477a2d70f4d859c7dab0746f306"));

            // Osorio's original response pays 150 gold. Close both objectives without duplicating payment.
            var cook=book.Edit("HOGEX4_00076");
            cook.Header.Set(7,"").Set(8,book.Original("HOGEC2_00070").Header.Values[8]);
            cook.Actions.Add(Finish("Osorio_BringMeat"));
            cook.Actions.Add(Finish("Gilles_ReportThompkins"));
            cook.Actions.Add(book.Original("FILLERP24_01368").Actions[6].Set(0,"PC_Hero").Set(1,Data.Hex("e96761e3124f7743867dfd99c0a1bee8")));

            // Keep the original dialogue and quest header. The two unrelated
            // story cutoffs must not hide an already found logbook from Patty.
            var patty=book.Edit("GARTMANNE2_00996");
            Data.Check(patty.Tests.Count==3,"Garcias Logbuch");
            patty.Tests.RemoveRange(1,2);
        }
        void Inventory()
        {
            var osamu=book.Edit("GARTMANNE2_00626").Actions;
            osamu.Insert(7,Say("Osamu","INFO_GARTMANNE2_00001838"));
            osamu.Insert(8,Give("Osamu","PC_Hero","8705f37cd0ce4e4bb282d671f1657589"));

            // Trade the fruit basket only if the player has one. Stop Yuzuki's duplicate delivery.
            const string fruit="3e99b1e4e42dd94a8224080473c95768";
            var slick=book.Edit("FILLERP24_00505");
            var branch=book.Original("GARTMANNE2_00065");
            slick.Actions.Insert(6,branch.Actions[2].If(slick.Tests[0].Copy().Set(1,Data.Hex(fruit))));
            slick.Actions.Insert(7,Give("PC_Hero","Slick",fruit));
            slick.Actions.Insert(8,branch.Actions[4]);
            book.Edit("KALVERAMX2B_00535").Tests.Add(Flag("Slick_Bargain",false));

            var duel=book.Edit("PANKRATZX2_01316").Actions;
            duel.Insert(1,book.Original("FILLERP24_00097").Actions[1].Set(0,"Slayne").Set(1,Items.StandInId));
            duel.Insert(2,Give("Slayne","Grace","f59d28ac3c4d254ca5260a53ed12cdba"));
        }
        void Story()
        {
            foreach(string id in new[]{"HOGEC2_00071","HOGEC2_00072"})
                book.Edit(id).Header.Set(18,0).Set(19,1);
            var severin=book.Add("R2CP_SEVERIN_001","HOGEC2_00069",8205);
            severin.Header.Set(18,2).Set(19,10);
            severin.Actions.Clear();severin.Actions.Add(Mark("Severin_SecretMission"));
            severin.Tests.Clear();severin.Tests.Add(Flag("Severin_SecretMission",false));

            // Only the ghost may join the player in the underworld.
            var ghost=book.Add("R2CP_GHOST_00001","PANKRATZX2_00904",8206);
            ghost.Header.Set(3,"Stahlbart_Ghost");
            book.Edit("PANKRATZX2_00904").Tests.Add(Flag("IOD",false));

            var retry=book.Add("R2CP_RILEY_00001","HOGEX4_00233",8207);
            retry.Header.Set(1,4).Set(6,"").Set(14,1);
            retry.Actions.Insert(0,book.Original("HOGEX4_00229").Actions[0]);
            retry.Actions.Insert(0,book.Original("GARTMANNE2_00836").Actions[0].Set(0,"INFO_HOGEX4_00000818"));
            retry.Tests.Add(book.Original("GARTMANNE2_00996").Tests[0].Set(0,"Largo_Bandana").Set(2,0));
            retry.Tests.Add(Flag("Riley_Boss",true));
        }
        internal const int Sneak = 1, Theft = 2;
        internal static byte[] Library(string root,int options=0)
        {
            var archive=new Archive(Path.Combine(root,@"data\compiled\library.p00"));
            var book=new Dialogue(archive.Read("compiled_infos.bin"));
            var fixes=new Rules(book);
            fixes.Teachers();fixes.Quests();fixes.Inventory();fixes.Story();
            fixes.Extension();
            if((options&Theft)!=0) fixes.ShortTheft();
            var entries = new List<KeyValuePair<string,byte[]>>();
            entries.Add(new KeyValuePair<string,byte[]>("compiled_infos.bin",book.Encode()));
            if((options&Sneak)!=0)
            {
                const string file="compiled_movementspecies.bin";
                var data=archive.Read(file);
                Thresholds(data);
                entries.Add(new KeyValuePair<string,byte[]>(file,data));
            }
            return Archive.Make(entries.ToArray());
        }
    }
}
