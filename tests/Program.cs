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
    var w=new MainWindow {ShowActivated=false,ShowInTaskbar=false,Left=-8000,WindowStartupLocation=WindowStartupLocation.Manual};
    w.Show();Check(DataStore.Load().Topics.Count==1,"starter");
    foreach(var lang in I18n.Languages){
       w.LanguageBox.SelectedIndex=Array.IndexOf(I18n.Languages,lang);
       w.ThemeBox.SelectedIndex=w.LanguageBox.SelectedIndex%6;
       Check(QuestionParser.Parse(LibraryText.Template).Count==2,lang+" template");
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
         pop.Show();Shot(pop,"word");Click((Button)pop.OptionsPanel.Children[(q.CorrectIndex+1)%4]);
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
