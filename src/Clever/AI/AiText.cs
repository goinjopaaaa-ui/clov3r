using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Clever.CommonData;

namespace Clever.AI;

internal static class AiText
{
	public static string Lang
	{
		get
		{
			try
			{
				string l = Configurations.Get?.Language;
				if (l == "en" || l == "ua" || l == "ru")
				{
					return l;
				}
			}
			catch
			{
			}
			return "ru";
		}
	}

	public static string Pick(string ru, string ua, string en)
	{
		switch (Lang)
		{
		case "en":
			return en;
		case "ua":
			return ua;
		default:
			return ru;
		}
	}

	public static bool IsRu => Lang == "ru";

	public static string TabTitle => Pick("ИИ-помощник", "ШІ-помічник", "AI Assistant");

	public static string TabSettings => Pick("Настройки", "Налаштування", "Settings");

	public static string ThemeToLight => Pick("☀ Светлая тема", "☀ Світла тема", "☀ Light theme");

	public static string ThemeToDark => Pick("☾ Тёмная тема", "☾ Темна тема", "☾ Dark theme");

	public static string ThemeToLightTip => Pick("Переключить на светлую тему", "Перемкнути на світлу тему", "Switch to light theme");

	public static string ThemeToDarkTip => Pick("Переключить на тёмную тему", "Перемкнути на темну тему", "Switch to dark theme");

	public static string WindowTitle => Pick("ИИ-помощник Clov3r", "ШІ-помічник Clov3r", "Clov3r AI Assistant");

	public static string HeaderTitle => Pick("ИИ-помощник по Clov3r", "ШІ-помічник з Clov3r", "Clov3r AI Assistant");

	public static string HeaderSub => Pick("Отвечает по официальной справке Clov3r · офлайн и с бесплатными ИИ", "Відповідає за офіційною довідкою Clov3r · офлайн і з безкоштовними ШІ", "Answers from the official Clov3r help · offline and with free AI");

	public static string SettingsButton => Pick("Настройки", "Налаштування", "Settings");

	public static string ClearButton => Pick("Очистить чат", "Очистити чат", "Clear chat");

	public static string SendButton => Pick("Отправить", "Надіслати", "Send");

	public static string StopButton => Pick("Стоп", "Стоп", "Stop");

	public static string InputHint => Pick("Напишите вопрос о Clov3r... (Ctrl+Enter — отправить)", "Напишіть питання про Clov3r... (Ctrl+Enter — надіслати)", "Ask a question about Clov3r... (Ctrl+Enter to send)");

	public static string IncludeCode => Pick("Учитывать код из редактора", "Враховувати код із редактора", "Include editor code");

	public static string YouLabel => Pick("Вы", "Ви", "You");

	public static string AssistantLabel => Pick("ИИ-помощник", "ШІ-помічник", "AI Assistant");

	public static string ProviderFieldLabel => Pick("Провайдер ИИ:", "Провайдер ШІ:", "AI provider:");

	public static string ModelLabel => Pick("Модель (необязательно):", "Модель (необов'язково):", "Model (optional):");

	public static string BaseUrlLabel => Pick("Base URL:", "Base URL:", "Base URL:");

	public static string ApiKeyLabel => Pick("API-ключ:", "API-ключ:", "API key:");

	public static string SaveButton => Pick("Сохранить настройки", "Зберегти налаштування", "Save settings");

	public static string SavedText => Pick("Настройки сохранены", "Налаштування збережено", "Settings saved");

	public static string SettingsThemeCaption => Pick("Тема:", "Тема:", "Theme:");

	public static string SettingsThemeDark => Pick("☾ Тёмная", "☾ Темна", "☾ Dark");

	public static string SettingsThemeLight => Pick("☀ Светлая", "☀ Світла", "☀ Light");

	public static string SettingsThemeDarkTip => Pick("Тёмная тема оформления Clov3r", "Темна тема оформлення Clov3r", "Clov3r dark color theme");

	public static string SettingsThemeLightTip => Pick("Светлая тема оформления Clov3r", "Світла тема оформлення Clov3r", "Clov3r light color theme");

	public static string SettingsThemeSection => Pick("Тема оформления", "Тема оформлення", "Color theme");

	public static string SettingsThemeHint => Pick("Применяется сразу, без перезапуска", "Застосовується одразу, без перезапуску", "Applies instantly, no restart needed");

	public static string SettingsAiSection => Pick("ИИ-помощник", "ШІ-помічник", "AI assistant");

	public static string SettingsAiButton => Pick("Настройки ИИ ▾", "Налаштування ШІ ▾", "AI settings ▾");

	public static string SettingsAiTip => Pick("Показать или скрыть настройки ИИ-помощника", "Показати або сховати налаштування ШІ-помічника", "Show or hide the AI assistant settings");

	public static string SettingsEditorColors => Pick("Цвета редактора…", "Кольори редактора…", "Editor colors…");

	public static string SettingsEditorColorsTip => Pick("Настроить цвета редактора и подсветки синтаксиса", "Налаштувати кольори редактора та підсвічування синтаксису", "Configure editor and syntax highlighting colors");

	public static string SettingsLanguage => Pick("Язык интерфейса…", "Мова інтерфейсу…", "Interface language…");

	public static string SettingsLanguageTip => Pick("Выбрать язык интерфейса Clov3r", "Вибрати мову інтерфейсу Clov3r", "Choose the Clov3r interface language");

