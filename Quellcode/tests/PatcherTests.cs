using System;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

// Exercises the actual packaged WPF window on a private copy. No keyboard
// or mouse events are sent to the desktop. No real user profile is opened.
internal static partial class PatcherTests
{
    const BindingFlags Internal=BindingFlags.Instance|BindingFlags.NonPublic;
    static readonly string[] Originals={
        @"system\Risen2.exe",@"data\common\templates.pak",@"data\common\templates.p00",
        @"data\common\projects.pak",@"data\common\projects.p00",@"data\compiled\strings.pak",
        @"data\compiled\library.pak",@"data\compiled\library.p00"};
    static readonly string[] Extras={
        @"data\common\templates.p01",@"data\common\projects.p01",@"data\compiled\library.p01",
        @"data\compiled\strings.p00",@"system\version.dll",@"system\version.ini",
        @"system\scripts\Risen2-Erfolgsfortschritt.asi"};
    static Type type;
    static Window win;
    static Grid root;
    static string game,profile;
    static int checks;
    static T Get<T>(string name) where T:class
    {
        T t=root.FindName(name) as T;
        if(t==null)throw new InvalidOperationException(name);
        return t;
    }
    static void Check(bool success,string item)
    {
        if(!success)throw new Exception(item+" · "+Title+" · "+Get<TextBlock>("StateNote").Text);
        checks++;
    }
    static string Title {get {return Get<TextBlock>("StateTitle").Text;}}
    static bool Visible(string name){return Get<UIElement>(name).Visibility==Visibility.Visible;}
    static bool Enabled(string name){return Get<UIElement>(name).IsEnabled;}
    static bool On(string name){return Get<ToggleButton>(name).IsChecked==true;}
    static void Pump()
    {
        var clock=Stopwatch.StartNew();
        do {
            var frame=new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>frame.Continue=false));
            Dispatcher.PushFrame(frame);
            if(!Visible("Activity"))return;
            Thread.Sleep(10);
        }while(clock.Elapsed.TotalSeconds<45);
        throw new TimeoutException(Title);
    }
    static void Choose(string name,bool value=true)
    {
        Check(Enabled(name),"Aktiv "+name);
        Get<ToggleButton>(name).IsChecked=value;
        Pump();
    }
    static void Click(string name)
    {
        var b=Get<Button>(name);
        Check(b.IsEnabled && b.Visibility==Visibility.Visible,"Schaltfläche "+name);
        b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,b));
        Pump();
    }
    static void Call(string method,params object[] args)
    {
        type.GetMethod(method,Internal).Invoke(win,args);
        Pump();
    }
    static void Press(Key key)
    {
        var source=HwndSource.FromHwnd(new WindowInteropHelper(win).Handle);
        var e=new KeyEventArgs(Keyboard.PrimaryDevice,source,Environment.TickCount,key);
        e.RoutedEvent=Keyboard.PreviewKeyDownEvent;
        win.RaiseEvent(e);
        Pump();
        Check(e.Handled,"Taste "+key);
    }
    static void Layout(int w,int h)
    {
        var size=new Size(w,h);
        for(int i=0;i<2;++i)
        {
            root.Measure(size);
            root.Arrange(new Rect(size));
            root.UpdateLayout();
            Pump();
        }
        var image=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
        image.Render(root);
    }
    static void Fits(string name,int width,int height)
    {
        var element=Get<FrameworkElement>(name);
        var p=element.TranslatePoint(new Point(),root);
        Check(element.ActualWidth>0 && element.ActualHeight>0 && p.X>=0 && p.Y>=0 &&
            p.X+element.ActualWidth<=width+1 && p.Y+element.ActualHeight<=height+1,"Fenstergrenzen "+name);
    }
    static void Screen(string tab,params string[] controls)
    {
        Choose(tab);
        foreach(var dims in new[]{new[]{940,688},new[]{718,410},new[]{810,620},new[]{1366,735},new[]{1920,1080}})
        {
            int w=dims[0],h=dims[1];
            Layout(w,h);
            foreach(string name in controls)Fits(name,w,h);
            foreach(string name in new[]{"InstallTab","GraphicsTab","NotesTab","SetupLanguage","Mini","Maximize","Quit","StateTitle","StateNote"})
                Fits(name,w,h);
            var menu=Get<StackPanel>("Sections");
            var version=Get<TextBlock>("VersionText");
            Check(menu.TranslatePoint(new Point(menu.ActualWidth,0),root).X<=version.TranslatePoint(new Point(),root).X,
                "Version und Register");
            if(tab!="NotesTab")
            {
                var sc=Get<ScrollViewer>("Body");
                if(w==940)Check(sc.ScrollableHeight==0,"Standardgröße ohne Scrollen / "+tab+" / "+sc.ScrollableHeight);
                if(w==718)
                {
                    sc.ScrollToEnd();root.UpdateLayout();Pump();
                    Check(sc.VerticalOffset>0,"Kleines Fenster scrollbar");
                    sc.ScrollToTop();root.UpdateLayout();Pump();
                }
            }
        }
        Layout(940,688);
    }
    static void TestNotes()
    {
        Screen("NotesTab","CloseNotes","Query","Topics","Article");
        var topics=Get<ListBox>("Topics");
        var query=Get<TextBox>("Query");
        Check(Title=="41 Spielkorrekturen und 17 Steam-Erfolge" && topics.Items.Count==9,"Vollständige Liste");
        for(int i=0;i<9;i++)
        {
            topics.SelectedIndex=i;Pump();
            Check(Get<StackPanel>("ArticleLines").Children.Count>0 && Get<TextBlock>("TopicLabel").Text==(string)topics.SelectedItem,"Thema "+i);
        }
        query.Text="Affentrainer";
        Check(topics.Items.Count==1 && Get<StackPanel>("ArticleLines").Children.Count==2,"Beide Lektionseinträge");
        query.Text="pATty";
        Check(topics.Items.Count==2,"Patty in zwei Themen");
        query.Text="Kuscheltiere";
        Check(topics.Items.Count==1 && (string)topics.SelectedItem=="Steam-Erfolge","Erfolgsname");
        query.Text="keineTreffer7894";
        Check(topics.Items.Count==0 && Get<TextBlock>("TopicLabel").Text=="Keine Treffer","Leere Suche");
        Click("ClearQuery");
        Check(topics.Items.Count==9,"Suche löschen");
        Click("CloseNotes");
    }
    static void TestSetup()
    {
        Layout(940,688);
        win.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent,win));
        Pump();
        Check(Visible("PathHint") && !Enabled("ApplyButton") && !Enabled("CheckButton"),"Keine Installation gefunden");
        Call("LoadGame",profile);
        Check(!Enabled("ApplyButton") && !Enabled("RemoveButton") && Enabled("CheckButton"),"Kein Spielordner");
        Check((string)Get<Button>("CheckButton").Content=="Details","Details bei ungültigem Pfad");
        Click("CheckButton");
        Check(Visible("Overlay") && !Visible("Confirm") && !Enabled("MainPane"),"Fehlerdialog");
        Press(Key.Escape);
        Check(!Visible("Overlay"),"Dialog per Escape geschlossen");
        Call("LoadGame",game);
        Check(Title=="Bereit zur Installation" && Enabled("ApplyButton") && !Enabled("RemoveButton"),"Neuinstallation");
        Check((string)Get<Button>("CheckButton").Content=="Prüfen","Fehler nach Ordnerwechsel behoben");
        Check(Get<TextBox>("FolderPath").Text==game && Get<TextBox>("FolderPath").IsReadOnly,"Spielpfad");
        Screen("InstallTab","Browse","ApplyButton","CheckButton","RemoveButton");
        Check(On("Counter") && On("Fixes") && !On("Sneak") && !On("Theft") && !On("Plants"),"Voreinstellungen");
        Screen("GraphicsTab","SaveOptions","CancelOptions","ResetButton");
        Check(!Enabled("Limiter") && !Enabled("ResetButton") && !Enabled("SaveOptions"),"Abhängigkeiten vor der Installation");
        Choose("WindowMode");
        Check(Enabled("SaveOptions"),"Übernehmen angeboten");
        TestNotes();
        Choose("GraphicsTab");
        Check(On("WindowMode"),"Auswahl über Registerwechsel behalten");
        Click("CancelOptions");
        Check(!File.Exists(Path.Combine(profile,"ConfigUser.xml")),"Abbruch ohne Schreibzugriff");
        Choose("Fixes",false);
        Check(!Enabled("Sneak") && !Enabled("Plants") && !Enabled("Theft"),"Optionale Änderungen inaktiv");
        Choose("Counter",false);
        Check(!Enabled("ApplyButton") && !Enabled("CheckButton") && Title=="Keine Auswahl","Leere Auswahl");
        for(int i=0;i<8;i++)Get<CheckBox>("Fixes").IsChecked=i%2==0;
        Choose("Counter");
        Choose("Fixes");
        Choose("Sneak");Choose("Theft");Choose("Plants");
        Click("ApplyButton");
        Check(Title=="Patch installiert" && Get<TextBlock>("StateNote").Text.Contains("7 von 7"),"Automatische Prüfung");
        foreach(string file in Extras)Check(File.Exists(Path.Combine(game,file)),file);
        Press(Key.F5);
        Check(Title=="Prüfung erfolgreich" && Enabled("RemoveButton"),"Manuelle Prüfung");
        Call("LoadGame",game);
        Check(On("Sneak") && On("Theft") && On("Plants"),"Alle drei Optionen wiedererkannt");
        Choose("Theft",false);
        Check(Title=="Optionen geändert","Geänderte Option");
        Click("ApplyButton");
        Check(Title=="Patch installiert","Änderung übernommen");
        Call("LoadGame",game);
        Check(On("Sneak") && !On("Theft") && On("Plants"),"Gemischte Optionen geladen");
        Choose("GraphicsTab");
        Check(Enabled("Limiter") && !On("WindowMode"),"Limit nach Installation, verworfene Fensterwahl");
        Choose("WindowMode");Choose("Cache");Choose("Limiter");
        if(Enabled("Rate"))
        {
            Choose("Rate");
            Check(!On("Limiter"),"Controller deaktiviert Limit");
            Choose("Limiter");
            Check(!On("Rate"),"Limit deaktiviert Controller");
        }
        Click("SaveOptions");
        var config=Path.Combine(profile,"ConfigUser.xml");
        string backup=Path.Combine(profile,"R2CP-Einstellungen.xml");
        Check(File.Exists(config) && File.Exists(backup) && File.ReadAllText(config).Contains("60.00"),"Einstellungen und Sicherung");
        Choose("InstallTab");Choose("GraphicsTab");
        Check(On("WindowMode") && On("Cache") && On("Limiter"),"Einstellungen erneut geladen");
        Click("ResetButton");Click("Dismiss");
        Check(File.Exists(backup) && On("Cache"),"Zurücksetzen abgebrochen");
        Click("ResetButton");Click("Confirm");
        Check(!On("WindowMode") && !On("Cache") && !On("Limiter") && !File.Exists(backup) && !File.Exists(config),
            "Einstellungen vollständig zurückgenommen");
        Choose("InstallTab");
        Click("RemoveButton");
        Check(Visible("Overlay") && Visible("Confirm") && !Enabled("ApplyButton"),"Bestätigung vor Entfernen");
        Check(Get<Button>("Dismiss").IsDefault && !Get<Button>("Confirm").IsDefault,"Abbrechen als Standard");
        Layout(718,410);
        Fits("Confirm",718,410);Fits("Dismiss",718,410);
        Click("Dismiss");
        foreach(string file in Extras)Check(File.Exists(Path.Combine(game,file)),"Abbrechen "+file);
        Choose("Fixes",false);
        Click("RemoveButton");Click("Confirm");
        Check(Title=="Auswahl entfernt" && !Enabled("RemoveButton"),"Einzelne Komponente entfernt");
        Choose("Fixes");
        Check(Title=="Installation ergänzen","Unvollständige Installation");
        Click("ApplyButton");
        Check(Title=="Patch installiert","Ergänzung");
        var foreign=Path.Combine(game,@"system\version.ini");
        var saved=File.ReadAllBytes(foreign);
        File.WriteAllText(foreign,"fremde Einstellungen");
        Click("CheckButton");
        Check(!Enabled("ApplyButton") && !Enabled("RemoveButton") && Visible("Overlay"),"Überlagerung bei fremder Datei");
        Click("Dismiss");
        Check(!Enabled("ApplyButton") && !Enabled("RemoveButton") && File.ReadAllText(foreign)=="fremde Einstellungen","Fremde Datei unverändert");
        File.WriteAllBytes(foreign,saved);
        Click("CheckButton");
        Click("RemoveButton");Click("Confirm");
        Check(Title=="Auswahl entfernt" && !On("Sneak") && !On("Plants"),"Optionen nach Entfernen aus");
        foreach(string file in Extras)Check(!File.Exists(Path.Combine(game,file)),"Entfernt "+file);
        Choose("GraphicsTab");Choose("Cache");
        win.Close();
        Check(Visible("Overlay") && Get<TextBlock>("DialogTitle").Text.Contains("verwerfen"),"Warnung vor ungespeicherten Einstellungen");
        Click("Dismiss");
        Click("CancelOptions");
        Check(!File.Exists(backup) && !File.Exists(config),"Persönliche Änderungen verworfen");
        win.Close();
    }
    static void CopyGame(string original)
    {
        foreach(string item in Originals)
        {
            string target=Path.Combine(game,item);
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.Copy(Path.Combine(original,item),target,false);
        }
        Directory.CreateDirectory(profile);
    }
    static void Cleanup(string directory)
    {
        foreach(string item in Originals)if(File.Exists(Path.Combine(game,item)))File.Delete(Path.Combine(game,item));
        foreach(string item in Extras)if(File.Exists(Path.Combine(game,item)))File.Delete(Path.Combine(game,item));
        foreach(string item in new[]{"ConfigUser.xml","R2CP-Einstellungen.xml"})
            if(File.Exists(Path.Combine(profile,item)))File.Delete(Path.Combine(profile,item));
        var defaults=Path.Combine(game,@"data\ini\ConfigDefault.xml");
        if(File.Exists(defaults))File.Delete(defaults);
        foreach(string item in new[]{@"system\scripts","system",@"data\common",@"data\compiled",@"data\ini","data",""})
        {
            string path=Path.Combine(game,item);
            if(Directory.Exists(path))Directory.Delete(path,false);
        }
        if(Directory.Exists(profile))Directory.Delete(profile,false);
        Directory.Delete(directory,false);
    }
    [STAThread] static int Main(string[] args)
    {
        if(args.Length!=2){Console.WriteLine("PatcherTests.exe Setup.exe Spielordner|--languages");return 2;}
        bool withGame=args[1]!="--languages";
        Thread.CurrentThread.CurrentUICulture=System.Globalization.CultureInfo.GetCultureInfo("de-DE");
        // Keep room for the staging file even with the legacy 260-character
        // limit in the standalone .NET Framework test runner.
        string parent=AppDomain.CurrentDomain.BaseDirectory;
        if(Path.GetTempPath().Length<parent.Length)parent=Path.GetTempPath();
        var directory=Path.Combine(parent,"Test-"+Guid.NewGuid().ToString("N"));
        string library=directory.Length<=117?
            "Eine lange Bibliotheksbezeichnung mit Leerzeichen und Umlauten äöü – Risen 2":
            "Bibliothek äöü – Risen 2";
        game=Path.Combine(directory,library);
        profile=Path.Combine(directory,"Testprofil");
        Directory.CreateDirectory(directory);
        try
        {
            if(withGame)CopyGame(args[1]);
            else Directory.CreateDirectory(profile);
            Directory.CreateDirectory(Path.Combine(game,@"data\ini"));
            var app=new Application {ShutdownMode=ShutdownMode.OnExplicitShutdown};
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
            var assembly=Assembly.Load(File.ReadAllBytes(args[0]));
            type=assembly.GetType("CommunityPatch.Setup",true);
            var prefs=Activator.CreateInstance(assembly.GetType("CommunityPatch.Preferences",true),Internal,null,new object[]{profile},null);
            Func<string> locate=()=>String.Empty;
            win=(Window)Activator.CreateInstance(type,Internal,null,new object[]{prefs,locate},null);
            root=(Grid)win.Content;
            win.ShowInTaskbar=false;
            win.ShowActivated=false;
            new WindowInteropHelper(win).EnsureHandle();
            if(withGame)TestSetup();
            TestLanguages(assembly,prefs,withGame);
            app.Shutdown();
            Console.WriteLine("PASS {0} checks for the packaged installer",checks);
            return 0;
        }
        catch(Exception e){Console.WriteLine(e);return 1;}
        finally {Cleanup(directory);}
    }
}
