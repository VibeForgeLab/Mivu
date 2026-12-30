using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace RecallBell;

public sealed class Question
{
    public string Text { get; set; } = "";
    public string? Gloss { get; set; }
    public string? Picture { get; set; }
    public string? FlagCode { get; set; }
    public List<string> Options { get; set; } = [];
    public int CorrectIndex { get; set; }
}

public sealed class Topic
{
    public string? CatalogKey { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public List<Question> Questions { get; set; } = [];
}

public sealed class Settings
{
    public bool Limited { get; set; }
    public int StartMinute { get; set; } = 540;
    public int EndMinute { get; set; } = 1260;
    public string? NativeLanguage { get; set; }
    public bool TrayNoticeShown { get; set; }
    public bool StarterInitialized { get; set; }
    public bool CheckDaily { get; set; } = true;
    public DateTime LastCheckUtc { get; set; }
    public int IntervalMinutes { get; set; } = 30;
    public string Language { get; set; } = "ru";
    public string Theme { get; set; } = "light";
    public bool AutoClose { get; set; } = true;
    public bool Sounds { get; set; } = true;
    public string PopupSize { get; set; } = "medium";
    public List<Topic> Topics { get; set; } = [];
}

public static class DataStore
{
    internal static string? TestFolder { get; set; }
    internal static bool LocalCopy => Environment.GetCommandLineArgs().Contains("--local18");
    public static string Folder => TestFolder ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),LocalCopy?"Mivu-Local18":"Mivu");
    public static string FilePath => Path.Combine(Folder, "data.json");
    private static string LegacyFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RecallBell", "data.json");

    public static Settings Load()
    {
        try
        {
            if (File.Exists(FilePath)) return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings();
            if (TestFolder is null && File.Exists(LegacyFilePath))
            {
                var previous = JsonSerializer.Deserialize<Settings>(File.ReadAllText(LegacyFilePath)) ?? new Settings();
                Save(previous);
                return previous;
            }
            return new Settings();
        }
        catch (Exception ex)
        {
            throw new InvalidDataException(I18n.T("loadError", ex.Message), ex);
        }
    }

    public static void Save(Settings data)
    {
        Directory.CreateDirectory(Folder);
        var temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, FilePath, true);
    }
}

public static class QuestionParser
{
    private static readonly Regex Number = new(@"^\s*(\d+)[.)]\s*(.*)$", RegexOptions.Compiled);
    private static readonly Regex Option = new(@"^\s*([A-EА-Е])[.)]\s*(.+)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex Answer = new(@"^\s*(?:Ответ|Answer)\s*[:：]\s*([A-EА-Е])\s*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private const string Latin = "ABCDE";
    private const string Cyrillic = "АБВГД";

    private static int LetterIndex(char c)
    {
        c = char.ToUpperInvariant(c);
        var i = Latin.IndexOf(c);
        return i >= 0 ? i : Cyrillic.IndexOf(c);
    }

    public static List<Question> Parse(string content)
    {
        var results = new List<Question>();
        var lines = content.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        string? text = null;
        var options = new List<string>();
        int? correct = null;
        int expectedNumber = 1;

        void Finish(int line)
        {
            if (text is null) return;
            if (string.IsNullOrWhiteSpace(text)) throw new FormatException($"{I18n.T("parserQuestion", expectedNumber)}: {I18n.T("parserNoText")} ({I18n.T("parserLine", line)}).");
            if (options.Count is < 2 or > 5) throw new FormatException($"{I18n.T("parserQuestion", expectedNumber)}: {I18n.T("parserOptions")}.");
            if (correct is null || correct < 0 || correct >= options.Count)
                throw new FormatException($"{I18n.T("parserQuestion", expectedNumber)}: {I18n.T("parserAnswer")}.");
            results.Add(new Question { Text = text.Trim(), Options = [.. options], CorrectIndex = correct.Value });
            expectedNumber++;
            text = null;
            options.Clear();
            correct = null;
        }

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line.Length == 0) continue;
            var number = Number.Match(line);
            if (number.Success)
            {
                Finish(i + 1);
                if (!int.TryParse(number.Groups[1].Value, out var n) || n != expectedNumber)
                    throw new FormatException($"{I18n.T("parserLine", i + 1)}: {I18n.T("parserNumber", expectedNumber)}.");
                text = number.Groups[2].Value;
                continue;
            }
            if (text is null) throw new FormatException($"{I18n.T("parserLine", i + 1)}: {I18n.T("parserFirst")}.");
            var option = Option.Match(line);
            if (option.Success)
            {
                if (correct is not null) throw new FormatException($"{I18n.T("parserLine", i + 1)}: {I18n.T("parserAfter")}.");
                var index = LetterIndex(option.Groups[1].Value[0]);
                if (index != options.Count) throw new FormatException($"{I18n.T("parserLine", i + 1)}: {I18n.T("parserOrder")}.");
                options.Add(option.Groups[2].Value.Trim());
                if (options.Count > 5) throw new FormatException($"{I18n.T("parserLine", i + 1)}: {I18n.T("parserOptions")}.");
                continue;
            }
            var answer = Answer.Match(line);
            if (answer.Success)
            {
                if (correct is not null) throw new FormatException($"{I18n.T("parserLine", i + 1)}: {I18n.T("parserDuplicate")}.");
                correct = LetterIndex(answer.Groups[1].Value[0]);
                continue;
            }
            if (options.Count > 0) throw new FormatException($"{I18n.T("parserLine", i + 1)}: {I18n.T("parserUnknown")}.");
            text += " " + line;
        }
        Finish(lines.Length);
        if (results.Count == 0) throw new FormatException(I18n.T("parserEmpty"));
        return results;
    }
}