	public static string SettingsOpenChat => Pick("Открыть чат с ИИ", "Відкрити чат із ШІ", "Open AI chat");

	public static string SettingsChatTip => Pick("Открыть окно ИИ-помощника Clov3r", "Відкрити вікно ШІ-помічника Clov3r", "Open the Clov3r AI assistant window");

	public static string SettingsThemeModern => Pick("✦ Современная", "✦ Сучасна", "✦ Modern");

	public static string SettingsThemeModernTip => Pick("Современная тема Clov3r: тёмная палитра с фиолетовыми акцентами и увеличением кнопок при наведении", "Сучасна тема Clov3r: темна палітра з фіолетовими акцентами та збільшенням кнопок при наведенні", "Clov3r modern theme: dark palette with violet accents and hover zoom");

	public static string SettingsThemeModernHint => Pick("Современная: тёмная палитра с акцентами и увеличением при наведении", "Сучасна: темна палітра з акцентами та збільшенням при наведенні", "Modern: dark palette with accents and hover zoom");

	public static string SettingsThemeAccentSection => Pick("Цвет акцента (для современной темы)", "Колір акценту (для сучасної теми)", "Accent color (for the modern theme)");

	public static string SettingsThemeAccentTip => Pick("Цвет акцентов, ссылок, выделения и палитры редактора в современной теме", "Колір акцентів, посилань, виділення та палітри редактора в сучасній темі", "Color of accents, links, selection and the editor palette in the modern theme");

	public static string AccentName(string id)
	{
		switch (id)
		{
		case "blue":
			return Pick("Синий", "Синій", "Blue");
		case "emerald":
			return Pick("Изумрудный", "Смарагдовий", "Emerald");
		case "orange":
			return Pick("Оранжевый", "Помаранчевий", "Orange");
		case "pink":
			return Pick("Розовый", "Рожевий", "Pink");
		default:
			return Pick("Фиолетовый", "Фіолетовий", "Violet");
		}
	}

	public static string SettingsAutoSave => Pick("Автосохранение (каждые 20 с)", "Автосохранення (кожні 20 с)", "Autosave (every 20 s)");

	public static string SettingsAutoSaveTip => Pick("Автоматически сохранять изменённые программы и черновики; после сбоя черновики можно восстановить при запуске", "Автоматично зберігати змінені програми та чернетки; після збою чернетки можна відновити під час запуску", "Automatically save modified programs and drafts; after a crash drafts can be restored at startup");

	public static string AutoSavedStatus(int count)
	{
		return Pick("Автосохранение: сохранено программ — " + count, "Автосохранення: збережено програм — " + count, "Autosave: saved programs — " + count);
	}

	public static string RecoveryTitle => Pick("Восстановление черновиков", "Відновлення чернеток", "Recover drafts");

	public static string RecoveryHint => Pick("Найдены несохранённые черновики после прошлого сеанса. Отметьте программы, которые нужно восстановить:", "Знайдено незбережені чернетки після попереднього сеансу. Позначте програми, які потрібно відновити:", "Unsaved drafts from the previous session were found. Check the programs you want to restore:");

	public static string RecoveryRestore => Pick("Восстановить выбранные", "Відновити вибрані", "Restore selected");

	public static string RecoveryDeleteAll => Pick("Удалить все", "Видалити всі", "Delete all");

	public static string RecoveryLater => Pick("Позже", "Пізніше", "Later");

	public static string RecoveryNoPath => Pick("новый файл (ещё не сохранён на диск)", "новий файл (ще не збережений на диск)", "new file (not saved to disk yet)");

	public static string ApplyButton => Pick("Применить…", "Застосувати…", "Apply…");

	public static string ApplyDialogTitle => Pick("Применить правку ИИ", "Застосувати правку ШІ", "Apply AI edit");

	public static string ApplyHint => Pick("Проверьте результат и выберите, как вставить код из ответа ИИ. Изменение можно отменить в редакторе (Ctrl+Z).", "Перевірте результат і виберіть, як вставити код із відповіді ШІ. Зміну можна скасувати в редакторі (Ctrl+Z).", "Review the result and choose how to insert the code from the AI answer. You can undo it in the editor (Ctrl+Z).");

	public static string ApplyHeaderFor(string programName)
	{
		string suffix = string.IsNullOrWhiteSpace(programName) ? "" : " — " + programName;
		return Pick("Правка от ИИ-помощника", "Правка від ШІ-помічника", "Edit from the AI assistant") + suffix;
	}

	public static string ApplyModeSelection => Pick("Заменить выделение", "Замінити виділене", "Replace selection");

	public static string ApplyModeInsert => Pick("Вставить в позицию курсора", "Вставити в позицію курсора", "Insert at caret");

	public static string ApplyModeAll => Pick("Заменить всю программу", "Замінити всю програму", "Replace whole program");

	public static string ApplyBefore => Pick("До", "До", "Before");

	public static string ApplyAfter => Pick("После", "Після", "After");

	public static string ApplyConfirm => Pick("Применить", "Застосувати", "Apply");

	public static string ApplyCancel => Pick("Отмена", "Скасувати", "Cancel");

	public static string ApplySummary(int beforeLen, int afterLen)
	{
		return Pick("Символов в программе: было " + beforeLen + ", станет " + afterLen, "Символів у програмі: було " + beforeLen + ", стане " + afterLen, "Program length: " + beforeLen + " → " + afterLen);
	}

	public static string ApplyNoCode => Pick("В этом ответе нет блока кода, который можно применить.", "У цій відповіді немає блоку коду, який можна застосувати.", "This answer has no code block to apply.");

