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

	public static string TabSettings => Pick("Настройки", "Налаштування", "Settings");

	public static string ThemeToLight => Pick("☀ Светлая тема", "☀ Світла тема", "☀ Light theme");

	public static string ThemeToDark => Pick("☾ Тёмная тема", "☾ Темна тема", "☾ Dark theme");

	public static string ThemeToLightTip => Pick("Переключить на светлую тему", "Перемкнути на світлу тему", "Switch to light theme");

	public static string ThemeToDarkTip => Pick("Переключить на тёмную тему", "Перемкнути на темну тему", "Switch to dark theme");

	public static string SettingsThemeCaption => Pick("Тема:", "Тема:", "Theme:");

	public static string SettingsThemeDark => Pick("☾ Тёмная", "☾ Темна", "☾ Dark");

	public static string SettingsThemeLight => Pick("☀ Светлая", "☀ Світла", "☀ Light");

	public static string SettingsThemeDarkTip => Pick("Тёмная тема оформления Clov3r", "Темна тема оформлення Clov3r", "Clov3r dark color theme");

	public static string SettingsThemeLightTip => Pick("Светлая тема оформления Clov3r", "Світла тема оформлення Clov3r", "Clov3r light color theme");

	public static string SettingsThemeSection => Pick("Тема оформления", "Тема оформлення", "Color theme");

	public static string SettingsThemeHint => Pick("Применяется сразу, без перезапуска", "Застосовується одразу, без перезапуску", "Applies instantly, no restart needed");

	public static string SettingsEditorColors => Pick("Цвета редактора…", "Кольори редактора…", "Editor colors…");

	public static string SettingsEditorColorsTip => Pick("Настроить цвета редактора и подсветки синтаксиса", "Налаштувати кольори редактора та підсвічування синтаксису", "Configure editor and syntax highlighting colors");

	public static string SettingsLanguage => Pick("Язык интерфейса…", "Мова інтерфейсу…", "Interface language…");

	public static string SettingsLanguageTip => Pick("Выбрать язык интерфейса Clov3r", "Вибрати мову інтерфейсу Clov3r", "Choose the Clov3r interface language");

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


	// ===== v1.1.0: settings tabs, block builder, error analysis, updates =====

	public static string SettingsWindowTitle => Pick("Настройки Clov3r", "Налаштування Clov3r", "Clov3r Settings");

	public static string SettingsTabColors => Pick("Цвета редактора", "Кольори редактора", "Editor colors");

	public static string SettingsTabBlocks => Pick("Конструктор блоков", "Конструктор блоків", "Block builder");

	public static string SettingsUpdatesSection => Pick("Обновления", "Оновлення", "Updates");

	public static string SettingsUpdateCheck => Pick("Проверять обновления при запуске", "Перевіряти оновлення під час запуску", "Check for updates at startup");

	public static string SettingsUpdateCheckTip => Pick("При запуске проверять на GitHub, вышла ли новая версия Clov3r, и показывать ссылку на релиз", "Під час запуску перевіряти на GitHub, чи вийшла нова версія Clov3r, і показувати посилання на реліз", "Check GitHub at startup for a new Clov3r release and show a link to it");

	public static string SettingsCheckUpdates => Pick("Проверить обновления", "Перевірити оновлення", "Check for updates");

	public static string SettingsCheckUpdatesTip => Pick("Проверить наличие новой версии Clov3r на GitHub прямо сейчас", "Перевірити наявність нової версії Clov3r на GitHub зараз", "Check GitHub for a new Clov3r version right now");

	public static string UpdateWindowTitle => Pick("Обновление Clov3r", "Оновлення Clov3r", "Clov3r update");

	public static string UpdateCheckingText => Pick("Проверка обновлений…", "Перевірка оновлень…", "Checking for updates…");

	public static string UpdateNewHeader(string version) => Pick("Доступна новая версия Clov3r " + version, "Доступна нова версія Clov3r " + version, "Clov3r " + version + " is available");

	public static string UpdateNewSub(string current, string latest) => Pick("У вас установлена версия " + current + " · Новая версия: " + latest, "У вас встановлена версія " + current + " · Нова версія: " + latest, "Installed version: " + current + " · New version: " + latest);

	public static string UpdateLatestHeader => Pick("У вас последняя версия", "У вас остання версія", "You have the latest version");

	public static string UpdateLatestSub(string current) => Pick("Установлена самая свежая версия Clov3r " + current + ".", "Встановлена найсвіжіша версія Clov3r " + current + ".", "Clov3r " + current + " is the newest version.");

	public static string UpdateErrorHeader => Pick("Не удалось проверить обновления", "Не вдалося перевірити оновлення", "Could not check for updates");

	public static string UpdateErrorSub(string error) => Pick("Проверьте подключение к интернету и попробуйте позже.", "Перевірте підключення до інтернету та спробуйте пізніше.", "Check your internet connection and try again later.") + (string.IsNullOrWhiteSpace(error) ? "" : "\n" + error);

	public static string UpdateNotesHeader => Pick("Что нового:", "Що нового:", "What's new:");

	public static string UpdateDownloadButton => Pick("Скачать с GitHub", "Завантажити з GitHub", "Download from GitHub");

	public static string UpdateLaterButton => Pick("Позже", "Пізніше", "Later");

	public static string UpdateCloseButton => Pick("Закрыть", "Закрити", "Close");

	public static string UpdateOpenFailed => Pick("Не удалось открыть ссылку в браузере: ", "Не вдалося відкрити посилання в браузері: ", "Could not open the link in the browser: ");

	public static string UpdateReleaseUrlFallback => "https://github.com/goinjopaaaa-ui/clov3r/releases/latest";

	public static string ExplainErrorButton => Pick("Объяснить/исправить ошибку", "Пояснити/виправити помилку", "Explain/fix error");

	public static string ExplainErrorButtonTip => Pick("Разобрать ошибку компилятора: причина, как исправить и автоисправление", "Розібрати помилку компілятора: причина, як виправити та автовиправлення", "Analyze the compiler error: cause, how to fix and auto-fix");

	public static string ErrorWindowTitle => Pick("Разбор ошибки компилятора", "Розбір помилки компілятора", "Compiler error analysis");

	public static string ErrorWindowHeader => Pick("Разбор ошибки", "Розбір помилки", "Error analysis");

	public static string ErrorWindowSub => Pick("Встроенный разбор ошибок Bplus (работает без интернета)", "Вбудований розбір помилок Bplus (працює без інтернету)", "Built-in Bplus error analysis (works offline)");

	public static string ErrorApplyButton => Pick("Применить исправление", "Застосувати виправлення", "Apply fix");

	public static string ErrorCloseButton => Pick("Закрыть", "Закрити", "Close");

	public static string ErrorAppliedText => Pick("Исправление применено к программе. Закройте окно и скомпилируйте снова (F5).", "Виправлення застосовано до програми. Закрийте вікно та скомпілюйте знову (F5).", "The fix has been applied to the program. Close this window and compile again (F5).");

	public static string ErrorApplyFailedText => Pick("Не удалось применить исправление: программа открыта только для чтения или файл не найден.", "Не вдалося застосувати виправлення: програма відкрита лише для читання або файл не знайдено.", "Could not apply the fix: the program is read-only or the file was not found.");

	public static string ErrorOfflineNote => Pick("Разбор выполнен по правилам компилятора Bplus.", "Розбір виконано за правилами компілятора Bplus.", "Analysis performed using Bplus compiler rules.");

	public static string ErrorUserBubble(int line, string code, string message)
	{
		string where = line > 0 ? Pick(" (строка " + line + ", код " + code + ")", " (рядок " + line + ", код " + code + ")", " (line " + line + ", code " + code + ")") : (string.IsNullOrEmpty(code) ? "" : Pick(" (код " + code + ")", " (код " + code + ")", " (code " + code + ")"));
		string ask = Pick(". Объясни и исправь.", ". Поясни та виправ.", ". Explain and fix it.");
		return Pick("Ошибка компилятора", "Помилка компілятора", "Compiler error") + where + ": " + (message ?? "").Trim() + ask;
	}

	public static string ErrorHeader(int line, string code, string message)
	{
		string where = line > 0 ? Pick(" в строке " + line, " у рядку " + line, " on line " + line) : "";
		string codePart = string.IsNullOrEmpty(code) ? "" : Pick(" (код " + code + ")", " (код " + code + ")", " (code " + code + ")");
		return Pick("Ошибка компилятора", "Помилка компілятора", "Compiler error") + where + codePart + ": " + message;
	}

	public static string ErrorSourceLine => Pick("Строка с ошибкой:", "Рядок з помилкою:", "Line with the error:");

	public static string ErrorHowToFix => Pick("Как исправить:", "Як виправити:", "How to fix:");

	public static string ErrorFixApplied => Pick("Автоматическое исправление:", "Автоматичне виправлення:", "Automatic fix:");

	public static string ErrorFixedSummary(string summary) => Pick("Что исправлено: ", "Що виправлено: ", "What was fixed: ") + summary;

	public static string ErrorApplyHint => Pick("Нажмите «Применить исправление» — программа будет исправлена автоматически (отменить можно в редакторе: Ctrl+Z).", "Натисніть «Застосувати виправлення» — програму буде виправлено автоматично (скасувати можна в редакторі: Ctrl+Z).", "Click \"Apply fix\" to correct the program automatically (undo in the editor: Ctrl+Z).");

	public static string ErrorNoAutoFix => Pick("Автоматически исправить эту ошибку нельзя — внесите правку вручную по подсказке выше.", "Автоматично виправити цю помилку не можна — внесіть правку вручну за підказкою вище.", "This error cannot be fixed automatically — apply the fix manually using the hints above.");

	public static string ErrorRelatedHelp => Pick("Похожие разделы справки:", "Схожі розділи довідки:", "Related help topics:");

	public static string ErrorProgramLabel => Pick("Программа: ", "Програма: ", "Program: ");

	public static string BlocksTitle => Pick("Конструктор блоков Bplus", "Конструктор блоків Bplus", "Bplus block builder");

	public static string BlocksHint => Pick("Нажимайте на блоки слева — они добавляются в программу. Настройте параметры, при необходимости измените порядок стрелками и нажмите «Сохранить в код».", "Натискайте на блоки ліворуч — вони додаються до програми. Налаштуйте параметри, за потреби змініть порядок стрілками та натисніть «Зберегти в код».", "Click blocks on the left to add them to the program. Adjust parameters, reorder with arrows if needed, then click \"Save to code\".");

	public static string BlocksPalette => Pick("Блоки", "Блоки", "Blocks");

	public static string BlocksProgram => Pick("Программа", "Програма", "Program");

	public static string BlocksPreview => Pick("Код Bplus", "Код Bplus", "Bplus code");

	public static string BlocksScheme(string name) => Pick("Схема: ", "Схема: ", "Scheme: ") + name;

	public static string BlocksNoProgram => Pick("нет открытой программы — будет создан новый файл Program1.bp", "немає відкритої програми — буде створено новий файл Program1.bp", "no open program — a new Program1.bp file will be created");

	public static string BlocksEmpty => Pick("Пока нет блоков. Добавьте первый блок из палитры слева.", "Поки немає блоків. Додайте перший блок із палітри ліворуч.", "No blocks yet. Add the first block from the palette on the left.");

	public static string BlocksEmptyPreview => "' Добавьте блоки из палитры слева";

	public static string BlocksSaveToCode => Pick("Сохранить в код", "Зберегти в код", "Save to code");

	public static string BlocksSaveToCodeTip => Pick("Перенести сгенерированный код Bplus в редактор активной программы и вернуться к коду", "Перенести згенерований код Bplus у редактор активної програми та повернутися до коду", "Put the generated Bplus code into the active program editor and return to the code");

	public static string BlocksExport => Pick("Экспорт в .bp…", "Експорт у .bp…", "Export to .bp…");

	public static string BlocksExportTip => Pick("Сохранить сгенерированный код в отдельный файл .bp", "Зберегти згенерований код в окремий файл .bp", "Save the generated code to a separate .bp file");

	public static string BlocksClear => Pick("Очистить", "Очистити", "Clear");

	public static string BlocksClearTip => Pick("Удалить все блоки из схемы", "Видалити всі блоки зі схеми", "Remove all blocks from the scheme");

	public static string BlocksApplyDone(string name) => Pick("Код сохранён в программу " + name + ". Открываю редактор…", "Код збережено в програму " + name + ". Відкриваю редактор…", "Code saved to " + name + ". Opening the editor…");

	public static string BlocksApplyFailed => Pick("Не удалось применить код: ", "Не вдалося застосувати код: ", "Could not apply the code: ");

	public static string BlocksExported(string path) => Pick("Код экспортирован: " + path, "Код експортовано: " + path, "Code exported: " + path);

	public static string BlocksExportFailed => Pick("Не удалось экспортировать: ", "Не вдалося експортувати: ", "Could not export: ");

	public static string BlocksExportDialogTitle => Pick("Экспорт кода Bplus", "Експорт коду Bplus", "Export Bplus code");

	public static string BlocksCodeHeader => "' Сгенерировано конструктором блоков Clov3r";

	public static string BlocksWarnUnclosed(string names) => Pick("Не хватает закрывающих блоков — добавлены автоматически: " + names, "Не вистачає закриваючих блоків — додано автоматично: " + names, "Missing closing blocks were added automatically: " + names);

	public static string BlocksWarnSkipped(string names) => Pick("Лишние закрывающие блоки пропущены: " + names, "Зайві закриваючі блоки пропущено: " + names, "Extra closing blocks were skipped: " + names);

	public static string BlocksSaved => Pick("Схема сохранена", "Схему збережено", "Scheme saved");

	public static string BlockCategory(string category)
	{
		switch (category)
		{
		case "motion":
			return Pick("Движение", "Рух", "Motion");
		case "display":
			return Pick("Экран и звук", "Екран і звук", "Display & sound");
		case "control":
			return Pick("Управление", "Керування", "Control");
		case "data":
			return Pick("Переменные и код", "Змінні та код", "Variables & code");
		case "ends":
			return Pick("Закрытие блоков", "Закриття блоків", "Block closers");
		default:
			return category;
		}
	}

	public static string BlockName(string kind)
	{
		switch (kind)
		{
		case "MotorStart": return Pick("Запустить мотор", "Запустити мотор", "Start motor");
		case "MotorStop": return Pick("Остановить мотор", "Зупинити мотор", "Stop motor");
		case "MotorMove": return Pick("Повернуть мотор", "Повернути мотор", "Move motor");
		case "MotorSteer": return Pick("Движение с поворотом", "Рух із поворотом", "Move with steering");
		case "LcdClear": return Pick("Очистить экран", "Очистити екран", "Clear screen");
		case "LcdWrite": return Pick("Текст на экран", "Текст на екран", "Write text to screen");
		case "SpeakerTone": return Pick("Звуковой сигнал", "Звуковий сигнал", "Play tone");
		case "LedColor": return Pick("Цвет кнопок EV3", "Колір кнопок EV3", "EV3 button light");
		case "Delay": return Pick("Пауза", "Пауза", "Wait / delay");
		case "ButtonsWait": return Pick("Ждать нажатия кнопки", "Чекати натискання кнопки", "Wait for button press");
		case "WhileStart": return Pick("Цикл While", "Цикл While", "While loop");
		case "ForStart": return Pick("Цикл For", "Цикл For", "For loop");
		case "IfStart": return Pick("Если", "Якщо", "If");
		case "ElseIf": return Pick("Иначе если", "Інакше якщо", "Else if");
		case "Else": return Pick("Иначе", "Інакше", "Else");
		case "VarAssign": return Pick("Присвоить переменную", "Присвоїти змінну", "Set variable");
		case "SensorRead": return Pick("Прочитать датчик", "Прочитати датчик", "Read sensor");
		case "RawCode": return Pick("Код Bplus (вручную)", "Код Bplus (вручну)", "Raw Bplus code");
		case "WhileEnd": return Pick("Конец While", "Кінець While", "End While");
		case "ForEnd": return Pick("Конец For", "Кінець For", "End For");
		case "EndIf": return Pick("Конец If", "Кінець If", "End If");
		default: return kind;
		}
	}

	public static string BlockParamLabel(string key)
	{
		switch (key)
		{
		case "ports": return Pick("Порты", "Порти", "Ports");
		case "speed": return Pick("Скорость", "Швидкість", "Speed");
		case "degrees": return Pick("Градусы", "Градуси", "Degrees");
		case "brake": return Pick("Тормозить", "Гальмувати", "Brake");
		case "turn": return Pick("Поворот", "Поворот", "Turn");
		case "x": return "X";
		case "y": return "Y";
		case "frequency": return Pick("Частота, Гц", "Частота, Гц", "Frequency, Hz");
		case "duration": return Pick("Длительность, мс", "Тривалість, мс", "Duration, ms");
		case "wait": return Pick("Ждать окончания", "Чекати завершення", "Wait until done");
		case "color": return Pick("Цвет", "Колір", "Color");
		case "effect": return Pick("Эффект", "Ефект", "Effect");
		case "ms": return Pick("Задержка, мс", "Затримка, мс", "Delay, ms");
		case "condition": return Pick("Условие", "Умова", "Condition");
		case "variable": return Pick("Переменная", "Змінна", "Variable");
		case "from": return Pick("От", "Від", "From");
		case "to": return Pick("До", "До", "To");
		case "code": return Pick("Код", "Код", "Code");
		case "text": return Pick("Текст", "Текст", "Text");
		case "volume": return Pick("Громкость", "Гучність", "Volume");
		case "name": return Pick("Имя", "Ім'я", "Name");
		case "value": return Pick("Значение", "Значення", "Value");
		case "port": return Pick("Порт", "Порт", "Port");
		default: return key;
		}
	}

	public static string BlockParamTip(string key)
	{
		switch (key)
		{
		case "ports": return Pick("Порты моторов: A, B, C, D или пара AB, BC, CD, AC…", "Порти моторів: A, B, C, D або пара AB, BC, CD, AC…", "Motor ports: A, B, C, D or a pair AB, BC, CD, AC…");
		case "speed": return Pick("От -100 (назад) до 100 (вперёд)", "Від -100 (назад) до 100 (вперед)", "From -100 (reverse) to 100 (forward)");
		case "brake": return Pick("Тормозить после остановки", "Гальмувати після зупинки", "Brake after stopping");
		case "turn": return Pick("Поворот от -100 (влево) до 100 (вправо)", "Поворот від -100 (ліворуч) до 100 (праворуч)", "Turn from -100 (left) to 100 (right)");
		case "color": return "OFF, GREEN, RED, ORANGE";
		case "effect": return "NORMAL, FLASH, PULSE";
		case "condition": return Pick("Условие Bplus, например: Sensor.ReadPercent(1) > 50", "Умова Bplus, наприклад: Sensor.ReadPercent(1) > 50", "Bplus condition, for example: Sensor.ReadPercent(1) > 50");
		case "text": return Pick("Текст или число; кавычки заменяются автоматически", "Текст або число; лапки замінюються автоматично", "Text or number; quotes are replaced automatically");
		case "code": return Pick("Строки кода Bplus как есть (можно несколько строк)", "Рядки коду Bplus як є (можна кілька рядків)", "Raw Bplus code lines (multiline allowed)");
		case "volume": return Pick("Громкость от 0 до 100", "Гучність від 0 до 100", "Volume from 0 to 100");
		case "name": return Pick("Имя переменной", "Ім'я змінної", "Variable name");
		case "value": return Pick("Значение или выражение Bplus", "Значення або вираз Bplus", "Bplus value or expression");
		case "port": return Pick("Номер порта датчика: 1–4", "Номер порту датчика: 1–4", "Sensor port number: 1–4");
		default: return null;
		}
	}

	public static string BlockMoveUp => Pick("Выше", "Вище", "Move up");

	public static string BlockMoveDown => Pick("Ниже", "Нижче", "Move down");

	public static string BlockDelete => Pick("Удалить", "Видалити", "Delete");

	public static string BlockSelectTip => Pick("Выберите блок, чтобы новые блоки вставлялись после него", "Виберіть блок, щоб нові блоки вставлялися після нього", "Select a block so new blocks are inserted after it");
}

