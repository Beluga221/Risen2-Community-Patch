using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using CommunityPatch;

internal static class PreferenceTests
{
    static int checks;
    static void Check(bool ok,string label)
    {
        if(!ok) throw new Exception(label);
        checks++;
    }
    static XmlDocument Load(string path)
    {
        var doc=new XmlDocument{XmlResolver=null};
        doc.Load(path);return doc;
    }
    static void Main(string[] args)
    {
        string dir=Path.GetFullPath(args[0]);
        if(Directory.GetFiles(dir).Length!=0) throw new Exception("Test directory must be empty.");
        string config=Path.Combine(dir,Preferences.Config), backup=Path.Combine(dir,Preferences.Backup);
        var prefs=new Preferences(dir);
        var raw=Encoding.UTF8.GetBytes("<options>\r\n<Engine><Cache Preset=\"High\"/><Window FullScreen=\"true\" Right=\"1920\" Bottom=\"1080\" RefreshRate=\"144\"/><Audio Master=\"33\"/></Engine><Game Hint=\"Küche\"/></options>");
        prefs.Apply(0,0,0,0);
        Check(Directory.GetFiles(dir).Length==0,"No action on first visit");
        prefs.Apply(2,0,1920,1040);
        Check(Load(config).SelectSingleNode("//Window/@Right").Value=="1280","First launch in window");
        prefs.Apply(0,0,0,0);
        Check(Directory.GetFiles(dir).Length==0,"Undo first launch");
        foreach(string language in new[]{"German","English","French","Italian","Spanish","Russian","Polish","Czech"})
        {
            string voice=language=="German"?"Polish":"German";
            string node="<Language SubtitleLanguage=\""+language+"\" VoiceLanguage=\""+voice+"\" ForceSubtitles=\"true\" />";
            File.WriteAllText(config,"<options><Engine/><Game>"+node+"</Game></options>",Encoding.Unicode);
            var original=File.ReadAllBytes(config);
            prefs.Apply(Preferences.Window|Preferences.Cache|Preferences.Limit60,60,1920,1080);
            Check(Load(config).SelectSingleNode("/options/Game/Language").OuterXml==node,"Language preserved "+language);
            prefs.Apply(0,0,0,0);
            Check(File.ReadAllBytes(config).SequenceEqual(original) && !File.Exists(backup),"Language restored "+language);
        }
        File.WriteAllBytes(config,raw);
        for(int i=1;i<=11;i++)
        {
            prefs.Apply(i,165,2560,1392);
            Check(prefs.Active==i,"Options loaded");
            var d=Load(config);
            Check(d.SelectSingleNode("//Cache/@Preset").Value==((i&1)!=0?"Medium":"High"),"Cache");
            Check(d.SelectSingleNode("//Window/@FullScreen").Value==((i&2)!=0?"false":"true"),"Window");
            Check(d.SelectSingleNode("//Window/@RefreshRate").Value==((i&2)!=0?"0":"144"),"Refresh");
            var timer=d.SelectSingleNode("//Timer/@MaxFPS");
            Check((i&8)!=0 ? timer.Value=="60.00" : (i&4)==0 ? timer==null : timer.Value==((i&2)!=0?"165.00":"144.00"),"FPS");
            Check(d.SelectSingleNode("//Game/@Hint").Value=="Küche","Game");
            Check(d.SelectSingleNode("//Audio/@Master").Value=="33","Audio");
            var before=File.ReadAllBytes(config);
            prefs.Apply(i,165,2560,1392);
            Check(File.ReadAllBytes(config).SequenceEqual(before),"Idempotent");
        }
        prefs.Apply(0,0,0,0);
        Check(File.ReadAllBytes(config).SequenceEqual(raw) && !File.Exists(backup),"Byte-identical undo");
        try {prefs.Apply(12,165,2560,1392);throw new Exception("Conflicting FPS modes accepted");}
        catch(ArgumentOutOfRangeException) {}
        Check(prefs.Active==0 && File.ReadAllBytes(config).SequenceEqual(raw),"Conflicting FPS modes blocked");
        foreach(string value in new[]{"1","48.00","59.94","60","0","0.001","-1","60.01","144","NaN","Infinity","1,5","bad"})
        {
            string input="<options><Engine><Timer MaxFPS=\""+value+"\"/></Engine></options>";
            File.WriteAllText(config,input);
            prefs.Apply(Preferences.Limit60,0,1920,1080);
            string expected=new[]{"1","48.00","59.94","60"}.Contains(value)?value:"60.00";
            Check(Load(config).SelectSingleNode("//Timer/@MaxFPS").Value==expected,"Safe FPS cap for "+value);
            Check(Load(backup).SelectSingleNode("/R2CP[@v='1' and @flags='8']")!=null,"Limit flag for "+value);
            prefs.Apply(0,0,0,0);
            Check(File.ReadAllText(config)==input && !File.Exists(backup),"Remove cap for "+value);
        }
        File.WriteAllBytes(config,raw);
        prefs.Apply(Preferences.Window|Preferences.Limit60,165,2560,1392);
        // Risen writes explicit closing tags, whitespace and a different attribute order.
        File.WriteAllText(config,"<options><Engine>\n<Cache Preset=\"High\"></Cache>\n"+
            "<Window Right=\"1280\" RefreshRate=\"0\" Left=\"0\" Top=\"0\" FullScreen=\"false\" Center=\"true\" Bottom=\"720\"></Window>\n"+
            "<Audio Master=\"33\"/><Timer MaxFPS=\"60.00\">\r\n\t\t</Timer>\n</Engine><Game Hint=\"Küche\"/></options>");
        prefs.Apply(0,0,0,0);
        Check(File.ReadAllBytes(config).SequenceEqual(raw) && !File.Exists(backup),"Undo game formatting byte for byte");
        prefs.Apply(Preferences.Limit60,0,0,0);
        File.WriteAllText(config,"<options><Engine><Audio Master=\"37\"/><Timer MaxFPS=\"60\">\n  </Timer></Engine></options>");
        prefs.Apply(0,0,0,0);
        Check(Load(config).SelectSingleNode("//Timer")==null,"Remove whitespace-only timer after numeric rewrite");
        Check(Load(config).SelectSingleNode("//Audio/@Master").Value=="37","Keep later audio edit on FPS reset");
        prefs.Apply(Preferences.Limit60,0,0,0);
        File.WriteAllText(config,"<options><Engine><Timer MaxFPS=\"60.00\"><!--new setting--></Timer></Engine></options>");
        prefs.Apply(0,0,0,0);
        Check(Load(config).SelectSingleNode("//Timer/comment()")!=null && Load(config).SelectSingleNode("//Timer/@MaxFPS")==null,
            "Retain new timer content");
        prefs.Apply(Preferences.Limit60,0,0,0);
        File.WriteAllText(config,"<options><Engine><Timer MaxFPS=\"45.50\"/></Engine></options>");
        prefs.Apply(Preferences.Window|Preferences.Limit60,165,2560,1392);
        Check(prefs.Active==10 && Load(config).SelectSingleNode("//Timer/@MaxFPS").Value=="45.50","Keep lower manual cap on reapply");
        prefs.Apply(Preferences.Window,165,2560,1392);
        Check(prefs.Active==2 && Load(config).SelectSingleNode("//Timer/@MaxFPS").Value=="45.50","Disable limit and keep window");
        prefs.Apply(0,0,0,0);
        Check(prefs.Active==0 && Load(config).SelectSingleNode("//Timer/@MaxFPS").Value=="45.50","Preserve lower cap on reset");
        File.WriteAllBytes(config,raw);
        prefs.Apply(7,165,1280,720);
        var edited=Load(config);
        Check(edited.SelectSingleNode("//Window/@Right").Value=="1024","Smaller screen");
        edited.SelectSingleNode("//Audio/@Master").Value="41";
        edited.SelectSingleNode("//Window/@Bottom").Value="666";
        edited.Save(config);
        prefs.Apply(0,0,0,0);
        edited=Load(config);
        Check(edited.SelectSingleNode("//Audio/@Master").Value=="41","Keep audio after change");
        Check(edited.SelectSingleNode("//Window/@Bottom").Value=="666","Keep manual override");
        Check(edited.SelectSingleNode("//Window/@Right").Value=="1920","Undo remaining fields");
        Check(edited.SelectSingleNode("//Timer")==null,"Remove empty timer after edited game configuration");
        File.WriteAllText(config,"<options><Engine><Cache Preset=\"Low\"/></Engine></options>");
        prefs.Apply(1,0,0,0);
        Check(Load(config).SelectSingleNode("//Cache/@Preset").Value=="Low","Never raise low cache");
        prefs.Apply(0,0,0,0);
        File.WriteAllBytes(config,raw);
        try {prefs.Apply(4,0,1920,1080);throw new Exception("Bad refresh accepted");}
        catch(IOException) {}
        Check(!File.Exists(backup) && File.ReadAllBytes(config).SequenceEqual(raw),"No unknown rate applied");
        using(var held=File.Open(config,FileMode.Open,FileAccess.Read,FileShare.Read))
        {
            try {prefs.Apply(1,60,1920,1080);throw new Exception("Locked write succeeded");}
            catch(IOException) {}
        }
        Check(!File.Exists(backup) && File.ReadAllBytes(config).SequenceEqual(raw),"Rollback on lock");
        File.WriteAllText(backup,"<foreign/>");
        try {prefs.Apply(1,60,1920,1080);throw new Exception("Unknown backup replaced");}
        catch(InvalidDataException) {}
        Check(File.ReadAllText(backup)=="<foreign/>","Foreign backup preserved");
        File.Delete(backup);
        const string broken="<options><Game></options>";
        File.WriteAllText(config,broken);
        try {prefs.Apply(1,60,1920,1080);throw new Exception("Invalid XML replaced");}
        catch(XmlException) {}
        Check(!File.Exists(backup) && File.ReadAllText(config)==broken,"Broken config preserved");
        File.Delete(config);
        Console.WriteLine("PASS {0} checks for user preferences",checks);
    }
}