	public static string ApplyNoProgram => Pick("Нет открытой программы: откройте вкладку с кодом и повторите.", "Немає відкритої програми: відкрийте вкладку з кодом і повторіть.", "No open program: open a code tab and try again.");

	public static string ApplyDone(string programName)
	{
		return Pick("Правка применена к программе " + programName + ". Отменить можно в редакторе: Ctrl+Z.", "Правку застосовано до програми " + programName + ". Скасувати можна в редакторі: Ctrl+Z.", "The edit was applied to " + programName + ". Undo in the editor: Ctrl+Z.");
	}

	public static string MonitorTitle => Pick("Монитор EV3", "Монітор EV3", "EV3 Monitor");

	public static string MonitorButtonTooltip => Pick("Открыть монитор EV3: заряд батареи, моторы и датчики (USB / Bluetooth / демо-режим)", "Відкрити монітор EV3: заряд батареї, мотори та датчики (USB / Bluetooth / демо-режим)", "Open the EV3 monitor: battery, motors and sensors (USB / Bluetooth / demo mode)");

	public static string MonitorSubtitle => Pick("Следит за подключённым EV3: батарея, моторы и датчики. Подключение по USB или Bluetooth; есть демо-режим для проверки без робота.", "Стежить за підключеним EV3: батарея, мотори та датчики. Підключення через USB або Bluetooth; є демо-режим для перевірки без робота.", "Watches the connected EV3: battery, motors and sensors. Connects over USB or Bluetooth; includes a demo mode for testing without a robot.");

	public static string MonitorModeLabel => Pick("Подключение:", "Підключення:", "Connection:");

	public static string MonitorModeAuto => Pick("Авто (USB / Bluetooth)", "Авто (USB / Bluetooth)", "Auto (USB / Bluetooth)");

	public static string MonitorModeUsb => "USB";

	public static string MonitorModeBluetooth => "Bluetooth";

	public static string MonitorModeDemo => Pick("Демо-режим", "Демо-режим", "Demo mode");

	public static string MonitorModeDemoTip => Pick("Симуляция данных без реального робота", "Симуляція даних без реального робота", "Simulated data without a real robot");

	public static string MonitorRefresh => Pick("Обновить", "Оновити", "Refresh");

	public static string MonitorDisconnect => Pick("Отключить", "Відключити", "Disconnect");

	public static string MonitorStatusIdle => Pick("Не подключено. Нажмите «Обновить» или выберите режим подключения.", "Не підключено. Натисніть «Оновити» або виберіть режим підключення.", "Not connected. Press Refresh or pick a connection mode.");

	public static string MonitorStatusSearching => Pick("Поиск EV3… Проверяем USB и Bluetooth (это может занять несколько секунд).", "Пошук EV3… Перевіряємо USB і Bluetooth (це може зайняти кілька секунд).", "Looking for an EV3… Checking USB and Bluetooth (this can take a few seconds).");

	public static string MonitorStatusConnected(string transport, string deviceName)
	{
		string suffix = string.IsNullOrEmpty(deviceName) ? "" : " · " + deviceName;
		return Pick("Подключено: " + transport + suffix + ". Данные обновляются автоматически.", "Підключено: " + transport + suffix + ". Дані оновлюються автоматично.", "Connected: " + transport + suffix + ". Data refreshes automatically.");
	}

	public static string MonitorStatusDemo => Pick("Демо-режим: показаны имитированные данные, робот не опрашивается.", "Демо-режим: показані імітовані дані, робот не опитується.", "Demo mode: simulated data is shown, no robot is polled.");

	public static string MonitorStatusNotFound(string mode)
	{
		if (mode == "usb")
		{
			return Pick("EV3 не найден по USB. Подключите кабель, включите робота и нажмите «Обновить».", "EV3 не знайдено через USB. Підключіть кабель, увімкніть робота та натисніть «Оновити».", "No EV3 found over USB. Connect the cable, turn the robot on and press Refresh.");
		}
		if (mode == "bluetooth")
		{
			return Pick("EV3 не найден по Bluetooth. Включите робота, проверьте сопряжение и нажмите «Обновить».", "EV3 не знайдено через Bluetooth. Увімкніть робота, перевірте сполучення та натисніть «Оновити».", "No EV3 found over Bluetooth. Turn the robot on, check pairing and press Refresh.");
		}
		return Pick("EV3 не найден (USB / Bluetooth). Подключите робота и нажмите «Обновить».", "EV3 не знайдено (USB / Bluetooth). Підключіть робота та натисніть «Оновити».", "No EV3 found (USB / Bluetooth). Connect the robot and press Refresh.");
	}

	public static string MonitorStatusError(string detail)
	{
		return Pick("Ошибка связи с EV3: " + detail + ". Проверьте подключение и нажмите «Обновить».", "Помилка зв'язку з EV3: " + detail + ". Перевірте підключення та натисніть «Оновити».", "EV3 communication error: " + detail + ". Check the connection and press Refresh.");
	}

	public static string MonitorStatusDisconnected => Pick("Отключено.", "Відключено.", "Disconnected.");

