using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Clever.AI;

internal sealed class HelpParam
{
	public string Name = "";

	public string Text = "";
}

internal sealed class HelpEntry
{
	public string File = "";

	public string FileBase = "";

	public string Kind = "";

	public string Name = "";

	public string Title = "";

	public string Summary = "";

	public List<HelpParam> Params = new List<HelpParam>();

	public string Returns = "";

	public string ExampleText = "";

	public string ExampleCode = "";

	public string Extra = "";
}

internal sealed class HelpHit
{
	public HelpEntry Entry;

	public double Score;
}

/// <summary>
/// Offline knowledge base built from Clever's Help\&lt;lang&gt;\*.xml documentation files.
/// Supports multilingual (ru/en/ua) tokenization and TF-IDF/BM25-like retrieval.
/// </summary>
internal sealed class HelpKnowledgeBase
{
	private sealed class IndexedEntry
	{
		public HelpEntry Entry;

		public Dictionary<string, double> Tf = new Dictionary<string, double>();

		public double Length;
	}

	private readonly object _lock = new object();

	private readonly List<IndexedEntry> _index = new List<IndexedEntry>();

	private readonly Dictionary<string, int> _df = new Dictionary<string, int>();

	private double _avgLen = 1.0;

	private bool _loaded;

	private string _loadedDir = "";

	private string _loadedLang = "";

	public string LoadedLanguage => _loadedLang;

	public int EntryCount
	{
		get
		{
			lock (_lock)
			{
				return _index.Count;
			}
		}
	}

	private static readonly Regex WordRe = new Regex("[\\p{L}\\p{Nd}]+", RegexOptions.Compiled);

	private static readonly Regex DottedRe = new Regex("[a-z_][a-z0-9_]*(?:\\.[a-z_][a-z0-9_]*)+", RegexOptions.Compiled);

	private static readonly Regex Camel1 = new Regex("([a-z0-9])([A-Z])", RegexOptions.Compiled);

	private static readonly Regex Camel2 = new Regex("([A-Z]+)([A-Z][a-z])", RegexOptions.Compiled);

	private static readonly HashSet<string> StopWords = new HashSet<string>
	{
		"и", "в", "во", "не", "что", "он", "на", "я", "с", "со", "как", "а", "то", "все", "она", "так", "его", "но", "да", "ты", "к", "у", "же", "вы", "за", "бы", "по", "только",
		"ее", "мне", "было", "вот", "от", "меня", "еще", "нет", "о", "из", "ему", "теперь", "когда", "даже", "ну", "вдруг", "ли", "если", "уже", "или", "ни", "быть", "был",
		"него", "до", "вас", "нибудь", "опять", "уж", "вам", "ведь", "там", "потом", "себя", "ничего", "ей", "может", "они", "тут", "где", "есть", "надо", "ней", "для", "мы",
		"тебя", "их", "чем", "была", "сам", "чтоб", "без", "будто", "чего", "раз", "тоже", "себе", "под", "будет", "ж", "тогда", "кто", "этот", "того", "потому", "этого",
		"какой", "совсем", "ним", "здесь", "этом", "один", "почти", "мой", "тем", "чтобы", "нее", "сейчас", "были", "куда", "зачем", "всех", "никогда", "можно", "при",
		"наконец", "два", "об", "другой", "хоть", "после", "над", "больше", "тот", "через", "эти", "нас", "про", "всего", "них", "какая", "много", "разве", "три", "эту",
		"моя", "впрочем", "хорошо", "свою", "этой", "перед", "иногда", "лучше", "чуть", "том", "нельзя", "такой", "им", "более", "всегда", "конечно", "всю", "между", "это",
		"мне", "нужно", "нужен", "нужна", "пожалуйста", "подскажи", "расскажи", "объясни", "скажи", "дай", "хочу", "знаю", "понимаю", "делать", "сделать", "работает", "работать",
		"использовать", "используется", "использования", "помощью", "помощь", "помоги", "пользоваться", "ли", "же", "ведь", "вот", "это", "этот", "эта", "эти", "тех", "тот",
		"приведи", "пример", "примеры", "например", "короткий", "кратко", "краткий", "покажи", "показать", "подскажите", "объясните", "расскажите", "напиши", "помогите",
		"правильно", "бы", "какие", "приклад", "приклади", "наприклад", "коротко", "підкажіть", "поясніть", "розкажіть", "напишіть", "допоможіть", "example", "examples",
		"show", "give", "short", "briefly", "explain",
		// NOTE: Bplus keywords/operators (For, To, If, Then, Else, And, Or, Not, This, In, Out, ...) must NOT be stop words.
		"the", "an", "are", "was", "were", "be", "been", "being", "of", "does", "did", "can", "could", "should", "would",
		"with", "what", "where", "why", "when", "which", "that", "these", "those", "my", "me", "you", "your", "please", "tell", "about", "from", "at", "as", "by",
		"use", "using", "via", "need", "want", "make", "how", "there", "their", "have", "has", "had", "will", "shall", "may", "might", "must", "yes",
		"but", "so", "we", "they", "them", "he", "she", "his", "her", "its", "our", "us", "am", "also", "just", "than", "too", "very", "into", "over", "under", "again",
		"як", "що", "це", "цей", "ця", "ці", "для", "мене", "тобі", "будь", "ласка", "скажи", "розкажи", "поясни", "підкажи", "хочу", "знаю", "робити", "зробити", "працює",
		"працювати", "використовувати", "допомогою", "допомога", "допоможи", "також", "який", "яка", "яке", "які", "де", "коли", "чому", "як", "або", "та", "і", "й", "з", "зі",
		"на", "у", "в", "до", "від", "за", "під", "над", "після", "перед", "між", "через", "без", "для", "про", "при", "потрібно", "треба", "можна", "може", "бути", "був", "була"
	};

