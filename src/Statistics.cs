using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Button=System.Windows.Controls.Button;
using CheckBox=System.Windows.Controls.CheckBox;
using Brush=System.Windows.Media.Brush;
using Color=System.Windows.Media.Color;
using HorizontalAlignment=System.Windows.HorizontalAlignment;
using Orientation=System.Windows.Controls.Orientation;
using Point=System.Windows.Point;
using Path=System.Windows.Shapes.Path;

namespace RecallBell;

public partial class MainWindow
{
    private Action? UpdateReport;
    private static SolidColorBrush SeriesColor(int index)
    {
        string[] colors=ThemeManager.IsDark
            ? ["#AFABFF","#52E1C0","#FFA781","#75C8FF","#FF92CE","#EAD36F","#9BDD80","#D9A0FF","#68DAE5","#FFA6A6"]
            : ["#7047D9","#008369","#C45219","#136DC7","#BF3282","#96700A","#4B8616","#9633B3","#00798B","#CC394A"];
        if(index<colors.Length)return new SolidColorBrush((Color)System.Windows.Media.ColorConverter.ConvertFromString(colors[index]));
        var angle=index*2.399963;
        byte Channel(double shift)=>(byte)((ThemeManager.IsDark?180:103)+65*Math.Sin(angle+shift));
        return new SolidColorBrush(Color.FromRgb(Channel(0),Channel(2.094),Channel(4.189)));
    }
    private static TextBlock Caption(string text,double size=13,Brush? color=null,bool bold=false)=>new(){
        Text=text,FontSize=size,Foreground=color??ThemeManager.Get("Ink"),
        FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,
        VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap
    };
    private static Border PanelBox(UIElement child)=>new(){
        Background=ThemeManager.Get("CardBg"),CornerRadius=new CornerRadius(14),Child=child,
        Padding=new Thickness(16),BorderBrush=ThemeManager.Get("Line"),BorderThickness=new Thickness(1)
    };

