using System;
using System.Linq;

namespace CommunityPatch
{
    internal sealed partial class Rules
    {
        void Extension()
        {
            // 01. Use the same Pistols II reward as the equivalent lesson from
            // Egas. Do not touch Webster's lines, cost or the level check.
            var pistol=book.Edit("KALVERAMX2B_00442");
            var levelTwo=book.Original("KALVERAMX2B_00450").Actions[5];
            Data.Expect(pistol.Actions[5].Values[1],52,Data.Hex("3d4a59c129000000"),"Webster");
            Data.Expect(pistol.Tests[0].Values[2],52,Data.Hex("384a59c128000000"),"Pistole II");
            Data.Expect(levelTwo.Values[1],52,Data.Hex("384a59c128000000"),"Egas");
            pistol.Actions[5]=levelTwo;
            // 02. Keep the embargo prerequisite in place.
            book.Edit("KALVERAMX2B_00150").Header.Change(14,0,1);
            // 06. Keep the lead to Corrientes and the separate DLC map handout.
            var map=book.Edit("GARTMANNE2_00461").Actions;
            Data.Check(map[1].Values[2].SequenceEqual(Data.Str("INFO_GARTMANNE2_00001601")),"Valdez");
            map.RemoveAt(1);
            Crow();
            Venturo();
            Cannons();
            // 27. The grog delivery may already be finished while Patty is
            // still working. Test her current NPC routine, not Gilles's quest.
            var kitchen=book.Original("GARTMANNE2_00446").Tests[0]
                .Change(1,"SWC_EGBCave","TAK_Cook");
            book.Edit("HOGEX4_00410").Actions[1].If(kitchen);
        }

        static byte[] NameProperty(string name)
        {
            return Data.Join(new byte[]{1,0},Data.Str(name));
        }
        ObjectData ItemCheck(string who,string id,int amount)
        {
            return book.Original("FILLERP24_00505").Tests[0]
                .Set(0,NameProperty(who)).Set(1,Data.Hex(id)).Set(2,amount);
        }
        ObjectData When(params ObjectData[] test)
        {
            return book.Original("PANKRATZX2_01226").Actions[10].If(test);
        }
        ObjectData EndWhen() { return book.Original("PANKRATZX2_01226").Actions[12]; }
        ObjectData Successful(string quest)
        {
            return book.Original("HOGEX4_00072").Tests[0].Set(0,quest);
        }
        void Crow()
        {
            // 13. One post-titan conversation common to both factions. Transfer
            // the real stacks when still present. Recreate a missing one only
            // after both victories, never if the hero already has it.
            var a=book.Edit("HOGEX4_00324").Actions;
            // The engine uses flat SwitchCase chains of conjunctions. Both
            // cases require victory and absence from the hero's inventory.
            foreach(string item in new[]{"d11869f1cda1984aaebde59cebd0aab9","8e98b8ff6eebbc49a957ce04551e9f1d"})
            {
                var won=Successful("Player_KillCrow");
                var missing=ItemCheck("PC_Hero",item,1).Change(3,0,1);
                a.Add(When(won,missing,ItemCheck("Crow",item,1)));
                a.Add(Give("Crow","PC_Hero",item));
                a.Add(When(won,missing));
                a.Add(book.Original("FILLERP24_00097").Actions[1].Set(1,Data.Hex(item)));
                a.Add(EndWhen());
            }
        }
        void Venturo()
        {
            // 14. A delayed attack may miss the original automatic scene.
            // Also support the report having already been brought to Sebastiano.
            var retry=book.Add("R2CP_BASIL_00001","KALVERAMX2B_00058",8208);
            var info=book.Original("HOGEC2_00070").Header;
            retry.Header.Set(7,"").Set(8,info.Values[8]).Set(9,info.Values[9]);
            retry.Actions.RemoveAt(0); // Start with the hero's "Das war's für Basil."
            retry.Tests.RemoveAt(2);
            retry.Tests.Add(Flag("Venturo_ReadyToGo",false));
            retry.Tests.Add(Flag("Venturo_AttackTempleStarted",false));
            retry.Tests.Add(Flag("Player_OwnsShip",false));
            retry.Tests.Add(book.Original("PANKRATZX2_01057").Tests[0]
                .Change(0,NameProperty("Mara"),NameProperty("Basil")));
            retry.Tests.Add(book.Original("PANKRATZX2_01459").Tests[0]);
            book.Edit("KALVERAMX2B_00058").Tests.Add(Flag("Venturo_ReadyToGo",false));
        }
        void Cannons()
        {
            // 15. Patty should report delivery only after success, not as
            // soon as the commission is open. Do not waive other supplies.
            const string job="Wilson_GetHisCannon";
            var state=book.Edit("PANKRATZX2_00030").Actions;
            state[1].If(Successful(job).Set(2,0));

        }
    }
}
