using System.Windows;
using System.Windows.Media;

namespace RecallBell;

public static class I18n
{
    public static string Language { get; set; } = "ru";
    public static readonly string[] Languages = ["ru", "en", "es", "zh", "ja", "de", "fr", "pt"];
    public static readonly string[] LanguageNames = ["Русский", "English", "Español", "简体中文", "日本語", "Deutsch", "Français", "Português"];
    private static readonly Dictionary<string, string[]> Strings = new()
    {
        ["popupSize"] = ["Размер окна вопроса", "Question window size", "Tamaño de la ventana", "问题窗口大小", "問題ウィンドウのサイズ"],
        ["small"] = ["Маленький", "Small", "Pequeño", "小", "小"],
        ["medium"] = ["Средний", "Medium", "Mediano", "中", "中"],
        ["large"] = ["Большой", "Large", "Grande", "大", "大"],
        ["tagline"] = ["Учите понемногу, запоминайте надолго", "Small moments, lasting memory", "Pequeños momentos, grandes recuerdos", "每天一点，记得更牢", "少しずつ、しっかり覚える"],
        ["import"] = ["＋  Загрузить TXT", "＋  Import TXT", "＋  Importar TXT", "＋  导入 TXT", "＋  TXT を読み込む"],
        ["topics"] = ["Темы", "Topics", "Temas", "主题", "テーマ"],
        ["noTopics"] = ["Добавьте первый файл с вопросами", "Add your first question file", "Añade tu primer archivo de preguntas", "添加第一个问题文件", "最初の問題ファイルを追加"],
        ["topicHint"] = ["Здесь появятся ваши темы. Один TXT-файл — одна тема.", "Your topics will appear here. One TXT file is one topic.", "Tus temas aparecerán aquí. Un TXT es un tema.", "主题会显示在这里。每个 TXT 文件对应一个主题。", "テーマはここに表示されます。TXT ファイル 1 つが 1 テーマです。"],
        ["selectedHint"] = ["Отмеченные темы участвуют в показе вопросов", "Questions come from selected topics", "Se mostrarán preguntas de los temas seleccionados", "仅显示已选主题的问题", "選択したテーマから問題を表示します"],
        ["questions"] = ["Вопросы", "Questions", "Preguntas", "问题", "問題"],
        ["chooseTopic"] = ["Выберите тему слева, чтобы просмотреть вопросы", "Select a topic to view its questions", "Elige un tema para ver sus preguntas", "选择主题以查看问题", "テーマを選ぶと問題が表示されます"],
        ["correctMarked"] = ["верные ответы отмечены зелёным", "correct answers are marked in green", "respuestas correctas en verde", "正确答案标为绿色", "正解は緑色で表示"],
        ["rename"] = ["Переименовать", "Rename", "Renombrar", "重命名", "名前を変更"],
        ["interval"] = ["Интервал показа", "Question interval", "Intervalo", "显示间隔", "表示間隔"],
        ["minutes"] = ["Минуты · 1–10080", "Minutes · 1–10080", "Minutos · 1–10080", "分钟 · 1–10080", "分 · 1–10080"],
        ["save"] = ["Сохранить", "Save", "Guardar", "保存", "保存"],
        ["showNow"] = ["Показать вопрос", "Show question", "Mostrar pregunta", "显示问题", "問題を表示"],
        ["format"] = ["Формат TXT", "TXT format", "Formato TXT", "TXT 格式", "TXT 形式"],
        ["autoClose"] = ["Автозакрытие · 3 сек", "Auto close · 3 sec", "Cerrar automáticamente · 3 s", "自动关闭 · 3 秒", "自動で閉じる · 3 秒"],
        ["sounds"] = ["Тихие звуки", "Soft sounds", "Sonidos suaves", "轻柔提示音", "やさしい通知音"],
        ["language"] = ["Язык", "Language", "Idioma", "语言", "言語"],
        ["theme"] = ["Оформление", "Theme", "Tema", "主题外观", "テーマ"],
        ["light"] = ["Светлая", "Light", "Claro", "浅色", "ライト"],
        ["dark"] = ["Тёмная", "Dark", "Oscuro", "深色", "ダーク"],
        ["neon"] = ["Неоновая", "Neon", "Neón", "霓虹", "ネオン"],
        ["forest"] = ["Лесная", "Forest", "Bosque", "森林", "フォレスト"],
        ["sand"] = ["Тёплая", "Warm", "Cálido", "暖色", "ウォーム"],
        ["loaded"] = ["Тем: {0} · выбрано: {1}", "Topics: {0} · selected: {1}", "Temas: {0} · elegidos: {1}", "主题：{0} · 已选：{1}", "テーマ：{0} · 選択：{1}"],
        ["questionCount"] = ["Вопросов: {0} · {1}", "Questions: {0} · {1}", "Preguntas: {0} · {1}", "问题：{0} · {1}", "問題：{0} · {1}"],
        ["enableTopic"] = ["Показывать вопросы этой темы", "Show this topic's questions", "Mostrar preguntas de este tema", "显示此主题的问题", "このテーマの問題を表示"],
        ["openTopic"] = ["Открыть вопросы", "View questions", "Ver preguntas", "查看问题", "問題を見る"],
        ["delete"] = ["Удалить тему", "Delete topic", "Eliminar tema", "删除主题", "テーマを削除"],
        ["deleteConfirm"] = ["Удалить тему «{0}»?", "Delete topic “{0}”?", "¿Eliminar el tema «{0}»?", "删除主题“{0}”？", "テーマ「{0}」を削除しますか？"],
        ["newName"] = ["Новое название темы", "New topic name", "Nuevo nombre del tema", "新的主题名称", "新しいテーマ名"],
        ["filesTitle"] = ["Выберите файлы с вопросами", "Select question files", "Elige archivos de preguntas", "选择问题文件", "問題ファイルを選択"],
        ["filesFilter"] = ["Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*", "Text files (*.txt)|*.txt|All files (*.*)|*.*", "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*", "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*", "テキストファイル (*.txt)|*.txt|すべてのファイル (*.*)|*.*"],
        ["importErrors"] = ["Ошибки импорта", "Import errors", "Errores de importación", "导入错误", "読み込みエラー"],
        ["invalidInterval"] = ["Введите число минут от 1 до 10080.", "Enter a number of minutes from 1 to 10080.", "Introduce un número de minutos entre 1 y 10080.", "请输入 1 到 10080 之间的分钟数。", "1～10080 の分数を入力してください。"],
        ["needTopic"] = ["Загрузите TXT-файл и отметьте хотя бы одну тему.", "Import a TXT file and select at least one topic.", "Importa un TXT y selecciona al menos un tema.", "请导入 TXT 文件并至少选择一个主题。", "TXT ファイルを読み込み、テーマを 1 つ以上選んでください。"],
        ["correct"] = ["Верно!", "Correct!", "¡Correcto!", "答对了！", "正解！"],
        ["incorrect"] = ["Неверно. Правильный ответ выделен зелёным.", "Not quite. The correct answer is green.", "No es correcto. La respuesta correcta está en verde.", "答错了。正确答案已标为绿色。", "残念。正解を緑色で表示しました。"],
        ["done"] = ["Готово", "Done", "Listo", "完成", "完了"],
        ["open"] = ["Открыть", "Open", "Abrir", "打开", "開く"],
        ["exit"] = ["Выход", "Exit", "Salir", "退出", "終了"],
        ["trayTitle"] = ["Mivu работает в трее", "Mivu is running in the tray", "Mivu sigue en la bandeja", "Mivu 正在托盘运行", "Mivu はトレイで動作中"],
        ["trayText"] = ["Дважды щёлкните значок для настроек. Выход — через меню значка.", "Double-click the icon for settings. Use its menu to exit.", "Haz doble clic en el icono para abrir. Sal desde su menú.", "双击图标打开设置，通过图标菜单退出。", "アイコンをダブルクリックして開き、メニューから終了します。"],
        ["saveError"] = ["Не удалось сохранить данные: {0}", "Could not save data: {0}", "No se pudieron guardar los datos: {0}", "无法保存数据：{0}", "データを保存できませんでした: {0}"],
        ["loadError"] = ["Не удалось прочитать настройки: {0}", "Could not read settings: {0}", "No se pudo leer la configuración: {0}", "无法读取设置：{0}", "設定を読み込めませんでした: {0}"],
        ["formatHelp"] = ["Один TXT-файл — одна тема. Название берётся из имени файла.\n\n1. Какой вариант верный?\nA. Первый\nB. Второй\nОтвет: B\n\n2. Следующий вопрос?\nA. Да\nB. Нет\nОтвет: A\n\nНужно от 2 до 5 вариантов A–E. Номера вопросов идут по порядку, начиная с 1.", "One TXT file is one topic. Its filename becomes the topic name.\n\n1. Which answer is correct?\nA. First\nB. Second\nAnswer: B\n\n2. Next question?\nA. Yes\nB. No\nAnswer: A\n\nUse 2–5 options A–E. Number questions in order, starting at 1.", "Un TXT es un tema. El nombre del archivo será el tema.\n\n1. ¿Cuál es la respuesta correcta?\nA. Primera\nB. Segunda\nAnswer: B\n\n2. ¿Otra pregunta?\nA. Sí\nB. No\nAnswer: A\n\nUsa de 2 a 5 opciones A–E. Numera las preguntas desde 1.", "每个 TXT 文件对应一个主题，文件名会成为主题名。\n\n1. 哪个答案正确？\nA. 第一个\nB. 第二个\nAnswer: B\n\n2. 下一个问题？\nA. 是\nB. 否\nAnswer: A\n\n每题使用 2–5 个选项 A–E，题号从 1 开始连续编号。", "TXT ファイル 1 つが 1 テーマです。ファイル名がテーマ名になります。\n\n1. 正しい答えは？\nA. 1 つ目\nB. 2 つ目\nAnswer: B\n\n2. 次の問題？\nA. はい\nB. いいえ\nAnswer: A\n\n選択肢は A–E の 2～5 個。問題番号は 1 から順番に付けます。"],
        ["parserEmpty"] = ["В файле нет вопросов.", "No questions found in the file.", "No hay preguntas en el archivo.", "文件中没有问题。", "ファイルに問題がありません。"],
        ["parserQuestion"] = ["Вопрос {0}", "Question {0}", "Pregunta {0}", "问题 {0}", "問題 {0}"],
        ["parserLine"] = ["строка {0}", "line {0}", "línea {0}", "第 {0} 行", "{0} 行目"],
        ["parserNoText"] = ["пустой текст", "empty question text", "texto vacío", "问题文本为空", "問題文が空です"],
        ["parserOptions"] = ["нужно от 2 до 5 вариантов", "use 2 to 5 options", "usa de 2 a 5 opciones", "需要 2 到 5 个选项", "選択肢は 2～5 個必要です"],
        ["parserAnswer"] = ["укажите существующий правильный вариант строкой «Ответ: B» или «Answer: B»", "mark an existing correct option with “Answer: B”", "indica una opción correcta existente con «Answer: B»", "请用“Answer: B”标记正确选项", "「Answer: B」で正解を指定してください"],
        ["parserNumber"] = ["ожидался номер вопроса {0}", "expected question number {0}", "se esperaba la pregunta número {0}", "应为问题编号 {0}", "問題番号 {0} が必要です"],
        ["parserFirst"] = ["сначала укажите номер и текст вопроса", "start with a question number and text", "comienza con un número y texto de pregunta", "请先输入问题编号和文本", "最初に問題番号と本文を入力してください"],
        ["parserAfter"] = ["вариант расположен после строки ответа", "an option appears after the answer line", "hay una opción después de la respuesta", "答案行之后出现了选项", "答えの行の後に選択肢があります"],
        ["parserOrder"] = ["варианты должны идти по порядку A, B, C, D, E", "options must be in A, B, C, D, E order", "las opciones deben seguir A, B, C, D, E", "选项必须按 A、B、C、D、E 排序", "選択肢は A、B、C、D、E の順にしてください"],
        ["parserDuplicate"] = ["ответ указан дважды", "answer is given twice", "la respuesta aparece dos veces", "答案重复标记", "答えが 2 回指定されています"],
        ["parserUnknown"] = ["неизвестная строка после вариантов", "unrecognized line after options", "línea desconocida después de las opciones", "选项后出现无法识别的行", "選択肢の後に不明な行があります"]
    };

