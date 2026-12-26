using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;

internal static partial class PatcherTests
{
    static readonly string[] Languages={"German","English","French","Italian","Spanish","Russian","Polish","Czech"};
    static readonly string[] Locale={"de","en","fr","it","es","ru","pl","cs"};
    static readonly string[] LanguageNames={"Deutsch","English","Français","Italiano","Español","Русский","Polski","Čeština"};
    static readonly string[] InstallLabel={"Einrichten","Install","Installer","Installa","Instalar","Установить","Zainstaluj","Instalovat"};
    static readonly string[] RatNames={"Friedhof der Kuscheltiere","Pet Cemetery","Cimetière des animaux","Cimitero degli animali",
        "Cementerio de mascotas","Санитар джунглей","Cmentarz dla zwierząt","Hřbitov mazlíčků"};
    static readonly string[] TrainerNames={"Affentrainer","Monkey Trainer","Dressage de singes","Addestratore di scimmie",
        "Entrenador de monos","Дрессировщик обезьян","Treser małp","Cvičitel opic"};

    static string ReadResource(Assembly assembly,string name)
    {
        using(var reader=new StreamReader(assembly.GetManifestResourceStream(name),new UTF8Encoding(false,true)))
            return reader.ReadToEnd();
    }
    static string Slots(string s)
    {
        return String.Join("",Regex.Matches(s,@"\{\d+\}").Cast<Match>().Select(m=>m.Value).OrderBy(x=>x));
    }
    static Dictionary<string,string[]> TestResources(Assembly assembly)
    {
        var strings=new Dictionary<string,string[]>();
        var rows=ReadResource(assembly,"languages.tsv").Replace("\r","").TrimEnd('\n').Split('\n');
        Check(rows[0]=="Key\t"+String.Join("\t",Locale),"Spalten der Sprachtabelle");
        foreach(string row in rows.Skip(1))
        {
            string[] cells=row.Split('\t');
            Check(cells.Length==9 && cells.All(x=>x.Length!=0 && x.Trim()==x && x.IndexOf('\uFFFD')<0),cells[0]);
            string slots=Slots(cells[1]);
            Check(cells.Skip(1).All(x=>Slots(x)==slots),"Platzhalter "+cells[0]);
            foreach(string text in cells.Skip(1))String.Format(CultureInfo.InvariantCulture,text,41,17);
            strings.Add(cells[0],cells.Skip(1).ToArray());
        }
        foreach(Match m in Regex.Matches(ReadResource(assembly,"patcher.xaml"),@"\{DynamicResource Lang\.([\w.]+)\}"))
            Check(strings.ContainsKey(m.Groups[1].Value),"XAML "+m.Value);
        Check(strings.Count(x=>x.Key.StartsWith("N.",StringComparison.Ordinal))==90,"Kapitel und Einträge");
        return strings;
    }
    static string Config(string rootName,string text,string audio)
    {
        return "<"+rootName+"><Engine/><Game><Language SubtitleLanguage=\""+text+"\" VoiceLanguage=\""+
            audio+"\" ForceSubtitles=\"false\"/></Game></"+rootName+">";
    }
    static void CheckLanguage(int i,Dictionary<string,string[]> strings)
    {
        var picker=Get<ListBox>("SetupLanguage");
        Check(picker.SelectedIndex==i && picker.SelectedItems.Count==1 && root.Language.IetfLanguageTag==Locale[i],"Sprache "+Locale[i]);
        Check(Get<TextBlock>("LanguageName").Text==LanguageNames[i],"Aktive Sprache "+Locale[i]);
        Check(AutomationProperties.GetName(picker)==strings["Language"][i],"Sprachwahl "+Locale[i]);
        Check((string)Get<RadioButton>("GraphicsTab").Content==strings["Graphics"][i],"Bild und Laden "+Locale[i]);
        Check(AutomationProperties.GetName(Get<CheckBox>("Counter"))==strings["Counters"][i],"Sprachausgabe "+Locale[i]);
        Check((string)Get<Button>("Browse").ToolTip==strings["BrowseHint"][i],"Hinweis "+Locale[i]);
    }
    static void CheckFlags()
    {
        var picker=Get<ListBox>("SetupLanguage");
        var masthead=Get<Grid>("Masthead");
        var heading=Get<StackPanel>("Heading");
        var caption=Get<StackPanel>("Caption");
        Check(heading.TranslatePoint(new Point(heading.ActualWidth,0),root).X<=caption.TranslatePoint(new Point(),root).X,
              "Getrennte Titelleiste und Sprachwahl");
        for(int i=0;i<Locale.Length;i++)
        {
            var item=(ListBoxItem)picker.Items[i];
            Check(item.Background!=null && item.Background==root.Resources["Flag."+Locale[i]],"Flagge "+Locale[i]);
            Check((string)item.ToolTip==LanguageNames[i] && AutomationProperties.GetName(item)==LanguageNames[i],"Sprachname "+Locale[i]);
            // A visual hit test includes collapsed overlays. Check the title bar itself.
            var center=item.TranslatePoint(new Point(item.ActualWidth/2,item.ActualHeight/2),masthead);
            var hit=VisualTreeHelper.HitTest(masthead,center);
            Check(!Visible("Overlay") && item.ActualWidth>=28 && item.ActualHeight>=28 && item.IsEnabled && item.IsHitTestVisible &&
                hit!=null && picker.ContainerFromElement(hit.VisualHit)==item,"Anklickbare Flagge "+Locale[i]);
        }
    }
    static void TestLanguages(Assembly assembly,object prefs,bool withGame)
    {
        if(withGame)
        {
            Func<string> locate=()=>game;
            win=(Window)Activator.CreateInstance(type,Internal,null,new object[]{prefs,locate},null);
            root=(Grid)win.Content;
            win.ShowInTaskbar=false;
            win.ShowActivated=false;
            new WindowInteropHelper(win).EnsureHandle();
        }
        var strings=TestResources(assembly);
        var picker=Get<ListBox>("SetupLanguage");
        var query=Get<TextBox>("Query");
        var topics=Get<ListBox>("Topics");
        var config=Path.Combine(game,@"data\ini\ConfigDefault.xml");
        string user=Path.Combine(profile,"ConfigUser.xml");
        var files=new Dictionary<string,byte[]>();
        Check(picker.Items.Count==8,"Acht Sprachen");
        Layout(940,688);
        win.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent,win));Pump();
        for(int i=0;i<Languages.Length;i++)
        {
            string name=Languages[i];
            Console.WriteLine("Language {0} ({1})",name,withGame?"local Steam files":"UI only");
            // Deliberately use a different audio language in every case.
            string content=Config("global",name,i==0?"English":"German");
            File.WriteAllText(config,content);
            Call("LoadGame",game);
            CheckLanguage(i,strings);
            if(withGame && i>0)
            {
                Check(Title==strings["Installed"][i],"Sprachwechsel ohne Neuinstallation");
                Check(Extras.All(x=>File.ReadAllBytes(Path.Combine(game,x)).SequenceEqual(files[x])),"Gleiches Paket bei Sprachwechsel");
                Click("RemoveButton");
                Check(Get<TextBlock>("DialogTitle").Text==strings["RemoveBoth"][i],"Rückfrage");
                Check(Get<TextBlock>("DialogMessage").Text.Contains(strings["RemoveWarning"][i]),"Hinweis zum Entfernen");
                Click("Confirm");
            }
            Check((string)Get<Button>("ApplyButton").Content==InstallLabel[i],"Installationsschaltfläche");
            Screen("InstallTab","Browse","ApplyButton","CheckButton","RemoveButton");
            if(withGame)
            {
                Check(Enabled("ApplyButton"),"Installieren möglich");
                Click("ApplyButton");
                Check(Title==strings["Installed"][i] && Enabled("RemoveButton"),"Installation");
                foreach(string file in Extras)
                {
                    var bytes=File.ReadAllBytes(Path.Combine(game,file));
                    if(i==0)files.Add(file,bytes);
                    Check(files[file].SequenceEqual(bytes),"Gleiche Ausgabedatei "+file);
                }
                Click("CheckButton");
                Check(Title==strings["Verified"][i],"Prüfung");
            }
            else
            {
                Check(!Enabled("ApplyButton") && Title==strings["CannotInstall"][i],"Kein Spiel");
                Click("CheckButton");
                Check(Visible("Overlay") && !picker.IsEnabled && Get<TextBlock>("DialogMessage").Text==strings["E.NoExe"][i],"Lokalisierter Fehler");
                Layout(718,410);Fits("Dismiss",718,410);
                Click("Dismiss");
            }
            Screen("GraphicsTab","ResetButton","CancelOptions","SaveOptions");
            Check(Enabled("Limiter")==withGame,"FPS-Limit");
            Choose("WindowMode");
            Screen("NotesTab","CloseNotes","Query","Topics","Article");
            Check(Title==String.Format(strings["Totals"][i],41,17) && topics.Items.Count==9,"Vollständige Liste");
            int[] order={7,1,2,3,4,5,6,8,9};
            for(int j=0;j<topics.Items.Count;j++)
            {
                topics.SelectedIndex=j;Pump();
                Check((string)topics.SelectedItem==strings["N."+order[j]+".title"][i],"Themenfolge "+j);
                Check(Get<StackPanel>("ArticleLines").Children.Count>0 && Get<TextBlock>("TopicLabel").Text==(string)topics.SelectedItem,"Thema "+j);
            }
            query.Text=RatNames[i];
            Check(topics.Items.Count==1 && (string)topics.SelectedItem==strings["N.7.title"][i],"Ratten-Erfolg");
            query.Text=TrainerNames[i];
            Check(topics.Items.Count==1 && Get<StackPanel>("ArticleLines").Children.Count==2,"Affentrainer");
            query.Clear();
            Choose("GraphicsTab");
            Check(On("WindowMode") && Enabled("SaveOptions"),"Ungespeicherte Einstellungen");
            Click("CancelOptions");
            Check(!File.Exists(user) && File.ReadAllText(config)==content,"Spieldateien nur gelesen");
            int other=(i+1)%Languages.Length;
            string personal=Config("options",Languages[other].ToUpperInvariant(),name);
            File.WriteAllText(user,personal,Encoding.Unicode);
            byte[] before=File.ReadAllBytes(user);
            Call("LoadGame",game);
            CheckLanguage(other,strings);
            Check(File.ReadAllBytes(user).SequenceEqual(before),"Persönliche Sprache nur gelesen");
            File.Delete(user);
        }
        if(withGame)
        {
            Click("RemoveButton");Click("Confirm");
            Check(Extras.All(x=>!File.Exists(Path.Combine(game,x))),"Entfernen");
        }
        File.WriteAllText(config,Config("global","Polish","English"));
        foreach(string invalid in new[]{"<options>",Config("options","Unknown","German"),
            "<!DOCTYPE options [<!ENTITY lang 'French'>]><options><Game><Language SubtitleLanguage='&lang;'/></Game></options>"})
        {
            File.WriteAllText(user,invalid);
            Call("LoadGame",game);CheckLanguage(6,strings);
            Check(File.ReadAllText(user)==invalid,"Ungültige Einstellungen unverändert");
        }
        File.Delete(user);
        File.WriteAllText(config,Config("global","Unknown","Russian"));
        Thread.CurrentThread.CurrentUICulture=CultureInfo.GetCultureInfo("ja-JP");
        Call("LoadGame",game);CheckLanguage(1,strings);
        Thread.CurrentThread.CurrentUICulture=CultureInfo.GetCultureInfo("de-DE");
        File.Delete(config);
        Call("LoadGame",game);CheckLanguage(0,strings);
        foreach(int width in new[]{718,940})
        {
            Layout(width,width==718?410:688);
            CheckFlags();
            for(int i=1;i<=Locale.Length;i++)
            {
                var item=(ListBoxItem)picker.Items[i%Locale.Length];
                item.IsSelected=true;Pump();
                CheckLanguage(i%Locale.Length,strings);
                Check(AutomationProperties.GetHelpText(item)==strings["LanguageTip"][i%Locale.Length],"Hinweis zur Sprachwahl");
            }
            picker.SelectedIndex=-1;Pump();CheckLanguage(0,strings);
        }
        Choose("Sneak");
        Choose("GraphicsTab");Choose("WindowMode");
        picker.SelectedIndex=5;Pump();CheckLanguage(5,strings);
        Check(On("WindowMode") && Enabled("SaveOptions") && Title==strings["Dirty"][5],"Wechsel ohne Verlust der Auswahl");
        Choose("NotesTab");topics.SelectedIndex=3;Pump();
        picker.SelectedIndex=2;Pump();CheckLanguage(2,strings);
        Check(topics.SelectedIndex==3 && (string)topics.SelectedItem==strings["N.3.title"][2],"Kapitel bleibt ausgewählt");
        query.Text="Patty";picker.SelectedIndex=4;Pump();
        Check(query.Text=="Patty" && topics.Items.Count==2,"Suche bleibt erhalten");
        query.Clear();
        Choose("GraphicsTab");Click("CancelOptions");
        Check(On("Sneak"),"Spieloption bleibt ausgewählt");
        File.WriteAllText(config,Config("global","German","German"));
        Call("LoadGame",game);CheckLanguage(4,strings);
        Check(!File.Exists(user),"Keine persönliche Konfiguration angelegt");
        var foreign=Path.Combine(profile,"R2CP-Einstellungen.xml");
        const string unsupported="<R2CP v='99'/>";
        File.WriteAllText(foreign,unsupported);
        Choose("GraphicsTab");
        Check(Visible("Overlay") && Get<TextBlock>("DialogMessage").Text==strings["E.Backup"][4],"Unbekannte Sicherung");
        Click("Dismiss");picker.SelectedIndex=7;Pump();
        Check(Title==strings["BadSettings"][7] && Get<TextBlock>("StateNote").Text==strings["E.Backup"][7],"Fehler nach Sprachwechsel");
        Check(File.ReadAllText(foreign)==unsupported,"Sicherung bleibt unberührt");
        File.Delete(foreign);
        win.Close();
    }
}
