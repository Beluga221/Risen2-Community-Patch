using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;

namespace CommunityPatch
{
    // One table embedded in the installer. Language data is plain text,
    // never XAML or a path supplied by a mod or by the game.
    internal static class Catalog
    {
        internal static readonly string[] Names={"Deutsch","English","Français","Italiano","Español","Русский","Polski","Čeština"};
        static readonly string[] GameNames={"German","English","French","Italian","Spanish","Russian","Polish","Czech"};
        internal static readonly string[] Codes={"de","en","fr","it","es","ru","pl","cs"};
        static readonly Dictionary<string,string[]> Rows=new Dictionary<string,string[]>(StringComparer.Ordinal);
        static readonly Dictionary<string,string> Notes=new Dictionary<string,string>(StringComparer.Ordinal);
        static readonly Dictionary<string,string> Errors=new Dictionary<string,string>(StringComparer.Ordinal);

        static Catalog()
        {
            using(var file=typeof(Catalog).Assembly.GetManifestResourceStream("languages.tsv"))
            using(var input=new StreamReader(file,new UTF8Encoding(false,true)))
            {
                if(input.ReadLine()!="Key\t"+String.Join("\t",Codes)) throw new InvalidDataException("languages.tsv");
                string line;
                while((line=input.ReadLine())!=null)
                {
                    var cells=line.Split('\t');
                    if(cells.Length!=Codes.Length+1 || Array.Exists(cells,String.IsNullOrWhiteSpace))
                        throw new InvalidDataException("languages.tsv / "+cells[0]);
                    string key=cells[0];
                    Rows.Add(key,cells);
                    if(key.StartsWith("N.",StringComparison.Ordinal)) Notes.Add(cells[1],key);
                    if(key.StartsWith("E.",StringComparison.Ordinal)) Errors.Add(cells[1],key);
                }
            }
        }
        internal static int Index(string value)
        {
            if(String.IsNullOrWhiteSpace(value))return -1;
            value=value.Trim();
            for(int i=0;i<Codes.Length;i++)
                if(String.Equals(value,GameNames[i],StringComparison.OrdinalIgnoreCase) ||
                   String.Equals(value,Codes[i],StringComparison.OrdinalIgnoreCase))return i;
            return -1;
        }
        internal static int Default
        {
            get {
                int i=Index(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
                return i<0?Index("en"):i;
            }
        }
        internal static string Get(int language,string key)
        {
            return Rows[key][language+1];
        }
        internal static string Note(int language,string source)
        {
            string key;
            if(!Notes.TryGetValue(source,out key))throw new InvalidDataException("changes.txt / "+source);
            return Get(language,key);
        }
        internal static string Error(int language,string message)
        {
            // Keep filenames, paths and Windows messages verbatim. The engine's
            // command-line interface and internal action names stay unchanged.
            if(language==0 || String.IsNullOrEmpty(message))return message;
            var lines=message.Split('\n');
            for(int i=0;i<lines.Length;i++)
            {
                string key;
                if(Errors.TryGetValue(lines[i],out key)) lines[i]=Get(language,key);
            }
            return String.Join("\n",lines);
        }
        internal static void Apply(int language,Grid view)
        {
            view.Language=XmlLanguage.GetLanguage(Codes[language]);
            foreach(var pair in Rows)
                if(!pair.Key.StartsWith("N.",StringComparison.Ordinal) && !pair.Key.StartsWith("E.",StringComparison.Ordinal))
                    view.Resources["Lang."+pair.Key]=pair.Value[language+1];
        }
    }

    internal sealed partial class Setup
    {
        int language=Catalog.Default;
        bool manualLanguage,selectingLanguage;
        ListBox picker;

        string T(string key) {return Catalog.Get(language,key);}
        string F(string key,params object[] values) {return String.Format(CultureInfo.InvariantCulture,T(key),values);}
        void SetupLanguages()
        {
            picker=Find<ListBox>("SetupLanguage");
            for(int i=0;i<Catalog.Names.Length;i++)
            {
                var flag=(System.Windows.Media.DrawingBrush)view.FindResource("Flag."+Catalog.Codes[i]);
                picker.Items.Add(new ListBoxItem {Content=Catalog.Names[i],Background=flag});
            }
            ApplyLanguage(language);
            picker.SelectionChanged+=delegate {
                if(selectingLanguage || closed)return;
                // Ctrl+click can clear a single-selection ListBox. Keep one flag active.
                if(picker.SelectedIndex<0){picker.SelectedIndex=language;return;}
                if(picker.SelectedIndex==language)return;
                manualLanguage=true;
                ApplyLanguage(picker.SelectedIndex);
                if(!started || loading || writing)return;
                if(notes) OpenNotes();
                else if(graphics && preferencesLoaded) PersonalStatus();
                else if(graphics && preferencesError!=null) Problem(T("BadSettings"),preferencesError,false);
                else if(!graphics) Inspect(false,false);
            };
        }
        void ApplyLanguage(int index)
        {
            selectingLanguage=true;
            try {
                language=index;
                picker.SelectedIndex=index;
                Catalog.Apply(index,view);
                Text("VersionText").Text=F("Version",Engine.Release);
                UpdateMaximize();
                chapters.Clear();
                corrections=achievements=0;
            } finally {selectingLanguage=false;}
        }
        void UpdateMaximize()
        {
            bool full=WindowState==WindowState.Maximized;
            var button=Btn("Maximize");
            button.Tag=Symbol(full?"Restore":"Max");
            button.ToolTip=T(full?"Restore":"Maximize");
            AutomationProperties.SetName(button,(string)button.ToolTip);
        }
    }
}
