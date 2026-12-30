using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace RecallBell;

internal static class LoginShortcut
{
    internal static string FileName=>Path.Combine(DataStore.TestFolder??Environment.GetFolderPath(Environment.SpecialFolder.Startup),"Mivu.lnk");
    internal static void Set(bool enabled)
    {
        if(!enabled){File.Delete(FileName);return;}
        string exe=Environment.ProcessPath??throw new InvalidOperationException();
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true)!)!;
        dynamic link=shell.CreateShortcut(FileName);
        link.TargetPath=exe;
        link.WorkingDirectory=Path.GetDirectoryName(exe);
        string args=DataStore.LocalCopy?"--startup --local18":"--startup";
        link.Arguments=args;
        link.Description="Mivu";
        link.IconLocation=exe+",0";
        link.Save();
        dynamic stored=shell.CreateShortcut(FileName);
        if(!string.Equals(stored.TargetPath,exe,StringComparison.OrdinalIgnoreCase)||stored.Arguments!=args)
            throw new IOException(FileName);
    }
}

public partial class MainWindow
{
    internal static string L(string labels)=>labels.Split('|')[CatalogLibrary.DisplayIndex];
    private DateTime nextUtc;
    private Practice practice=new();
    private void StoreProgress()
    {
        try{practice.Save();}
        catch(Exception ex){Notice(I18n.T("saveError",ex.Message),"Mivu");}
    }
    private void InitPreferences()
    {
        LoginBox.IsChecked=File.Exists(LoginShortcut.FileName);
        ActiveBox.IsChecked=data.Limited;
        FromTime.Text=TimeOnly.MinValue.AddMinutes(data.StartMinute).ToString("HH:mm",CultureInfo.InvariantCulture);
        UntilTime.Text=TimeOnly.MinValue.AddMinutes(data.EndMinute).ToString("HH:mm",CultureInfo.InvariantCulture);
        NativeBox.ItemsSource=CatalogLibrary.LanguageNames;
        int n=Array.IndexOf(CatalogLibrary.Data.Languages,data.NativeLanguage);
        NativeBox.SelectedIndex=n>=0?n:CatalogLibrary.DisplayIndex;
        data.NativeLanguage=CatalogLibrary.Data.Languages[NativeBox.SelectedIndex];
        LoginBox.Click+=(_,_)=>{
            try{LoginShortcut.Set(LoginBox.IsChecked==true);}
            catch(Exception ex){LoginBox.IsChecked=File.Exists(LoginShortcut.FileName);Notice(ex.Message,"Mivu");}
        };
        NativeBox.SelectionChanged+=(_,_)=>{
            if(!ready||NativeBox.SelectedIndex<0)return;
            data.NativeLanguage=CatalogLibrary.Data.Languages[NativeBox.SelectedIndex];
            Save();RefreshQuestions();
        };
        ActiveBox.Click+=(_,_)=>{if(!ApplyHours())ActiveBox.IsChecked=data.Limited;};
        HoursSave.Click+=(_,_)=>{if(ApplyHours())HoursSave.Content="✓ "+I18n.T("save");};
        FromTime.TextChanged+=(_,_)=>HoursSave.Content=I18n.T("save");
        UntilTime.TextChanged+=(_,_)=>HoursSave.Content=I18n.T("save");
    }

    private bool ApplyHours()
    {
        bool limited=ActiveBox.IsChecked==true;
        if(!TryHours(FromTime.Text,UntilTime.Text,out int start,out int end)){
            if(limited){
                Notice(L("Введите разное время начала и конца в формате ЧЧ:ММ.|Enter two different times in HH:mm format.|Introduce dos horas distintas en formato HH:mm.|请输入两个不同的时间（HH:mm）。|異なる時刻を HH:mm 形式で入力してください。|Zwei unterschiedliche Uhrzeiten im Format HH:mm eingeben.|Entrez deux heures différentes au format HH:mm.|Insira horários diferentes em HH:mm."),"Mivu");
                return false;
            }
        }else{data.StartMinute=start;data.EndMinute=end;}
        data.Limited=limited;
        Save();
        return true;
    }

    internal static bool TryHours(string a,string b,out int from,out int until)
    {
        static int Minute(string s)=>TimeOnly.TryParseExact(s.Trim(),new[]{"H:mm","HH:mm"},CultureInfo.InvariantCulture,DateTimeStyles.None,out var t)?t.Hour*60+t.Minute:-1;
        from=Minute(a);until=Minute(b);
        return from>=0&&until>=0&&from!=until;
    }
    internal static bool Active(Settings s,DateTime local)
    {
        int now=local.Hour*60+local.Minute;
        return !s.Limited || (s.StartMinute<s.EndMinute ? now>=s.StartMinute&&now<s.EndMinute : now>=s.StartMinute||now<s.EndMinute);
    }
    private void Tick()
    {
        if(DateTime.UtcNow<nextUtc || !Active(data,DateTime.Now))return;
        nextUtc=DateTime.UtcNow.AddMinutes(data.IntervalMinutes);
        if(popup==null && data.Topics.Any(t=>t.Enabled && t.Questions.Count>0)) ShowQuestion();
    }
    private void PreferenceLabels()
    {
        LoginBox.Content=L("Запускать с Windows|Start with Windows|Iniciar con Windows|随 Windows 启动|Windows 起動時に実行|Mit Windows starten|Lancer avec Windows|Iniciar com o Windows");
        ActiveBox.Content=L("Активное время|Active hours|Horario activo|答题时段|表示時間帯|Aktive Zeiten|Heures actives|Horário ativo");
        HoursHint.Text=L("Местное время · можно через полночь|Local time · overnight supported|Hora local · puede cruzar la medianoche|当地时间 · 可跨午夜|現地時間・日付をまたぐ設定も可能|Ortszeit · auch über Mitternacht|Heure locale · même après minuit|Hora local · inclusive após meia-noite");
        HoursSave.Content=I18n.T("save");
        NativeLabel.Text=L("Язык подсказок к картинкам|Picture hint language|Idioma de las pistas visuales|图片提示语言|画像のヒント言語|Sprache der Bildhinweise|Langue des indices visuels|Idioma das dicas visuais");
        StatsButton.Content=Glyph(StatsButton,"M3 3 V21 H22 M7 16 L11 10 15 13 21 5",StatsName);
    }
    static string StatsName=>L("Статистика|Statistics|Estadísticas|统计|統計|Statistik|Statistiques|Estatísticas");
    internal static string? Hint(Question q,string? native)
    {
        if(q.Picture==null)return q.Gloss;
        int n=Array.IndexOf(CatalogLibrary.Data.Languages,native);
        return Lexicon.Value.TryGetValue(q.Picture,out var words)?words[(n<0?CatalogLibrary.DisplayIndex:n)+1]:q.Gloss;
    }
    private static readonly Lazy<Dictionary<string,string[]>> Lexicon=new(()=>{
        using var r=new StreamReader(typeof(MainWindow).Assembly.GetManifestResourceStream("Mivu.lexicon")!);
        return r.ReadToEnd().Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r').Split('\t')).ToDictionary(x=>x[0]);
    });
}
