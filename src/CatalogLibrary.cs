using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Windows.Media.Imaging;

namespace RecallBell;

public sealed class CatalogDocument
{
    public string[] Languages { get; set; } = [];
    public CatalogEntry[] Sets { get; set; } = [];
}
public sealed class CatalogEntry
{
    public string Id { get; set; } = "";
    public string[] Titles { get; set; } = [];
    public string Category { get; set; } = "";
    public string Level { get; set; } = "";
    public string[] Descriptions { get; set; } = [];
    public int Count { get; set; }
}
public static class CatalogLibrary
{
    private static readonly Lazy<CatalogDocument> document = new(() =>
    {
        using var stream = typeof(CatalogLibrary).Assembly.GetManifestResourceStream("Mivu.Assets.catalog-index.json.gz")
            ?? throw new InvalidDataException("Catalog resource not found");
        using var zip = new GZipStream(stream, CompressionMode.Decompress);
        return JsonSerializer.Deserialize<CatalogDocument>(zip) ?? throw new InvalidDataException("Invalid catalog");
    });
    public static CatalogDocument Data => document.Value;
    public static readonly string[] LanguageNames = ["Русский", "English", "Español", "简体中文", "日本語", "Deutsch", "Français", "Português"];
    public static int DisplayIndex => Math.Max(0, Array.IndexOf(Data.Languages, I18n.Language));
    public static List<Question> Load(string id, int language)
    {
        using var stream = typeof(CatalogLibrary).Assembly.GetManifestResourceStream("catalog-set." + id + ".gz")
            ?? throw new InvalidDataException("Catalog set not found");
        using var zip = new GZipStream(stream, CompressionMode.Decompress);
        var versions = JsonSerializer.Deserialize<List<Question>[]>(zip) ?? throw new InvalidDataException("Invalid catalog set");
        return versions[language];
    }
    public static BitmapImage? Picture(Question q)
    {
        string? resource = q.Picture is {Length: > 0 and <= 48} name && name.All(c => char.IsAsciiHexDigit(c) || c == '-')
            ? "words." + name + ".png"
            : q.FlagCode is {Length: 2} code && code.All(char.IsAsciiLetterLower) ? "flags." + code + ".png" : null;
        if (resource is null) return null;
        using var stream = typeof(CatalogLibrary).Assembly.GetManifestResourceStream(resource);
        if (stream is null) return null;
        var image = new BitmapImage();
        image.BeginInit(); image.CacheOption = BitmapCacheOption.OnLoad; image.StreamSource = stream; image.EndInit();
        image.Freeze(); return image;
    }
}
