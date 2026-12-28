using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Threading;

namespace RecallBell;

public static class ReleaseFeed
{
    const string Key = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAErRfy9du+fjA0tO3ZoNddqdstW1p6sEWtfObdgM4FfkxBR1gpHzAoX8XRxttOB8zO1cO8tMRmTV4EYu0Xf8BMLg==";
    const string Root = "https://github.com/VibeForgeLab/Mivu/releases/";
    static readonly HttpClient Client = new() { Timeout = TimeSpan.FromMinutes(5), MaxResponseContentBufferSize = 16384 };
    public static (Version version, string hash) Verify(string text)
    {
        var p = text.Trim().Split('|');
        using var key = ECDsa.Create();
        key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(Key),out _);
        if (p.Length != 3 || p[1].Length != 64 || !key.VerifyData(Encoding.UTF8.GetBytes(p[0]+"|"+p[1]),Convert.FromBase64String(p[2]),HashAlgorithmName.SHA256))
            throw new InvalidDataException();
        return (Version.Parse(p[0]), p[1]);
    }
    public static async Task<(Version version,string hash)> Latest()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(25));
        return Verify(await Client.GetStringAsync(Root+"latest/download/update.txt",timeout.Token));
    }
    public static async Task<string> Download(Version version,string hash)
    {
        var dir = Directory.CreateTempSubdirectory("Mivu-");
        var path = Path.Combine(dir.FullName,"MivuSetup.exe");
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(6));
            using var input = await Client.GetStreamAsync(Root+$"download/v{version}/MivuSetup.exe",timeout.Token);
            await using var file = new FileStream(path,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None,81920,true);
            byte[] buffer = new byte[81920];
            int n;
            while ((n = await input.ReadAsync(buffer,timeout.Token)) > 0)
            {
                if (file.Length+n > 300_000_000) throw new InvalidDataException();
                await file.WriteAsync(buffer.AsMemory(0,n),timeout.Token);
            }
            file.Position = 0;
            if (Convert.ToHexString(await SHA256.HashDataAsync(file,timeout.Token)) != hash) throw new InvalidDataException();
            return path;
        }
        catch { File.Delete(path); throw; }
    }
}

public partial class MainWindow
{
    readonly DispatcherTimer updateTimer = new() { Interval = TimeSpan.FromHours(1) };
    bool checking;
    static readonly string[][] Labels = [
        ["Проверить обновления","Check for updates","Buscar actualizaciones","检查更新","更新を確認"],
        ["Проверять ежедневно","Check daily","Comprobar a diario","每天检查","毎日確認"],
        ["Установлена последняя версия.","You're up to date.","Ya tienes la última versión.","已是最新版本。","最新版です。"],
        ["Скачать обновление и перезапустить Mivu?","Download the update and restart Mivu?","¿Descargar y reiniciar Mivu?","下载更新并重启 Mivu？","更新をダウンロードして再起動しますか？"],
        ["Не удалось проверить или установить обновление. Повторите позже.","Update failed. Please try again later.","No se pudo actualizar. Inténtalo más tarde.","更新失败，请稍后重试。","更新できませんでした。後でもう一度お試しください。"],
        ["Загрузка…","Downloading…","Descargando…","正在下载…","ダウンロード中…"],
        ["Проверка…","Checking…","Buscando…","正在检查…","確認中…"]
    ];
    static readonly string[][] MoreLabels = [
        ["Updates suchen","Täglich prüfen","Mivu ist aktuell.","Update herunterladen und Mivu neu starten?","Update fehlgeschlagen. Versuche es später erneut.","Download…","Überprüfung…"],
        ["Vérifier les mises à jour","Vérifier chaque jour","Mivu est à jour.","Télécharger la mise à jour et redémarrer Mivu ?","Échec de la mise à jour. Réessayez plus tard.","Téléchargement…","Vérification…"],
        ["Verificar atualizações","Verificar diariamente","Mivu está atualizado.","Baixar a atualização e reiniciar o Mivu?","Falha na atualização. Tente novamente mais tarde.","Baixando…","Verificando…"]
    ];
    static string U(int i)
    {
        int lang = Math.Max(0, Array.IndexOf(I18n.Languages, I18n.Language));
        return lang < 5 ? Labels[i][lang] : MoreLabels[lang-5][i];
    }
    void InitializeUpdates()
    {
        Daily.IsChecked = data.CheckDaily;
        Loaded += async (_,_) => { updateTimer.Start(); await Check(false); };
        updateTimer.Tick += async (_,_) => await Check(false);
    }
    void DailyChanged(object sender,RoutedEventArgs e)
    {
        if (!ready) return;
        data.CheckDaily = Daily.IsChecked == true;
        Save();
    }
    async void CheckNow(object sender,RoutedEventArgs e) => await Check(true);
    async Task Check(bool manual)
    {
        if (checking || exiting || (!manual && (!data.CheckDaily || DateTime.UtcNow-data.LastCheckUtc < TimeSpan.FromDays(1)))) return;
        checking = true;
        Updates.IsEnabled = false;
        Updates.Content = U(6);
        try
        {
            var (version, hash) = await ReleaseFeed.Latest();
            if (exiting || (!manual && !data.CheckDaily)) return;
            data.LastCheckUtc = DateTime.UtcNow;
            Save();
            var current = typeof(MainWindow).Assembly.GetName().Version!;
            if (version <= new Version(current.Major,current.Minor,current.Build))
            {
                if (manual) System.Windows.MessageBox.Show(this,U(2),"Mivu "+current.ToString(3));
                return;
            }
            if (System.Windows.MessageBox.Show(U(3),"Mivu "+version,MessageBoxButton.YesNo,MessageBoxImage.Information,MessageBoxResult.No)!=MessageBoxResult.Yes) return;
            Updates.Content = U(5);
            var path = await ReleaseFeed.Download(version,hash);
            if (exiting) return;
            var setup = Process.Start(new ProcessStartInfo(path,"/SILENT /NORESTART /UPDATE=1"){UseShellExecute=true});
            if (setup == null) throw new IOException();
            Exit();
        }
        catch (Exception) { if (!exiting && (manual || Updates.Content as string == U(5))) System.Windows.MessageBox.Show(U(4),"Mivu"); }
        finally { checking=false; Updates.Content=U(0); Updates.IsEnabled=true; }
    }
}
