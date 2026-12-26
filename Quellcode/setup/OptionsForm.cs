using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace CommunityPatch
{
    internal sealed class OptionsForm : Form
    {
        readonly Preferences prefs;
        readonly string gameFolder;
        const string NeedLimiter="Für das 60-FPS-Limit im Hauptfenster „Erfolgsfortschritt“ auswählen und auf „Einrichten“ klicken.";
        readonly CheckBox cache,window,rate,limit;
        readonly int hz;
        static readonly Color Ink=Color.FromArgb(21,46,54),Teal=Color.FromArgb(6,101,96),
            Muted=Color.FromArgb(70,91,97),Soft=Color.FromArgb(224,231,228);

        [DllImport("gdi32.dll")]
        static extern int GetDeviceCaps(IntPtr device,int index);
        static int DisplayRate()
        {
            using(var g=Graphics.FromHwnd(IntPtr.Zero))
            {
                IntPtr dc=g.GetHdc();
                try {return GetDeviceCaps(dc,116);}
                finally {g.ReleaseHdc(dc);}
            }
        }
        void Note(string s,int y,int h,int indent)
        {
            Controls.Add(new Label{Text=s,Bounds=new Rectangle(indent,y,565-indent,h),
                ForeColor=Muted,UseMnemonic=false});
        }
        CheckBox Option(int y,string title,string hint,bool selected)
        {
            var c=new CheckBox{Bounds=new Rectangle(28,y,535,29),Font=new Font("Segoe UI",10.5f,FontStyle.Bold),
                Text=title,Checked=selected,Cursor=Cursors.Hand};
            Controls.Add(c);Note(hint,y+32,47,49);
            return c;
        }
        void ButtonAt(int x,int width,string label,Color bg,Color fg,EventHandler click)
        {
            var b=new Button{Bounds=new Rectangle(x,494,width,37),Text=label,FlatStyle=FlatStyle.Flat,
                Font=new Font("Segoe UI",10,FontStyle.Bold),BackColor=bg,ForeColor=fg,Cursor=Cursors.Hand};
            b.FlatAppearance.BorderSize=0;
            b.Click+=click;Controls.Add(b);
        }
        internal OptionsForm(Preferences settings,string folder)
        {
            prefs=settings;
            gameFolder=folder;
            int flags=prefs.Active;
            hz=DisplayRate();
            Font=new Font("Segoe UI",10);
            ForeColor=Ink; BackColor=Color.FromArgb(246,245,240);
            Text="Bild und Laden · Risen 2";
            StartPosition=FormStartPosition.CenterParent;
            ClientSize=new Size(594,555);
            FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;
            AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
            Controls.Add(new Label{Text="Bild und Laden",Font=new Font("Segoe UI",17,FontStyle.Bold),
                Bounds=new Rectangle(24,18,530,43)});
            Note("Nur bei Problemen ausprobieren. Übernehmen sichert und ändert deine persönlichen Spieleinstellungen. Das Spiel muss geschlossen sein.",67,50,27);
            cache=Option(123,"Speicherbedarf beim Laden senken",
                "Begrenzt den Cache auf höchstens „Mittel“. Texturen können weniger scharf aussehen oder später nachladen.",(flags&Preferences.Cache)!=0);
            window=Option(215,"Bei schwarzem Bild im Fenster starten",
                "Verwendet ein zentriertes Fenster mit bis zu 1280 × 720 Pixeln. Die Auflösung deines Desktops bleibt gleich.",(flags&Preferences.Window)!=0);
            rate=Option(307,"Kameraruckeln mit Controller verringern",
                hz<30 || hz>500 ? "Die Bildwiederholrate des Hauptbildschirms ist unbekannt." :
                "Passt das Limit an die Vollbildfrequenz im Spiel oder die Desktopfrequenz ("+hz+" Hz) an. Externe Limits bleiben aktiv.",(flags&Preferences.Rate)!=0);
            rate.Enabled=(hz>=30 && hz<=500) || rate.Checked;
            bool ready=Engine.HasLimiter(gameFolder);
            limit=Option(397,"Bildrate auf höchstens 60 Bilder pro Sekunde begrenzen",
                ready ? "Das Limit gilt ab dem nächsten Spielstart. Es kann bei blockierten Türschwellen helfen und ersetzt die Controller-Anpassung." :
                NeedLimiter,(flags&Preferences.Limit60)!=0);
            limit.Enabled=ready || limit.Checked;
            rate.CheckedChanged+=delegate{if(rate.Checked)limit.Checked=false;};
            limit.CheckedChanged+=delegate{
                if(limit.Checked)rate.Checked=false;
                else if(!ready)limit.Enabled=false;
            };
            ButtonAt(25,160,"Zurücksetzen",Soft,Ink,delegate {Save(0);});
            ButtonAt(269,127,"Abbrechen",BackColor,Ink,delegate {Close();});
            ButtonAt(403,165,"Übernehmen",Teal,Color.White,delegate{
                Save((cache.Checked?Preferences.Cache:0)|(window.Checked?Preferences.Window:0)|
                    (rate.Checked?Preferences.Rate:0)|(limit.Checked?Preferences.Limit60:0));
            });
        }
        void Save(int selected)
        {
            try {
                if((selected&Preferences.Limit60)!=0 && !Engine.HasLimiter(gameFolder))
                    throw new InvalidOperationException(NeedLimiter+"\nAlternativ das Häkchen beim 60-FPS-Limit entfernen.");
                var area=Screen.PrimaryScreen.WorkingArea;
                prefs.Apply(selected,hz,area.Width,area.Height);
                MessageBox.Show(this,selected==0?"Die zusätzlichen Einstellungen sind zurückgesetzt.":
                    "Die persönlichen Spieleinstellungen sind gespeichert. Du kannst sie hier wieder zurücksetzen.",
                    Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                Close();
            }
            catch(Exception e){MessageBox.Show(this,e.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
    }
}
