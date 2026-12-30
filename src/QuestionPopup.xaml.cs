using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Button = System.Windows.Controls.Button;
using Brush = System.Windows.Media.Brush;
using Color = System.Windows.Media.Color;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace RecallBell;

public partial class QuestionPopup : Window
{
    private readonly Question question;
    private readonly bool autoClose;
    private readonly bool sounds;
    private readonly List<Button> choices = [];
    private readonly DispatcherTimer countdown = new() { Interval = TimeSpan.FromMilliseconds(35) };
    private readonly Stopwatch stopwatch = new();
    private bool answered;
    internal event Action<bool>? Answered;
    private readonly string? hint;
    private readonly Brush green;
    private readonly Brush greenBg;
    private readonly Brush red;
    private readonly Brush redBg;

    public QuestionPopup(Topic topic, Question question, bool autoClose, bool sounds, string size = "medium",string? native=null)
    {
        InitializeComponent();
        var area = SystemParameters.WorkArea;
        // WPF work area is measured in device independent pixels and excludes the taskbar.
        var fraction = size switch { "small" => 0.26, "large" => 0.44, _ => 0.34 };
        var heightFraction = size switch { "small" => 0.42, "large" => 0.60, _ => 0.50 };
        Width = Math.Min(Math.Max(300, area.Width * fraction), Math.Max(1, area.Width - 16));
        MaxHeight = Math.Min(area.Height - 16, Math.Max(260, area.Height * heightFraction));
        var fontScale = size switch { "small" => 0.92, "large" => 1.15, _ => 1.0 };
        QuestionText.FontSize = 18 * fontScale;
        this.question = question;
        this.autoClose = autoClose;
        this.sounds = sounds;
        green = new SolidColorBrush(ThemeManager.IsDark ? Color.FromRgb(115, 230, 179) : Color.FromRgb(22, 126, 91));
        greenBg = new SolidColorBrush(ThemeManager.IsDark ? Color.FromRgb(28, 69, 58) : Color.FromRgb(229, 248, 239));
        red = new SolidColorBrush(ThemeManager.IsDark ? Color.FromRgb(255, 143, 151) : Color.FromRgb(187, 56, 70));
        redBg = new SolidColorBrush(ThemeManager.IsDark ? Color.FromRgb(73, 42, 54) : Color.FromRgb(255, 237, 239));
        TopicText.Text = topic.Name;
        QuestionText.Text = question.Text;
        if (CatalogLibrary.Picture(question) is { } flag)
        {
            FlagImage.Source = flag;
            FlagImage.Visibility = Visibility.Visible;
        }
        hint=MainWindow.Hint(question,native);
        if(question.Picture!=null && hint!=null && !question.Options.Contains(hint,StringComparer.OrdinalIgnoreCase)){
            PictureHint.Text=hint;
            PictureHint.Visibility=Visibility.Visible;
        }
        DoneButton.Content = I18n.T("done");
        for (var i = 0; i < question.Options.Count; i++)
        {
            var index = i;
            var button = new Button
            {
                Content = new TextBlock { Text = $"{(char)('A' + i)}.  {question.Options[i]}", TextWrapping = TextWrapping.Wrap, FontSize = 13 * fontScale },
                HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left,
                Margin = new Thickness(0, 0, 0, 8),
                Padding = new Thickness(13, 11 * fontScale, 13, 11 * fontScale),
                Background = ThemeManager.Get("CardBg"),
                Foreground = ThemeManager.Get("Ink"),
                BorderBrush = ThemeManager.Get("Line"),
                Tag = i
            };
            button.Click += (_, _) => Choose(index);
            choices.Add(button);
            button.SetResourceReference(Button.BackgroundProperty,"WindowBg");
            button.SetResourceReference(Button.ForegroundProperty,"Ink");
            button.SetResourceReference(Button.BorderBrushProperty,"Line");
            OptionsPanel.Children.Add(button);
        }
        countdown.Tick += (_, _) => UpdateCountdown();
        Loaded += (_, _) => Position();
        SizeChanged += (_, _) => Position();
        Closed += (_, _) => countdown.Stop();
    }

    private void Position()
    {
        var area = SystemParameters.WorkArea;
        Left = Math.Max(area.Left, area.Right - ActualWidth - 14);
        Top = Math.Max(area.Top, area.Bottom - ActualHeight - 14);
    }

    private void Choose(int index)
    {
        if (answered) return;
        answered = true;
        foreach (var choice in choices) choice.IsEnabled = false;
        var correct = choices[question.CorrectIndex];
        correct.IsEnabled = true;
        correct.Background = greenBg;
        correct.Foreground = green;
        correct.BorderBrush = green;
        if (index != question.CorrectIndex)
        {
            var wrong = choices[index];
            wrong.IsEnabled = true;
            wrong.Background = redBg;
            wrong.Foreground = red;
            wrong.BorderBrush = red;
        }
        FeedbackText.Text = index == question.CorrectIndex ? "✦  " + I18n.T("correct") : I18n.T("incorrect");
        if (hint is { } gloss) FeedbackText.Text += " · " + gloss;
        FeedbackText.Foreground = index == question.CorrectIndex ? green : red;
        FeedbackText.Visibility = Visibility.Visible;
        Answered?.Invoke(index==question.CorrectIndex);
        if (sounds) AudioFx.Play(index == question.CorrectIndex ? "correct" : "wrong");
        if (autoClose)
        {
            CountdownGrid.Visibility = Visibility.Visible;
            stopwatch.Restart();
            UpdateCountdown();
            countdown.Start();
        }
        else DoneButton.Visibility = Visibility.Visible;
    }

    private void UpdateCountdown()
    {
        var remaining = Math.Max(0, 3 - stopwatch.Elapsed.TotalSeconds);
        if (remaining <= 0)
        {
            countdown.Stop();
            Close();
            return;
        }
        CountdownText.Text = Math.Ceiling(remaining).ToString();
        var fraction = Math.Clamp(remaining / 3, 0.0001, 0.9999);
        var angle = 2 * Math.PI * fraction;
        var end = new Point(21 + 16 * Math.Sin(angle), 21 - 16 * Math.Cos(angle));
        var segment = new ArcSegment(end, new Size(16, 16), 0, fraction > 0.5, SweepDirection.Clockwise, true);
        CountdownArc.Data = new PathGeometry([new PathFigure(new Point(21, 5), [segment], false)]);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
