using System.Windows;
using System.Windows.Controls;
using Button=System.Windows.Controls.Button;
using Forms=System.Windows.Forms;
namespace RecallBell;

public partial class MainWindow
{
    sealed class TrayRenderer : Forms.ToolStripSystemRenderer
    {
        public static System.Drawing.Color ColorOf(string name){
            var c=((System.Windows.Media.SolidColorBrush)ThemeManager.Get(name)).Color;
            return System.Drawing.Color.FromArgb(c.R,c.G,c.B);
        }
        protected override void OnRenderMenuItemBackground(Forms.ToolStripItemRenderEventArgs e){
            using var brush=new System.Drawing.SolidBrush(ColorOf(e.Item.Selected?"SelectedBg":"CardBg"));
            e.Graphics.FillRectangle(brush,new System.Drawing.Rectangle(System.Drawing.Point.Empty,e.Item.Size));
        }
    }

    private MessageBoxResult Notice(string text,string title,MessageBoxButton buttons=MessageBoxButton.OK,
        MessageBoxImage image=MessageBoxImage.None,MessageBoxResult initial=MessageBoxResult.None)
    {
        var dialog=new Window{Title=title,Width=420,SizeToContent=SizeToContent.Height,Background=ThemeManager.Get("WindowBg"),
            WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterScreen,ShowInTaskbar=false};
        if(IsVisible){dialog.Owner=this;dialog.WindowStartupLocation=WindowStartupLocation.CenterOwner;}
        var body=new StackPanel{Margin=new Thickness(22)};
        body.Children.Add(LabelText(title,19));
        body.Children.Add(new ScrollViewer{Content=LabelText(text),MaxHeight=280,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        var actions=new StackPanel{Orientation=System.Windows.Controls.Orientation.Horizontal,HorizontalAlignment=System.Windows.HorizontalAlignment.Right};
        bool confirm=buttons==MessageBoxButton.YesNo;
        int i=CatalogLibrary.DisplayIndex;
        if(confirm)actions.Children.Add(new Button{Content=new[]{"Нет","No","No","否","いいえ","Nein","Non","Não"}[i],IsCancel=true,IsDefault=true,Margin=new Thickness(0,0,10,0)});
        var ok=new Button{Content=confirm?new[]{"Да","Yes","Sí","是","はい","Ja","Oui","Sim"}[i]:"OK",IsDefault=!confirm,
            Background=ThemeManager.Get("Accent"),Foreground=ThemeManager.Get("AccentText")};
        ok.Click+=(_,_)=>dialog.DialogResult=true;
        actions.Children.Add(ok);body.Children.Add(actions);
        dialog.Content=new Border{Child=body,BorderBrush=ThemeManager.Get("Line"),BorderThickness=new Thickness(1)};
        return dialog.ShowDialog()==true?(confirm?MessageBoxResult.Yes:MessageBoxResult.OK):MessageBoxResult.No;
    }
}
