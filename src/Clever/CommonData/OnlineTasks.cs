using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Clever.AI;

namespace Clever.CommonData;

/// <summary>One task/program of the online catalog.</summary>
public sealed class OnlineTask
{
	public string Id = "";

	public string Title = "";

	public string Author = "";

	public string Description = "";

	public string Lang = "ru";

	public string Updated = "";

	/// <summary>Storage key on textdb.online (empty for bundled official tasks).</summary>
	public string Key = "";

	public bool IsOfficial;

	/// <summary>Loaded code (null until downloaded for community tasks).</summary>
	public string Code;

	public string Badge => IsOfficial ? AiText.OnlineBadgeOfficial : AiText.OnlineBadgeCommunity;

	public string Subtitle
	{
		get
		{
			string author = string.IsNullOrWhiteSpace(Author) ? AiText.GuestName : Author;
			string line = AiText.OnlineAuthor(author);
			if (!string.IsNullOrWhiteSpace(Updated))
			{
				line += "  ·  " + AiText.OnlineUpdated(Updated);
			}
			return line;
		}
	}

	public string Preview
	{
		get
		{
			string text = (Description ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
			if (text.Length == 0)
			{
				text = "(" + AiText.PubDesc.ToLowerInvariant() + ")";
			}
			return text;
		}
	}
}

public sealed class CatalogResult
{
	public List<OnlineTask> Tasks = new List<OnlineTask>();

	public bool Online;

	public string Error = "";
}

/// <summary>Local Clov3r account used only as the author signature of published online tasks.</summary>
public sealed class LocalAccount
{
	public string Nick = "";

	public string Salt = "";

	public string Hash = "";

	public bool Active;

	public bool HasAccount => !string.IsNullOrEmpty(Nick) && !string.IsNullOrEmpty(Hash);
}

/// <summary>
/// v1.2.0: online task catalog on top of textdb.online (anonymous key-value store, no server of our own).
///   index key  clov3r-v120-tasks-index -> base64(UTF-8 JSON {"version":1,"tasks":[{id,title,author,desc,lang,updated,key}]})
///   task key   clov3r-task-&lt;id&gt;        -> base64(UTF-8 JSON {"title","author","desc","code","date","lang"})
/// Base64 keeps the payload intact (the store normalizes plain text) and allows Cyrillic text and quotes.
/// The environment variables CLOV3R_TASKS_INDEX / CLOV3R_TASKS_BASE may override the index key and server (tests).
/// </summary>
internal static class OnlineTasksService
{
	public const string DefaultIndexKey = "clov3r-v120-tasks-index";

	public const string DefaultBaseUrl = "https://textdb.online";

	public const int MaxTitle = 60;

	public const int MinTitle = 3;

	public const int MaxDesc = 300;

	public const int MaxCode = 20000;

	public const int MaxIndexTasks = 200;

	private static readonly HttpClient Http = CreateClient();

	private static string _cachedAt = "";

	private static string _cachedIndexJson = "";