	public static string MonitorTransport(string info)
	{
		string value = info ?? "";
		if (value == "panel")
		{
			return Pick("подключение из панели EV3", "підключення з панелі EV3", "connection from the EV3 panel");
		}
		if (value == "demo")
		{
			return Pick("Демо-режим (симуляция)", "Демо-режим (симуляція)", "Demo mode (simulated)");
		}
		if (value == "usb")
		{
			return "USB";
		}
		if (value.StartsWith("bluetooth:", StringComparison.OrdinalIgnoreCase))
		{
			return "Bluetooth · " + value.Substring("bluetooth:".Length);
		}
		if (string.IsNullOrEmpty(value))
		{
			return Pick("нет данных", "немає даних", "no data");
		}
		return value;
	}

	public static string MonitorFirmware(string os) => Pick("ОС EV3: ", "ОС EV3: ", "EV3 OS: ") + os;

	public static string MonitorBatteryLabel => Pick("Батарея", "Батарея", "Battery");

	public static string MonitorVoltage(double v) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}", v) + Pick(" В", " В", " V");

	public static string MonitorCurrent(double a) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}", a) + Pick(" А", " А", " A");

	public static string MonitorMotorsHeader => Pick("Моторы (порты A–D)", "Мотори (порти A–D)", "Motors (ports A–D)");

	public static string MonitorSensorsHeader => Pick("Датчики (порты 1–4)", "Датчики (порти 1–4)", "Sensors (ports 1–4)");

	public static string MonitorMotorFallback => Pick("Мотор", "Мотор", "Motor");

	public static string MonitorSensorFallback => Pick("Датчик", "Датчик", "Sensor");

	public static string MonitorNoDevice => Pick("Нет устройства", "Немає пристрою", "No device");

	public static string MonitorPortFree => Pick("порт свободен", "порт вільний", "port is free");

	public static string MonitorMotorRunning => Pick("работает", "працює", "running");

	public static string MonitorMotorStopped => Pick("остановлен", "зупинений", "stopped");

	public static string MonitorSensorReady => Pick("подключён", "підключений", "connected");

	public static string MonitorUpdated(string time) => Pick("Обновлено: ", "Оновлено: ", "Updated: ") + time;

	public static string MonitorFooterHint => Pick("Опрос ~2 раза в секунду · только чтение, команды роботу не отправляются", "Опитування ~2 рази на секунду · лише читання, команди роботу не надсилаються", "Polling ~2 times per second · read-only, no commands are sent to the robot");

	public static string SettingsZoomLabel => Pick("Масштаб редактора:", "Масштаб редактора:", "Editor zoom:");

	public static string SettingsZoomOutTip => Pick("Уменьшить шрифт редактора", "Зменшити шрифт редактора", "Decrease editor font size");

	public static string SettingsZoomInTip => Pick("Увеличить шрифт редактора", "Збільшити шрифт редактора", "Increase editor font size");

	public static string SettingsZoomReset => Pick("↺ 100%", "↺ 100%", "↺ 100%");

	public static string SettingsZoomResetTip => Pick("Сбросить масштаб (100%)", "Скинути масштаб (100%)", "Reset zoom (100%)");

	public static string SettingsZoomHint => Pick("Ctrl+колесо — быстрее", "Ctrl+колесо — швидше", "Ctrl+wheel — quicker");

	public static string GotoLineTitle => Pick("Перейти к строке", "Перейти до рядка", "Go to line");

	public static string GotoLineMenu => Pick("Перейти к строке…", "Перейти до рядка…", "Go to line…");

	public static string GotoLinePrompt => Pick("Номер строки:", "Номер рядка:", "Line number:");

	public static string GotoLineError => Pick("Введите число от 1 до {0}", "Введіть число від 1 до {0}", "Enter a number from 1 to {0}");

	public static string GotoLineOk => Pick("Перейти", "Перейти", "Go");

	public static string GotoLineCancel => Pick("Отмена", "Скасувати", "Cancel");

	public static string AskAboutMenu => Pick("Спросить ИИ о выделенном", "Запитати ШІ про виділене", "Ask AI about selection");

	public static string AskAboutPrompt => Pick("Объясни, пожалуйста, этот фрагмент кода из Clov3r и подскажи, как его улучшить:", "Поясни, будь ласка, цей фрагмент коду з Clov3r і підкажи, як його покращити:", "Please explain this Clov3r code fragment and suggest how to improve it:");

	public static string AskAboutNoSelection => Pick("Расскажи, как пользоваться редактором кода Clov3r, и перечисли основные горячие клавиши.", "Розкажи, як користуватися редактором коду Clov3r, і перелічи основні гарячі клавіші.", "Tell me how to use the Clov3r code editor and list the main hotkeys.");

	public static string StatusCaret(int line, int column, int selected, int zoom)
	{
		int percent = 100 + zoom * 10;
		if (Lang == "en")
		{
			return string.Format("Ln {0}, Col {1}{2}  |  {3}%", line, column, (selected > 0) ? string.Format("  |  Selected: {0}", selected) : "", percent);
		}
		if (Lang == "ua")
		{
			return string.Format("Ряд {0}, стовп. {1}{2}  |  {3}%", line, column, (selected > 0) ? string.Format("  |  Виділено: {0}", selected) : "", percent);
		}
		return string.Format("Стр {0}, стлб {1}{2}  |  {3}%", line, column, (selected > 0) ? string.Format("  |  Выделено: {0}", selected) : "", percent);
	}

	public static string ThinkingText => Pick("Думаю...", "Думаю...", "Thinking...");

	public static string StopGenerationNote => Pick("Генерация остановлена.", "Генерацію зупинено.", "Generation stopped.");

	public static string OfflineNote => Pick("Офлайн-режим: ответ составлен по официальной справке Clov3r.", "Офлайн-режим: відповідь складено за офіційною довідкою Clov3r.", "Offline mode: the answer was composed from the official Clov3r help.");

	public static string SourcesLabel => Pick("Источники (справка Clov3r):", "Джерела (довідка Clov3r):", "Sources (Clov3r help):");

	public static string ShowExcerptsText => Pick("Показать выдержки из справки", "Показати витяги з довідки", "Show help excerpts");

	public static string HideExcerptsText => Pick("Скрыть выдержки из справки", "Сховати витяги з довідки", "Hide help excerpts");

	public static string CopyButton => Pick("Копировать", "Копіювати", "Copy");

	public static string CopiedText => Pick("Скопировано", "Скопійовано", "Copied");

	public static string SimilarLabel => Pick("Похожие разделы справки:", "Схожі розділи довідки:", "Related help topics:");

	public static string ParamsLabel => Pick("Параметры:", "Параметри:", "Parameters:");

	public static string ReturnsLabel => Pick("Возвращает:", "Повертає:", "Returns:");

	public static string ExampleLabel => Pick("Пример:", "Приклад:", "Example:");

	public static string TypeWord => Pick(" — объект/модуль", " — об'єкт/модуль", " — object/module");

	public static string KeywordWord => Pick(" — ключевое слово", " — ключове слово", " — keyword");

	public static string WelcomeText => Pick(
		"Привет! Я бесплатный ИИ-помощник, встроенный в Clov3r. Я изучил официальную справку программы (разделы Help на русском, английском и украинском) и отвечаю на вопросы по языку Bplus и работе с LEGO EV3.\n\n" +
		"Просто напишите вопрос обычными словами — например, «как вывести текст на экран» или «как ехать вперёд 2 секунды». Я найду подходящие статьи справки, покажу параметры и пример кода.\n\n" +
		"По умолчанию я работаю полностью офлайн — по официальной справке, без интернета и ключей. В «Настройках» можно включить бесплатный облачный ИИ Pollinations (без ключа, ограничение — 1 ответ в 45 секунд), полностью бесплатную локальную Ollama (без интернета и лимитов), Google Gemini или свой OpenAI-совместимый API. Если выбранный ИИ недоступен, я автоматически отвечаю сам — по справке.",
		"Привіт! Я безкоштовний ШІ-помічник, вбудований у Clov3r. Я вивчив офіційну довідку програми (розділи Help) і відповідаю на запитання щодо мови Bplus та роботи з LEGO EV3.\n\n" +
		"Просто напишіть запитання звичайними словами — наприклад, «як вивести текст на екран» або «як їхати вперед 2 секунди». Я знайду відповідні статті довідки, покажу параметри та приклад коду.\n\n" +
		"За замовчуванням я працюю повністю офлайн — за офіційною довідкою, без інтернету та ключів. У «Налаштуваннях» можна увімкнути безкоштовний хмарний ШІ Pollinations (без ключа, обмеження — 1 відповідь за 45 секунд), повністю безкоштовну локальну Ollama (без інтернету та лімітів), Google Gemini або власний OpenAI-сумісний API. Якщо вибраний ШІ недоступний, я автоматично відповідаю сам — за довідкою.",
		"Hi! I am a free AI assistant built into Clov3r. I have studied the official Clov3r help (Help sections) and answer questions about the Bplus language and LEGO EV3 programming.\n\n" +
		"Just ask in plain words — for example, \"how to print text on the LCD\" or \"how to drive forward for 2 seconds\". I will find the relevant help articles, show parameters and a code example.\n\n" +
		"By default I work fully offline, from the official help, with no internet and no keys. In Settings you can enable the free Pollinations cloud AI (no key, limit — 1 reply per 45 seconds), fully free local Ollama (no internet, no limits), Google Gemini, or your own OpenAI-compatible API. If the selected AI is unavailable, I automatically answer by myself from the help docs.");

	public static string[] Suggestions => Lang switch
	{
		"en" => new string[5] { "How to control motors?", "How to print text on the LCD?", "How to read the color sensor?", "How to write a For loop?", "How to play a sound?" },
		"ua" => new string[5] { "Як керувати моторами?", "Як вивести текст на екран LCD?", "Як зчитати датчик кольору?", "Як зробити цикл For?", "Як відтворити звук?" },
		_ => new string[5] { "Как управлять моторами?", "Как вывести текст на экран LCD?", "Как читать датчик цвета?", "Как сделать цикл For?", "Как воспроизвести звук?" },
	};

	public static string ProviderName(string id)
	{
		switch (AiSettings.NormalizeProvider(id))
		{
		case "offline":
			return Pick("Офлайн-справка (без интернета)", "Офлайн-довідка (без інтернету)", "Offline help (no internet)");
		case "ollama":
			return Pick("Ollama — локальный ИИ (бесплатно)", "Ollama — локальний ШІ (безкоштовно)", "Ollama — local AI (free)");
		case "openai":
			return Pick("OpenAI-совместимый API (свой ключ)", "OpenAI-сумісний API (власний ключ)", "OpenAI-compatible API (your key)");
		case "gemini":
			return Pick("Google Gemini (бесплатный ключ)", "Google Gemini (безкоштовний ключ)", "Google Gemini (free key)");
		default:
			return Pick("Pollinations — бесплатно, без ключа", "Pollinations — безкоштовно, без ключа", "Pollinations — free, no key");
		}
	}

	public static string ProviderHint(string id)
	{
		switch (AiSettings.NormalizeProvider(id))
		{
		case "offline":
			return Pick("Поиск по официальной справке Clov3r без интернета: ответы составляются из подходящих статей документации. Работает всегда и без ключей.", "Пошук за офіційною довідкою Clov3r без інтернету: відповіді складаються з відповідних статей документації. Працює завжди і без ключів.", "Searches the official Clov3r help offline: answers are composed from the matching documentation articles. Always works, no keys needed.");
		case "ollama":
			return Pick("Полностью бесплатный ИИ на вашем компьютере — без интернета и лимитов. Установите Ollama (ollama.com), в терминале выполните «ollama pull llama3.2» и запустите «ollama serve». Base URL по умолчанию: http://localhost:11434/v1", "Повністю безкоштовний ШІ на вашому комп'ютері — без інтернету та лімітів. Встановіть Ollama (ollama.com), у терміналі виконайте «ollama pull llama3.2» і запустіть «ollama serve». Base URL за замовчуванням: http://localhost:11434/v1", "Completely free AI on your computer — no internet and no limits. Install Ollama (ollama.com), run \"ollama pull llama3.2\" and start \"ollama serve\". Default Base URL: http://localhost:11434/v1");
		case "openai":
			return Pick("Любой OpenAI-совместимый сервис: OpenAI, OpenRouter (есть бесплатные модели), Groq, Together и др. Укажите Base URL, модель и API-ключ. Пример: https://openrouter.ai/api/v1 или https://api.groq.com/openai/v1", "Будь-який OpenAI-сумісний сервіс: OpenAI, OpenRouter (є безкоштовні моделі), Groq, Together та ін. Вкажіть Base URL, модель і API-ключ. Приклад: https://openrouter.ai/api/v1 або https://api.groq.com/openai/v1", "Any OpenAI-compatible service: OpenAI, OpenRouter (free models available), Groq, Together, etc. Specify Base URL, model and API key. Example: https://openrouter.ai/api/v1 or https://api.groq.com/openai/v1");
		case "gemini":
			return Pick("Бесплатный API-ключ можно получить в Google AI Studio (aistudio.google.com) и вставить сюда. Модель по умолчанию: gemini-2.0-flash.", "Безкоштовний API-ключ можна отримати в Google AI Studio (aistudio.google.com) і вставити сюди. Модель за замовчуванням: gemini-2.0-flash.", "Get a free API key in Google AI Studio (aistudio.google.com) and paste it here. Default model: gemini-2.0-flash.");
		default:
			return Pick("Бесплатный облачный ИИ без регистрации и ключа (модель openai-fast). Ограничение сервиса: 1 ответ в 45 секунд на сеть; сервис может быть временно перегружен. Если он недоступен или лимит исчерпан, я автоматически отвечаю сам — по справке (офлайн).", "Безкоштовний хмарний ШІ без реєстрації та ключа (модель openai-fast). Обмеження сервісу: 1 відповідь за 45 секунд на мережу; сервіс може бути тимчасово перевантажений. Якщо він недоступний або ліміт вичерпано, я автоматично відповідаю сам — за довідкою (офлайн).", "Free cloud AI with no signup and no key (openai-fast model). Service limit: 1 reply per 45 seconds per network; the service may be temporarily overloaded. If it is unavailable or rate-limited, I automatically fall back to an offline answer from the help docs.");
		}
	}

	public static string FallbackNote(string providerName, string error)
	{
		return Pick("Не удалось получить ответ от ИИ («" + providerName + "»): " + error + "\nПоказан ответ по официальной справке (офлайн).", "Не вдалося отримати відповідь від ШІ («" + providerName + "»): " + error + "\nПоказано відповідь за офіційною довідкою (офлайн).", "Could not get an AI reply (\"" + providerName + "\"): " + error + "\nShowing an offline answer from the official help instead.");
	}

	public static string StatusLine(string providerId, int hits)
	{
		return Pick("Провайдер: " + ProviderName(providerId) + " · найдено статей справки: " + hits, "Провайдер: " + ProviderName(providerId) + " · знайдено статей довідки: " + hits, "Provider: " + ProviderName(providerId) + " · help articles matched: " + hits);
	}

	public static string BuildSystemPrompt(string lang, string context, string code)
	{
		StringBuilder sb = new StringBuilder();
		switch (lang)
		{
		case "en":
			sb.AppendLine("You are the built-in AI assistant of the Clov3r IDE (the Bplus language for programming LEGO EV3 controllers).");
			sb.AppendLine("Reply in the user's language, concisely and to the point. Include code examples when useful.");
			sb.AppendLine("The primary source of facts is the provided fragments of the official Clov3r help below. If the answer is not there, say so honestly; mark general advice as your own. Do not invent methods, properties or syntax.");
			sb.AppendLine("Format the answer as plain text (no Markdown tables); keep code formatting with indentation.");
			break;
		case "ua":
			sb.AppendLine("Ти — вбудований ШІ-помічник середовища розробки Clov3r (мова Bplus для програмування контролерів LEGO EV3).");
			sb.AppendLine("Відповідай мовою користувача, коротко і по суті. Додавай приклади коду, коли це корисно.");
			sb.AppendLine("Головне джерело фактів — наведені нижче фрагменти офіційної довідки Clov3r. Якщо відповіді там немає, чесно скажи про це; загальні поради позначай як власні. Не вигадуй неіснуючі методи, властивості та синтаксис.");
			sb.AppendLine("Оформлюй відповідь простим текстом (без Markdown-таблиць); код залишай з відступами.");
			break;
		default:
			sb.AppendLine("Ты — встроенный ИИ-помощник среды разработки Clov3r (язык Bplus для программирования контроллеров LEGO EV3).");
			sb.AppendLine("Отвечай на языке пользователя (обычно по-русски), кратко и по делу. Используй примеры кода, когда это полезно.");
			sb.AppendLine("Главный источник фактов — приведённые ниже фрагменты официальной справки Clov3r. Если ответа в справке нет, честно скажи об этом; общие советы помечай как свой совет. Не выдумывай несуществующие методы, свойства и синтаксис.");
			sb.AppendLine("Оформляй ответ простым текстом (без Markdown-таблиц); код оставляй как есть, с отступами.");
			break;
		}
		sb.AppendLine();
		sb.AppendLine(lang == "en" ? "Clov3r help fragments:" : ((lang == "ua") ? "Фрагменти довідки Clov3r:" : "Фрагменты справки Clov3r:"));
		sb.AppendLine(string.IsNullOrWhiteSpace(context) ? (lang == "en" ? "(nothing relevant found for this question)" : "(по запросу ничего не найдено)") : context);
		if (!string.IsNullOrWhiteSpace(code))
		{
			sb.AppendLine();
			sb.AppendLine(lang == "en" ? "Current code in the user's editor (for context):" : ((lang == "ua") ? "Поточний код у редакторі користувача (для контексту):" : "Текущий код в редакторе пользователя (для контекста):"));
			sb.AppendLine("```");
			sb.AppendLine(code);
			sb.AppendLine("```");
		}
		return sb.ToString();
	}
}

