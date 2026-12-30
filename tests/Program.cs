using System.Collections.Generic;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using RecallBell;

class Checks {
 static void Check(bool ok,string detail) {if(!ok) throw new Exception(detail);}
 static void Shot(Window w,string file){
    w.UpdateLayout();
    var bmp=new RenderTargetBitmap((int)w.ActualWidth,(int)w.ActualHeight,96,96,PixelFormats.Pbgra32);
    bmp.Render(w);
    var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
    using var stream=File.Create("artifacts/"+file+".png");png.Save(stream);
 }
 static void Click(Button b)=>b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 static void RunPracticeTests(){
    var config=new Settings{Limited=true,StartMinute=9*60,EndMinute=18*60};
    bool At(int minute)=>MainWindow.Active(config,DateTime.Today.AddMinutes(minute));
    Check(!At(539)&&At(540)&&At(1079)&&!At(1080),"day hours");
    config.StartMinute=1320;config.EndMinute=420;
    Check(At(1320)&&At(419)&&!At(420)&&At(0)&&!At(1319),"overnight");
    Check(!MainWindow.TryHours("25:10","00:00",out _,out _)&&!MainWindow.TryHours("12:00","12:00",out _,out _),"hours validation");
    var bank=new Topic{Name="test",Questions=Enumerable.Range(0,100).Select(i=>new Question{Text="Q"+i,Options=["A","B"]}).ToList()};
    var extra=new Topic{Name="dup",Questions=[bank.Questions[0]]};
    var disabled=new Topic{Enabled=false,Questions=[new Question{Text="off",Options=["A","B"]}]};
    var topics=new[]{bank,extra,disabled};
    var p=new Practice();
    var seen=new HashSet<string>();
    for(int i=0;i<100;i++){
       var card=p.Next(topics)!;
       Check(seen.Add(card.Key)&&card.Topic==bank,"first cycle");
       p.MarkShown(card,DateTime.Now);
       if(i!=5)p.Answer(card,i!=0,DateTime.Now);
       if(i==52){p.Save();p=Practice.Load();}
    }
    var now=DateTime.Now;var today=DateOnly.FromDateTime(now);
    var h=p.History[bank.Id];
    Check(h.Sum(today,1).Shown==100&&h.Sum(today,1).Count==99&&h.Sum(today,1).Wrong==1,"skip");
    h.Add(now.AddDays(-6),true);h.Add(now.AddDays(-7),false);h.Add(now.AddDays(-29),false);h.Add(now.AddDays(-30),true);
    Check(h.Sum(today,7).Count==100&&h.Sum(today,30).Count==102,"calendar bounds");
    var retry=p.Next(topics)!;
    Check(p.Items[retry.Key].Mistakes==1,"mistake first");
    p.Answer(retry,false,now);
    string last=retry.Key;
    for(int i=0;i<400;i++){
       var c=p.Next(topics)!;
       Check(c.Key!=last,"no consecutive");last=c.Key;
       p.Answer(c,c.Key!=retry.Key,now);
    }
    Check(p.Items[retry.Key].Mistakes>p.Items.Values.Max(x=>x.Correct),"adaptive");
    Check(p.Next([disabled])==null,"disabled");
    new Practice().Save();
    Console.WriteLine("100 unique + resume + 401 reviews + scheduling + date ranges OK");
 }
 [STAThread] static void Main(){
    Directory.CreateDirectory("artifacts");
    DataStore.TestFolder=Path.GetFullPath("artifacts/profile-"+Guid.NewGuid());
    DataStore.Save(new Settings{ CheckDaily=false, Sounds=false });
    var app=new App();app.InitializeComponent();app.ShutdownMode=ShutdownMode.OnExplicitShutdown;
    var catalog=CatalogLibrary.Data;
    int count=0;
    foreach(var s in catalog.Sets){
      Check(s.Descriptions.Length==8 && s.Descriptions.All(x=>!string.IsNullOrWhiteSpace(x)),s.Id);
      var asm=typeof(App).Assembly;
      using var raw=asm.GetManifestResourceStream("catalog-set."+s.Id+".gz")!;
      using var gz=new System.IO.Compression.GZipStream(raw,System.IO.Compression.CompressionMode.Decompress);
      var rows=System.Text.Json.JsonSerializer.Deserialize<Question[][]>(gz)!;
      Check(rows.Length==8,s.Id);
      foreach(var qs in rows){
        Check(qs.Length==s.Count,s.Id);
        foreach(var q in qs){
            Check(q.Options.Count>=2 && q.Options.Count<=5 && q.CorrectIndex>=0 && q.CorrectIndex<q.Options.Count && q.Options.Distinct().Count()==q.Options.Count,s.Id);
            count++;
        }
      }
      if(s.Id=="flags"||s.Id.StartsWith("vocab-en-"))foreach(var q in rows[0])Check(CatalogLibrary.Picture(q)!=null,s.Id);
    }
    Console.WriteLine($"Embedded questions {count}");
    RunPracticeTests();
    var w=new MainWindow {ShowActivated=false,ShowInTaskbar=false,Left=-8000,WindowStartupLocation=WindowStartupLocation.Manual};
    w.Show();Check(DataStore.Load().Topics.Count==1,"starter");
    foreach(var lang in I18n.Languages){
       w.LanguageBox.SelectedIndex=Array.IndexOf(I18n.Languages,lang);
       w.ThemeBox.SelectedIndex=w.LanguageBox.SelectedIndex%6;
       Check(QuestionParser.Parse(LibraryText.Template).Count==2,lang+" template");
       using(var terms=typeof(App).Assembly.GetManifestResourceStream("Mivu.terms."+lang+".txt"))
           Check(terms!=null && terms.Length>800 && w.TermsButton.Content!=null,"terms "+lang);
       var about=w.CreateAbout();
       about.WindowStartupLocation=WindowStartupLocation.Manual;about.Left=-8000;about.ShowActivated=false;about.Show();
       Check(((StackPanel)about.Content).Children.OfType<TextBlock>().Any(x=>x.Text.Contains(typeof(App).Assembly.GetName().Version!.ToString(3))),"about");
       if(lang=="ru")Shot(about,"about");
       about.Close();
       var c=w.CreateCatalog();c.WindowStartupLocation=WindowStartupLocation.Manual;c.Left=-8000;c.ShowActivated=false;c.ShowInTaskbar=false;c.Show();
       var g=(Grid)c.Content;var filters=((WrapPanel)g.Children[2]).Children.OfType<ComboBox>().ToList();
       var search=(TextBox)((StackPanel)g.Children[1]).Children[1];
       var results=(StackPanel)((ScrollViewer)g.Children[3]).Content;
       Check(results.Children.Count==catalog.Sets.Length,"all");
       search.Text="python"; Check(results.Children.Count==3,"search "+lang);
       filters[1].SelectedIndex=12;Check(results.Children.Count==1,"level");
       filters[1].SelectedIndex=0;
       if(lang=="ru"){
         foreach(var b in results.Children.OfType<Border>().Take(2)) Click(((StackPanel)b.Child).Children.OfType<Button>().Single());
         Check(DataStore.Load().Topics.Select(t=>t.CatalogKey).Distinct().Count()==3,"separate levels");
         search.Text="английский";Check(results.Children.Count==6,"vocab");
         var q=CatalogLibrary.Load("vocab-en-A1",0)[0];
         var pop=new QuestionPopup(new Topic{Name="Английский · A1"},q,false,false){ShowActivated=false};
         pop.Show();Check(pop.PictureHint.Text=="школа","native label before answer");Shot(pop,"word");Click((Button)pop.OptionsPanel.Children[(q.CorrectIndex+1)%4]);
         Check(pop.FeedbackText.Text.Contains(q.Gloss!),"gloss");pop.Close();
       }
       if(lang=="ru"){
          for(int i=0;i<6;i++){
            w.ThemeBox.SelectedIndex=i; Shot(w,"palette"+i);
            Click(w.Prefs);Shot(w,"settings"+i);Click(w.Prefs);
            var view=new QuestionPopup(new Topic{Name="English"},CatalogLibrary.Load("vocab-en-A1",0)[1],false,false){ShowActivated=false};
            view.Show();Shot(view,"popup"+i);view.Close();
          }
          w.ThemeBox.SelectedIndex=0;
       }
       if(lang=="ru"){

          w.LoginBox.IsChecked=true; w.LoginBox.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
          Check(File.Exists(LoginShortcut.FileName),"startup");
          w.LoginBox.IsChecked=false; w.LoginBox.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
          Check(!File.Exists(LoginShortcut.FileName),"startup off");
          w.FromTime.Text="22:30";w.UntilTime.Text="06:45";w.ActiveBox.IsChecked=true;Click(w.HoursSave);
          var saved=DataStore.Load();
          Check(saved.Limited && saved.StartMinute==1350 && saved.EndMinute==405,"time saved");
          Click(w.Prefs);Shot(w,"prefs18");Click(w.Prefs);
          search.Text="";Shot(c,"catalog18");
          var field=typeof(MainWindow).GetField("practice",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!;
          var stats=(Practice)field.GetValue(w)!;
          var sample=DataStore.Load().Topics;
          var random=new Random(19);
          foreach(var t in sample){
             stats.History[t.Id]=new TopicHistory{Name=t.Name};
             for(int day=0;day<35;day++){
                int answers=random.Next(4,28);
                for(int i=0;i<answers;i++){
                    var time=DateTime.Today.AddDays(-day).AddHours(i%24);
                    stats.History[t.Id].Add(time,null);
                    if(i%11!=0)stats.History[t.Id].Add(time,random.Next(10)<7);
                }
             }
          }
          w.ThemeBox.SelectedIndex=5;
          Click(w.StatsButton);
          Shot(w,"stats18");
          var layout=(DockPanel)w.StatsPane.Child;
          var main=(DockPanel)layout.Children[2];
          var tile=(System.Windows.Controls.Primitives.UniformGrid)main.Children[0];
          Click((Button)tile.Children[2]);
          ((ComboBox)((DockPanel)layout.Children[0]).Children[1]).SelectedIndex=1;
          Shot(w,"month18");
          Click((Button)((DockPanel)layout.Children[0]).Children[0]);
          Check(!w.StatsPane.IsVisible,"back");
          stats.History.Clear();
          Click(w.ShowNowButton);
          var ask=app.Windows.OfType<QuestionPopup>().Single();
          Click((Button)ask.OptionsPanel.Children[0]);
          ask.Close();
          var logs=Practice.Load().History.Values.Select(x=>x.Sum(DateOnly.FromDateTime(DateTime.Today),1)).ToList();
          Check(logs.Sum(x=>x.Shown)==1 && logs.Sum(x=>x.Count)==1,"actual popup persistence");
          Check(w.QuestionsPanel.Children.Count>0,"question preview");
       }
       Shot(w,"main-"+lang);Shot(c,"catalog-"+lang);
       c.Close();Console.WriteLine(lang+" OK");
    }
    void RemoveFirst(bool yes){
        var row=(Grid)((Border)w.TopicsPanel.Children[0]).Child;
        var more=(Button)row.Children[2];
        Click(more);Check(more.ContextMenu!.IsOpen,"menu");
        var action=(MenuItem)more.ContextMenu.Items[0];
        more.ContextMenu.IsOpen=false;
        w.Dispatcher.BeginInvoke(new Action(()=>{
           var dlg=app.Windows.OfType<Window>().Single(x=>x.Owner==w && x.IsVisible);
           dlg.DialogResult=yes;
        }));
        action.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
    }
    var title=w.PreviewTitle.Text;
    var before=DataStore.Load().Topics;
    RemoveFirst(false);Check(DataStore.Load().Topics.Count==before.Count,"cancel");
    RemoveFirst(true);Check(DataStore.Load().Topics.Select(t=>t.Id).SequenceEqual(before.Skip(1).Select(t=>t.Id)) && title==w.PreviewTitle.Text,"target");
    Check(!w.QuestionsPanel.Children.OfType<Button>().Any(),"no bottom delete");
    Console.WriteLine("Topic menu OK");
    w.Close();Check(DataStore.Load().TrayNoticeShown,"notice");
    w.Show();w.Close();Check(DataStore.Load().TrayNoticeShown,"notice remembered");
    Console.WriteLine("OK");app.Shutdown();
 }
}