	private static readonly Dictionary<string, string[]> Synonyms = BuildSynonyms();

	private static Dictionary<string, string[]> BuildSynonyms()
	{
		Dictionary<string, string[]> d = new Dictionary<string, string[]>();
		AddSyn(d, new string[9] { "ехать", "едет", "едем", "ездить", "езда", "двигаться", "движение", "движется", "перемещаться" }, "motor", "move", "drive", "forward", "start", "speed");
		AddSyn(d, new string[2] { "вперед", "вперёд" }, "forward", "move", "motor", "start");
		AddSyn(d, new string[2] { "назад", "обратно" }, "backward", "back", "move", "motor", "start");
		AddSyn(d, new string[6] { "поворот", "повернуть", "поворачивать", "поверни", "вращать", "вращение" }, "turn", "rotate", "spin", "motor", "move");
		AddSyn(d, new string[3] { "развернуть", "разворот", "развернуться" }, "turn", "rotate", "spin");
		AddSyn(d, new string[7] { "экран", "дисплей", "вывести", "выводит", "показать", "показывает", "напечатать" }, "lcd", "write", "text", "display", "print");
		AddSyn(d, new string[3] { "печать", "напечатать", "вывод" }, "lcd", "write", "text", "print");
		AddSyn(d, new string[11] { "звук", "звуковой", "динамик", "писк", "пищать", "гудок", "сигнал", "мелодия", "нота", "тон", "бип" }, "speaker", "tone", "note", "play", "beep", "sound");
		AddSyn(d, new string[5] { "датчик", "сенсор", "измерить", "измерение", "показание" }, "sensor", "read", "value");
		AddSyn(d, new string[5] { "кнопка", "кнопки", "нажатие", "нажать", "клик" }, "buttons", "clicks", "click", "pressed");
		AddSyn(d, new string[8] { "ждать", "подождать", "задержка", "пауза", "таймер", "спать", "уснуть", "ожидание" }, "delay", "wait", "timer", "sleep", "time", "program", "pause");
		AddSyn(d, new string[3] { "секунда", "секунды", "секунд" }, "delay", "wait", "time", "milliseconds");
		AddSyn(d, new string[4] { "миллисекунда", "миллисекунды", "миллисекунд", "мс" }, "delay", "wait", "time", "milliseconds");
		AddSyn(d, new string[5] { "цикл", "повтор", "повторить", "повторять", "повторение" }, "for", "while", "loop", "repeat", "endfor");
		AddSyn(d, new string[5] { "условие", "если", "иначе", "ветвление", "проверка" }, "if", "else", "endif", "then", "condition");
		AddSyn(d, new string[5] { "цвет", "подсветка", "светодиод", "лампочка", "свет" }, "led", "color", "setledcolor", "light");
		AddSyn(d, new string[5] { "батарея", "батареи", "заряд", "питание", "напряжение" }, "battery", "power", "level", "voltage");
		AddSyn(d, new string[7] { "файл", "файлы", "сохранить", "записать", "запись", "читать", "чтение" }, "file", "open", "read", "write", "close", "line");
		AddSyn(d, new string[4] { "массив", "список", "таблица", "вектор" }, "vector", "array", "row", "data", "list", "table");
		AddSyn(d, new string[8] { "математика", "синус", "косинус", "корень", "модуль", "округлить", "случайный", "рандом" }, "math", "sin", "cos", "sqareroot", "square", "root", "abs", "round", "random", "number");
		AddSyn(d, new string[7] { "строка", "текст", "символ", "буква", "подстрока", "длина", "строки" }, "text", "string", "character", "length", "subtext", "append");
		AddSyn(d, new string[8] { "мотор", "моторы", "мотором", "двигатель", "колесо", "колеса", "привод", "двигатели" }, "motor", "motora", "motorb", "motorc", "motord", "power", "speed", "start", "move");
		AddSyn(d, new string[6] { "мощность", "скорость", "обороты", "тахометр", "энкодер", "датчик" }, "power", "speed", "tacho", "gettacho", "ticks");
		AddSyn(d, new string[6] { "поток", "потоки", "мьютекс", "блокировка", "параллельно", "одновременно" }, "thread", "mutex", "lock", "unlock", "yield", "create");
		AddSyn(d, new string[6] { "подключить", "подключение", "соединить", "соединение", "связь", "блок" }, "connect", "connection", "brick", "ev3", "bluetooth", "wifi", "usb");
		AddSyn(d, new string[7] { "компилировать", "компиляция", "собрать", "запустить", "выполнить", "загрузка", "загрузить" }, "compile", "run", "program", "download", "start");
		AddSyn(d, new string[6] { "переменная", "переменные", "объявить", "объявление", "глобальная", "локальная" }, "var", "dim", "global", "local", "variable");
		AddSyn(d, new string[7] { "функция", "функции", "метод", "методы", "подпрограмма", "процедура", "вернуть" }, "function", "method", "sub", "endfunction", "return", "call");
		AddSyn(d, new string[5] { "ошибка", "ошибки", "исключение", "проверка", "проверить" }, "error", "assert", "exception", "failed", "equal");
		AddSyn(d, new string[6] { "оператор", "операторы", "сложение", "умножение", "деление", "сравнение" }, "operators", "plus", "minus", "multiplication", "division", "comparison", "increment");
		AddSyn(d, new string[6] { "порт", "порты", "разъем", "разъём", "разветвитель", "разветвители" }, "port", "ports", "sensor", "motor");
		AddSyn(d, new string[6] { "остановить", "остановка", "стоп", "тормоз", "затормозить", "остановись" }, "stop", "off", "brake", "offandbrake");
		AddSyn(d, new string[5] { "готов", "готовность", "занят", "занятость", "ожидать" }, "wait", "isbusy", "ready", "busy");
		AddSyn(d, new string[4] { "яркость", "контрастность", "подсвечивать", "подсветить" }, "led", "lcd", "brightness", "backlight");
		AddSyn(d, new string[5] { "прямоугольник", "линия", "круг", "точка", "пиксель" }, "lcd", "line", "circle", "pixel", "rect", "fillrect", "rectb", "draw");
		AddSyn(d, new string[6] { "фото", "картинка", "изображение", "рисунок", "bmp", "изображения" }, "lcd", "bmpfile", "image", "bitmap");
		AddSyn(d, new string[4] { "обновить", "очистить", "очистка", "стереть" }, "lcd", "clear", "update", "stopupdate");
		AddSyn(d, new string[5] { "преобразовать", "конвертировать", "перевод", "перевести", "шестнадцатеричный" }, "convert", "tohex", "tobinary", "tologic", "text");
		AddSyn(d, new string[5] { "двоичный", "бинарный", "логический", "бит", "байт" }, "byte", "bit", "binary", "logic", "shift", "and", "or", "xor", "not");
		AddSyn(d, new string[4] { "увеличить", "уменьшить", "инкремент", "декремент" }, "increment", "decrement", "plus", "minus");
		AddSyn(d, new string[3] { "случайное", "случайных", "случайноечисло" }, "math", "getrandomnumber", "random", "number");
		AddSyn(d, new string[4] { "включить", "выключить", "переключить", "установить" }, "set", "start", "on", "off", "enable", "setpower", "setspeed");
		AddSyn(d, new string[4] { "время", "часы", "таймер", "секундомер" }, "time", "get1", "reset1", "timer", "delay");
		AddSyn(d, new string[4] { "спикер", "колонка", "мелодию", "проиграть" }, "speaker", "play", "tone", "note", "sound");
		AddSyn(d, new string[3] { "self", "самого", "себя" }, "this", "self");
		return d;
	}

