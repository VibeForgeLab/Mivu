<h1 align="center"><img src="src/Assets/mivu-logo.png" width="56" alt=""><br>Mivu</h1>
<p align="center"><b>Короткие паузы. Знания надолго.</b></p>
<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe"><img alt="Скачать для Windows · Windows 10 / 11 x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-3574d4?style=for-the-badge" title="Скачать для Windows"></a></p>

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md) · **[Релизы](https://github.com/VibeForgeLab/Mivu/releases)**

https://github.com/user-attachments/assets/2e4b3b6c-5e4a-4cc9-b20c-1b456282e37d

<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4">Скачать видео · MP4</a></p>

Проводишь много времени за компьютером, а на учёбу всё не хватает времени? Mivu помогает найти место для коротких повторений в течение дня. Выбери темы, настрой частоту вопросов и подстрой обучение под свой график.

## Что нового в Mivu 1.6

**100 тем · 260 наборов · 32 112 заданий на каждом языке интерфейса.** Встроенный каталог работает без интернета. Найдите тему, выберите уровень и добавьте набор в свои вопросы. Можно учить флаги и столицы, решать задачи по физике и химии, практиковаться в Python, C# и командах Linux, изучать сольфеджио и историю живописи.

- Восемь языков, по 711 карточек на каждый. Выберите слово по картинке и посмотрите перевод после ответа. Уровни A1–C2 условные. Упражнений на грамматику нет.
- Теперь можно добавить сразу несколько уровней одной темы. Расширили практику Bash и исправили чередование вопросов с одинаковым заголовком.
- При первом запуске уже есть одна тема для примера. В справке можно скопировать шаблон для своих TXT. Напоминание о работе в трее появляется один раз за всё время использования профиля.

[Все наборы](catalog/inventory.tsv) · [1.6.0](https://github.com/VibeForgeLab/Mivu/releases/tag/v1.6.0) · [©](src/Assets/catalog-notices.txt)

## Запуск

**1. [Скачать для Windows · MivuSetup.exe](https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe)**

Запусти **MivuSetup.exe**. Внутри уже есть .NET. Программа установится для твоей учётной записи. У установщика пока нет сертификата издателя, поэтому Windows может показать предупреждение SmartScreen.

Проверено на Windows 11. Сборка рассчитана и на Windows 10 версии 1809 и новее, но там ещё не тестировалась.

<details>
<summary>2. Другой вариант · ZIP</summary>

Скачайте и распакуйте [Mivu 1.6 ZIP](https://github.com/VibeForgeLab/Mivu/releases/download/v1.6.0/Mivu-1.6.zip), затем запустите `Mivu.exe` из распакованной папки. Файлы должны лежать рядом. Нужен Windows 10/11 x64 и .NET Desktop Runtime 10 с сайта [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0).

</details>

## Твои темы и твой ритм

Добавляй собственные списки из TXT — для изучения языков, подготовки к экзаменам, теории вождения или любой другой темы. Выбирай светлое, тёмное, неоновое, лесное или тёплое оформление, меняй размер карточки и сразу проверяй ответы возле панели задач.

![Mivu · Windows 11](docs/images/Desktop.png)

### Обновления

Раз в день Mivu проверяет GitHub. Нажми **Да**, чтобы скачать и проверить обновление, а затем перезапустить программу. Для ручной проверки сними галочку **Проверять ежедневно**. При обновлении ZIP-версии Mivu установится в профиль пользователя.

<details>
<summary>Mivu 1.5 · Обновления</summary>

![Mivu](docs/images/Dark.png)

</details>


## Импорт вопросов

Нажмите **Загрузить TXT** и выберите файлы UTF-8. Каждый файл становится темой. Пример есть в [example.txt](example.txt).

```text
1. Какая планета ближе всего к Солнцу?
A. Венера
B. Меркурий
C. Марс
Ответ: B
```

Нумеруйте вопросы подряд с 1. Укажите 2–5 вариантов A–E и правильный вариант строкой `Ответ: B`. Язык интерфейса не переводит вопросы.

При закрытии главного окна Mivu остаётся в трее. Для выхода используйте меню значка.

## Сборка

Установите .NET 10 SDK на Windows. Из корня репозитория выполните `dotnet build src/RecallBell.csproj -c Release`. EXE появится в `src/bin/Release/net10.0-windows/`.

## Лицензия

[English](LICENSE) · [Русский](LICENSE.ru.md) · [Español](LICENSE.es.md) · [简体中文](LICENSE.zh.md) · [日本語](LICENSE.ja.md)