    private void CloseStats()
    {
        UpdateReport=null;
        StatsPane.Child=null;
        StatsPane.Visibility=Visibility.Collapsed;
        StatsButton.Focus();
    }
    internal void Stats_Click(object sender,RoutedEventArgs e)
    {
        var muted=ThemeManager.Get("Muted");
        var good=SeriesColor(1);
        var bad=SeriesColor(9);
        string correct=L("Верно|Correct|Aciertos|正确|正解|Richtig|Correctes|Acertos");
        string incorrect=L("Ошибки|Incorrect|Errores|错误|不正解|Falsch|Erreurs|Erros");
        string shown=L("Показано|Shown|Mostradas|已显示|表示数|Gezeigt|Affichées|Exibidas");
        string total=L("Ответы|Answers|Respuestas|回答|回答|Antworten|Réponses|Respostas");
        string[] range={L("Сегодня|Today|Hoy|今天|今日|Heute|Aujourd’hui|Hoje"),L("7 дней|7 days|7 días|7 天|7 日間|7 Tage|7 jours|7 dias"),L("30 дней|30 days|30 días|30 天|30 日間|30 Tage|30 jours|30 dias")};
        int[] periods={1,7,30};
        int index=1;
        var entries=data.Topics.Select(t=>(t.Id,t.Name)).Concat(practice.History
            .Where(x=>!data.Topics.Any(t=>t.Id==x.Key)).Select(x=>(Id:x.Key,Name:x.Value.Name+" · "+L("архив|archive|archivo|归档|履歴|Archiv|archive|arquivo")))).ToList();
        var chosen=entries.Select(x=>x.Id).ToHashSet();
        var layout=new DockPanel{Margin=new Thickness(25,18,25,22)};
        StatsPane.Child=layout;StatsPane.Visibility=Visibility.Visible;
        var header=new DockPanel{Margin=new Thickness(0,0,0,16)};
        DockPanel.SetDock(header,Dock.Top);layout.Children.Add(header);
        var back=new Button{Content="←  Mivu",Margin=new Thickness(0,0,16,0)};
        back.Click+=(_,_)=>CloseStats();header.Children.Add(back);
        var mode=new System.Windows.Controls.ComboBox{ItemsSource=new[]{L("Сравнить темы|Compare topics|Comparar temas|比较主题|テーマ比較|Vergleich|Comparer les thèmes|Comparar temas"),L("Сумма по темам|Combined totals|Totales|合计|合計|Gesamt|Total|Total")},SelectedIndex=data.Topics.Count>5?1:0,Width=185};
        DockPanel.SetDock(mode,Dock.Right);header.Children.Add(mode);
        header.Children.Add(Caption(StatsName,23,null,true));
        var left=new DockPanel();
        var side=PanelBox(left);side.Width=240;side.Margin=new Thickness(0,0,18,0);layout.Children.Add(side);
        var all=new CheckBox{Content=I18n.T("topics"),IsChecked=true,FontSize=16,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,14)};
        DockPanel.SetDock(all,Dock.Top);left.Children.Add(all);
        var list=new StackPanel();
        left.Children.Add(new ScrollViewer{Content=list,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        var main=new DockPanel();layout.Children.Add(main);
        var summaries=new System.Windows.Controls.Primitives.UniformGrid{Rows=1,Columns=3,Margin=new Thickness(0,0,0,14)};
        DockPanel.SetDock(summaries,Dock.Top);main.Children.Add(summaries);
        var detail=new DockPanel();
        main.Children.Add(PanelBox(detail));
        var tools=new WrapPanel{Margin=new Thickness(0,0,0,12)};
        DockPanel.SetDock(tools,Dock.Top);detail.Children.Add(tools);
        var right=new CheckBox{Content="━━  "+correct,IsChecked=true,FontSize=14,Margin=new Thickness(0,0,22,0)};
        var wrong=new CheckBox{Content="┄┄  "+incorrect,IsChecked=true,FontSize=14};
        tools.Children.Add(right);tools.Children.Add(wrong);
        var note=Caption("",12,muted);note.Margin=new Thickness(0,8,0,0);
        DockPanel.SetDock(note,Dock.Bottom);detail.Children.Add(note);
        var chart=new Canvas{Background=ThemeManager.Get("CardBg")};detail.Children.Add(chart);
        var checks=new List<CheckBox>();
        var badges=new List<TextBlock>();

        for(int i=0;i<entries.Count;i++){
            int k=i;
            var box=new CheckBox{IsChecked=true,VerticalAlignment=VerticalAlignment.Center};
            checks.Add(box);
            var row=new DockPanel{Margin=new Thickness(0,5,4,10)};
            var label=Caption(entries[i].Name,13,null,true);
            var count=Caption("",12,muted);
            badges.Add(count);
            var dot=new Ellipse{Width=10,Height=10,Fill=SeriesColor(i),Margin=new Thickness(0,0,8,0)};
            row.Children.Add(box);row.Children.Add(dot);
            var texts=new StackPanel();texts.Children.Add(label);texts.Children.Add(count);
            row.Children.Add(texts);list.Children.Add(row);
            label.Cursor=System.Windows.Input.Cursors.Hand;
            label.MouseLeftButtonUp+=(_,_)=>{chosen.Clear();chosen.Add(entries[k].Id);Refresh();};
            box.Click+=(_,_)=>{if(box.IsChecked==true)chosen.Add(entries[k].Id);else chosen.Remove(entries[k].Id);Refresh();};
        }

        TopicHistory Stats(Guid id)=>practice.History.GetValueOrDefault(id)??new();
        void Refresh()
        {
            var today=DateOnly.FromDateTime(DateTime.Now);
            var active=entries.Where(x=>chosen.Contains(x.Id)).ToList();
            all.IsChecked=chosen.Count==entries.Count?true:chosen.Count==0?false:null;
            for(int i=0;i<entries.Count;i++){
                checks[i].IsChecked=chosen.Contains(entries[i].Id);
                var b=Stats(entries[i].Id).Sum(today,periods[index]);
                badges[i].Text=$"✓ {b.Right}    × {b.Wrong}    ·    {b.Count}/{b.Shown}";
                badges[i].ToolTip=$"{total}  {b.Count}   ·   {shown}  {b.Shown}";
            }
            summaries.Children.Clear();
            for(int j=0;j<3;j++){
                int k=j;
                var sums=active.Select(x=>Stats(x.Id).Sum(today,periods[k])).ToList();
                int yes=sums.Sum(x=>x.Right),no=sums.Sum(x=>x.Wrong),n=yes+no;
                var tile=new StackPanel();
                tile.Children.Add(Caption(range[k],14,k==index?ThemeManager.Get("Accent"):muted,true));
                var numbers=new WrapPanel();
                numbers.Children.Add(Caption(n==0?"—":((double)yes/n).ToString("P0"),24,null,true));

                tile.Children.Add(numbers);
                tile.Children.Add(Caption($"{total}  {n}   ·   {shown}  {sums.Sum(x=>x.Shown)}",11,muted));
                var values=new WrapPanel();
                values.Children.Add(Caption($"✓ {yes}    ",14,good,true));values.Children.Add(Caption($"× {no}",14,bad,true));tile.Children.Add(values);
                var btn=new Button{Content=tile,Margin=new Thickness(4,0,4,0),Padding=new Thickness(12),HorizontalContentAlignment=HorizontalAlignment.Left,
                    Background=ThemeManager.Get(k==index?"SelectedBg":"CardBg"),BorderBrush=ThemeManager.Get(k==index?"Accent":"Line"),ToolTip=total};
                btn.Click+=(_,_)=>{index=k;Refresh();};summaries.Children.Add(btn);
            }
            note.Text=L("Нажмите название для одной темы. Галочки объединяют темы.|Click a name to isolate it. Tick boxes to combine topics.|Pulsa un nombre para aislarlo. Marca varios para comparar.|点击名称单独查看，勾选可组合。|名前で単独表示、チェックで複数選択。|Name anklicken oder mehrere Themen markieren.|Cliquez sur un nom ou cochez plusieurs thèmes.|Clique no nome ou marque vários temas.");
            Draw(today);
        }
        void Draw(DateOnly today)
        {
            chart.Children.Clear();
            double width=chart.ActualWidth-62,height=chart.ActualHeight-56;
            if(width<100||height<50)return;
            int n=index==0?24:periods[index];
            string DateLabel(int j)=>index==0?$"{j:00}:00":today.AddDays(j+1-n).ToString("dd.MM");
            var series=new List<(string name,Brush color,int[] y,int[] z)>();
            for(int i=0;i<entries.Count;i++){
                var item=entries[i];if(!chosen.Contains(item.Id))continue;
                var history=Stats(item.Id);
                var points=Enumerable.Range(0,n).Select(j=>index==0?
                    (history.HourDate==today?history.Hours.GetValueOrDefault(j):null):history.Days.GetValueOrDefault(today.AddDays(j+1-n))).ToArray();
                series.Add((item.Name,SeriesColor(i),points.Select(x=>x?.Right??0).ToArray(),points.Select(x=>x?.Wrong??0).ToArray()));
            }
            if(mode.SelectedIndex==1 && series.Count>0){
                var a=Enumerable.Range(0,n).Select(i=>series.Sum(s=>s.y[i])).ToArray();
                var b=Enumerable.Range(0,n).Select(i=>series.Sum(s=>s.z[i])).ToArray();
                series.Clear();series.Add((total,good,a,b));
            }
            double x(int j)=>38+width*j/(n-1);
            void Place(FrameworkElement el,double l,double t){
                Canvas.SetLeft(el,l);Canvas.SetTop(el,t);chart.Children.Add(el);
            }
            int peak=series.Select(s=>Math.Max(right.IsChecked==true?s.y.Max():0,wrong.IsChecked==true?s.z.Max():0)).DefaultIfEmpty().Max();
            int step=Math.Max(1,(int)Math.Ceiling(peak/4.0));
            double y(int count)=>18+height*(1-count/(4.0*step));
            for(int j=0;j<=4;j++){
                var label=Caption((j*step).ToString(),11,muted);
                Place(label,0,y(j*step)-8);
                Place(new Line{X2=width,Stroke=ThemeManager.Get("Line"),StrokeThickness=1},38,y(j*step));
            }
            int spacing=(int)Math.Ceiling((n-1)/Math.Max(2,Math.Floor(width/65)));
            for(int j=0;j<n;j++)
                if(j==n-1||j%spacing==0&&n-1-j>=spacing*.65)Place(Caption(DateLabel(j),11,muted),x(j)-15,y(0)+12);
            if(peak==0){
                var empty=Caption(L("Нет ответов за этот период|No answers in this period|Sin respuestas en este período|此时段没有回答|この期間の回答なし|Keine Antworten in diesem Zeitraum|Aucune réponse sur cette période|Sem respostas neste período"),15,muted,true);
                empty.TextAlignment=TextAlignment.Center;empty.Width=width;empty.Background=ThemeManager.Get("CardBg");
                Place(empty,38,height*.5);return;
            }
            void Curve(int[] vals,Brush color,bool dashed)
            {
                if(vals.All(v=>v==0))return;
                var f=new PathFigure{StartPoint=new Point(x(0),y(vals[0]))};
                for(int j=1;j<n;j++){
                    double mid=(x(j-1)+x(j))/2;
                    f.Segments.Add(new BezierSegment(new Point(mid,y(vals[j-1])),new Point(mid,y(vals[j])),new Point(x(j),y(vals[j])),true));
                }
                var path=new Path{Data=new PathGeometry(new[]{f}),Stroke=color,StrokeThickness=2.5,StrokeLineJoin=PenLineJoin.Round};
                if(dashed)path.StrokeDashArray=new DoubleCollection{3,2};
                Place(path,0,0);
                for(int j=0;j<n;j++)if(vals[j]>0)
                    Place(new Ellipse{Width=7,Height=7,Fill=dashed?ThemeManager.Get("CardBg"):color,Stroke=color,StrokeThickness=2},x(j)-3.5,y(vals[j])-3.5);
            }
            foreach(var s in series){
                if(right.IsChecked==true)Curve(s.y,s.color,false);
                if(wrong.IsChecked==true)Curve(s.z,mode.SelectedIndex==1?bad:s.color,true);
            }
            double dx=width/(n-1);
            for(int j=0;j<n;j++){
                var zone=new Border{Width=j==0||j==n-1?dx/2:dx,Height=height+14,Background=System.Windows.Media.Brushes.Transparent,
                    ToolTip=DateLabel(j)+"\n"+string.Join("\n",series.Where(s=>s.y[j]+s.z[j]>0).Select(s=>$"{s.name}   ✓ {s.y[j]}   × {s.z[j]}"))};
                ToolTipService.SetInitialShowDelay(zone,80);
                Place(zone,x(j)-(j==0?0:dx/2),10);
            }
        }
        all.Click+=(_,_)=>{chosen.Clear();if(all.IsChecked==true)chosen.UnionWith(entries.Select(x=>x.Id));Refresh();};
        void Toggle(object sender,RoutedEventArgs args){
            if(right.IsChecked!=true&&wrong.IsChecked!=true)(sender==right?wrong:right).IsChecked=true;
            Refresh();
        }
        right.Click+=Toggle;wrong.Click+=Toggle;
        mode.SelectionChanged+=(_,_)=>Refresh();
        chart.SizeChanged+=(_,_)=>Draw(DateOnly.FromDateTime(DateTime.Now));
        UpdateReport=Refresh;Refresh();back.Focus();
    }
}