	private static void AddSyn(Dictionary<string, string[]> d, string[] keys, params string[] vals)
	{
		foreach (string k in keys)
		{
			if (!d.ContainsKey(k))
			{
				d[k] = vals;
			}
		}
	}

	internal static string Stem(string w)
	{
		if (string.IsNullOrEmpty(w))
		{
			return "";
		}
		if (w.Length <= 4)
		{
			return w;
		}
		return w.Substring(0, 4);
	}

	public void EnsureLoaded(string helpRoot, string lang)
	{
		lock (_lock)
		{
			string dir = ResolveHelpDir(helpRoot, lang);
			if (_loaded && _loadedDir == dir)
			{
				return;
			}
			_index.Clear();
			_df.Clear();
			_avgLen = 1.0;
			_loadedDir = dir;
			_loadedLang = lang;
			if (dir.Length > 0 && Directory.Exists(dir))
			{
				foreach (string path in Directory.GetFiles(dir, "*.xml").OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
				{
					try
					{
						ParseXml(path);
					}
					catch
					{
					}
				}
				try
				{
					string ops = Path.Combine(dir, "Operators.txt");
					if (File.Exists(ops))
					{
						string text = File.ReadAllText(ops, Encoding.UTF8);
						if (text.Trim().Length > 0)
						{
							AddEntry(new HelpEntry
							{
								File = "Operators.txt",
								FileBase = "Operators",
								Kind = "O",
								Name = "Operators",
								Title = (lang == "ru" ? "Операторы" : ((lang == "ua") ? "Оператори" : "Operators")),
								Summary = "Арифметические, логические и сравнительные операторы языка, а также операторы присваивания и ссылки на глобальные переменные.",
								Extra = text
							});
						}
					}
				}
				catch
				{
				}
			}
			BuildIndex();
			_loaded = true;
		}
	}

	private static string ResolveHelpDir(string helpRoot, string lang)
	{
		if (string.IsNullOrEmpty(helpRoot))
		{
			return "";
		}
		string[] order = new string[3] { lang, "ru", "en" };
		foreach (string l in order)
		{
			if (!string.IsNullOrEmpty(l))
			{
				string d = Path.Combine(helpRoot, l);
				if (Directory.Exists(d))
				{
					return d;
				}
			}
		}
		return "";
	}

	private void ParseXml(string path)
	{
		XDocument doc = XDocument.Load(path);
		XElement members = doc.Root?.Element("members");
		if (members == null)
		{
			return;
		}
		string file = Path.GetFileName(path);
		string fileBase = Path.GetFileNameWithoutExtension(path);
		foreach (XElement m in members.Elements("member"))
		{
			string raw = (string)m.Attribute("name") ?? "";
			if (raw.Length < 2 || raw[1] != ':')
			{
				continue;
			}
			string kind = raw.Substring(0, 1);
			string name = raw.Substring(2).Trim();
			if (name.Length == 0)
			{
				continue;
			}
			HelpEntry e = new HelpEntry
			{
				File = file,
				FileBase = fileBase,
				Kind = kind,
				Name = name
			};
			switch (kind)
			{
			case "M":
			case "P":
			case "E":
			case "F":
				e.Title = fileBase + "." + name;
				break;
			default:
				e.Title = name;
				break;
			}
			foreach (XElement el in m.Elements())
			{
				string ln = el.Name.LocalName;
				string text = InlineText(el);
				if (ln == "summary")
				{
					e.Summary = JoinText(e.Summary, text);
				}
				else if (ln == "returns" || ln == "return")
				{
					e.Returns = JoinText(e.Returns, text);
				}
				else if (ln == "example")
				{
					XElement t = el.Element("text");
					XElement c = el.Element("code");
					if (t != null)
					{
						e.ExampleText = JoinText(e.ExampleText, InlineText(t));
					}
					if (c != null)
					{
						e.ExampleCode = JoinLines(e.ExampleCode, MultilineText(c));
					}
					if (t == null && c == null && text.Length > 0)
					{
						e.ExampleText = JoinText(e.ExampleText, text);
					}
				}
				else if (ln == "param")
				{
					string pn = (string)el.Attribute("name") ?? "";
					e.Params.Add(new HelpParam
					{
						Name = pn,
						Text = text
					});
				}
				else if (ln == "remarks")
				{
					e.Summary = JoinText(e.Summary, text);
				}
				else
				{
					e.Params.Add(new HelpParam
					{
						Name = ln,
						Text = text
					});
				}
			}
			AddEntry(e);
		}
	}

	private static string InlineText(XElement el)
	{
		StringBuilder sb = new StringBuilder();
		foreach (XText t in el.DescendantNodes().OfType<XText>())
		{
			sb.Append(t.Value);
		}
		return Collapse(sb.ToString());
	}

	private static string MultilineText(XElement el)
	{
		StringBuilder sb = new StringBuilder();
		foreach (XText t in el.DescendantNodes().OfType<XText>())
		{
			sb.Append(t.Value);
		}
		string[] lines = sb.ToString().Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
		List<string> result = new List<string>();
		bool started = false;
		foreach (string line in lines)
		{
			string l = line.TrimEnd();
			if (l.Trim().Length != 0)
			{
				started = true;
			}
			if (started)
			{
				result.Add(l);
			}
		}
		while (result.Count > 0 && result[result.Count - 1].Trim().Length == 0)
		{
			result.RemoveAt(result.Count - 1);
		}
		int indent = int.MaxValue;
		foreach (string l2 in result)
		{
			if (l2.Trim().Length > 0)
			{
				int n = l2.Length - l2.TrimStart().Length;
				if (n < indent)
				{
					indent = n;
				}
			}
		}
		if (indent == int.MaxValue || indent < 2)
		{
			indent = 0;
		}
		if (indent > 0)
		{
			for (int i = 0; i < result.Count; i++)
			{
				if (result[i].Length >= indent)
				{
					result[i] = result[i].Substring(indent);
				}
				else
				{
					result[i] = result[i].TrimStart();
				}
			}
		}
		return string.Join("\n", result);
	}

	private static string Collapse(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		StringBuilder sb = new StringBuilder(s.Length);
		bool space = false;
		foreach (char ch in s)
		{
			if (char.IsWhiteSpace(ch))
			{
				space = true;
				continue;
			}
			if (space && sb.Length > 0)
			{
				sb.Append(' ');
			}
			space = false;
			sb.Append(ch);
		}
		return sb.ToString();
	}

	private static string JoinText(string a, string b)
	{
		if (string.IsNullOrEmpty(a))
		{
			return b ?? "";
		}
		if (string.IsNullOrEmpty(b))
		{
			return a;
		}
		return a + " " + b;
	}

	private static string JoinLines(string a, string b)
	{
		if (string.IsNullOrEmpty(a))
		{
			return b ?? "";
		}
		if (string.IsNullOrEmpty(b))
		{
			return a;
		}
		return a + "\n\n" + b;
	}

	private static void AddTf(Dictionary<string, double> tf, string token, double weight)
	{
		if (tf.TryGetValue(token, out double cur))
		{
			tf[token] = cur + weight;
		}
		else
		{
			tf[token] = weight;
		}
	}

	private static void AddWords(Dictionary<string, double> tf, string text, double weight)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (Match m in WordRe.Matches(text.ToLowerInvariant()))
		{
			string s = Stem(m.Value);
			if (s.Length > 0)
			{
				AddTf(tf, s, weight);
			}
		}
	}