internal static class AnswerComposer
{
	private static readonly Regex GreetingRe = new Regex("^\\s*(привет|приветик|здравствуй|здравствуйте|добрый\\s+(день|вечер)|доброе\\s+утро|хай|салют|hello|hi|hey|привіт|вітаю|добридень|добрий\\s+день)(\\s+(clov3r|кловер|клевер|друг|дружище))?\\s*[!.,)]*\\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex ThanksRe = new Regex("^\\s*(спасибо|благодарю|спс|thanks|thank\\s+you|thx|дякую|дяки)\\s*[!.,)]*\\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex CapabilityRe = new Regex("(что\\s+ты\\s+умеешь|кто\\s+ты|что\\s+можешь|твои\\s+возможности|как\\s+тобой\\s+пользоваться|как\\s+пользоваться\\s+тобой|how\\s+to\\s+use\\s+you|what\\s+can\\s+you\\s+do|who\\s+are\\s+you|що\\s+ти\\s+вмієш|хто\\s+ти|що\\s+можеш)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public static bool TrySmallTalk(string query, out string answer)
	{
		string q = (query ?? "").Trim();
		if (GreetingRe.IsMatch(q))
		{
			answer = AiText.Pick("Привет! Я бесплатный ИИ-помощник по Clov3r. Спросите меня о любой команде или объекте языка (например, «как вывести текст на LCD» или «как управлять моторами») — я найду ответ в официальной справке и покажу пример.", "Привіт! Я безкоштовний ШІ-помічник з Clov3r. Запитайте мене про будь-яку команду або об'єкт мови (наприклад, «як вивести текст на LCD» або «як керувати моторами») — я знайду відповідь в офіційній довідці та покажу приклад.", "Hi! I am a free AI assistant for Clov3r. Ask me about any command or language object (for example, \"how to print text on the LCD\" or \"how to control motors\") — I will find the answer in the official help and show an example.");
			return true;
		}
		if (ThanksRe.IsMatch(q))
		{
			answer = AiText.Pick("Пожалуйста! Если появятся ещё вопросы по Clov3r — спрашивайте.", "Будь ласка! Якщо виникнуть ще запитання щодо Clov3r — питайте.", "You are welcome! Feel free to ask if you have more questions about Clov3r.");
			return true;
		}
		if (CapabilityRe.IsMatch(q))
		{
			answer = AiText.Pick(
				"Я — бесплатный ИИ-помощник Clov3r. Я изучил официальную справку программы и умею:\n" +
				"• объяснять, как работают команды и объекты Bplus (LCD, Motor, Sensor, EV3, Byte, Math, Text и другие);\n" +
				"• показывать параметры, возвращаемые значения и примеры кода;\n" +
				"• подсказывать, какой раздел справки нужен для вашей задачи;\n" +
				"• учитывать код, открытый в редакторе (галочка «Учитывать код из редактора»).\n\n" +
				"Пишите вопрос обычными словами, например: «как вывести текст на экран», «как ехать вперёд 2 секунды», «как сделать цикл For».\n" +
				"По умолчанию я работаю офлайн по справке; в настройках можно включить бесплатный Pollinations, локальную Ollama, Google Gemini или свой API-ключ.",
				"Я — безкоштовний ШІ-помічник Clov3r. Я вивчив офіційну довідку програми і вмію:\n" +
				"• пояснювати, як працюють команди та об'єкти Bplus (LCD, Motor, Sensor, EV3, Byte, Math, Text та інші);\n" +
				"• показувати параметри, значення, що повертаються, та приклади коду;\n" +
				"• підказувати, який розділ довідки потрібен для вашого завдання;\n" +
				"• враховувати код, відкритий у редакторі (прапорець «Враховувати код із редактора»).\n\n" +
				"Пишіть запитання звичайними словами, наприклад: «як вивести текст на екран», «як їхати вперед 2 секунди».\n" +
				"За замовчуванням я працюю офлайн за довідкою; у налаштуваннях можна увімкнути безкоштовний Pollinations, локальну Ollama, Google Gemini або власний API-ключ.",
				"I am the free Clov3r AI assistant. I have studied the official Clov3r help and I can:\n" +
				"• explain how Bplus commands and objects work (LCD, Motor, Sensor, EV3, Byte, Math, Text and more);\n" +
				"• show parameters, return values and code examples;\n" +
				"• point you to the right help section for your task;\n" +
				"• take the code opened in the editor into account (\"Include editor code\" checkbox).\n\n" +
				"Ask in plain words, for example: \"how to print text on the LCD\", \"how to drive forward for 2 seconds\", \"how to write a For loop\".\n" +
				"By default I work offline from the help docs; in Settings you can enable free Pollinations, local Ollama, Google Gemini or your own API key.");
			return true;
		}
		answer = "";
		return false;
	}

	public static string ComposeOffline(string query, List<HelpHit> hits, HelpKnowledgeBase kb)
	{
		if (TrySmallTalk(query, out string small))
		{
			return small;
		}
		if (hits == null || hits.Count == 0)
		{
			StringBuilder none = new StringBuilder();
			none.Append(AiText.Pick("В официальной справке Clov3r не нашлось подходящего раздела по вашему запросу.", "В офіційній довідці Clov3r не знайдено відповідного розділу за вашим запитом.", "No matching section was found in the official Clov3r help for your query."));
			none.Append(AiText.Pick(" Попробуйте переформулировать вопрос или назвать конкретную команду (например, LCD.Write, MotorA.Start, Sensor.ReadPercent).", " Спробуйте переформулювати запитання або назвати конкретну команду (наприклад, LCD.Write, MotorA.Start, Sensor.ReadPercent).", " Try rephrasing the question or naming a specific command (for example, LCD.Write, MotorA.Start, Sensor.ReadPercent)."));
			if (kb != null)
			{
				List<string> topics = kb.GetTopicNames();
				if (topics.Count > 0)
				{
					none.Append("\n\n");
					none.Append(AiText.Pick("Доступные разделы справки: ", "Доступні розділи довідки: ", "Available help topics: "));
					none.Append(string.Join(", ", topics.Take(18)));
					if (topics.Count > 18)
					{
						none.Append("...");
					}
				}
			}
			return none.ToString();
		}
		StringBuilder sb = new StringBuilder();
		HelpEntry main = hits[0].Entry;
		sb.Append(main.Title);
		if (main.Kind == "T")
		{
			sb.Append(AiText.Pick(" — объект/модуль", " — об'єкт/модуль", " — object/module"));
		}
		else if (main.Kind == "K")
		{
			sb.Append(AiText.Pick(" — ключевое слово", " — ключове слово", " — keyword"));
		}
		sb.AppendLine();
		if (main.Summary.Length > 0)
		{
			sb.AppendLine();
			sb.AppendLine(Trim(main.Summary, 1400));
		}
		if (main.Params.Count > 0)
		{
			sb.AppendLine();
			sb.AppendLine(AiText.ParamsLabel);
			foreach (HelpParam p in main.Params)
			{
				string text = Trim(p.Text, 600);
				if (text.Length > 0)
				{
					sb.AppendLine("  • " + p.Name + " — " + text);
				}
				else
				{
					sb.AppendLine("  • " + p.Name);
				}
			}
		}
		if (main.Returns.Length > 0)
		{
			sb.AppendLine();
			sb.AppendLine(AiText.ReturnsLabel + " " + Trim(main.Returns, 500));
		}
		if (main.ExampleCode.Length > 0 || main.ExampleText.Length > 0)
		{
			sb.AppendLine();
			sb.AppendLine(AiText.ExampleLabel);
			if (main.ExampleText.Length > 0)
			{
				sb.AppendLine(Trim(main.ExampleText, 500));
			}
			if (main.ExampleCode.Length > 0)
			{
				sb.AppendLine("```");
				sb.AppendLine(Trim(main.ExampleCode, 1200));
				sb.AppendLine("```");
			}
		}
		if (main.Extra.Length > 0)
		{
			sb.AppendLine();
			sb.AppendLine(Trim(main.Extra, 1800));
		}
		List<HelpEntry> related = new List<HelpEntry>();
		foreach (HelpHit h in hits.Skip(1))
		{
			HelpEntry e = h.Entry;
			if (e.Kind == "T" && hits.Count > 2)
			{
				continue;
			}
			if (string.Equals(e.Title, main.Title, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			bool dup = false;
			foreach (HelpEntry r in related)
			{
				if (string.Equals(r.Title, e.Title, StringComparison.OrdinalIgnoreCase))
				{
					dup = true;
					break;
				}
			}
			if (!dup)
			{
				related.Add(e);
			}
			if (related.Count >= 3)
			{
				break;
			}
		}
		if (related.Count > 0)
		{
			sb.AppendLine();
			sb.AppendLine(AiText.SimilarLabel);
			foreach (HelpEntry r in related)
			{
				string sum = Trim(r.Summary, 150);
				sb.AppendLine("  • " + r.Title + (sum.Length > 0 ? " — " + sum : ""));
			}
		}
		return sb.ToString().TrimEnd();
	}

	private static string Trim(string s, int max)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		string t = s.Trim();
		if (t.Length <= max)
		{
			return t;
		}
		return t.Substring(0, max).TrimEnd() + "...";
	}
}
