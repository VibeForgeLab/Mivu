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
    private bool exiting;
    private bool ready;
    private Question? previousQuestion;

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
        try { data = DataStore.Load(); }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(ex.Message, "Mivu", MessageBoxButton.OK, MessageBoxImage.Warning);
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
        IntervalBox.Text = data.IntervalMinutes.ToString();
        AutoCloseBox.IsChecked = data.AutoClose;
        SoundsBox.IsChecked = data.Sounds;
        LanguageBox.ItemsSource = I18n.LanguageNames;
        LanguageBox.SelectedIndex = Array.IndexOf(I18n.Languages, data.Language);
        RefreshThemeChoices();
        RefreshSizeChoices();
        RefreshLabels();
        timer.Tick += (_, _) => ShowQuestion();
        ResetTimer();
        RefreshTopics();
        Closing += OnClosing;
        InitializeUpdates();
        ready = true;
    }

    private void Save()
    {
        try { DataStore.Save(data); }
        catch (Exception ex) { System.Windows.MessageBox.Show(I18n.T("saveError", ex.Message), "Mivu", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void ResetTimer()
    {
        timer.Stop();
        timer.Interval = TimeSpan.FromMinutes(data.IntervalMinutes);
        timer.Start();
    }

    private void RefreshLabels()
    {
        Updates.Content = U(0);
        Daily.Content = U(1);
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
        FormatButton.ToolTip = LibraryText.T("guide");
        AutoCloseBox.Content = I18n.T("autoClose");
        SoundsBox.Content = I18n.T("sounds");
        PopupSizeLabel.Text = I18n.T("popupSize");
        tray.ContextMenuStrip!.Items[0].Text = I18n.T("open");
        tray.ContextMenuStrip.Items[1].Text = I18n.T("showNow");
        tray.ContextMenuStrip.Items[3].Text = I18n.T("exit");
    }

    private void RefreshThemeChoices()
    {
        var old = ThemeBox.SelectedIndex;
        ThemeBox.ItemsSource = null;
        ThemeBox.ItemsSource = ThemeManager.Names.Select(name => I18n.T(name)).ToArray();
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
            var border = new Border { Background = ThemeManager.Get(topic == selected ? "SelectedBg" : "RowBg"), CornerRadius = new CornerRadius(10), Margin = new Thickness(0, 0, 0, 7), Padding = new Thickness(8), BorderBrush = ThemeManager.Get("Line"), BorderThickness = new Thickness(1) };
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var check = new System.Windows.Controls.CheckBox { IsChecked = topic.Enabled, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(2, 0, 11, 0), ToolTip = I18n.T("enableTopic") };
            check.Checked += (_, _) => SetEnabled(topic, true);
            check.Unchecked += (_, _) => SetEnabled(topic, false);
            var button = new Button { Content = new TextBlock { Text = $"{topic.Name}  ·  {topic.Questions.Count}", TextWrapping = TextWrapping.Wrap }, HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left, Background = Brushes.Transparent, BorderThickness = new Thickness(0), Padding = new Thickness(0), ToolTip = I18n.T("openTopic") };
            button.Click += (_, _) => { selected = topic; RefreshTopics(); };
            Grid.SetColumn(button, 1);
            grid.Children.Add(check);
            grid.Children.Add(button);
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
            var card = new Border { BorderBrush = ThemeManager.Get("Line"), Background = ThemeManager.Get("CardBg"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(13), Margin = new Thickness(0, 0, 0, 10) };
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = $"{i + 1}. {q.Text}", FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = ThemeManager.Get("Ink"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 7) });
            if (CatalogLibrary.Picture(q) is { } flag)
                stack.Children.Add(new System.Windows.Controls.Image { Source = flag, Height = 50, HorizontalAlignment = System.Windows.HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 8) });
            if (q.Gloss is { } gloss) stack.Children.Add(new TextBlock { Text = gloss, Foreground = ThemeManager.Get("Muted") });
            for (var j = 0; j < q.Options.Count; j++)
                stack.Children.Add(new TextBlock { Text = $"{(char)('A' + j)}. {q.Options[j]}{(j == q.CorrectIndex ? "  ✦" : "")}", FontSize = 12, Foreground = j == q.CorrectIndex ? ThemeManager.Get("Accent") : ThemeManager.Get("Muted"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            card.Child = stack;
            QuestionsPanel.Children.Add(card);
        }
        var delete = new Button { Content = I18n.T("delete"), Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(187, 56, 70)), Margin = new Thickness(0, 5, 0, 0) };
        delete.Click += (_, _) => DeleteSelected();
        QuestionsPanel.Children.Add(delete);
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
        if (errors.Count > 0) System.Windows.MessageBox.Show(string.Join("\n\n", errors), I18n.T("importErrors"), MessageBoxButton.OK, MessageBoxImage.Warning);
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

    private void DeleteSelected()
    {
        if (selected is null) return;
        if (System.Windows.MessageBox.Show(I18n.T("deleteConfirm", selected.Name), "Mivu", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        data.Topics.Remove(selected);
        selected = null;
        Save();
        RefreshTopics();
    }

    private void IntervalBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e) => e.Handled = e.Text.Any(c => !char.IsDigit(c));

    private void SaveInterval_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(IntervalBox.Text, out var value) || value is < 1 or > 10080)
        {
            System.Windows.MessageBox.Show(I18n.T("invalidInterval"), "Mivu", MessageBoxButton.OK, MessageBoxImage.Information);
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
        var pool = data.Topics.Where(t => t.Enabled).SelectMany(t => t.Questions.Select(q => (topic: t, question: q))).ToList();
        if (pool.Count == 0)
        {
            if (IsVisible) System.Windows.MessageBox.Show(I18n.T("needTopic"), "Mivu", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var candidates = pool.Where(p => !ReferenceEquals(p.question, previousQuestion)).ToList();
        if (candidates.Count == 0) candidates = pool;
        var choice = candidates[Random.Shared.Next(candidates.Count)];
        previousQuestion = choice.question;
        popup = new QuestionPopup(choice.topic, choice.question, data.AutoClose, data.Sounds, data.PopupSize);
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