	private static void AddIdentifier(Dictionary<string, double> tf, string identifier, double weight)
	{
		if (string.IsNullOrEmpty(identifier))
		{
			return;
		}
		string spaced = Camel1.Replace(identifier, "$1 $2");
		spaced = Camel2.Replace(spaced, "$1 $2");
		foreach (Match m in WordRe.Matches(spaced.ToLowerInvariant()))
		{
			string s = Stem(m.Value);
			if (s.Length > 0)
			{
				AddTf(tf, s, weight);
			}
		}
	}

	private IndexedEntry MakeIndexed(HelpEntry e)
	{
		Dictionary<string, double> tf = new Dictionary<string, double>();
		string titleLower = e.Title.ToLowerInvariant();
		if (titleLower.IndexOf('.') >= 0)
		{
			AddTf(tf, titleLower, 7.0);
		}
		AddIdentifier(tf, e.Title, 5.0);
		if (!string.IsNullOrEmpty(e.FileBase))
		{
			AddWords(tf, e.FileBase, 2.0);
		}
		AddWords(tf, e.Summary, 1.0);
		foreach (HelpParam p in e.Params)
		{
			AddWords(tf, p.Name, 0.8);
			AddWords(tf, p.Text, 0.7);
		}
		AddWords(tf, e.Returns, 0.7);
		AddWords(tf, e.ExampleText, 0.45);
		AddWords(tf, e.ExampleCode, 0.3);
		AddWords(tf, e.Extra, 1.0);
		double len = 0.0;
		foreach (double v in tf.Values)
		{
			len += v;
		}
		return new IndexedEntry
		{
			Entry = e,
			Tf = tf,
			Length = Math.Max(1.0, len)
		};
	}

