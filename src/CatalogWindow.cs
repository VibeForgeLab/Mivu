using System.Windows;
using System.Windows.Controls;
using Button = System.Windows.Controls.Button;
using TextBox = System.Windows.Controls.TextBox;
using ComboBox = System.Windows.Controls.ComboBox;

namespace RecallBell;
public partial class MainWindow
{
    private void Catalog_Click(object sender, RoutedEventArgs e) => CreateCatalog().ShowDialog();
    internal Window CreateCatalog()
    {
        var panel = new Grid { Margin = new Thickness(20) };
        foreach (var h in new[] { GridLength.Auto, GridLength.Auto, GridLength.Auto, new GridLength(1, GridUnitType.Star) })
            panel.RowDefinitions.Add(new RowDefinition { Height = h });
        var heading = new Grid();
        var intro = new StackPanel { Margin = new Thickness(0,0,50,0) };
        heading.Children.Add(intro);
        intro.Children.Add(LabelText(LibraryText.T("catalog"), 22));
        intro.Children.Add(LabelText(LibraryText.T("local")));
        var notices = new Button { Content = "ⓘ", ToolTip = "Sources / Licenses", HorizontalAlignment = System.Windows.HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0,0,0,8) };
        notices.Content=Glyph(notices,"M22 12 A10 10 0 1 1 2 12 A10 10 0 1 1 22 12 M12 11 V17 M12 7 V7.5");
        notices.Click += (_, _) =>
        {
            using var stream = typeof(CatalogLibrary).Assembly.GetManifestResourceStream("Mivu.catalog-notices.txt");
            if (stream is null) return;
            using var reader = new System.IO.StreamReader(stream);
            var text = new TextBox { Text = reader.ReadToEnd(), IsReadOnly = true, AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            Dialog("Sources / Licenses", 650, 540, text).ShowDialog();
        };
        heading.Children.Add(notices);
        panel.Children.Add(heading);
        var searchPanel = new StackPanel();
        searchPanel.Children.Add(LabelText(LibraryText.T("search"), 12));
        var search = new TextBox { Margin = new Thickness(0, 0, 0, 8) };
        searchPanel.Children.Add(search); Grid.SetRow(searchPanel, 1); panel.Children.Add(searchPanel);
        var filters = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
        string[] categories = ["all", "geography", "language", "science", "tech", "music", "culture", "history", "nature", "games", "daily"];
        string[] levels = ["allLevels", "general", "easy", "medium", "hard", "A1", "A2", "B1", "B2", "C1", "C2", "junior", "middle", "senior"];
        string LevelName(string key) => key is "A1" or "A2" or "B1" or "B2" or "C1" or "C2" ? key : LibraryText.T(key);
        var category = new ComboBox { Width = 190, ItemsSource = categories.Select(LibraryText.T).ToArray(), SelectedIndex = 0, ToolTip = LibraryText.T("category") };
        var level = new ComboBox { Width = 165, ItemsSource = levels.Select(LevelName).ToArray(), SelectedIndex = 0, ToolTip = LibraryText.T("difficulty") };
        var language = new ComboBox { Width = 165, ItemsSource = CatalogLibrary.LanguageNames, SelectedIndex = CatalogLibrary.DisplayIndex, ToolTip = LibraryText.T("questionLanguage") };
        foreach (var box in new[] { category, level, language }) { box.Margin = new Thickness(0, 0, 6, 4); filters.Children.Add(box); }
        Grid.SetRow(filters, 2); panel.Children.Add(filters);
        var results = new StackPanel();
        var scroll = new ScrollViewer { Content = results, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        Grid.SetRow(scroll, 3); panel.Children.Add(scroll);
        void Refresh()
        {
            results.Children.Clear();
            int lang = language.SelectedIndex;
            if (lang < 0 || category.SelectedIndex < 0 || level.SelectedIndex < 0) return;
            scroll.ScrollToTop();
            foreach (var set in CatalogLibrary.Data.Sets.Where(s => s.Titles.Any(title => title.Contains(search.Text.Trim(), StringComparison.CurrentCultureIgnoreCase))
                && (category.SelectedIndex == 0 || categories[category.SelectedIndex] == s.Category)
                && (level.SelectedIndex == 0 || levels[level.SelectedIndex] == s.Level))
                .OrderBy(s => s.Titles[CatalogLibrary.DisplayIndex]).ThenBy(s => Array.IndexOf(levels, s.Level)))
            {
                string title = set.Titles[CatalogLibrary.DisplayIndex];
                var card = new Border { Background = ThemeManager.Get("WindowBg"), BorderBrush = ThemeManager.Get("Line"), BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10), Padding = new Thickness(12), Margin = new Thickness(0, 0, 0, 8) };
                var row = new StackPanel();
                var tone=SeriesColor(Math.Max(0,Array.IndexOf(categories,set.Category)-1));
                var strip=new DockPanel{Margin=new Thickness(0,0,0,9)};
                var shade=tone.Clone();shade.Opacity=.13;
                var chip=new Border{CornerRadius=new CornerRadius(8),Background=shade,Padding=new Thickness(9,4,9,4),Margin=new Thickness(8,0,0,0),Child=Caption(LibraryText.T(set.Category),12,tone,true)};
                DockPanel.SetDock(chip,Dock.Right);strip.Children.Add(chip);
                strip.Children.Add(Caption(title,18,null,true));
                row.Children.Add(strip);
                var detail=LabelText(set.Descriptions[CatalogLibrary.DisplayIndex],14);
                detail.Foreground=ThemeManager.Get("Muted");
                row.Children.Add(detail);
                var meta=Caption($"{LevelName(set.Level)}   ·   {I18n.T("questions")} · {set.Count}   ·   {CatalogLibrary.LanguageNames[lang]}",13,tone,true);
                meta.Margin=new Thickness(0,0,0,12);
                row.Children.Add(meta);
                string topicName = title + (set.Level=="general" ? "" : " · "+LevelName(set.Level)) + " · " + CatalogLibrary.LanguageNames[lang];
                string key = set.Id + "/" + CatalogLibrary.Data.Languages[lang];
                bool exists = data.Topics.Any(t => t.CatalogKey == key);
                var add = new Button { Content = LibraryText.T(exists ? "added" : "add"), IsEnabled = !exists, HorizontalAlignment = System.Windows.HorizontalAlignment.Left };
                if(!exists){add.Background=shade;add.Foreground=tone;add.BorderBrush=shade;}
                add.Click += (_, _) =>
                {
                    var questions = CatalogLibrary.Load(set.Id, lang);
                    var topic = new Topic { Name = topicName, CatalogKey = key, Questions = questions };
                    data.Topics.Add(topic); selected = topic; Save(); RefreshTopics();
                    add.Content = LibraryText.T("added"); add.IsEnabled = false;
                };
                row.Children.Add(add); card.Child = row; results.Children.Add(card);
            }
            if (results.Children.Count == 0) results.Children.Add(LabelText(LibraryText.T("empty")));
        }
        search.TextChanged += (_, _) => Refresh();
        category.SelectionChanged += (_, _) => Refresh();
        level.SelectionChanged += (_, _) => Refresh();
        language.SelectionChanged += (_, _) => Refresh();
        Refresh();
        var window = Dialog(LibraryText.T("catalog"), 650, Math.Min(700, SystemParameters.WorkArea.Height - 30), panel);
        window.MinWidth = 540; window.MinHeight = 450; return window;
    }
}
