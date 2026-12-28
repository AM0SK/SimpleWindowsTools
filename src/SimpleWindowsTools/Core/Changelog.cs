using System;

namespace SimpleWindowsTools.Core;

/// <summary>
/// "What's new" in the settings window, newest first. Add an entry for every version that ships —
/// the self-test fails if the newest one doesn't match the assembly version.
/// Each item is { Ukrainian, English }.
/// </summary>
public static class Changelog
{
    public sealed record Release(string Version, DateOnly Date, string[][] Items);

    public static readonly Release[] Releases =
    {
        new("0.10.1", new DateOnly(2026, 12, 28), new[]
        {
            new[] { "Виправлено: сполучення на кшталт Ctrl+` іноді спрацьовували від самої клавіші ` — застосунок пропускав відпускання Ctrl, наприклад на екрані блокування чи в запиті UAC",
                    "Fixed: shortcuts like Ctrl+` sometimes fired from the ` key alone — the app missed the release of Ctrl, for example on the lock screen or in a UAC prompt" },
        }),
        new("0.10.0", new DateOnly(2026, 12, 21), new[]
        {
            new[] { "Нова картка «Емодзі»: будь-яке емодзі на своє сполучення клавіш, у будь-якій розкладці. Популярні (👍, ❤️, 🔥, 😂…) додаються одним кліком, інші можна вставити або ввести кодом U+XXXX",
                    "New “Emoji” card: any emoji on your own shortcut, in any layout. Popular ones (👍, ❤️, 🔥, 😂…) are one click away, others can be pasted or typed as a U+XXXX code" },
        }),
        new("0.9.6", new DateOnly(2026, 12, 3), new[]
        {
            new[] { "Сполучення клавіш у налаштуваннях тепер завжди праворуч: у функцій — під перемикачем, у програм і символів — біля правого краю",
                    "Shortcuts in the settings are now always on the right: under the switch for features, at the right edge for apps and characters" },
            new[] { "Символи в рядках показано як значки, а інструменти скриншота — пунктиром з ручкою для перетягування, щоб їх не плутати з кнопками",
                    "Characters in the rows are shown as icons, and the screenshot tools have a dashed outline with a drag handle, so they don't look like buttons" },
            new[] { "Описи в картках закінчуються на одній лінії з відступом до правої колонки й ширшають разом із вікном",
                    "Card descriptions end on one line with a gap before the right column, and widen with the window" },
            new[] { "Прибрано значок олівця з сполучень клавіш — чипи стали компактнішими",
                    "The pencil icon is gone from the shortcut chips, so they're more compact" },
        }),
        new("0.9.5", new DateOnly(2026, 12, 3), new[]
        {
            new[] { "Прибрано блок «Закрити програму» з налаштувань і сполучення Ctrl+Alt+F12. Вийти можна з меню в треї",
                    "Removed the “Quit the app” block from the settings and the Ctrl+Alt+F12 shortcut. Quit from the tray menu" },
        }),
        new("0.9.4", new DateOnly(2026, 12, 3), new[]
        {
            new[] { "Плашка розкладки тепер без тіні",
                    "The layout pill no longer has a shadow" },
        }),
        new("0.9.3", new DateOnly(2026, 12, 3), new[]
        {
            new[] { "Опис плашки розкладки більше не перелічує конкретні мови",
                    "The layout pill description no longer lists specific languages" },
        }),
        new("0.9.2", new DateOnly(2026, 12, 3), new[]
        {
            new[] { "Пропущена мова тепер помітно перекреслена червоною рискою, а її чип виглядає вимкненим",
                    "A skipped language is now clearly crossed out with a red line, and its chip looks switched off" },
            new[] { "Вибраний варіант (мова інтерфейсу) позначено помітнішою галочкою в кружечку",
                    "The selected option (interface language) is marked with a bolder check in a circle" },
            new[] { "У «Налаштуваннях» з'явилося посилання «Повідомити про проблему або ідею» — відкриває заявку на GitHub з уже вписаними версіями програми й Windows",
                    "Settings now has a “Report a bug or suggest an idea” link: it opens a GitHub issue with the app and Windows versions already filled in" },
        }),
        new("0.9.1", new DateOnly(2026, 11, 27), new[]
        {
            new[] { "Вкладка «Програма» тепер називається «Налаштування», внизу — посилання на сторінку проєкту на GitHub",
                    "The “App” tab is now called “Settings”, with a link to the project's GitHub page at the bottom" },
        }),
        new("0.9.0",new DateOnly(2026, 11, 24), new[]
        {
            new[] { "Символи: будь-який символ на своє сполучення клавіш, рядків скільки завгодно. Популярні (тире, лапки, стрілки, ₴…) додаються одним кліком, інші — вставкою або кодом U+XXXX. Довге тире тепер перший рядок і працює як раніше",
                    "Characters: any character on your own shortcut, as many rows as you like. Popular ones (dashes, quotes, arrows, €…) are one click away, others can be pasted or typed as a U+XXXX code. The em dash is now the first row and works as before" },
        }),
        new("0.8.0", new DateOnly(2026, 11, 22), new[]
        {
            new[] { "Запуск програм: будь-яка програма, ярлик, файл чи тека за своїм сполученням клавіш. Рядків скільки завгодно",
                    "Launch apps: any program, shortcut, file or folder on your own shortcut, as many rows as you like" },
        }),
        new("0.7.1", new DateOnly(2026, 11, 21), new[]
        {
            new[] { "Коли оновлення вже знайдено, кнопки «Перевірити зараз» немає, а встановлюється найсвіжіша версія",
                    "When an update is on offer, “Check now” is hidden and the newest release is the one installed" },
        }),
        new("0.7.0", new DateOnly(2026, 11, 21), new[]
        {
            new[] { "Автоприховування панелі завдань гарячою клавішею (Ctrl+Alt+F8), також у меню трею",
                    "Taskbar auto-hide on a hotkey (Ctrl+Alt+F8), also in the tray menu" },
        }),
        new("0.6.3", new DateOnly(2026, 11, 20), new[]
        {
            new[] { "Світлу тему прибрано: програма знову лише темна",
                    "The light theme was removed: the app is dark only again" },
        }),
        new("0.6.2", new DateOnly(2026, 11, 20), new[]
        {
            new[] { "Інсталятор без зайвого кроку «Готово»: після оновлення програма одразу запускається, після першого встановлення відкриває налаштування",
                    "No extra “Done” step in the installer: after an update the app just starts, after a first install it opens its settings" },
        }),
        new("0.6.1", new DateOnly(2026, 11, 20), new[]
        {
            new[] { "Завантаження оновлення більше не зависає, якщо зв'язок завмер, і не запускає недокачаний файл",
                    "Downloading an update no longer hangs when the connection freezes, and a cut-off file is never started" },
        }),
        new("0.6.0", new DateOnly(2026, 11, 20), new[]
        {
            new[] { "Олівець у редакторі скриншотів (клавіша 6): малювання від руки, лінія згладжується",
                    "Pencil in the screenshot editor (key 6): freehand drawing with a smoothed line" },
            new[] { "Інструменти на панелі можна перетягувати мишкою — тут або в налаштуваннях. Клавіші 1–6 ідуть за порядком",
                    "Drag the toolbar tools to reorder them, in the editor or in settings. Keys 1–6 follow the order" },
            new[] { "Інтерфейс тепер українською та англійською, російську прибрано",
                    "The interface is now in Ukrainian and English; Russian was removed" },
            new[] { "Оновлення — внизу вкладки «Програма», історія оновлень згорнута",
                    "Updates moved to the bottom of the App tab, the update history is collapsed" },
        }),
        new("0.5.1", new DateOnly(2026, 11, 20), new[]
        {
            new[] { "Програма займає значно менше пам'яті й більше не «росте» після скриншотів і налаштувань",
                    "Uses much less memory and no longer grows after screenshots and the settings window" },
        }),
        new("0.5.0", new DateOnly(2026, 11, 20), new[]
        {
            new[] { "Світла тема. Типово тема як у Windows і перемикається разом із нею",
                    "Light theme. By default the theme follows Windows and switches along with it" },
            new[] { "Налаштування розділено на дві вкладки: «Функції» і «Програма»",
                    "Settings are split into two tabs: Features and App" },
            new[] { "Оновлення з GitHub: сповіщення про нову версію і встановлення в один клік. Можна вимкнути",
                    "Updates from GitHub: a notification about a new version and one-click install. Can be turned off" },
        }),
        new("0.4.0", new DateOnly(2026, 11, 20), new[]
        {
            new[] { "Інтерфейс українською та англійською. Мову можна обрати в налаштуваннях і в інсталяторі",
                    "Interface in Ukrainian and English. Pick the language in settings or in the installer" },
            new[] { "Розділ «Що нового» в налаштуваннях",
                    "This “What's new” section in settings" },
        }),
        new("0.3.1", new DateOnly(2026, 11, 20), new[]
        {
            new[] { "Мова, що пропускається (наприклад, UA), більше не блимає в плашці, коли вікно перемикається повільно",
                    "A skipped language (e.g. UA) no longer flashes in the pill when a window switches slowly" },
        }),
        new("0.3.0", new DateOnly(2026, 11, 19), new[]
        {
            new[] { "Розмиття в редакторі скриншотів: виділи область — її буде сховано. Коліщатко змінює силу",
                    "Blur in the screenshot editor: select an area to hide it. The wheel changes the strength" },
        }),
        new("0.2.0", new DateOnly(2026, 11, 19), new[]
        {
            new[] { "Інсталятор: ставить у Program Files, оновлює поверх, видаляється через «Програми»",
                    "Installer: goes to Program Files, updates in place, uninstalls from Apps" },
            new[] { "Автозапуск з Windows без вікна UAC",
                    "Starts with Windows without a UAC prompt" },
        }),
        new("0.1.0", new DateOnly(2026, 11, 19), new[]
        {
            new[] { "Перша версія: плашка розкладки, пропуск мов, блокування Win, довге тире, редактор скриншотів",
                    "First version: layout pill, language skipping, Win blocker, em dash, screenshot editor" },
        }),
    };
}