	private void AddEntry(HelpEntry e)
	{
		IndexedEntry ie = MakeIndexed(e);
		_index.Add(ie);
		foreach (string token in ie.Tf.Keys)
		{
			if (_df.TryGetValue(token, out int c))
			{
				_df[token] = c + 1;
			}
			else
			{
				_df[token] = 1;
			}
		}
	}

	private void BuildIndex()
	{
		if (_index.Count == 0)
		{
			_avgLen = 1.0;
			return;
		}
		double sum = 0.0;
		foreach (IndexedEntry e in _index)
		{
			sum += e.Length;
		}
		_avgLen = sum / _index.Count;
	}

	public List<HelpHit> Search(string query, int topK = 5)
	{
		List<HelpHit> hits = new List<HelpHit>();
		if (query == null || query.Trim().Length == 0)
		{
			return hits;
		}
		List<KeyValuePair<string, double>> qTokens = BuildQueryTokens(query);
		if (qTokens.Count == 0)
		{
			return hits;
		}
		lock (_lock)
		{
			if (_index.Count == 0)
			{
				return hits;
			}
			int n = _index.Count;
			double[] scores = new double[n];
			double k1 = 1.5;
			double b = 0.6;
			for (int i = 0; i < n; i++)
			{
				IndexedEntry e = _index[i];
				double score = 0.0;
				foreach (KeyValuePair<string, double> qt in qTokens)
				{
					string token = qt.Key;
					double qw = qt.Value;
					if (e.Tf.TryGetValue(token, out double tf) && tf > 0.0)
					{
						int df = _df.TryGetValue(token, out int c) ? c : 1;
						double idf = Math.Log(1.0 + (n - df + 0.5) / (df + 0.5));
						double norm = tf * (k1 + 1.0) / (tf + k1 * (1.0 - b + b * e.Length / _avgLen));
						score += qw * idf * norm;
					}
				}
				scores[i] = score;
			}
			double best = 0.0;
			for (int j = 0; j < n; j++)
			{
				if (scores[j] > best)
				{
					best = scores[j];
				}
			}
			if (best < 0.75)
			{
				return hits;
			}
			List<int> order = new List<int>();
			for (int k = 0; k < n; k++)
			{
				if (scores[k] > 0.0)
				{
					order.Add(k);
				}
			}
			order.Sort((a, c2) => scores[c2].CompareTo(scores[a]));
			double threshold = Math.Max(0.75, best * 0.22);
			int count = 0;
			foreach (int idx in order)
			{
				if (scores[idx] < threshold)
				{
					break;
				}
				// Skip pure type entries (T:) when a more specific member with the same prefix already scored higher.
				hits.Add(new HelpHit
				{
					Entry = _index[idx].Entry,
					Score = scores[idx]
				});
				count++;
				if (count >= topK)
				{
					break;
				}
			}
		}
		return hits;
	}