    public static string T(string key, params object[] values)
    {
        var index = Array.IndexOf(Languages, Language);
        if (index < 0) index = 0;
        var text = index >= 5 ? ExtraLanguages.Find(key) : null;
        text ??= Strings.TryGetValue(key, out var variants) ? variants[index >= variants.Length ? 1 : index] : key;
        return values.Length == 0 ? text : string.Format(text, values);
    }
}

public static class ThemeManager
{
    public static readonly string[] Names = ["light", "dark", "mint", "neon", "sand", "forest"];
    private static readonly Dictionary<string,string[]> Colors = new(){
        ["light"] = ["#ffffff", "#f6f4ff", "#171831", "#62637b", "#6434de", "#ffffff", "#e5e3ef", "#e9e2ff", "#f6f4ff", "#ffffff", "#f6f4ff"],
        ["dark"] = ["#151b2b", "#20283c", "#f5f6ff", "#b6bfd8", "#a9baff", "#131932", "#38435c", "#374877", "#20283c", "#151b2b", "#20283c"],
        ["mint"] = ["#ffffff", "#eafaf6", "#102e30", "#496a68", "#00685f", "#ffffff", "#d6e9e5", "#c4efe5", "#eafaf6", "#ffffff", "#eafaf6"],
        ["neon"] = ["#30132f", "#401f3d", "#fff6ff", "#e0bfdc", "#f6a8ed", "#311128", "#654161", "#69375e", "#401f3d", "#30132f", "#401f3d"],
        ["sand"] = ["#fffcf8", "#fff2e5", "#38201a", "#7b574a", "#ad390c", "#ffffff", "#efded1", "#ffdec6", "#fff2e5", "#fffcf8", "#fff2e5"],
        ["forest"] = ["#161e21", "#202f2b", "#f1fff9", "#b0c8bf", "#92f4bd", "#10261e", "#384946", "#325846", "#202f2b", "#161e21", "#202f2b"],
    };
    private static readonly string[] Keys = ["WindowBg", "CardBg", "Ink", "Muted", "Accent", "AccentText", "Line", "SelectedBg", "RowBg", "InputBg", "PopupBg"];
    public static bool IsDark { get; private set; }

    public static void Apply(string name)
    {
        if (!Colors.TryGetValue(name, out var colors)) colors = Colors["light"];
        IsDark = name is "dark" or "neon" or "forest";
        for (var i = 0; i < Keys.Length; i++)
            System.Windows.Application.Current.Resources[Keys[i]] = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(colors[i]));
    }

    public static System.Windows.Media.Brush Get(string key) => (System.Windows.Media.Brush)System.Windows.Application.Current.Resources[key];
}
