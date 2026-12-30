using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Button = System.Windows.Controls.Button;
using TextBox = System.Windows.Controls.TextBox;
using ComboBox = System.Windows.Controls.ComboBox;

namespace RecallBell;

public static class LibraryText
{
    private static readonly Dictionary<string, string[]> Texts = new()
    {
        ["catalog"] = ["Каталог", "Catalog", "Catálogo", "目录", "カタログ"],
        ["guide"] = ["Формат TXT", "TXT format", "Formato TXT", "TXT 格式", "TXT 形式"],
        ["intro"] = ["Один файл — одна тема. Нумеруйте вопросы с 1, добавьте 2–5 вариантов A–E и укажите букву правильного ответа.", "One file per topic. Number questions from 1, add 2–5 options A–E and specify the correct letter.", "Un archivo por tema. Numera desde 1, añade 2–5 opciones A–E e indica la letra correcta.", "每个文件对应一个主题。从 1 开始编号，添加 2–5 个 A–E 选项并标明正确字母。", "1 ファイルが 1 テーマです。1 から番号を付け、A–E の選択肢を 2～5 個と正解の文字を指定します。"],
        ["advice"] = ["Совет для ИИ", "AI tip", "Consejo para IA", "AI 使用建议", "AI 活用のヒント"],
        ["tip"] = ["Отправьте этот запрос любому ИИ, заменив тему на свою. Сохраните результат в UTF-8 как .txt и загрузите в Mivu.", "Send this prompt to any AI and replace the topic. Save the result as a UTF-8 .txt file and import it into Mivu.", "Envía este texto a una IA y cambia el tema. Guarda el resultado en UTF-8 como .txt e impórtalo en Mivu.", "将此提示发给任意 AI 并替换主题。以 UTF-8 编码保存为 .txt 后导入 Mivu。", "この依頼文を AI に送り、テーマを変更してください。UTF-8 の .txt として保存し Mivu に読み込みます。"],
        ["prompt"] = ["Создай 10 вопросов по теме «МОЯ ТЕМА». Для каждого дай 4 варианта и один правильный. Используй строго этот шаблон, без Markdown и пояснений. Нумеруй с 1.\n\n", "Create 10 questions on “MY TOPIC”. Give 4 options and one correct answer each. Use this exact format without Markdown or explanations. Number from 1.\n\n", "Crea 10 preguntas sobre «MI TEMA». Da 4 opciones y una respuesta correcta. Usa este formato sin Markdown ni explicaciones. Numera desde 1.\n\n", "围绕“我的主题”创建 10 道题。每题 4 个选项，只有一个正确答案。严格使用此格式，不加 Markdown 或解释，从 1 编号。\n\n", "「私のテーマ」について問題を 10 問作成してください。各問に 4 選択肢と正解 1 つを付けます。説明や Markdown を省き、1 から番号を付けて次の形式を使ってください。\n\n"],
        ["copy"] = ["Копировать шаблон", "Copy template", "Copiar plantilla", "复制模板", "テンプレートをコピー"],
        ["copyPrompt"] = ["Копировать запрос для ИИ", "Copy AI prompt", "Copiar consulta para IA", "复制 AI 提示", "AI 依頼文をコピー"],
        ["copied"] = ["Скопировано", "Copied", "Copiado", "已复制", "コピーしました"],
        ["copyError"] = ["Не удалось скопировать. Попробуйте ещё раз.", "Could not copy. Please try again.", "No se pudo copiar. Inténtalo de nuevo.", "无法复制，请重试。", "コピーできませんでした。もう一度お試しください。"],
        ["search"] = ["Поиск по названию", "Search by title", "Buscar por título", "按名称搜索", "名前で検索"],
        ["category"] = ["Категория", "Category", "Categoría", "分类", "カテゴリー"],
        ["all"] = ["Все категории", "All categories", "Todas las categorías", "全部分类", "すべて"],
        ["science"] = ["Наука", "Science", "Ciencia", "科学", "科学"],
        ["language"] = ["Языки", "Languages", "Idiomas", "语言", "言語"],
        ["tech"] = ["Технологии", "Technology", "Tecnología", "技术", "技術"],
        ["geography"] = ["География", "Geography", "Geografía", "地理", "地理"],
        ["music"] = ["Музыка", "Music", "Música", "音乐", "音楽"],
        ["daily"] = ["Повседневные знания","Everyday skills","Vida cotidiana","生活技能","暮らし"],
        ["history"] = ["История","History","Historia","历史","歴史"],
        ["nature"] = ["Природа","Nature","Naturaleza","自然","自然"],
        ["games"] = ["Игры и спорт","Games and sports","Juegos y deportes","游戏和体育","ゲームとスポーツ"],
        ["culture"] = ["Культура", "Culture", "Cultura", "文化", "文化"],
        ["general"] = ["Без уровня", "Unlevelled", "Sin nivel", "无难度", "レベルなし"],
        ["easy"] = ["Лёгкий", "Easy", "Fácil", "简单", "初級"],
        ["medium"] = ["Средний", "Medium", "Medio", "中等", "中級"],
        ["hard"] = ["Сложный", "Hard", "Difícil", "困难", "上級"],
        ["junior"] = ["Junior", "Junior", "Junior", "初级开发", "ジュニア"],
        ["middle"] = ["Middle", "Middle", "Middle", "中级开发", "ミドル"],
        ["senior"] = ["Senior", "Senior", "Senior", "高级开发", "シニア"],
        ["questionLanguage"] = ["Язык вопросов", "Question language", "Idioma de preguntas", "问题语言", "問題の言語"],
        ["difficulty"] = ["Уровень", "Level", "Nivel", "难度", "難易度"],
        ["beginner"] = ["Начальный", "Beginner", "Inicial", "入门", "初級"],
        ["intermediate"] = ["Средний", "Intermediate", "Intermedio", "中级", "中級"],
        ["allLevels"] = ["Все уровни", "All levels", "Todos los niveles", "全部难度", "すべての難易度"],
        ["local"] = ["Все наборы доступны без интернета.", "All sets are available offline.", "Todos los conjuntos funcionan sin conexión.", "所有题集均可离线使用。", "すべての問題集をオフラインで利用できます。"],
        ["empty"] = ["Ничего не найдено", "No results", "Sin resultados", "无结果", "該当なし"],
        ["add"] = ["Добавить в темы", "Add to topics", "Añadir a temas", "添加到主题", "テーマに追加"],
        ["added"] = ["Уже добавлено", "Already added", "Ya añadido", "已添加", "追加済み"],
        ["scienceTitle"] = ["Основы астрономии", "Astronomy basics", "Astronomía básica", "天文学基础", "天文学の基礎"],
        ["languageTitle"] = ["Английские слова", "English vocabulary", "Vocabulario inglés", "英语词汇", "英単語"],
        ["techTitle"] = ["Основы программирования", "Programming basics", "Programación básica", "编程基础", "プログラミングの基礎"],
    };
    public static string T(string key)
    {
        int i = Math.Max(0, Array.IndexOf(I18n.Languages, I18n.Language));
        return (i >= 5 ? ExtraLanguages.Find("lib:" + key) : null) ?? Texts[key][i >= 5 ? 1 : i];
    }
    public static string Template
    {
        get
        {
            string[] samples = [
                "Столица Италии?|Париж|Рим|Столица Франции?",
                "What is the capital of Italy?|Paris|Rome|What is the capital of France?",
                "¿Cuál es la capital de Italia?|París|Roma|¿Cuál es la capital de Francia?",
                "意大利的首都是哪里？|巴黎|罗马|法国的首都是哪里？",
                "イタリアの首都は？|パリ|ローマ|フランスの首都は？",
                "Was ist die Hauptstadt Italiens?|Paris|Rom|Was ist die Hauptstadt Frankreichs?",
                "Quelle est la capitale de l’Italie ?|Paris|Rome|Quelle est la capitale de la France ?",
                "Qual é a capital da Itália?|Paris|Roma|Qual é a capital da França?"
            ];
            var x = samples[Math.Max(0,Array.IndexOf(I18n.Languages,I18n.Language))].Split('|');
            string marker = I18n.Language == "ru" ? "Ответ" : "Answer";
            return $"1. {x[0]}\nA. {x[1]}\nB. {x[2]}\n{marker}: B\n\n2. {x[3]}\nA. {x[1]}\nB. {x[2]}\n{marker}: A";
        }
    }

}

