using System;
using System.IO;
using System.Reflection;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Xml;

[assembly: AssemblyTitle("Risen 2 · Community-Patch")]
[assembly: AssemblyVersion(CommunityPatch.Engine.Release+".1")]
[assembly: AssemblyFileVersion(CommunityPatch.Engine.Release+".1")]
[assembly: AssemblyProduct("Risen 2 Community-Patch")]
[assembly: AssemblyDescription("Installation und Spieleinstellungen für Risen 2 – Dark Waters")]
[assembly: TargetFramework(".NETFramework,Version=v4.7.2")]

namespace CommunityPatch
{
    internal sealed partial class Setup : Window
    {
        readonly Grid view;
        readonly Preferences prefs;
        readonly Func<string> locate;
        readonly SemaphoreSlim reader=new SemaphoreSlim(1,1);
        readonly TranslateTransform light=new TranslateTransform();
        readonly TextBox path;
        readonly CheckBox counter,fixes,stealth,theft,plants;
        readonly Button apply,check,remove;
        int generation;
        bool loading,writing,checking,updating,complete,closed,graphics,started;
        bool allowClose;
        Action accepted;
        IInputElement lastFocus;

        static Stream Asset(string name)
        {
            var stream=typeof(Setup).Assembly.GetManifestResourceStream(name);
            if(stream==null) throw new InvalidDataException("Im Setup fehlt eine Datei.\n"+name);
            return stream;
        }
        T Find<T>(string name) where T:class
        {
            var item=view.FindName(name) as T;
            if(item==null) throw new InvalidDataException("Unbekanntes Steuerelement.\n"+name);
            return item;
        }
        Button Btn(string name){return Find<Button>(name);}
        CheckBox Option(string name){return Find<CheckBox>(name);}
        TextBlock Text(string name){return Find<TextBlock>(name);}
        void ShowPart(string name,bool visible)
        {
            Find<UIElement>(name).Visibility=visible?Visibility.Visible:Visibility.Collapsed;
        }
        Geometry Symbol(string name){return (Geometry)view.Resources[name];}
        static bool On(ToggleButton c){return c.IsChecked==true;}