	private static List<KeyValuePair<string, double>> BuildQueryTokens(string query)
	{
		string lower = query.ToLowerInvariant();
		List<KeyValuePair<string, double>> list = new List<KeyValuePair<string, double>>();
		Dictionary<string, double> map = new Dictionary<string, double>();
		List<string> rawWords = new List<string>();
		foreach (Match m in WordRe.Matches(lower))
		{
			string w = m.Value;
			if (w.Length == 0)
			{
				continue;
			}
			rawWords.Add(w);
			if (StopWords.Contains(w))
			{
				continue;
			}
			// Single Cyrillic letters are almost always prepositions/conjunctions; single Latin letters (A, B, C, D) matter for MotorA..MotorD.
			if (w.Length == 1 && (w[0] < 'a' || w[0] > 'z'))
			{
				continue;
			}
			string s = Stem(w);
			if (map.TryGetValue(s, out double cur))
			{
				map[s] = cur + 1.0;
			}
			else
			{
				map[s] = 1.0;
			}
		}
		// Dotted identifiers (e.g. "LCD.Write", "MotorA.Start") get a big weight and are matched exactly against the entry title.
		foreach (Match m in DottedRe.Matches(lower))
		{
			string id = m.Value;
			if (map.ContainsKey(id))
			{
				map[id] = map[id] + 2.0;
			}
			else
			{
				map[id] = 2.5;
			}
		}
		// Synonym expansion (Russian/English/Ukrainian everyday words -> API terms).
		foreach (string w in rawWords)
		{
			if (!Synonyms.TryGetValue(w, out string[] exp) || exp == null)
			{
				continue;
			}
			foreach (string rawExp in exp)
			{
				string s = Stem(rawExp);
				if (s.Length == 0 || map.ContainsKey(s))
				{
					continue;
				}
				map[s] = 0.55;
			}
		}
		foreach (KeyValuePair<string, double> kv in map)
		{
			list.Add(kv);
		}
		return list;
	}

