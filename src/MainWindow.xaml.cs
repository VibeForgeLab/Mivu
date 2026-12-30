using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Button = System.Windows.Controls.Button;
using TextBox = System.Windows.Controls.TextBox;
using Brushes = System.Windows.Media.Brushes;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;

namespace RecallBell;

public partial class MainWindow : Window
{
    private Settings data = new();
    private readonly DispatcherTimer timer = new();
    private readonly Forms.NotifyIcon tray;
    private Topic? selected;
    private QuestionPopup? popup;
    private bool initialHide;
    private bool exiting;
    private bool ready;


    private static readonly string[] SizeNames = ["small", "medium", "large"];

    public MainWindow()
    {
        InitializeComponent();
        tray = new Forms.NotifyIcon
        {
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!) ?? System.Drawing.SystemIcons.Information,
            Text = "Mivu",
            Visible = DataStore.TestFolder is null,
            ContextMenuStrip = new Forms.ContextMenuStrip()
        };
        tray.ContextMenuStrip.Items.Add("", null, (_, _) => Dispatcher.Invoke(ShowMain));
        tray.ContextMenuStrip.Items.Add("", null, (_, _) => Dispatcher.Invoke(ShowQuestion));
        tray.ContextMenuStrip.Items.Add(new Forms.ToolStripSeparator());
        tray.ContextMenuStrip.Items.Add("", null, (_, _) => Dispatcher.Invoke(Exit));
        tray.DoubleClick += (_, _) => Dispatcher.Invoke(ShowMain);
        try { data = DataStore.Load(); practice=Practice.Load(); }
        catch (Exception ex)
        {
            Notice(ex.Message, "Mivu", MessageBoxButton.OK, MessageBoxImage.Warning);
            tray.Dispose();
            System.Windows.Application.Current.Shutdown();
            return;
        }
        I18n.Language = I18n.Languages.Contains(data.Language) ? data.Language : "ru";
        if (!data.StarterInitialized)
        {
            if (data.Topics.Count == 0)
            {
                var entry = CatalogLibrary.Data.Sets.First(s => s.Id == "capitals");
                int language = CatalogLibrary.DisplayIndex;
                selected = new Topic { Name = entry.Titles[language], Questions = CatalogLibrary.Load(entry.Id, language).Take(5).ToList() };
                data.Topics.Add(selected);
            }
            data.StarterInitialized = true;
            Save();
        }
        if (data.IntervalMinutes is < 1 or > 10080) data.IntervalMinutes = 30;
        if (!I18n.Languages.Contains(data.Language)) data.Language = "ru";
        if (!ThemeManager.Names.Contains(data.Theme)) data.Theme = "light";
        if (!SizeNames.Contains(data.PopupSize)) data.PopupSize = "medium";
        I18n.Language = data.Language;
        ThemeManager.Apply(data.Theme);
        tray.ContextMenuStrip!.Renderer=new TrayRenderer();
        tray.ContextMenuStrip.BackColor=TrayRenderer.ColorOf("CardBg");
        foreach(Forms.ToolStripItem item in tray.ContextMenuStrip.Items)item.ForeColor=TrayRenderer.ColorOf("Ink");
        IntervalBox.Text = data.IntervalMinutes.ToString();
        AutoCloseBox.IsChecked = data.AutoClose;
        SoundsBox.IsChecked = data.Sounds;
        LanguageBox.ItemsSource = I18n.LanguageNames;
        LanguageBox.SelectedIndex = Array.IndexOf(I18n.Languages, data.Language);
        RefreshThemeChoices();
        RefreshSizeChoices();
        RefreshLabels();
        InitPreferences();
        Title=DataStore.LocalCopy?"Mivu 1.8 · Local":"Mivu 1.8";
        tray.Text=Title;
        selected=data.Topics.FirstOrDefault(t=>t.Enabled)??data.Topics.FirstOrDefault();
        timer.Tick += (_, _) => Tick();
        if(Environment.GetCommandLineArgs().Contains("--startup")){
            ShowActivated=false;
            Loaded+=(_,_)=>{ if(!initialHide){initialHide=true;Hide();} };
        }
        if(Environment.GetCommandLineArgs().Contains("--preview"))Title="Mivu · Preview";
        else ResetTimer();
        RefreshTopics();
        Closing += OnClosing;
        InitializeUpdates();
        ready = true;
    }

    private void Save()
    {
        try { DataStore.Save(data); }
        catch (Exception ex) { Notice(I18n.T("saveError", ex.Message), "Mivu", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void ResetTimer()
    {
        timer.Stop();
        nextUtc=DateTime.UtcNow.AddMinutes(data.IntervalMinutes);
        timer.Interval = TimeSpan.FromSeconds(2);
        timer.Start();
    }

    private void RefreshLabels()
    {
        Updates.Content = U(0);
        Daily.Content = U(1);
        PreferenceLabels();
        AboutButton.Content=L("О приложении|About Mivu|Acerca de Mivu|关于 Mivu|Mivu について|Über Mivu|À propos de Mivu|Sobre o Mivu");
        TermsButton.Content=L("Условия использования|Terms of use|Condiciones de uso|使用条款|利用規約|Nutzungsbedingungen|Conditions d’utilisation|Termos de uso");
        TaglineText.Text = I18n.T("tagline");
        ImportButton.Content = I18n.T("import");
        LanguageLabel.Text = I18n.T("language");
        ThemeLabel.Text = I18n.T("theme");
        TopicsTitle.Text = I18n.T("topics");
        SelectedHint.Text = I18n.T("selectedHint");
        RenameButton.Content = I18n.T("rename");
        IntervalTitle.Text = I18n.T("interval");
        MinutesHint.Text = I18n.T("minutes");
        SaveButton.Content = I18n.T("save");
        ShowNowButton.Content = I18n.T("showNow");
        HelpButton.Content = I18n.T("format");
        CatalogButton.Content = LibraryText.T("catalog");
        PrefsTitle.Text=new[]{"Настройки","Settings","Ajustes","设置","設定","Einstellungen","Paramètres","Configurações"}[CatalogLibrary.DisplayIndex];
        Prefs.ToolTip=PrefsTitle.Text;
        Prefs.Content=Glyph(Prefs,"M10 2 L14 2 15 5 17 6 20 5 22 9 20 11 20 13 22 15 20 19 17 18 15 19 14 22 10 22 9 19 7 18 4 19 2 15 4 13 4 11 2 9 4 5 7 6 9 5 Z M15 12 A3 3 0 1 1 9 12 A3 3 0 1 1 15 12");
        CatalogButton.Content=Glyph(CatalogButton,"M12 6 Q7 3 2 5 L2 20 Q7 18 12 21 Q17 18 22 20 L22 5 Q17 3 12 6 L12 21",LibraryText.T("catalog"));
        RenameButton.ToolTip=I18n.T("rename");
        RenameButton.Content=Glyph(RenameButton,"M3 21 L4 16 17 3 Q18 2 19 3 L21 5 Q22 6 21 7 L8 20 Z M15 5 L19 9");
        ImportButton.Content=Glyph(ImportButton,"M4 12 H20 M12 4 V20",I18n.T("import").TrimStart('＋','+',' '));
        ShowNowButton.Content=Glyph(ShowNowButton,"M6 3 L21 12 L6 21 Z",I18n.T("showNow"));
        FormatButton.Content=Glyph(FormatButton,"M22 12 A10 10 0 1 1 2 12 A10 10 0 1 1 22 12 M9 9 A3 3 0 1 1 13 12 Q12 12 12 14 M12 17 V17.3");
        FormatButton.ToolTip = LibraryText.T("guide");
        AutoCloseBox.Content = I18n.T("autoClose");
        SoundsBox.Content = I18n.T("sounds");
        PopupSizeLabel.Text = I18n.T("popupSize");
        tray.ContextMenuStrip!.Items[0].Text = I18n.T("open");
        tray.ContextMenuStrip.Items[1].Text = I18n.T("showNow");
        tray.ContextMenuStrip.Items[3].Text = I18n.T("exit");
    }

    private void TogglePrefs(object sender,RoutedEventArgs e) {
        SettingsPane.Visibility = SettingsPane.IsVisible ? Visibility.Collapsed : Visibility.Visible;
        if(SettingsPane.IsVisible)ThemeBox.Focus();else Prefs.Focus();
    }
    protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e){
        base.OnKeyDown(e);
        if(e.Key==System.Windows.Input.Key.Escape && StatsPane.IsVisible){CloseStats();e.Handled=true;return;}
        if(e.Key==System.Windows.Input.Key.Escape && SettingsPane.IsVisible){SettingsPane.Visibility=Visibility.Collapsed;Prefs.Focus();e.Handled=true;}
    }

    static FrameworkElement Glyph(Button b,string path,string? text=null)
    {
        var panel=new StackPanel{Orientation=System.Windows.Controls.Orientation.Horizontal};
        var icon=new System.Windows.Shapes.Path{Data=Geometry.Parse(path),StrokeThickness=1.8,StrokeLineJoin=PenLineJoin.Round,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,Width=24,Height=24};
        icon.SetBinding(System.Windows.Shapes.Shape.StrokeProperty,new System.Windows.Data.Binding("Foreground"){Source=b});
        panel.Children.Add(new Viewbox{Width=19,Height=19,Child=icon});
        if(text!=null)panel.Children.Add(new TextBlock{Text=text,Margin=new Thickness(8,0,0,0),VerticalAlignment=VerticalAlignment.Center});
        return panel;
    }

    private void RefreshThemeChoices()
    {
        var old = ThemeBox.SelectedIndex;
        ThemeBox.ItemsSource = null;
        ThemeBox.ItemsSource = new[]{"Lavender","Midnight","Mint","Orchid","Terracotta","Forest"};
        ThemeBox.SelectedIndex = old >= 0 ? old : Array.IndexOf(ThemeManager.Names, data.Theme);
    }

    private void RefreshSizeChoices()
    {
        PopupSizeBox.ItemsSource = null;
        PopupSizeBox.ItemsSource = SizeNames.Select(name => I18n.T(name)).ToArray();
        PopupSizeBox.SelectedIndex = Array.IndexOf(SizeNames, data.PopupSize);
    }

    private void PopupSizeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ready || PopupSizeBox.SelectedIndex < 0) return;
        data.PopupSize = SizeNames[PopupSizeBox.SelectedIndex];
        Save();
    }

    private void LanguageBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ready || LanguageBox.SelectedIndex < 0) return;
        data.Language = I18n.Languages[LanguageBox.SelectedIndex];
        I18n.Language = data.Language;
        ready = false;
        RefreshThemeChoices();
        RefreshSizeChoices();
        ready = true;
        RefreshLabels();
        RefreshTopics();
        Save();
    }

    private void ThemeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ready || ThemeBox.SelectedIndex < 0) return;
        data.Theme = ThemeManager.Names[ThemeBox.SelectedIndex];
        ThemeManager.Apply(data.Theme);
        tray.ContextMenuStrip!.Renderer=new TrayRenderer();
        tray.ContextMenuStrip.BackColor=TrayRenderer.ColorOf("CardBg");
        foreach(Forms.ToolStripItem item in tray.ContextMenuStrip.Items)item.ForeColor=TrayRenderer.ColorOf("Ink");
        RefreshTopics();
        Save();
    }

    private void AutoCloseBox_Changed(object sender, RoutedEventArgs e)
    {
        if (!ready) return;
        data.AutoClose = AutoCloseBox.IsChecked == true;
        Save();
    }

    private void SoundsBox_Changed(object sender, RoutedEventArgs e)
    {
        if (!ready) return;
        data.Sounds = SoundsBox.IsChecked == true;
        Save();
    }

    private void RefreshTopics()
    {
        TopicsPanel.Children.Clear();
        TopicsCount.Text = data.Topics.Count == 0 ? I18n.T("noTopics") : I18n.T("loaded", data.Topics.Count, data.Topics.Count(t => t.Enabled));
        if (data.Topics.Count == 0)
            TopicsPanel.Children.Add(new TextBlock { Text = I18n.T("topicHint"), Foreground = ThemeManager.Get("Muted"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 0) });
        foreach (var topic in data.Topics)
        {
            var border = new Border { Background = ThemeManager.Get(topic == selected ? "SelectedBg" : "RowBg"), CornerRadius = new CornerRadius(10), Margin = new Thickness(0, 0, 0, 7), Padding = new Thickness(9,13,9,13) };
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var check = new System.Windows.Controls.CheckBox { IsChecked = topic.Enabled, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(2, 0, 4, 0), ToolTip = I18n.T("enableTopic") };
            check.Checked += (_, _) => SetEnabled(topic, true);
            check.Unchecked += (_, _) => SetEnabled(topic, false);
            var button = new Button { Content = new TextBlock { Text = $"{topic.Name}  ·  {topic.Questions.Count}", TextWrapping = TextWrapping.Wrap }, HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left, Background = Brushes.Transparent, BorderThickness = new Thickness(0), Padding = new Thickness(0), ToolTip = I18n.T("openTopic") };
            button.Click += (_, _) => { selected = topic; RefreshTopics(); };
            Grid.SetColumn(button, 1);
            grid.Children.Add(check);
            grid.Children.Add(button);
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width=GridLength.Auto });
            var more=new Button { Content="⋯", FontSize=20, Width=32, Height=32, Padding=new Thickness(0),
                BorderThickness=new Thickness(0), Background=Brushes.Transparent, ToolTip=topic.Name };
            System.Windows.Automation.AutomationProperties.SetName(more,topic.Name+" · "+I18n.T("delete"));
            var menu=new System.Windows.Controls.ContextMenu { PlacementTarget=more,
                Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom };
            var remove=new System.Windows.Controls.MenuItem { Header=I18n.T("delete") };
            remove.Click+=(_,_)=>DeleteTopic(topic);
            menu.Items.Add(remove);
            more.ContextMenu=menu;
            more.Click+=(_,_)=>menu.IsOpen=true;
            Grid.SetColumn(more,2);
            grid.Children.Add(more);
            border.Child = grid;
            TopicsPanel.Children.Add(border);
        }
        RefreshQuestions();
    }

    private void SetEnabled(Topic topic, bool enabled)
    {
        topic.Enabled = enabled;
        TopicsCount.Text = I18n.T("loaded", data.Topics.Count, data.Topics.Count(t => t.Enabled));
        Save();
    }

    private void RefreshQuestions()
    {
        QuestionsPanel.Children.Clear();
        RenameButton.Visibility = selected is null ? Visibility.Collapsed : Visibility.Visible;
        PreviewTitle.Text = selected?.Name ?? I18n.T("questions");
        PreviewSubtitle.Text = selected is null ? I18n.T("chooseTopic") : I18n.T("questionCount", selected.Questions.Count, I18n.T("correctMarked"));
        if (selected is null) return;
        for (var i = 0; i < selected.Questions.Count; i++)
        {
            var q = selected.Questions[i];
            var card = new Border { BorderBrush = ThemeManager.Get("Line"), Background = ThemeManager.Get(ThemeManager.IsDark?"CardBg":"WindowBg"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14), Padding = new Thickness(18), Margin = new Thickness(0, 0, 0, 10) };
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = $"{i + 1}. {q.Text}", FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = ThemeManager.Get("Ink"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 7) });
            if (CatalogLibrary.Picture(q) is { } flag)
                stack.Children.Add(new System.Windows.Controls.Image { Source = flag, Height = 50, HorizontalAlignment = System.Windows.HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 8) });
            if (Hint(q,data.NativeLanguage) is { } gloss) stack.Children.Add(new TextBlock { Text = gloss, Foreground = ThemeManager.Get("Muted") });
            var choices=new System.Windows.Controls.Primitives.UniformGrid{Columns=q.Options.Any(x=>x.Length>28)?1:q.Options.Count>4 || q.Options.Any(x=>x.Length>15)?2:q.Options.Count};
            for(var j=0;j<q.Options.Count;j++){
                bool ok=j==q.CorrectIndex;
                var fg=ok ? new SolidColorBrush(ThemeManager.IsDark?System.Windows.Media.Color.FromRgb(143,244,191):System.Windows.Media.Color.FromRgb(15,102,62)):ThemeManager.Get("Ink");
                var bg=ok ? new SolidColorBrush(ThemeManager.IsDark?System.Windows.Media.Color.FromRgb(26,69,55):System.Windows.Media.Color.FromRgb(219,249,230)):ThemeManager.Get("WindowBg");
                choices.Children.Add(new Border{CornerRadius=new CornerRadius(9),Background=bg,BorderBrush=ok?bg:ThemeManager.Get("Line"),BorderThickness=new Thickness(1),Margin=new Thickness(3,5,3,2),Padding=new Thickness(7,10,7,10),
                    Child=new TextBlock{Text=q.Options[j]+(ok?"  ✓":""),TextAlignment=TextAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Foreground=fg,FontWeight=FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap}});
            }
            stack.Children.Add(choices);
            card.Child = stack;
            QuestionsPanel.Children.Add(card);
        }
    }

    private void Import_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = I18n.T("filesFilter"), Multiselect = true, Title = I18n.T("filesTitle") };
        if (dialog.ShowDialog(this) != true) return;
        var imported = new List<Topic>();
        var errors = new List<string>();
        foreach (var file in dialog.FileNames)
        {
            try
            {
                var content = File.ReadAllText(file, Encoding.UTF8);
                imported.Add(new Topic { Name = Path.GetFileNameWithoutExtension(file), Questions = QuestionParser.Parse(content) });
            }
            catch (Exception ex) { errors.Add($"{Path.GetFileName(file)}: {ex.Message}"); }
        }
        data.Topics.AddRange(imported);
        if (imported.Count > 0) { selected = imported[^1]; Save(); RefreshTopics(); }
        if (errors.Count > 0) Notice(string.Join("\n\n", errors), I18n.T("importErrors"), MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void Rename_Click(object sender, RoutedEventArgs e)
    {
        if (selected is null) return;
        var dialog = new Window { Title = I18n.T("rename"), Width = 370, Height = 165, WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this, ResizeMode = ResizeMode.NoResize, Background = ThemeManager.Get("CardBg") };
        var panel = new StackPanel { Margin = new Thickness(18) };
        panel.Children.Add(new TextBlock { Text = I18n.T("newName"), Margin = new Thickness(0, 0, 0, 8), FontWeight = FontWeights.SemiBold, Foreground = ThemeManager.Get("Ink") });
        var box = new TextBox { Text = selected.Name };
        panel.Children.Add(box);
        var ok = new Button { Content = I18n.T("save"), Background = ThemeManager.Get("Accent"), Foreground = ThemeManager.Get("AccentText"), BorderThickness = new Thickness(0), HorizontalAlignment = System.Windows.HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        ok.Click += (_, _) => { if (!string.IsNullOrWhiteSpace(box.Text)) dialog.DialogResult = true; };
        panel.Children.Add(ok);
        dialog.Content = panel;
        dialog.Loaded += (_, _) => { box.Focus(); box.SelectAll(); };
        if (dialog.ShowDialog() == true) { selected.Name = box.Text.Trim(); Save(); RefreshTopics(); }
    }

    private void DeleteTopic(Topic topic)
    {
        if (Notice(I18n.T("deleteConfirm", topic.Name), "Mivu", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        if(practice.History.TryGetValue(topic.Id,out var record)){record.Name=topic.Name;StoreProgress();}
        data.Topics.Remove(topic);
        if (selected == topic) selected = data.Topics.FirstOrDefault();
        Save();
        RefreshTopics();
    }

    private void IntervalBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e) => e.Handled = e.Text.Any(c => !char.IsDigit(c));

    private void SaveInterval_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(IntervalBox.Text, out var value) || value is < 1 or > 10080)
        {
            Notice(I18n.T("invalidInterval"), "Mivu", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        data.IntervalMinutes = value;
        Save();
        ResetTimer();
        IntervalBox.MoveFocus(new System.Windows.Input.TraversalRequest(System.Windows.Input.FocusNavigationDirection.Next));
    }

    private void ShowNow_Click(object sender, RoutedEventArgs e) => ShowQuestion();

    private void ShowQuestion()
    {
        if (popup is { IsVisible: true }) { popup.Activate(); return; }
        var card=practice.Next(data.Topics);
        if(card==null){
            if(IsVisible)Notice(I18n.T("needTopic"),"Mivu");
            return;
        }
        popup=new QuestionPopup(card.Topic,card.Question,data.AutoClose,data.Sounds,data.PopupSize,data.NativeLanguage);
        popup.Answered+=right=>{
            practice.Answer(card,right,DateTime.Now);
            StoreProgress();
            UpdateReport?.Invoke();
        };
        practice.MarkShown(card,DateTime.Now);
        StoreProgress();
        UpdateReport?.Invoke();
        popup.Closed += (_, _) => popup = null;
        popup.Show();
        popup.Activate();
        if (data.Sounds) AudioFx.Play("appear");
    }

    private void Help_Click(object sender, RoutedEventArgs e) => ShowFormatGuide();

    private void ShowMain()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (exiting) { tray.Visible = false; tray.Dispose(); return; }
        e.Cancel = true;
        Hide();
        if (!data.TrayNoticeShown)
        {
            data.TrayNoticeShown = true;
            Save();
            tray.BalloonTipTitle = I18n.T("trayTitle");
            tray.BalloonTipText = I18n.T("trayText");
            if (DataStore.TestFolder is null) tray.ShowBalloonTip(3500);
        }
    }

    private void Exit()
    {
        exiting = true;
        updateTimer.Stop();
        timer.Stop();
        popup?.Close();
        Close();
        System.Windows.Application.Current.Shutdown();
    }
}