public partial class MainWindow
{
    private static TextBlock LabelText(string text, double size = 14) => new()
    {
        Text = text, FontSize = size, Foreground = ThemeManager.Get("Ink"),
        TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10)
    };
    private Window Dialog(string title, double width, double height, UIElement content) => new()
    {
        Title = title, Width = width, Height = height, Owner = this,
        WindowStartupLocation = WindowStartupLocation.CenterOwner,
        Background = ThemeManager.Get("CardBg"), Content = content
    };
    internal Window CreateAbout()
    {
        var panel=new StackPanel{Margin=new Thickness(26)};
        var version=typeof(App).Assembly.GetName().Version!.ToString(3);
        panel.Children.Add(new Logo{Width=54,Height=54,HorizontalAlignment=System.Windows.HorizontalAlignment.Center});
        foreach(var line in new[]{"Mivu  "+version,L("Разработчик|Developer|Desarrollador|开发者|開発元|Entwickler|Développeur|Desenvolvedor")+" · VibeForgeLab"}){
            var label=LabelText(line,line.StartsWith("Mivu")?23:15);
            label.TextAlignment=TextAlignment.Center;
            label.Margin=new Thickness(0,12,0,0);
            panel.Children.Add(label);
        }
        const string url="https://github.com/VibeForgeLab/Mivu";
        var link=new Button{Content="GitHub  ↗",ToolTip=url,Margin=new Thickness(0,20,0,0),Background=ThemeManager.Get("Accent"),Foreground=ThemeManager.Get("AccentText")};
        link.Click+=(_,_)=>{
            try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url){UseShellExecute=true});}
            catch{Notice(url,"Mivu");}
        };
        panel.Children.Add(link);
        var dialog=Dialog(AboutButton.Content.ToString()!,390,320,panel);
        dialog.SizeToContent=SizeToContent.Height;
        dialog.ResizeMode=ResizeMode.NoResize;
        return dialog;
    }
    private void About_Click(object sender,RoutedEventArgs e)=>CreateAbout().ShowDialog();

    private void Terms_Click(object sender,RoutedEventArgs e)
    {
        using var reader=new System.IO.StreamReader(typeof(MainWindow).Assembly.GetManifestResourceStream("Mivu.terms."+I18n.Language+".txt")!);
        var text=new TextBox{Text=reader.ReadToEnd(),IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Margin=new Thickness(16),Padding=new Thickness(16)};
        Dialog(TermsButton.Content.ToString()!,Math.Min(680,SystemParameters.WorkArea.Width-36),Math.Min(680,SystemParameters.WorkArea.Height-42),text).ShowDialog();
    }

    private void ShowFormatGuide()
    {
        var panel = new StackPanel { Margin = new Thickness(22) };
        panel.Children.Add(LabelText(LibraryText.T("guide"), 22));
        panel.Children.Add(LabelText(LibraryText.T("intro")));
        var template = new TextBox { Text = LibraryText.Template, IsReadOnly = true, AcceptsReturn = true,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MinHeight = 165, TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(template);
        var copy = new Button { Content = LibraryText.T("copy"), Margin = new Thickness(0, 10, 0, 16) };
        void CopyText(string value, Button button, string original)
        {
            try { System.Windows.Clipboard.SetText(value); button.Content = LibraryText.T("copied"); }
            catch (Exception) { Notice(LibraryText.T("copyError"), LibraryText.T("guide")); }
        }
        copy.Click += (_, _) => CopyText(LibraryText.Template, copy, LibraryText.T("copy"));
        panel.Children.Add(copy);
        panel.Children.Add(LabelText(LibraryText.T("advice"), 17));
        panel.Children.Add(LabelText(LibraryText.T("tip")));
        var prompt = new Button { Content = LibraryText.T("copyPrompt") };
        prompt.Click += (_, _) => CopyText(LibraryText.T("prompt") + LibraryText.Template, prompt, LibraryText.T("copyPrompt"));
        panel.Children.Add(prompt);
        Dialog(LibraryText.T("guide"), 520, 610, new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }).ShowDialog();
    }

}