	public List<string> GetTopicNames()
	{
		List<string> names = new List<string>();
		lock (_lock)
		{
			foreach (IndexedEntry e in _index)
			{
				if (e.Entry.Kind == "T" && e.Entry.Name.Length > 0 && !names.Contains(e.Entry.Name))
				{
					names.Add(e.Entry.Name);
				}
			}
		}
		names.Sort(StringComparer.OrdinalIgnoreCase);
		return names;
	}

	/// <summary>
	/// Formats top hits as compact reference text to be embedded in an LLM prompt.
	/// </summary>
	public string BuildContext(List<HelpHit> hits, int maxChars = 4500)
	{
		StringBuilder sb = new StringBuilder();
		if (hits == null)
		{
			return "";
		}
		foreach (HelpHit h in hits)
		{
			string block = FormatEntryBlock(h.Entry, compact: false);
			if (sb.Length + block.Length + 2 > maxChars)
			{
				if (sb.Length == 0)
				{
					int take = Math.Min(block.Length, maxChars);
					sb.Append(block.Substring(0, take)).Append("...");
				}
				break;
			}
			if (sb.Length > 0)
			{
				sb.Append("\n\n");
			}
			sb.Append(block);
		}
		return sb.ToString();
	}

	public static string FormatEntryBlock(HelpEntry e, bool compact)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("### ").Append(e.Title);
		if (e.Kind == "K")
		{
			sb.Append(" (keyword)");
		}
		else if (e.Kind == "T")
		{
			sb.Append(" (object/type)");
		}
		sb.Append(" [").Append(e.File).Append("]\n");
		if (e.Summary.Length > 0)
		{
			sb.Append(e.Summary).Append('\n');
		}
		if (compact)
		{
			return sb.ToString().TrimEnd();
		}
		if (e.Params.Count > 0)
		{
			sb.Append("Params:\n");
			foreach (HelpParam p in e.Params)
			{
				sb.Append("- ").Append(p.Name).Append(": ").Append(p.Text).Append('\n');
			}
		}
		if (e.Returns.Length > 0)
		{
			sb.Append("Returns: ").Append(e.Returns).Append('\n');
		}
		if (e.ExampleText.Length > 0)
		{
			sb.Append("Example: ").Append(e.ExampleText).Append('\n');
		}
		if (e.ExampleCode.Length > 0)
		{
			sb.Append("Code:\n").Append(e.ExampleCode).Append('\n');
		}
		if (e.Extra.Length > 0)
		{
			sb.Append(e.Extra).Append('\n');
		}
		return sb.ToString().TrimEnd();
	}
}
