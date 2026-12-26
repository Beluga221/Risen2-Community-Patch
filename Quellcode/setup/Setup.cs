using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;

[assembly: AssemblyTitle("Risen 2 · Community-Patch")]
[assembly: AssemblyVersion(CommunityPatch.Engine.Release+".0")]
[assembly: AssemblyFileVersion(CommunityPatch.Engine.Release+".0")]
[assembly: AssemblyProduct("Risen 2 Community-Patch")]

namespace CommunityPatch
{
    internal sealed class Setup : Form
    {
        static readonly Color Ink=Color.FromArgb(21,46,54), Light=Color.FromArgb(246,245,240),
            Teal=Color.FromArgb(6,101,96), Muted=Color.FromArgb(70,91,97), Gold=Color.FromArgb(250,204,120);
        readonly TextBox path=new TextBox();
        readonly CheckBox fixes=new CheckBox(),counter=new CheckBox();
        readonly CheckBox stealth=new CheckBox(),theft=new CheckBox(),plants=new CheckBox();
        Label status;
        bool busy;

        static Label TextAt(Control parent,string text,int x,int y,int w,int h,float size,Color color,bool bold=false)
        {
            var label=new Label { Text=text, ForeColor=color, Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),
                Bounds=new Rectangle(x,y,w,h),UseMnemonic=false };
            parent.Controls.Add(label);
            return label;
        }
        Button ButtonAt(string label,int x,int y,int width,Color bg,Color fg,EventHandler click)
        {
            var b=new Button {Text=label,FlatStyle=FlatStyle.Flat,BackColor=bg,ForeColor=fg,Cursor=Cursors.Hand,
                Bounds=new Rectangle(x,y,width,38), Font=new Font("Segoe UI",10,FontStyle.Bold)};
            b.FlatAppearance.BorderSize=0;
            b.Click+=click;Controls.Add(b);return b;
        }
        void Choice(CheckBox c,string label,string hint,int y)
        {
            c.Text=label;c.Checked=true;c.Bounds=new Rectangle(38,y,570,26);
            c.Font=new Font("Segoe UI",11,FontStyle.Bold);c.ForeColor=Ink;c.Cursor=Cursors.Hand;
            Controls.Add(c);
            TextAt(this,hint,56,y+28,520,26,10,Muted);
            c.CheckedChanged+=delegate{if(!busy) {EnableOptions();Inspect();}};
        }
        void Optional(CheckBox c,string label,int y)
        {
            c.Text=label;c.Bounds=new Rectangle(52,y,565,28);
            c.Font=new Font("Segoe UI",10);c.ForeColor=Ink;c.Cursor=Cursors.Hand;
            c.CheckedChanged+=delegate{if(!busy) Inspect();};
            Controls.Add(c);
        }
        void EnableOptions()
        {
            stealth.Enabled=theft.Enabled=plants.Enabled=fixes.Checked && !busy;
        }
        void SelectPath(string folder)
        {
            path.Text=folder;
            busy=true;
            try {
                var options=Engine.GetOptions(folder);
                stealth.Checked=(options&Engine.Sneak)!=0;
                theft.Checked=(options&Engine.Theft)!=0;
                plants.Checked=(options&Engine.Trees)!=0;
            }
            catch(Exception e){Error(e);return;}
            finally {busy=false;}
            Inspect();
        }
        void PreferencesClick(object sender,EventArgs e)
        {
            try {using(var dialog=new OptionsForm(Preferences.Current(),path.Text)) dialog.ShowDialog(this);}
            catch(Exception err){MessageBox.Show(this,err.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
        internal Setup()
        {
            Text="Risen 2 · Community-Patch "+Engine.Release+" (Beta)";
            Font=new Font("Segoe UI",10);
            BackColor=Light; ForeColor=Ink;
            FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
            StartPosition=FormStartPosition.CenterScreen;
            ClientSize=new Size(654,636);
            AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
            var top=new Panel {Bounds=new Rectangle(0,0,654,102),BackColor=Ink};
            Controls.Add(top);
            TextAt(top,"RISEN 2    /    DARK WATERS",32,15,400,24,10,Gold,true);
            TextAt(top,"Community-Patch",29,35,460,60,25,Color.White,true);
            TextAt(top,"v"+Engine.Release+"  Beta",510,49,130,32,12,Gold,true);
            TextAt(this,"Spielordner",32,121,450,27,10,Ink,true);
            path.Bounds=new Rectangle(35,153,462,29);path.Font=new Font("Segoe UI",10.5f);
            path.ReadOnly=true;path.BackColor=Color.White;Controls.Add(path);
            ButtonAt("Auswählen …",510,146,110,Color.FromArgb(224,231,228),Ink,Choose);
            Choice(counter,"Erfolgsfortschritt und automatische Korrekturen","Sichert Zähler und prüft Pistolen und „Affentrainer“. Optionales 60-FPS-Limit.",198);
            Choice(fixes,"Spielkorrekturen","Korrigiert Lernbedingungen, Gegenstände, Questabläufe und Handel.",259);
            TextAt(this,"Optionale Anpassungen im Spiel",36,324,580,26,10,Teal,true);
            Optional(stealth,"Geländeausgleich beim Schleichen an Türschwellen testen",353);
            Optional(theft,"Taschendiebstahl ohne Beuteruf und Carters Trinkanimation",386);
            Optional(plants,"Bäume und Büsche länger in hoher Detailstufe zeigen (mehr Grafiklast)",419);
            var box=new Panel {Bounds=new Rectangle(32,462,590,81),BackColor=Color.FromArgb(227,236,231)};
            Controls.Add(box);
            status=TextAt(box,"Steam-Bibliotheken werden geprüft …",14,11,562,62,10,Teal);
            ButtonAt("Entfernen",30,566,108,Light,Color.FromArgb(147,54,34),delegate{Apply("Entfernen");});
            ButtonAt("Bild && Laden …",151,566,160,Color.FromArgb(224,231,228),Ink,PreferencesClick);
            ButtonAt("Prüfen",327,566,107,Color.FromArgb(224,231,228),Ink,delegate{Apply("Pruefen");});
            ButtonAt("Einrichten",447,566,175,Teal,Color.White,delegate{Apply("Installieren");});
            Shown+=delegate {
                try {SelectPath(Engine.FindGame());}
                catch(Exception e){Error(e);}
            };
            FormClosing+=delegate(object sender,FormClosingEventArgs e){if(busy)e.Cancel=true;};
        }
        void Choose(object sender,EventArgs e)
        {
            using(var picker=new FolderBrowserDialog{Description="Spielordner mit dem Unterordner „system“ auswählen",ShowNewFolderButton=false,SelectedPath=path.Text})
                if(picker.ShowDialog(this)==DialogResult.OK) SelectPath(picker.SelectedPath);
        }
        int Selected {get {return (counter.Checked?Engine.Counter:0)|(fixes.Checked?Engine.Fixes:0);}}
        void Error(Exception err){status.ForeColor=Color.DarkRed;status.Text=err.Message;}
        void Inspect()
        {
            if(Selected==0) {status.Text="Bitte mindestens einen Bestandteil auswählen.";return;}
            if(path.Text.Length==0){status.Text="Risen 2 wurde nicht automatisch gefunden. Bitte den Spielordner auswählen.";return;}
            Apply("Pruefen");
        }
        async void Apply(string mode)
        {
            if(busy)return;
            int selection=Selected;
            int options=(stealth.Checked?Engine.Sneak:0)|(theft.Checked?Engine.Theft:0)|(plants.Checked?Engine.Trees:0);
            string root=path.Text;
            if(selection==0 || root.Length==0){Inspect();return;}
            string scope=selection==Engine.All?"beide Bestandteile":(selection==Engine.Counter?"den Erfolgszähler":"die Spielkorrekturen");
            string note=(selection&Engine.Counter)!=0 ? "\nDamit entfallen auch die Korrekturen für Pistolen und „Affentrainer“ sowie das 60-FPS-Limit." : "";
            if(mode=="Entfernen" && MessageBox.Show(this,"Möchtest du "+scope+" entfernen?"+note+"\nSpielstände und Erfolgsprofil bleiben erhalten.\nEigene Einstellungen kannst du unter „Bild & Laden“ zurücksetzen.",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
            busy=true;
            foreach(Control c in Controls) if(c is Button || c is CheckBox) c.Enabled=false;
            status.ForeColor=Teal;
            status.Text=mode=="Pruefen" ? "Spieldateien werden geprüft …" : "Bitte kurz warten …";
            try {status.Text=await Task.Run(()=>Engine.RunWithOptions(root,mode,selection,options));}
            catch(Exception e) {Error(e);if(mode!="Pruefen") MessageBox.Show(this,e.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
            finally {
                foreach(Control c in Controls) if(c is Button || c is CheckBox) c.Enabled=true;
                busy=false;
                EnableOptions();
            }
        }
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Setup());
        }
    }
}