	private static HttpClient CreateClient()
	{
		try
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		}
		catch
		{
		}
		HttpClient c = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(20)
		};
		c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Clov3r/" + UpdateChecker.CurrentVersion);
		return c;
	}

	private static string Env(string name, string fallback)
	{
		try
		{
			string v = Environment.GetEnvironmentVariable(name);
			if (!string.IsNullOrWhiteSpace(v))
			{
				return v.Trim();
			}
		}
		catch
		{
		}
		return fallback;
	}

	public static string IndexKey => Env("CLOV3R_TASKS_INDEX", DefaultIndexKey);

	public static string BaseUrl => Env("CLOV3R_TASKS_BASE", DefaultBaseUrl).TrimEnd('/');

	public static string TaskKey(string id) => "clov3r-task-" + id;

	private static string Encode(string text)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(text ?? ""));
	}

	private static string Decode(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "";
		}
		string clean = value.Trim();
		try
		{
			return Encoding.UTF8.GetString(Convert.FromBase64String(clean));
		}
		catch
		{
			// Not base64: maybe someone stored plain JSON/text; return as is.
			return clean;
		}
	}

	/// <summary>POST key/value to textdb.online; throws on HTTP or API errors.</summary>
	private static async Task StoreAsync(string key, string value, CancellationToken ct)
	{
		using FormUrlEncodedContent content = new FormUrlEncodedContent(new[]
		{
			new KeyValuePair<string, string>("key", key),
			new KeyValuePair<string, string>("value", value)
		});
		using HttpResponseMessage resp = await Http.PostAsync(BaseUrl + "/update", content, ct).ConfigureAwait(false);
		string body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
		if (!resp.IsSuccessStatusCode)
		{
			throw new InvalidOperationException("HTTP " + (int)resp.StatusCode);
		}
		// {"status":1,...} on success, {"status":0,"error":"..."} on failure
		if (body.IndexOf("\"status\":1", StringComparison.Ordinal) < 0 && body.IndexOf("\"status\": 1", StringComparison.Ordinal) < 0)
		{
			throw new InvalidOperationException(ExtractError(body));
		}
	}

	private static string ExtractError(string body)
	{
		try
		{
			JavaScriptSerializer ser = new JavaScriptSerializer();
			Dictionary<string, object> root = ser.DeserializeObject(body ?? "") as Dictionary<string, object>;
			if (root != null && root.TryGetValue("error", out object err) && err != null)
			{
				return Convert.ToString(err, CultureInfo.InvariantCulture);
			}
		}
		catch
		{
		}
		string t = (body ?? "").Trim();
		return t.Length > 120 ? t.Substring(0, 120) : (t.Length > 0 ? t : AiText.Pick("сервер отклонил запрос", "сервер відхилив запит", "the server rejected the request"));
	}

	private static async Task<string> FetchAsync(string key, bool cacheBust, CancellationToken ct)
	{
		string url = BaseUrl + "/" + Uri.EscapeDataString(key);
		if (cacheBust)
		{
			url += "?t=" + DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture);
		}
		using HttpResponseMessage resp = await Http.GetAsync(url, ct).ConfigureAwait(false);
		if (!resp.IsSuccessStatusCode)
		{
			throw new InvalidOperationException("HTTP " + (int)resp.StatusCode);
		}
		return await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
	}

	// ===== index =====

	private sealed class IndexDoc
	{
		public List<OnlineTask> Tasks = new List<OnlineTask>();
	}

	private static IndexDoc ParseIndex(string json)
	{
		IndexDoc doc = new IndexDoc();
		if (string.IsNullOrWhiteSpace(json))
		{
			return doc;
		}
		JavaScriptSerializer ser = new JavaScriptSerializer
		{
			MaxJsonLength = 8388608
		};
		Dictionary<string, object> root = ser.DeserializeObject(json) as Dictionary<string, object>;
		if (root == null || !root.TryGetValue("tasks", out object raw) || !(raw is object[] arr))
		{
			return doc;
		}
		foreach (object item in arr)
		{
			Dictionary<string, object> d = item as Dictionary<string, object>;
			if (d == null)
			{
				continue;
			}
			OnlineTask t = new OnlineTask
			{
				Id = Str(d, "id"),
				Title = Str(d, "title"),
				Author = Str(d, "author"),
				Description = Str(d, "desc"),
				Lang = Str(d, "lang"),
				Updated = Str(d, "updated"),
				Key = Str(d, "key")
			};
			if (t.Id.Length == 0 && t.Key.Length > 0)
			{
				t.Id = t.Key;
			}
			if (t.Key.Length == 0 && t.Id.Length > 0)
			{
				t.Key = TaskKey(t.Id);
			}
			if (t.Title.Length == 0 || t.Key.Length == 0)
			{
				continue;
			}
			doc.Tasks.Add(t);
		}
		return doc;
	}

	private static string SerializeIndex(List<OnlineTask> tasks)
	{
		List<object> list = new List<object>();
		foreach (OnlineTask t in tasks)
		{
			Dictionary<string, object> d = new Dictionary<string, object>();
			d["id"] = t.Id;
			d["title"] = t.Title;
			d["author"] = t.Author;
			d["desc"] = t.Description;
			d["lang"] = t.Lang;
			d["updated"] = t.Updated;
			d["key"] = t.Key;
			list.Add(d);
		}
		Dictionary<string, object> root = new Dictionary<string, object>();
		root["version"] = 1;
		root["tasks"] = list;
		JavaScriptSerializer ser = new JavaScriptSerializer
		{
			MaxJsonLength = 8388608
		};
		return ser.Serialize(root);
	}

	private static string Str(Dictionary<string, object> d, string key)
	{
		if (d.TryGetValue(key, out object v) && v != null && !(v is Dictionary<string, object>) && !(v is object[]))
		{
			return Convert.ToString(v, CultureInfo.InvariantCulture) ?? "";
		}
		return "";
	}

	private static async Task<string> FetchIndexRawAsync(bool cacheBust, CancellationToken ct)
	{
		string raw = await FetchAsync(IndexKey, cacheBust, ct).ConfigureAwait(false);
		return Decode(raw);
	}

	/// <summary>Loads the merged catalog: bundled official tasks first, then community tasks from the internet.</summary>
	public static async Task<CatalogResult> LoadCatalogAsync(CancellationToken ct = default(CancellationToken))
	{
		CatalogResult result = new CatalogResult();
		List<OnlineTask> list = new List<OnlineTask>();
		foreach (OnlineTask official in OfficialTasks())
		{
			list.Add(official);
		}
		try
		{
			string json = await FetchIndexRawAsync(true, ct).ConfigureAwait(false);
			IndexDoc doc = ParseIndex(json);
			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (OnlineTask t in doc.Tasks)
			{
				if (t.Title.Length == 0 || !seen.Add(t.Key))
				{
					continue;
				}
				t.IsOfficial = false;
				list.Add(t);
			}
			result.Online = true;
			result.Tasks = list;
		}
		catch (Exception ex)
		{
			result.Online = false;
			result.Error = ShortError(ex);
			result.Tasks = list;
		}
		return result;
	}

	/// <summary>Downloads the code of a community task (official tasks already carry their code).</summary>
	public static async Task<string> GetCodeAsync(OnlineTask task, CancellationToken ct = default(CancellationToken))
	{
		if (task == null)
		{
			throw new InvalidOperationException("No task selected");
		}
		if (!string.IsNullOrEmpty(task.Code))
		{
			return task.Code;
		}
		string raw = await FetchAsync(string.IsNullOrEmpty(task.Key) ? TaskKey(task.Id) : task.Key, true, ct).ConfigureAwait(false);
		string json = Decode(raw);
		if (string.IsNullOrWhiteSpace(json))
		{
			throw new InvalidOperationException(AiText.Pick("задача не найдена или удалена", "задачу не знайдено або видалено", "the task was not found or was deleted"));
		}
		JavaScriptSerializer ser = new JavaScriptSerializer
		{
			MaxJsonLength = 8388608
		};
		Dictionary<string, object> d = ser.DeserializeObject(json) as Dictionary<string, object>;
		if (d == null)
		{
			throw new InvalidOperationException(AiText.Pick("повреждённые данные задачи", "пошкоджені дані задачі", "corrupted task data"));
		}
		string code = Str(d, "code");
		if (code.Length == 0)
		{
			throw new InvalidOperationException(AiText.Pick("в задаче нет кода", "у задачі немає коду", "the task has no code"));
		}
		task.Code = code;
		if (string.IsNullOrEmpty(task.Title))
		{
			task.Title = Str(d, "title");
		}
		if (string.IsNullOrEmpty(task.Description))
		{
			task.Description = Str(d, "desc");
		}
		if (string.IsNullOrEmpty(task.Author))
		{
			task.Author = Str(d, "author");
		}
		return code;
	}

	/// <summary>Validates the publish form. Returns null when valid, otherwise a localized error.</summary>
	public static string ValidatePublish(string title, string desc, string code)
	{
		string t = (title ?? "").Trim();
		if (t.Length < MinTitle || t.Length > MaxTitle)
		{
			return AiText.PubTitleTooShort;
		}
		if ((desc ?? "").Trim().Length > MaxDesc)
		{
			return AiText.PubDescTooLong;
		}
		string c = code ?? "";
		if (c.Trim().Length == 0)
		{
			return AiText.PubNoCode;
		}
		if (c.Length > MaxCode)
		{
			return AiText.PubCodeTooLong(c.Length);
		}
		return null;
	}

	/// <summary>
	/// Publishes a task: writes the task payload first, then updates the shared index (read-modify-write, retried on conflict).
	/// Returns the created task entry.
	/// </summary>
	public static async Task<OnlineTask> PublishAsync(string title, string desc, string code, string author, string lang, CancellationToken ct = default(CancellationToken))
	{
		string error = ValidatePublish(title, desc, code);
		if (error != null)
		{
			throw new InvalidOperationException(error);
		}
		string cleanTitle = (title ?? "").Trim();
		string cleanDesc = (desc ?? "").Trim();
		string cleanAuthor = string.IsNullOrWhiteSpace(author) ? AiText.GuestName : author.Trim();
		string cleanLang = string.IsNullOrWhiteSpace(lang) ? "ru" : lang.Trim();
		string id = Guid.NewGuid().ToString("N").Substring(0, 10);
		string key = TaskKey(id);
		string date = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		Dictionary<string, object> payload = new Dictionary<string, object>();
		payload["title"] = cleanTitle;
		payload["author"] = cleanAuthor;
		payload["desc"] = cleanDesc;
		payload["code"] = code ?? "";
		payload["date"] = date;
		payload["lang"] = cleanLang;
		JavaScriptSerializer ser = new JavaScriptSerializer
		{
			MaxJsonLength = 8388608
		};
		await StoreAsync(key, Encode(ser.Serialize(payload)), ct).ConfigureAwait(false);

		OnlineTask task = new OnlineTask
		{
			Id = id,
			Title = cleanTitle,
			Author = cleanAuthor,
			Description = cleanDesc,
			Lang = cleanLang,
			Updated = date,
			Key = key,
			Code = code ?? ""
		};

		Exception last = null;
		for (int attempt = 0; attempt < 3; attempt++)
		{
			try
			{
				string json = await FetchIndexRawAsync(true, ct).ConfigureAwait(false);
				IndexDoc doc = ParseIndex(json);
				List<OnlineTask> tasks = new List<OnlineTask>();
				tasks.Add(task);
				foreach (OnlineTask existing in doc.Tasks)
				{
					if (string.Equals(existing.Key, key, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					tasks.Add(existing);
					if (tasks.Count >= MaxIndexTasks)
					{
						break;
					}
				}
				string b64 = Encode(SerializeIndex(tasks));
				await StoreAsync(IndexKey, b64, ct).ConfigureAwait(false);
				string check = await FetchIndexRawAsync(true, ct).ConfigureAwait(false);
				if (check == json && !string.IsNullOrEmpty(check))
				{
					// Our write did not stick (a concurrent publish won the race): try again.
					last = new InvalidOperationException(AiText.Pick("каталог изменился во время публикации, попробуйте ещё раз", "каталог змінився під час публікації, спробуйте ще раз", "the catalog changed during publishing, please try again"));
					await Task.Delay(250 + attempt * 300, ct).ConfigureAwait(false);
					continue;
				}
				return task;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				last = ex;
				await Task.Delay(250 + attempt * 300, ct).ConfigureAwait(false);
			}
		}
		throw new InvalidOperationException(last != null ? ShortError(last) : AiText.Pick("не удалось обновить каталог", "не вдалося оновити каталог", "could not update the catalog"));
	}

	public static string ShortError(Exception ex)
	{
		Exception inner = ex;
		while (inner is AggregateException agg && agg.InnerException != null)
		{
			inner = agg.InnerException;
		}
		string msg = (inner.Message ?? "").Trim().Replace("\r", " ").Replace("\n", " ");
		if (msg.Length > 180)
		{
			msg = msg.Substring(0, 180) + "…";
		}
		return msg;
	}

	// ===== bundled official tasks =====

	private static List<OnlineTask> OfficialTasks()
	{
		List<OnlineTask> list = new List<OnlineTask>();
		string author = "Clov3r";
		string date = "2026-12-20";
		list.Add(Official("official-pid-line", AiText.Pick("Езда по линии с PID-регулятором", "Їзда по лінії з PID-регулятором", "Line follower with PID"), author,
			AiText.Pick("Робот едет по чёрной линии на датчике цвета (порт 2): PID-регулятор удерживает отражённый свет около 45%, моторы BC рулят по разнице. Запустите на поле с линией.", "Робот їде по чорній лінії на датчику кольору (порт 2): PID-регулятор утримує відбите світло близько 45%, мотори BC кермують за різницею. Запустіть на полі з лінією.", "The robot follows a black line with the color sensor (port 2): a PID controller keeps the reflected light near 45% and motors BC steer by the output. Run it on a line field."),
			date,
			string.Join("\n", new[]
			{
				"' Езда по линии с PID-регулятором (датчик цвета — порт 2, моторы — B и C)",
				"' Цикл работает, пока не нажата кнопка «Вниз» (D). Переменные pidErr_u, pidI_u, pidPrev_u хранят состояние регулятора.",
				"pidErr_u = 0",
				"pidI_u = 0",
				"pidPrev_u = 0",
				"While Buttons.Current <> \"D\"",
				"  pidErr_u = 45 - Sensor.ReadPercent(2)",
				"  pidI_u = pidI_u + pidErr_u * 0.02",
				"  u = 1.1 * pidErr_u + 0.0 * pidI_u + 0.35 * (pidErr_u - pidPrev_u) / 0.02",
				"  pidPrev_u = pidErr_u",
				"  Motor.Start(\"B\", 30 - u)",
				"  Motor.Start(\"C\", 30 + u)",
				"EndWhile",
				"Motor.Stop(\"BC\", \"True\")"
			})));
		list.Add(Official("official-encoder-square", AiText.Pick("Квадрат по энкодеру", "Квадрат за енкодером", "Encoder square"), author,
			AiText.Pick("Проезд квадрата без гироскопа: четыре стороны по 360 импульсов энкодера и повороты на месте. Моторы подключены к портам B и C.", "Проїзд квадрата без гіроскопа: чотири сторони по 360 імпульсів енкодера та повороти на місці. Мотори підключені до портів B і C.", "Drives a square without a gyro: four sides of 360 encoder counts and turns in place. Motors are connected to ports B and C."),
			date,
			string.Join("\n", new[]
			{
				"' Квадрат по энкодеру: 4 стороны по 360 импульсов и поворот на 90 градусов",
				"' Движение: Motor.ResetCount + Motor.Move; поворот: моторы в разные стороны",
				"Motor.ResetCount(\"BC\")",
				"For i = 1 To 4",
				"  Motor.ResetCount(\"BC\")",
				"  Motor.Move(\"BC\", 40, 360, \"True\")",
				"  Motor.ResetCount(\"BC\")",
				"  Motor.Move(\"B\", 30, 180, \"True\")",
				"  Motor.Wait(\"B\")",
				"  Motor.Move(\"C\", -30, 180, \"True\")",
				"  Motor.Wait(\"C\")",
				"EndFor"
			})));
		list.Add(Official("official-color-calibration", AiText.Pick("Калибровка цвета: RGB и номер цвета", "Калібрування кольору: RGB і номер кольору", "Color calibration: RGB and color number"), author,
			AiText.Pick("Выводит на экран номер распознанного цвета LEGO (режим 2) и компоненты R, G, B (режим 4, 0–255). Поднесите цветной кубик к датчику на порту 2.", "Виводить на екран номер розпізнаного кольору LEGO (режим 2) та компоненти R, G, B (режим 4, 0–255). Піднесіть кольоровий кубик до датчика на порту 2.", "Shows the detected LEGO color number (mode 2) and the R, G, B components (mode 4, 0–255). Hold a colored brick in front of the sensor on port 2."),
			date,
			string.Join("\n", new[]
			{
				"' Калибровка цвета: номер цвета LEGO и RGB-составляющие",
				"' Режим 2 — номер цвета, режим 4 — RGB (три сырых значения)",
				"While Buttons.Current <> \"D\"",
				"  Sensor.SetMode(2, 2)",
				"  Program.Delay(20)",
				"  color = Sensor.ReadRawValue(2, 0)",
				"  Sensor.SetMode(2, 4)",
				"  Program.Delay(20)",
				"  red = Sensor.ReadRawValue(2, 0)",
				"  green = Sensor.ReadRawValue(2, 1)",
				"  blue = Sensor.ReadRawValue(2, 2)",
				"  LCD.Clear()",
				"  LCD.Write(4, 8, \"LEGO color: \" + color)",
				"  LCD.Write(4, 28, \"R=\" + red)",
				"  LCD.Write(4, 48, \"G=\" + green)",
				"  LCD.Write(4, 68, \"B=\" + blue)",
				"EndWhile"
			})));
		list.Add(Official("official-file-logger", AiText.Pick("Журнал датчика в файл на брике", "Журнал датчика у файл на брейку", "Sensor log to a brick file"), author,
			AiText.Pick("Каждые 0,5 секунды записывает показания датчика (порт 1) в файл log.txt на брике, затем читает первые строки обратно и показывает на экране.", "Кожні 0,5 секунди записує показники датчика (порт 1) у файл log.txt на брейку, потім читає перші рядки назад і показує на екрані.", "Every 0.5 s it appends the sensor reading (port 1) to log.txt on the brick, then reads the first lines back and shows them on screen."),
			date,
			string.Join("\n", new[]
			{
				"' Журнал датчика в файл на брике (EV3File)",
				"f = EV3File.OpenWrite(\"log.txt\")",
				"For i = 1 To 5",
				"  EV3File.WriteLine(f, \"#\" + i + \": \" + Sensor.ReadPercent(1))",
				"  Program.Delay(500)",
				"EndFor",
				"EV3File.Close(f)",
				"LCD.Clear()",
				"LCD.Write(4, 8, \"log.txt:\")",
				"f = EV3File.OpenRead(\"log.txt\")",
				"For i = 1 To 5",
				"  line = EV3File.ReadLine(f)",
				"  LCD.Write(4, 8 + i * 16, line)",
				"EndFor",
				"EV3File.Close(f)"
			})));
		list.Add(Official("official-mailbox-chat", AiText.Pick("Обмен сообщениями по Bluetooth (Mailbox)", "Обмін повідомленнями по Bluetooth (Mailbox)", "Bluetooth messaging (Mailbox)"), author,
			AiText.Pick("Два кирпича EV3 обмениваются сообщениями через почтовый ящик box1. Замените EV3 в блоке Connect на Brick Name второго кирпича; отправка — кнопка Up, приём — в цикле.", "Два цеглинки EV3 обмінюються повідомленнями через поштову скриньку box1. Замініть EV3 у блоці Connect на Brick Name другої цеглинки; надсилання — кнопка Up, приймання — у циклі.", "Two EV3 bricks exchange messages through the mailbox box1. Replace EV3 in Connect with the Brick Name of the second brick; send with the Up button and receive in a loop."),
			date,
			string.Join("\n", new[]
			{
				"' Обмен сообщениями между двумя кирпичами EV3 через Mailbox",
				"' На обоих кирпичах имя ящика должно совпадать (box1)",
				"Mailbox.Create(\"box1\")",
				"Mailbox.Connect(\"EV3\")",
				"While Buttons.Current <> \"D\"",
				"  If Buttons.Current = \"U\" Then",
				"    Mailbox.Send(\"EV3\", \"box1\", \"Hello from Clov3r!\")",
				"    Program.Delay(400)",
				"  EndIf",
				"  If Mailbox.IsAvailable(\"box1\") = \"True\" Then",
				"    msg = Mailbox.Receive(\"box1\")",
				"    LCD.Clear()",
				"    LCD.Write(4, 20, msg)",
				"  EndIf",
				"EndWhile"
			})));
		list.Add(Official("official-switch-menu", AiText.Pick("Меню режимов на Switch/Case", "Меню режимів на Switch/Case", "Mode menu with Switch/Case"), author,
			AiText.Pick("Демонстрация блока «Переключатель»: по нажатию кнопок Left/Right выбирается режим 1–3, Switch/Case выполняет свою ветку (тон, движение, экран).", "Демонстрація блоку «Перемикач»: за натисканням кнопок Left/Right вибирається режим 1–3, Switch/Case виконує свою гілку (тон, рух, екран).", "Demonstrates the Switch block: Left/Right buttons choose mode 1–3 and Switch/Case runs the matching branch (tone, movement, screen)."),
			date,
			string.Join("\n", new[]
			{
				"' Меню режимов: блок «Переключатель» компилируется в If / ElseIf / EndIf",
				"mode = 1",
				"While Buttons.Current <> \"D\"",
				"  If Buttons.Current = \"L\" Then",
				"    mode = mode - 1",
				"    If mode < 1 Then",
				"      mode = 3",
				"    EndIf",
				"    Program.Delay(250)",
				"  EndIf",
				"  If Buttons.Current = \"R\" Then",
				"    mode = mode + 1",
				"    If mode > 3 Then",
				"      mode = 1",
				"    EndIf",
				"    Program.Delay(250)",
				"  EndIf",
				"  If mode = 1 Then",
				"    LCD.Clear()",
				"    LCD.Write(4, 20, \"Mode 1: beep\")",
				"    Speaker.Tone(50, 600, 150)",
				"  ElseIf mode = 2 Then",
				"    LCD.Clear()",
				"    LCD.Write(4, 20, \"Mode 2: motors\")",
				"    Motor.Move(\"BC\", 40, 360, \"True\")",
				"  Else",
				"    LCD.Clear()",
				"    LCD.Write(4, 20, \"Mode 3: stop\")",
				"    Motor.Stop(\"BC\", \"True\")",
				"  EndIf",
				"  Program.Delay(100)",
				"EndWhile"
			})));
		return list;
	}

	private static OnlineTask Official(string id, string title, string author, string desc, string date, string code)
	{
		return new OnlineTask
		{
			Id = id,
			Title = title,
			Author = author,
			Description = desc,
			Lang = "ru",
			Updated = date,
			Key = "",
			IsOfficial = true,
			Code = code
		};
	}
}

/// <summary>
/// Local account store: %APPDATA%\Clov3r\account.json {nick, salt, hash, active, created}.
/// The account lives only on this PC and signs the author name of published tasks; no server registration.
/// </summary>
internal static class AccountStore
{
	private static readonly object Sync = new object();

	private static LocalAccount _current;

	public static string AccountPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Clov3r", "account.json");

	public static LocalAccount Current
	{
		get
		{
			lock (Sync)
			{
				if (_current == null)
				{
					_current = Load();
				}
				return _current;
			}
		}
	}

	private static LocalAccount Load()
	{
		try
		{
			if (File.Exists(AccountPath))
			{
				JavaScriptSerializer ser = new JavaScriptSerializer();
				Dictionary<string, object> d = ser.DeserializeObject(File.ReadAllText(AccountPath, Encoding.UTF8)) as Dictionary<string, object>;
				if (d != null)
				{
					LocalAccount a = new LocalAccount();
					a.Nick = Get(d, "nick");
					a.Salt = Get(d, "salt");
					a.Hash = Get(d, "hash");
					a.Active = Get(d, "active") == "true";
					if (a.HasAccount)
					{
						return a;
					}
				}
			}
		}
		catch
		{
		}
		return new LocalAccount();
	}

	private static string Get(Dictionary<string, object> d, string key)
	{
		if (d.TryGetValue(key, out object v) && v != null)
		{
			return Convert.ToString(v, CultureInfo.InvariantCulture);
		}
		return "";
	}

	private static void Save(LocalAccount a)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(AccountPath));
			Dictionary<string, object> d = new Dictionary<string, object>();
			d["nick"] = a.Nick;
			d["salt"] = a.Salt;
			d["hash"] = a.Hash;
			d["active"] = a.Active ? "true" : "false";
			d["created"] = a.Active || a.HasAccount ? DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "";
			JavaScriptSerializer ser = new JavaScriptSerializer();
			File.WriteAllText(AccountPath, ser.Serialize(d), new UTF8Encoding(false));
		}
		catch
		{
		}
	}

	private static string NewSalt()
	{
		byte[] salt = new byte[16];
		using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
		{
			rng.GetBytes(salt);
		}
		return BitConverter.ToString(salt).Replace("-", "").ToLowerInvariant();
	}

	private static string HashPassword(string password, string salt)
	{
		byte[] saltBytes = Encoding.UTF8.GetBytes(salt ?? "");
		using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password ?? "", saltBytes, 10000))
		{
			return BitConverter.ToString(kdf.GetBytes(32)).Replace("-", "").ToLowerInvariant();
		}
	}

	private static bool ValidNick(string nick)
	{
		string n = (nick ?? "").Trim();
		if (n.Length < 2 || n.Length > 24)
		{
			return false;
		}
		foreach (char c in n)
		{
			if (char.IsControl(c))
			{
				return false;
			}
		}
		return true;
	}

	private static bool ValidPassword(string pass)
	{
		return pass != null && pass.Length >= 4 && pass.Length <= 64;
	}

	/// <summary>Registers a local account (or replaces a signed-out one). Throws InvalidOperationException with a localized message.</summary>
	public static LocalAccount Register(string nick, string password, string password2)
	{
		lock (Sync)
		{
			LocalAccount cur = Current;
			string n = (nick ?? "").Trim();
			if (!ValidNick(n))
			{
				throw new InvalidOperationException(AiText.AccErrNick);
			}
			if (!ValidPassword(password))
			{
				throw new InvalidOperationException(AiText.AccErrPass);
			}
			if (!string.Equals(password, password2, StringComparison.Ordinal))
			{
				throw new InvalidOperationException(AiText.AccErrPassMatch);
			}
			if (cur.HasAccount && cur.Active)
			{
				throw new InvalidOperationException(AiText.AccErrExists);
			}
			if (cur.HasAccount && !cur.Active)
			{
				// Another account may only be created after signing out with the old one's password? Keep it simple:
				// a signed-out account is replaced by the new registration.
				cur = new LocalAccount();
			}
			string salt = NewSalt();
			LocalAccount a = new LocalAccount
			{
				Nick = n,
				Salt = salt,
				Hash = HashPassword(password, salt),
				Active = true
			};
			Save(a);
			_current = a;
			return a;
		}
	}

	public static LocalAccount Login(string nick, string password)
	{
		lock (Sync)
		{
			LocalAccount cur = Current;
			if (!cur.HasAccount || cur.Active)
			{
				throw new InvalidOperationException(cur.Active ? AiText.AccErrExists : AiText.AccErrNoAccount);
			}
			if (!string.Equals(cur.Nick, (nick ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException(AiText.AccErrWrongPass);
			}
			string hash = HashPassword(password ?? "", cur.Salt);
			if (!string.Equals(hash, cur.Hash, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException(AiText.AccErrWrongPass);
			}
			cur.Active = true;
			Save(cur);
			_current = cur;
			return cur;
		}
	}

	public static void Logout()
	{
		lock (Sync)
		{
			LocalAccount cur = Current;
			if (cur.HasAccount)
			{
				cur.Active = false;
				Save(cur);
			}
			_current = cur;
		}
	}

	/// <summary>Author name for publishing: the signed-in nickname or "Гость".</summary>
	public static string AuthorName
	{
		get
		{
			LocalAccount cur = Current;
			return (cur.HasAccount && cur.Active) ? cur.Nick : AiText.GuestName;
		}
	}

	public static bool IsSignedIn
	{
		get
		{
			LocalAccount cur = Current;
			return cur.HasAccount && cur.Active;
		}
	}

	public static bool HasStoredAccount
	{
		get
		{
			LocalAccount cur = Current;
			return cur.HasAccount;
		}
	}
}
