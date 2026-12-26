using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace CommunityPatch
{
    internal sealed partial class Setup
    {
        const string NeedLimiter="Installiere zuerst „Erfolgsfortschritt“ unter „Installation“.";
        CheckBox cache,window,rate,limit;
        int hz,savedFlags;
        bool limiterInstalled,preferencesLoaded;
        [DllImport("gdi32.dll")]
        static extern int GetDeviceCaps(IntPtr device,int index);
        static int DisplayRate()
        {
            using(var g=System.Drawing.Graphics.FromHwnd(IntPtr.Zero))
            {
                IntPtr dc=g.GetHdc();
                try {return GetDeviceCaps(dc,116);}
                finally {g.ReleaseHdc(dc);}
            }
        }
        void SetupPreferences()
        {
            cache=Option("Cache");window=Option("WindowMode");
            rate=Option("Rate");limit=Option("Limiter");
            foreach(var c in new[]{cache,window,rate,limit})
            {
                c.Checked+=PersonalSelection;
                c.Unchecked+=PersonalSelection;
            }
            Btn("CancelOptions").Click+=delegate {CancelGraphics();};
            Btn("SaveOptions").Click+=delegate {Save(PersonalFlags);};
            Btn("ResetButton").Click+=delegate {
                Dialog("Einstellungen zurücksetzen?",
                    "Das Setup stellt die gesicherten Werte für „Bild & Laden“ wieder her. Deine übrigen Spieleinstellungen bleiben erhalten.",
                    "Zurücksetzen","Reset",delegate {Save(0);});
            };
        }
        int PersonalFlags
        {
            get {
                return (On(cache)?Preferences.Cache:0)|(On(window)?Preferences.Window:0)|
                       (On(rate)?Preferences.Rate:0)|(On(limit)?Preferences.Limit60:0);
            }
        }
        bool PreferencesDirty {get {return preferencesLoaded && savedFlags!=PersonalFlags;}}
        void FillPreferences(int flags)
        {
            updating=true;
            try
            {
                cache.IsChecked=(flags&Preferences.Cache)!=0;
                window.IsChecked=(flags&Preferences.Window)!=0;
                rate.IsChecked=(flags&Preferences.Rate)!=0;
                limit.IsChecked=(flags&Preferences.Limit60)!=0;
            }
            finally {updating=false;}
        }
        void PersonalSelection(object sender,RoutedEventArgs e)
        {
            if(updating || !preferencesLoaded || loading || writing)return;
            updating=true;
            try
            {
                if(sender==rate && On(rate)) limit.IsChecked=false;
                if(sender==limit && On(limit)) rate.IsChecked=false;
            }
            finally {updating=false;}
            PersonalStatus();
        }
        void PersonalStatus()
        {
            bool known=hz>=30 && hz<=500;
            rate.IsEnabled=known || On(rate);
            limit.IsEnabled=limiterInstalled || On(limit);
            Text("RateHint").Text=known?
                "Bei ruckelnden Schwenks die Bildrate an die Vollbildfrequenz oder den Desktop ("+hz+" Hz) anpassen.":
                "Die Bildwiederholrate des Bildschirms konnte nicht ermittelt werden.";
            Text("LimitHint").Text=limiterInstalled?
                "Kann bei blockierten Türschwellen helfen. Ein niedrigeres Limit bleibt erhalten.":NeedLimiter;
            Btn("ResetButton").IsEnabled=savedFlags!=0;
            bool available=(!On(rate) || known) && (!On(limit) || limiterInstalled);
            Btn("SaveOptions").IsEnabled=PreferencesDirty && available;
            if(!available)Status("Auswahl prüfen",On(limit)?"Installiere „Erfolgsfortschritt“ oder deaktiviere das Limit.":"Deaktiviere die Controller-Anpassung.","Accent","Alert");
            else if(PreferencesDirty)Status("Auswahl geändert","Die Änderungen sind noch nicht gespeichert.","Accent","Mark");
            else if(savedFlags!=0)Status("Einstellungen gespeichert","Gilt ab dem nächsten Spielstart.");
            else Status("Keine Anpassungen aktiv","Wähle bei Bedarf eine Einstellung aus.","Info","Mark");
        }
        void CancelGraphics()
        {
            if(writing || loading)return;
            if(preferencesLoaded)FillPreferences(savedFlags);
            Find<RadioButton>("InstallTab").IsChecked=true;
        }
        async void SwitchPage(bool personal,bool showNotes=false)
        {
            if(loading || writing || closed || (graphics==personal && notes==showNotes))return;
            ++generation;
            checking=false;
            graphics=personal;
            notes=showNotes;
            ShowPart("Body",!notes);
            ShowPart("NotesPane",notes);
            ShowPart("CloseNotes",notes);
            ShowPart("InstallPane",!personal && !notes);
            ShowPart("GraphicsPane",personal);
            ShowPart("InstallActions",!personal && !notes);
            ShowPart("GraphicsActions",personal);
            Find<ScrollViewer>("Body").ScrollToHome();
            if(notes)
            {
                SetBusy();
                OpenNotes();
                return;
            }
            if(!personal)
            {
                Inspect(false,false);
                return;
            }
            bool keep=PreferencesDirty;
            loading=true;SetBusy();
            Btn("SaveOptions").IsEnabled=Btn("ResetButton").IsEnabled=false;
            Find<StackPanel>("GraphicsPane").IsEnabled=false;
            Status("Einstellungen werden gelesen …","Die gespeicherten Werte werden geprüft.","Info","Mark");
            try
            {
                hz=DisplayRate();
                string folder=path.Text;
                int flags=await Task.Run(()=>prefs.Active);
                limiterInstalled=await Task.Run(()=>Engine.HasLimiter(folder));
                if(closed)return;
                savedFlags=flags;
                if(!keep)FillPreferences(flags);
                preferencesLoaded=true;
                Find<StackPanel>("GraphicsPane").IsEnabled=true;
                PersonalStatus();
            }
            catch(Exception e)
            {
                preferencesLoaded=false;
                Problem("Einstellungen nicht lesbar",e,true);
            }
            finally {loading=false;SetBusy();}
        }
        async void Save(int flags)
        {
            if(!graphics || !preferencesLoaded || loading || writing || closed)return;
            writing=true;SetBusy();
            Status("Einstellungen werden gespeichert …","Bitte warte einen Moment.","Info","Mark");
            string folder=path.Text;
            try
            {
                var area=System.Windows.Forms.Screen.PrimaryScreen.WorkingArea;
                await Task.Run(delegate {
                    if((flags&Preferences.Limit60)!=0 && !Engine.HasLimiter(folder))
                        throw new InvalidOperationException(NeedLimiter+"\nDu kannst das 60-FPS-Limit auch abwählen.");
                    prefs.Apply(flags,hz,area.Width,area.Height);
                });
                savedFlags=flags;
                FillPreferences(flags);
                PersonalStatus();
                if(flags==0)Status("Einstellungen zurückgesetzt","Die gesicherten Werte wurden wiederhergestellt.");
            }
            catch(Exception e){Problem("Speichern fehlgeschlagen",e,true);}
            finally {writing=false;SetBusy();}
        }
    }
}
