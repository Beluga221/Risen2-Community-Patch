using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace CommunityPatch
{
    internal sealed partial class Setup
    {
        sealed class Paragraph
        {
            public bool Bullet;
            public string Body,Label;
        }
        sealed class Chapter
        {
            public string Heading;
            public List<Paragraph> Rows=new List<Paragraph>();
        }
        readonly List<Chapter> chapters=new List<Chapter>();
        readonly List<Chapter> hits=new List<Chapter>();
        ListBox topics;
        TextBox query;
        string search="";
        int corrections,achievements;
        bool notes,enumerating;

        // Only the plain text bundled into this executable is read. No loose
        // text file, external markup, browser or internet access is needed.
        void ReadChapters()
        {
            string[] lines;
            using(var file=new StreamReader(Asset("changes.txt"),Encoding.UTF8,true))
                lines=file.ReadToEnd().Replace("\r","").Split('\n');
            Chapter current=null;
            Paragraph previous=null;
            for(int i=0;i<lines.Length;i++)
            {
                string s=lines[i].Trim();
                if(i+1<lines.Length && lines[i+1].StartsWith("---",StringComparison.Ordinal))
                {
                    current=new Chapter {Heading=s};
                    chapters.Add(current);i++;previous=null;continue;
                }
                if(s.Length==0){previous=null;continue;}
                if(current==null) continue;
                bool bullet=s.StartsWith("- ",StringComparison.Ordinal);
                if(previous==null || bullet)
                {
                    previous=new Paragraph {Bullet=bullet,Body=bullet?s.Substring(2):s};
                    current.Rows.Add(previous);
                }
                else if(previous.Bullet && current.Heading=="Steam-Erfolge" && previous.Label==null)
                {
                    previous.Label=s;
                    achievements+=s.Split('/').Length;
                }
                else previous.Body+=" "+s;
            }
            var steam=chapters.First(c=>c.Heading=="Steam-Erfolge");
            corrections=chapters.TakeWhile(c=>c!=steam).Sum(c=>c.Rows.Count(p=>p.Bullet));
            chapters.Remove(steam);
            chapters.Insert(0,steam);
            // Count the original rows before translating. The German text
            // doubles as a check against stale or missing translated notes.
            foreach(var chapter in chapters)
            {
                chapter.Heading=Catalog.Note(language,chapter.Heading);
                foreach(var line in chapter.Rows)
                {
                    line.Body=Catalog.Note(language,line.Body);
                    if(line.Label!=null)line.Label=Catalog.Note(language,line.Label);
                }
            }
        }
        void SetupNotes()
        {
            query=Find<TextBox>("Query");
            topics=Find<ListBox>("Topics");
            query.TextChanged+=delegate {if(notes)FilterNotes();};
            topics.SelectionChanged+=delegate {if(!enumerating)DisplayTopic();};
            Btn("CloseNotes").Click+=delegate {Find<RadioButton>("InstallTab").IsChecked=true;};
            Btn("ClearQuery").Click+=delegate {query.Clear();query.Focus();};
        }
        void OpenNotes()
        {
            try
            {
                if(chapters.Count==0)ReadChapters();
                FilterNotes();
            }
            catch(Exception e)
            {
                chapters.Clear();corrections=achievements=0;
                Problem(T("ListFailed"),e,true);
            }
        }
        bool Matches(string text)
        {
            return text!=null && text.IndexOf(search,StringComparison.OrdinalIgnoreCase)>=0;
        }
        void FilterNotes()
        {
            search=query.Text.Trim();
            ShowPart("QueryHint",query.Text.Length==0);
            ShowPart("ClearQuery",query.Text.Length!=0);
            int previousIndex=topics.SelectedIndex;
            var active=topics.SelectedItem as string;
            enumerating=true;
            try {
                topics.Items.Clear();
                hits.Clear();
                foreach(var c in chapters)
                {
                    var found=new Chapter {Heading=c.Heading};
                    foreach(var line in c.Rows)
                        if(Matches(c.Heading) || Matches(line.Body) || Matches(line.Label))
                            found.Rows.Add(line);
                    if(found.Rows.Count==0)continue;
                    hits.Add(found);topics.Items.Add(found.Heading);
                }
                if(hits.Count>0)
                {
                    if(active!=null && topics.Items.Contains(active))topics.SelectedItem=active;
                    else if(search.Length==0 && previousIndex>=0 && previousIndex<topics.Items.Count)topics.SelectedIndex=previousIndex;
                    else topics.SelectedIndex=0;
                    topics.ScrollIntoView(topics.SelectedItem);
                }
            }
            finally {enumerating=false;}
            DisplayTopic();
            Status(F("Totals",corrections,achievements),
                T("Spoilers"),"Info","Mark");
        }
        void Highlight(TextBlock output,string content)
        {
            if(search.Length==0){output.Text=content;return;}
            int start=0,index;
            while((index=content.IndexOf(search,start,StringComparison.OrdinalIgnoreCase))>=0)
            {
                if(index>start)output.Inlines.Add(new Run(content.Substring(start,index-start)));
                output.Inlines.Add(new Run(content.Substring(index,search.Length)) {
                    Foreground=(Brush)view.Resources["Ink"],Background=(Brush)view.Resources["Accent"],FontWeight=FontWeights.SemiBold});
                start=index+search.Length;
            }
            if(start<content.Length)output.Inlines.Add(new Run(content.Substring(start)));
        }
        void DisplayTopic()
        {
            var list=Find<StackPanel>("ArticleLines");
            list.Children.Clear();
            Find<ScrollViewer>("Article").ScrollToHome();
            var index=topics.SelectedIndex;
            Text("TopicCount").Text="";
            if(index<0 || index>=hits.Count)
            {
                Text("TopicLabel").Text=T("NoResults");
                list.Children.Add(new TextBlock {Text=T("TryShorter"),
                    Margin=new Thickness(0,14,0,0),TextWrapping=TextWrapping.Wrap,Foreground=(Brush)view.Resources["Hint"]});
                return;
            }
            var current=hits[index];
            Text("TopicLabel").Text=current.Heading;
            int n=current.Rows.Count(p=>p.Bullet);
            if(search.Length>0)Text("TopicCount").Text=F("Hits",current.Rows.Count);
            else if(index==0)Text("TopicCount").Text=F("Achievements",achievements);
            else if(n>0)Text("TopicCount").Text=n==1?T("Entry"):F("Entries",n);
            foreach(var p in current.Rows)
            {
                var row=new DockPanel {Margin=new Thickness(0,12,0,2)};
                if(p.Bullet)
                {
                    var pin=new System.Windows.Shapes.Rectangle {Width=6,Height=6,Margin=new Thickness(2,8,12,0),
                        VerticalAlignment=VerticalAlignment.Top,Fill=(Brush)view.Resources["Accent"],
                        RenderTransform=new RotateTransform(45,3,3)};
                    row.Children.Add(pin);
                }
                var words=new StackPanel();
                if(p.Label!=null)
                {
                    var name=new TextBlock {FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,2)};
                    Highlight(name,p.Label);words.Children.Add(name);
                }
                var body=new TextBlock {TextWrapping=TextWrapping.Wrap,LineHeight=20,
                    Foreground=(Brush)view.Resources[p.Bullet && p.Label==null?"FG":"Hint"]};
                Highlight(body,p.Body);
                words.Children.Add(body);row.Children.Add(words);
                list.Children.Add(row);
            }
        }
    }
}