        internal Setup(Preferences settings,Func<string> locateGame)
        {
            prefs=settings;
            locate=locateGame;
            using(var file=Asset("patcher.xaml"))
            using(var xml=XmlReader.Create(file,new XmlReaderSettings {DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null}))
                view=(Grid)XamlReader.Load(xml);
            using(var stream=Asset("coast.png"))
            {
                var image=new BitmapImage();
                image.BeginInit();
                image.CacheOption=BitmapCacheOption.OnLoad;
                image.StreamSource=stream;
                image.EndInit();
                image.Freeze();
                Find<Image>("Coast").Source=image;
            }
            Content=view;
            if(Application.Current!=null)Application.Current.Resources[typeof(ToolTip)]=view.Resources[typeof(ToolTip)];
            Title="Risen 2 · Community-Patch "+Engine.Release+" (Beta)";
            SetupLanguages();
            Background=(Brush)view.Resources["Ink"];
            UseLayoutRounding=true;
            WindowStartupLocation=WindowStartupLocation.CenterScreen;
            var area=SystemParameters.WorkArea;
            MinWidth=Math.Min(718,area.Width);
            MinHeight=Math.Min(410,area.Height);
            Width=Math.Min(940,area.Width-12);
            Height=Math.Min(688,area.Height-12);
            WindowChrome.SetWindowChrome(this,new WindowChrome {
                CaptionHeight=32, GlassFrameThickness=new Thickness(0),
                ResizeBorderThickness=new Thickness(5), CornerRadius=new CornerRadius(0), UseAeroCaptionButtons=false
            });
            WindowChrome.SetIsHitTestVisibleInChrome(Find<StackPanel>("Caption"),true);
            WindowChrome.SetIsHitTestVisibleInChrome(Find<Grid>("Overlay"),true);
            Btn("Mini").Click+=delegate {WindowState=WindowState.Minimized;};
            Btn("Maximize").Click+=delegate {ToggleMaximize();};
            Btn("Quit").Click+=delegate {Close();};
            StateChanged+=delegate {UpdateMaximize();};
            Find<Grid>("Masthead").MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e) {
                if(e.Handled || Modal || Find<StackPanel>("Caption").IsMouseOver || e.ButtonState!=MouseButtonState.Pressed)return;
                if(e.ClickCount==2)ToggleMaximize();
                else DragMove();
            };
            view.SizeChanged+=delegate {LayoutFor(view.ActualWidth,view.ActualHeight);};
            LayoutFor(Width,Height);
            path=Find<TextBox>("FolderPath");
            counter=Option("Counter");fixes=Option("Fixes");stealth=Option("Sneak");
            theft=Option("Theft");plants=Option("Plants");
            apply=Btn("ApplyButton");remove=Btn("RemoveButton");check=Btn("CheckButton");
            Find<Border>("ActivityLight").RenderTransform=light;
            Btn("Browse").Click+=delegate {Choose();};
            check.Click+=delegate {Inspect(false,true);};
            apply.Click+=delegate {if(complete) Close(); else Change(false);};
            remove.Click+=delegate {AskToRemove();};
            foreach(var c in new[]{counter,fixes,stealth,theft,plants})
            {
                c.Checked+=SelectionChanged;
                c.Unchecked+=SelectionChanged;
            }
            SetupPreferences();
            SetupNotes();
            Find<RadioButton>("InstallTab").Checked+=delegate {SwitchPage(false);};
            Find<RadioButton>("GraphicsTab").Checked+=delegate {SwitchPage(true);};
            Find<RadioButton>("NotesTab").Checked+=delegate {SwitchPage(false,true);};
            Btn("Dismiss").Click+=delegate {HideDialog(false);};
            Btn("Confirm").Click+=delegate {HideDialog(true);};
            PreviewKeyDown+=KeyPressed;
            Loaded+=delegate {if(!started) Begin();};
            Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs e) {
                if(writing){e.Cancel=true;return;}
                if(allowClose)return;
                if(Modal){e.Cancel=true; HideDialog(false);return;}
                if(PreferencesDirty)
                {
                    e.Cancel=true;
                    Dialog(T("DiscardTitle"),T("DiscardHint"),
                        T("Discard"),"Exit",delegate {allowClose=true;Close();});
                }
            };
            Closed+=delegate {closed=true;++generation;};
        }
        void ToggleMaximize()
        {
            WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
        }
        void LayoutFor(double width,double height)
        {
            bool small=width<850;
            double gap=small?20:32;
            var hero=Find<Grid>("Masthead");
            hero.Height=Math.Round(Math.Min(312,Math.Min(width*0.1792,Math.Max(84,height-516))));
            var art=Find<Image>("Coast");
            art.Width=Math.Min(width,hero.Height*6.28);
            if(art.Width<width && art.OpacityMask==null)
                art.OpacityMask=new LinearGradientBrush(Colors.Transparent,Colors.Black,new Point(0,0),new Point(.21,0));
            else if(art.Width>=width)art.OpacityMask=null;
            Find<StackPanel>("Heading").Margin=new Thickness(Math.Max(gap,(width-1100)/2),6,0,0);
            Text("PatchName").FontSize=small || hero.Height<118?33:41;
            ShowPart("LanguageName",!small);
            Find<Grid>("TabStrip").Margin=new Thickness(gap,0,gap,0);
            Find<Grid>("TabStrip").Height=height<580?44:52;
            double navGap=width<780?12:24;
            Find<RadioButton>("NotesTab").Margin=new Thickness(navGap,0,0,0);
            Find<RadioButton>("GraphicsTab").Margin=new Thickness(navGap,0,0,0);
            ShowPart("VersionText",width>=670);
            var notesGrid=Find<Grid>("NotesPane");
            notesGrid.Margin=new Thickness(gap,16,gap,16);
            notesGrid.ColumnDefinitions[0].Width=new GridLength(small?218:240);
            notesGrid.ColumnDefinitions[1].Width=new GridLength(small?14:22);
            bool low=height<596;
            Find<Grid>("PageArea").Margin=new Thickness(gap,low?8:20,gap,low?8:24);
            Find<Grid>("FooterArea").Margin=new Thickness(gap,height<580?12:18,gap,height<580?12:19);
            foreach(string name in new[]{"RemoveButton","ResetButton"})
                Btn(name).Padding=new Thickness(small?6:11,0,small?6:11,0);
            foreach(string name in new[]{"ApplyButton","SaveOptions","CancelOptions","CheckButton"})
            {
                Btn(name).MinWidth=small?90:name=="ApplyButton" || name=="SaveOptions"?142:108;
                Btn(name).Padding=new Thickness(small?10:16,0,small?10:16,0);
            }
        }
        void KeyPressed(object sender,KeyEventArgs e)
        {
            if(e.Key==Key.Escape)
            {
                if(Modal)HideDialog(false);
                else if(notes && query.Text.Length>0)query.Clear();
                else if(notes)Find<RadioButton>("InstallTab").IsChecked=true;
                else if(graphics && !writing)CancelGraphics();
                else return;
                e.Handled=true;
            }
            else if(!Modal && !writing && !loading && e.Key==Key.Tab &&
                (Keyboard.Modifiers==ModifierKeys.Control || Keyboard.Modifiers==(ModifierKeys.Control|ModifierKeys.Shift)))
            {
                bool back=(Keyboard.Modifiers&ModifierKeys.Shift)!=0;
                string next=graphics?"NotesTab":notes?"InstallTab":"GraphicsTab";
                string previous=graphics?"InstallTab":notes?"GraphicsTab":"NotesTab";
                var tab=Find<RadioButton>(back?previous:next);
                tab.IsChecked=true;tab.Focus();e.Handled=true;
            }
            else if(!Modal && !writing && !loading && Keyboard.Modifiers==ModifierKeys.Control && e.Key==Key.F)
            {
                Find<RadioButton>("NotesTab").IsChecked=true;
                query.Focus();query.SelectAll();e.Handled=true;
            }
            else if(!Modal && !notes && !graphics && !writing && !loading && e.Key==Key.F5)
            {
                Inspect(false,true);e.Handled=true;
            }
        }
        bool Modal { get {return Find<Grid>("Overlay").Visibility==Visibility.Visible;} }
        void Dialog(string title,string message,string label=null,string icon=null,Action proceed=null)
        {
            if(Modal || closed)return;
            accepted=proceed;
            lastFocus=Keyboard.FocusedElement;
            Text("DialogTitle").Text=title;
            Text("DialogMessage").Text=message;
            Btn("Dismiss").Content=proceed==null?T("Close"):T("Cancel");
            Btn("Confirm").Content=label;
            Btn("Confirm").Tag=icon==null?null:Symbol(icon);
            ShowPart("Confirm",proceed!=null);
            Find<Grid>("MainPane").IsEnabled=false;
            Find<Grid>("Masthead").IsEnabled=false;
            ShowPart("Overlay",true);
            Find<ScrollViewer>("DialogBody").ScrollToHome();
            Btn("Dismiss").Focus();
        }
        void HideDialog(bool commit)
        {
            if(!Modal)return;
            var act=accepted;accepted=null;
            ShowPart("Overlay",false);
            Find<Grid>("MainPane").IsEnabled=true;
            Find<Grid>("Masthead").IsEnabled=true;
            if(lastFocus!=null) Keyboard.Focus(lastFocus);
            lastFocus=null;
            if(commit && act!=null) act();
        }
        void Status(string title,string message,string tone="Good",string symbol="Tick")
        {
            var brush=(SolidColorBrush)view.Resources[tone];
            var color=brush.Color;
            Find<Border>("StateCircle").Background=new SolidColorBrush(Color.FromArgb(36,color.R,color.G,color.B));
            Find<Border>("StateRing").BorderBrush=brush;
            var mark=Find<System.Windows.Shapes.Path>("StateMark");
            mark.Stroke=brush;mark.Data=Symbol(symbol);
            Text("StateTitle").Foreground=brush;
            Text("StateTitle").Text=title;
            Text("StateNote").Text=message;
            Find<StackPanel>("StatusBlock").ToolTip=title+"\n"+message;
            AutomationProperties.SetName(Find<StackPanel>("StatusBlock"),title+". "+message);
        }
        void Problem(string title,Exception error,bool open)
        {
            string detail=Catalog.Error(language,error.Message);
            string first=detail.Split('\n')[0].Trim();
            if(first.Length>82) first=first.Substring(0,79).TrimEnd()+"…";
            Status(title,first,"Problem","Alert");
            Find<StackPanel>("StatusBlock").ToolTip=detail;
            if(open) Dialog(title,detail);
        }
        void CheckFailed(Exception error,bool open)
        {
            check.Content=T("Details");
            check.ToolTip=T("DetailsHint");
            Problem(T("CannotInstall"),error,open);
        }
        void SetBusy()
        {
            bool locked=writing || loading;
            picker.IsEnabled=!locked;
            Find<StackPanel>("Sections").IsEnabled=!locked;
            Find<Grid>("PageArea").IsEnabled=!locked;
            Find<StackPanel>("InstallActions").IsEnabled=!locked && !checking;
            Find<StackPanel>("GraphicsActions").IsEnabled=!locked;
            bool busy=locked || checking;
            ShowPart("Activity",busy);
            light.BeginAnimation(TranslateTransform.XProperty,null);
            if(busy && SystemParameters.ClientAreaAnimation)
            {
                var move=new DoubleAnimation(-130,Math.Max(view.ActualWidth,Width),TimeSpan.FromSeconds(1.1))
                    {RepeatBehavior=RepeatBehavior.Forever};
                light.BeginAnimation(TranslateTransform.XProperty,move);
            }
            Btn("Quit").IsEnabled=!writing;
        }
        void Begin()
        {
            started=true;
            LoadGame(null);
        }
        async void LoadGame(string folder)
        {
            if(loading || writing)return;
            int id=++generation;
            loading=true;checking=false;complete=false;
            check.IsEnabled=remove.IsEnabled=apply.IsEnabled=false;
            SetBusy();
            Status(folder==null?T("Finding"):T("ReadingFolder"),
                folder==null?T("Libraries"):T("ReadingOptions"),"Info","Mark");
            try
            {
                if(folder==null)folder=await Task.Run(locate);
                if(id!=generation || closed)return;
                path.Text=folder??"";
                path.ToolTip=String.IsNullOrEmpty(folder)?null:folder;
                ShowPart("PathHint",path.Text.Length==0);
                SetExtras(0);
                if(!manualLanguage)
                {
                    int detected=await Task.Run(()=>prefs.TextLanguage(folder));
                    if(id!=generation || closed)return;
                    // The Windows UI language belongs to the window thread.
                    // A worker can run with a different default culture.
                    if(detected<0)detected=Catalog.Default;
                    if(detected!=language)ApplyLanguage(detected);
                }
                int flags=await Task.Run(()=>Engine.GetOptions(folder));
                if(id!=generation || closed)return;
                SetExtras(flags);
            }
            catch(Exception e)
            {
                if(id==generation && !closed)Problem(T("CannotReadFolder"),e,true);
            }
            finally
            {
                if(id==generation && !closed){loading=false;SetBusy();}
            }
            if(id==generation && !closed)Inspect(false,false);
        }
        void Choose()
        {
            try
            {
                var folder=GameFolderPicker.Select(new WindowInteropHelper(this).Handle,path.Text,T("FolderDialog"),T("SelectFolder"));
                if(!String.IsNullOrEmpty(folder)) LoadGame(folder);
            }
            catch(Exception error){Dialog(T("FolderError"),Catalog.Error(language,error.Message));}
        }
        int Selected {get {return (On(counter)?Engine.Counter:0)|(On(fixes)?Engine.Fixes:0);}}
        int Extras {get {return On(fixes)?(On(stealth)?Engine.Sneak:0)|(On(theft)?Engine.Theft:0)|(On(plants)?Engine.Trees:0):0;}}
        void SetExtras(int flags)
        {
            updating=true;
            try {
                stealth.IsChecked=(flags&Engine.Sneak)!=0;
                theft.IsChecked=(flags&Engine.Theft)!=0;
                plants.IsChecked=(flags&Engine.Trees)!=0;
            } finally {updating=false;}
        }
        void SelectionChanged(object sender,RoutedEventArgs e)
        {
            if(updating || loading || writing || graphics || !started)return;
            Inspect(true,false);
        }
        void ActionLabel(bool done)
        {
            complete=done;
            apply.Content=done?T("Done"):T("Install");
            apply.Tag=Symbol(done?"Tick":"Install");
            apply.ToolTip=done?T("CloseSetup"):T("InstallTip");
        }
        void DisplayReport(Engine.Inspection result,bool explicitCheck,bool removed)
        {
            remove.IsEnabled=result.Present>0;
            apply.IsEnabled=true;
            ActionLabel(result.Pending==0);
            if(result.Pending==0)
            {
                string title=Selected==Engine.All?T("Installed"):T("SelectionInstalled");
                Status(explicitCheck?T("Verified"):title,
                    F("Match",result.Required,result.Required));
            }
            else if(removed && result.Present==0)
                Status(T("Removed"),T("Retained"));
            else if(result.Older)
                Status(T("Update"),T("KeepCount"),"Accent","Mark");
            else if(result.Different)
                Status(T("Changed"),T("ConfirmSelection"),"Accent","Mark");
            else if(result.Present==0)
                Status(T("Ready"),T("Found"));
            else
                Status(T("Partial"),F("Present",result.Present,result.Required),"Info","Mark");
        }
        async void Inspect(bool debounce,bool explicitCheck,bool removed=false)
        {
            if(loading || writing || graphics || notes || closed)return;
            int id=++generation;
            int parts=Selected,extras=Extras;
            string folder=path.Text;
            var extra=Find<Grid>("ExtraOptions");
            extra.IsEnabled=On(fixes);
            extra.ToolTip=On(fixes)?null:T("NeedFixes");
            ToolTipService.SetShowOnDisabled(extra,true);
            check.IsEnabled=folder.Length>0 && parts!=0;
            check.Content=T("Check");
            check.ToolTip=T("CheckHint");
            remove.IsEnabled=apply.IsEnabled=false;
            ActionLabel(false);
            if(!check.IsEnabled)
            {
                checking=false;SetBusy();
                if(folder.Length==0)Status(T("SelectFolder"),T("NotFound"),"Accent","Mark");
                else Status(T("NoSelection"),T("SelectOne"),"Accent","Mark");
                return;
            }
            checking=true;SetBusy();
            Status(T("Checking"),T("Comparing"),"Info","Mark");
            try
            {
                if(debounce) await Task.Delay(150);
                if(id!=generation)return;
                await reader.WaitAsync();
                try
                {
                    if(id!=generation)return;
                    Exception problem=null;
                    bool canRemove=false;
                    var result=await Task.Run(delegate {
                        try {return Engine.Inspect(folder,parts,extras);}
                        catch(Exception e)
                        {
                            problem=e;
                            // If Steam changed the game files, known patch files
                            // may still be removable. This is a read-only check.
                            try {canRemove=Engine.Inspect(folder,parts,extras,true).Present>0;}
                            catch(Exception){canRemove=false;}
                            return null;
                        }
                    });
                    if(id!=generation)return;
                    if(problem==null) DisplayReport(result,explicitCheck,removed);
                    else
                    {
                        remove.IsEnabled=canRemove;
                        CheckFailed(problem,explicitCheck);
                    }
                }
                finally {reader.Release();}
            }
            catch(Exception error)
            {
                if(id!=generation)return;
                CheckFailed(error,explicitCheck);
            }
            finally {if(id==generation){checking=false;SetBusy();}}
        }
        void AskToRemove()
        {
            if(!remove.IsEnabled || checking || writing || loading || graphics)return;
            string title=Selected==Engine.All?T("RemoveBoth"):
                Selected==Engine.Counter?T("RemoveCounters"):T("RemoveFixes");
            string note=(Selected&Engine.Counter)!=0?
                T("RemoveWarning")+"\n\n":"";
            Dialog(title,note+T("Retained")+" "+T("RemoveSettings"),
                T("Remove"),"Trash",delegate {Change(true);});
        }
        async void Change(bool deletion)
        {
            if(writing || checking || loading || graphics || closed || !(deletion?remove:apply).IsEnabled)return;
            string folder=path.Text;
            int parts=Selected,extras=Extras;
            writing=true;SetBusy();
            Status(deletion?T("Removing"):T("Installing"),T("WaitCheck"),"Info","Mark");
            Exception failure=null;
            try
            {
                await Task.Run(()=>Engine.RunWithOptions(folder,deletion?"Entfernen":"Installieren",parts,extras));
                if(deletion && (parts&Engine.Fixes)!=0)SetExtras(0);
            }
            catch(Exception e){failure=e;}
            finally {writing=false;SetBusy();}
            Inspect(false,false,deletion && failure==null);
            if(failure!=null)Dialog(deletion?T("RemoveFailed"):T("InstallFailed"),Catalog.Error(language,failure.Message));
        }
        [STAThread]
        static void Main()
        {
            try {
                var app=new Application();
                app.Run(new Setup(Preferences.Current(),Engine.FindGame));
            }
            catch(Exception error)
            {
                string message="Setup couldn’t start.";
                try {message=Catalog.Get(Catalog.Default,"StartFailed");} catch(TypeInitializationException) {}
                MessageBox.Show(message+"\n\n"+error.GetBaseException().Message,
                    "Risen 2 · Community-Patch",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
        }
    }
}
