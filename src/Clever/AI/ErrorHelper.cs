using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using Clever.Model.Bplus;
using Clever.Model.Utils;
using Clever.ViewModel;

namespace Clever.AI;

/// <summary>Parsed compiler error line from the Clov3r output panel.</summary>
public sealed class ErrorInfo
{
	public string Raw = "";

	public string File = "";

	public int Line;

	public string Code = "";

	public string Message = "";

	public string SourceLine = "";

	public string ProgramName = "";

	public string ProgramText = "";

	public string FixedProgram;

	public TabItem ProgramTab;

	public bool FromEditor;
}

/// <summary>Rule-based analysis of a compiler error: explanation, advice and an optional corrected program.</summary>
public sealed class ErrorAnalysis
{
	public string Meaning = "";

	public string Fix = "";

	public string FixedProgram;

	public string Summary;
}

/// <summary>
/// Parses Bplus compiler errors ("file: ... line: N | code: X ===> message"), collects the surrounding code
/// and explains/fixes common errors using built-in rules (no network, no external services).
/// </summary>
internal static class ErrorHelper
{
	private static readonly HashSet<string> StructureCodes = new HashSet<string> { "1003", "1004", "1005", "1007", "1010", "1012", "1013", "1014", "1028" };

	private static readonly Regex TagRegex = new Regex("\\(([^()]+)\\)\\s*$", RegexOptions.Compiled);

	private static readonly Dictionary<string, string> ObjectNames = BuildObjectNames();

	private static readonly Dictionary<string, string> MethodNames = BuildMethodNames();

	private enum BlockKind
	{
		None,
		If,
		While,
		For,
		Sub
	}

	private static Dictionary<string, string> BuildObjectNames()
	{
		string[] names = new string[]
		{
			"LCD", "Speaker", "EV3", "Buttons", "Sensor", "Sensor1", "Sensor2", "Sensor3", "Sensor4", "Program", "Math", "Text", "File",
			"EV3File", "Mailbox", "Thread", "Time", "Vector", "Row", "Byte", "Assert", "Motor", "MotorA", "MotorB", "MotorC", "MotorD",
			"MotorAB", "MotorAC", "MotorAD", "MotorBC", "MotorBD", "MotorCD"
		};
		Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string n in names)
		{
			map[n] = n;
		}
		return map;
	}

	private static Dictionary<string, string> BuildMethodNames()
	{
		string[] names = new string[]
		{
			"Clear", "Write", "Text", "Update", "StopUpdate", "Pixel", "Line", "Circle", "FillRect", "Rect", "InverseRect", "FillCircle", "BmpFile",
			"Stop", "Start", "StartPower", "StartSteer", "StartSync", "StartSpeed", "GetSpeed", "IsBusy", "Schedule", "SchedulePower", "ScheduleSteer",
			"ScheduleSync", "ResetCount", "GetCount", "GetTacho", "Move", "MovePower", "MoveSteer", "MoveSync", "Wait", "Invert", "Off", "OffAndBrake",
			"SetSpeed", "SetPower", "SetDirectPolarity", "SetReversPolarity", "IsLarge", "IsMedium",
			"Tone", "Note", "Play", "SetLEDColor", "SystemCall", "QueueNextCommand", "GetClicks", "Flush",
			"ReadPercent", "ReadRaw", "ReadRawValue", "Raw1", "Raw3", "GetName", "GetType", "GetMode", "SetMode", "CommunicateI2C", "ReadI2CRegister",
			"ReadI2CRegisters", "WriteI2CRegister", "WriteI2CRegisters", "SendUARTData", "Delay", "End", "GetArgument",
			"Abs", "Ceiling", "Floor", "NaturalLog", "Log", "Cos", "Sin", "Tan", "ArcSin", "ArcCos", "ArcTan", "GetDegrees", "GetRadians", "SquareRoot",
			"Power", "Round", "Max", "Min", "Remainder", "GetRandomNumber", "DoubleToDecimal",
			"Append", "GetLength", "IsSubText", "EndsWith", "StartsWith", "GetSubText", "GetSubTextToEnd", "GetIndexOf", "ConvertToLowerCase",
			"ConvertToUpperCase", "GetCharacter", "GetCharacterCode", "OpenWrite", "OpenAppend", "OpenRead", "Close", "WriteLine", "WriteByte",
			"ReadLine", "ReadByte", "ReadNumberArray", "WriteNumberArray", "ConvertToNumber", "TableLookup", "Create", "CreateForNumber", "Send",
			"SendNumber", "IsAvailable", "Receive", "ReceiveNumber", "Connect", "Yield", "CreateMutex", "Lock", "Unlock", "Init", "Data", "Add",
			"Sort", "Multiply", "Delete", "Read", "Resize", "Size", "NOT", "AND_", "OR_", "XOR", "BIT", "SHL", "SHR", "ToHex", "ToBinary", "ToLogic",
			"Failed", "Equal", "NotEqual", "Less", "Greater", "LessEqual", "GreaterEqual", "Near"
		};
		Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string n in names)
		{
			map[n] = n;
		}
		return map;
	}

	private static string L(string ru, string ua, string en)
	{
		return AiText.Pick(ru, ua, en);
	}

	public static bool IsErrorLine(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		return text.IndexOf("file:", StringComparison.OrdinalIgnoreCase) >= 0
			&& text.IndexOf("line:", StringComparison.OrdinalIgnoreCase) >= 0
			&& text.IndexOf("| code:", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	public static bool TryParse(string text, out ErrorInfo info)
	{
		info = null;
		if (!IsErrorLine(text))
		{
			return false;
		}
		try
		{
			int f = text.IndexOf("file:", StringComparison.OrdinalIgnoreCase);
			int l = text.IndexOf("line:", f + 5, StringComparison.OrdinalIgnoreCase);
			int c = text.IndexOf("| code:", l + 5, StringComparison.OrdinalIgnoreCase);
			if (l < 0 || c < 0)
			{
				return false;
			}
			string file = text.Substring(f + 5, l - (f + 5)).Trim();
			string lineText = text.Substring(l + 5, c - (l + 5)).Trim();
			int line;
			if (!int.TryParse(lineText, out line) || line <= 0)
			{
				return false;
			}
			int arrow = text.IndexOf("===>", c + 7, StringComparison.Ordinal);
			string code = ((arrow >= 0) ? text.Substring(c + 7, arrow - (c + 7)) : text.Substring(c + 7)).Trim();
			string message = ((arrow >= 0) ? text.Substring(arrow + 4) : "").Trim();
			info = new ErrorInfo
			{
				Raw = text,
				File = file,
				Line = line,
				Code = code,
				Message = message
			};
			return true;
		}
		catch
		{
			info = null;
			return false;
		}
	}

	/// <summary>Returns the selected line when it is an error, otherwise the first compiler error in the output.</summary>
	public static ErrorInfo PickError(IEnumerable<string> lines, string selected)
	{
		ErrorInfo info;
		if (TryParse(selected, out info))
		{
			return info;
		}
		if (lines != null)
		{
			foreach (string line in lines)
			{
				if (TryParse(line, out info))
				{
					return info;
				}
			}
		}
		return null;
	}

	/// <summary>Finds the program in the open tabs (or on disk) and extracts the error line.</summary>
	public static void ResolveContext(ErrorInfo info)
	{
		if (info == null)
		{
			return;
		}
		info.ProgramText = "";
		info.ProgramName = "";
		info.ProgramTab = null;
		info.FromEditor = false;
		info.SourceLine = "";
		string path = (info.File ?? "").Replace("/", "\\").Trim();
		ProgramData matched = null;
		try
		{
			if (MainWindowVM.Project != null)
			{
				string fileName = Path.GetFileName(path);
				foreach (ProgramData pd in MainWindowVM.Project.GetDictionary().Values)
				{
					if (pd == null)
					{
						continue;
					}
					string full = (pd.FullPath ?? "").Replace("/", "\\").Trim();
					if (full.Length > 0 && path.Length > 0 && string.Equals(full, path, StringComparison.OrdinalIgnoreCase))
					{
						matched = pd;
						break;
					}
				}
				if (matched == null && fileName.Length > 0)
				{
					foreach (ProgramData pd in MainWindowVM.Project.GetDictionary().Values)
					{
						if (pd != null && string.Equals(pd.Name, fileName, StringComparison.OrdinalIgnoreCase))
						{
							matched = pd;
							break;
						}
					}
				}
			}
		}
		catch
		{
		}
		string text = null;
		if (matched != null)
		{
			try
			{
				text = matched.Editor?.TextArea?.Text;
			}
			catch
			{
			}
			if (text == null)
			{
				try
				{
					if (!string.IsNullOrEmpty(matched.FullPath) && File.Exists(matched.FullPath))
					{
						text = File.ReadAllText(matched.FullPath);
					}
				}
				catch
				{
				}
			}
			if (text != null)
			{
				info.ProgramText = text;
				info.ProgramName = matched.Name ?? "";
				info.ProgramTab = matched.Item;
				info.FromEditor = true;
			}
		}
		if (text == null && path.Length > 0)
		{
			try
			{
				if (File.Exists(path))
				{
					text = File.ReadAllText(path);
				}
			}
			catch
			{
			}
			info.ProgramText = text ?? "";
			info.ProgramName = Path.GetFileName(path);
		}
		info.SourceLine = GetLine(info.ProgramText, info.Line) ?? "";
	}

	/// <summary>Replaces the whole program in its editor tab with the auto-fixed code as one undo step.</summary>
	public static bool ApplyFix(ErrorInfo info)
	{
		if (info == null || string.IsNullOrEmpty(info.FixedProgram) || !info.FromEditor || info.ProgramTab == null)
		{
			return false;
		}
		try
		{
			if (MainWindowVM.Project == null)
			{
				return false;
			}
			ProgramData pd = MainWindowVM.Project.GetProgramData(info.ProgramTab);
			if (pd == null || pd.Editor == null || pd.Editor.TextArea == null)
			{
				return false;
			}
			info.ProgramTab.IsSelected = true;
			if (!CodeApplyHelper.ReplaceAll(pd.Editor, info.FixedProgram))
			{
				return false;
			}
			pd.TextChange = true;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static string[] SplitLines(string text)
	{
		return (text ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
	}

	private static string GetLine(string text, int number)
	{
		if (string.IsNullOrEmpty(text) || number <= 0)
		{
			return null;
		}
		string[] lines = SplitLines(text);
		if (number > lines.Length)
		{
			return null;
		}
		return lines[number - 1];
	}

	private static string ReplaceLine(string text, int number, string newLine)
	{
		if (text == null || number <= 0)
		{
			return text;
		}
		string newline = (text.Contains("\r\n") ? "\r\n" : "\n");
		string[] lines = SplitLines(text);
		if (number > lines.Length)
		{
			return text;
		}
		lines[number - 1] = newLine;
		return string.Join(newline, lines);
	}

	private static string LeadingWhitespace(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return "";
		}
		int i = 0;
		while (i < line.Length && (line[i] == ' ' || line[i] == '\t'))
		{
			i++;
		}
		return line.Substring(0, i);
	}

	private static int FindComment(string line)
	{
		if (line == null)
		{
			return -1;
		}
		bool inStr = false;
		for (int i = 0; i < line.Length; i++)
		{
			char c = line[i];
			if (c == '"')
			{
				inStr = !inStr;
			}
			else if (c == '\'' && !inStr)
			{
				return i;
			}
		}
		return -1;
	}

	private static string StripComment(string line)
	{
		if (line == null)
		{
			return "";
		}
		int idx = FindComment(line);
		return (idx >= 0) ? line.Substring(0, idx) : line;
	}

	/// <summary>Balances quotes and parentheses on a single line. Returns true when the line was changed.</summary>
	private static bool TryFixBrackets(string sourceLine, out string fixedLine)
	{
		fixedLine = null;
		if (string.IsNullOrEmpty(sourceLine))
		{
			return false;
		}
		int commentIdx = FindComment(sourceLine);
		string code = ((commentIdx >= 0) ? sourceLine.Substring(0, commentIdx) : sourceLine);
		string comment = ((commentIdx >= 0) ? sourceLine.Substring(commentIdx) : "");
		string lead = LeadingWhitespace(code);
		string body = code.Substring(lead.Length);
		int end = body.Length;
		while (end > 0 && char.IsWhiteSpace(body[end - 1]))
		{
			end--;
		}
		string trailing = body.Substring(end);
		body = body.Substring(0, end);
		string originalBody = body;
		int quoteCount = 0;
		foreach (char c in body)
		{
			if (c == '"')
			{
				quoteCount++;
			}
		}
		if (quoteCount % 2 != 0)
		{
			body += "\"";
		}
		StringBuilder sb = new StringBuilder();
		bool inStr = false;
		int depth = 0;
		foreach (char c in body)
		{
			if (c == '"')
			{
				inStr = !inStr;
				sb.Append(c);
			}
			else if (!inStr && c == '(')
			{
				depth++;
				sb.Append(c);
			}
			else if (!inStr && c == ')')
			{
				if (depth > 0)
				{
					depth--;
					sb.Append(c);
				}
			}
			else
			{
				sb.Append(c);
			}
		}
		while (depth > 0)
		{
			sb.Append(')');
			depth--;
		}
		string newBody = sb.ToString().TrimEnd();
		if (newBody == originalBody)
		{
			return false;
		}
		fixedLine = lead + newBody + trailing + comment;
		if (fixedLine == sourceLine)
		{
			fixedLine = null;
			return false;
		}
		return true;
	}

	private static bool HasWord(string lowered, string word)
	{
		if (!lowered.StartsWith(word, StringComparison.Ordinal))
		{
			return false;
		}
		if (lowered.Length == word.Length)
		{
			return true;
		}
		char c = lowered[word.Length];
		return char.IsWhiteSpace(c) || c == '(' || c == ':';
	}

	private static BlockKind OpenerKind(string stripped)
	{
		string s = stripped.ToLowerInvariant();
		if (HasWord(s, "if"))
		{
			return BlockKind.If;
		}
		if (HasWord(s, "while"))
		{
			return BlockKind.While;
		}
		if (HasWord(s, "for"))
		{
			return BlockKind.For;
		}
		if (HasWord(s, "function"))
		{
			return BlockKind.Sub;
		}
		return BlockKind.None;
	}

	private static BlockKind CloserKind(string stripped)
	{
		switch (stripped.TrimEnd().ToLowerInvariant())
		{
		case "endif":
			return BlockKind.If;
		case "endwhile":
			return BlockKind.While;
		case "endfor":
			return BlockKind.For;
		case "endfunction":
		case "endsub":
			return BlockKind.Sub;
		default:
			return BlockKind.None;
		}
	}

	private static string CloserName(BlockKind kind)
	{
		switch (kind)
		{
		case BlockKind.If:
			return "EndIf";
		case BlockKind.While:
			return "EndWhile";
		case BlockKind.For:
			return "EndFor";
		case BlockKind.Sub:
			return "EndFunction";
		default:
			return "";
		}
	}

	/// <summary>
	/// Simulates Bplus block nesting (If/EndIf, While/EndWhile, For/EndFor, Function/EndFunction):
	/// inserts missing closers before the closer of an outer block, comments out extra closers and appends unclosed blocks.
	/// </summary>
	private static string TryFixStructure(string program, out string summary)
	{
		summary = null;
		if (string.IsNullOrEmpty(program))
		{
			return null;
		}
		string newline = (program.Contains("\r\n") ? "\r\n" : "\n");
		string[] lines = program.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
		List<string> output = new List<string>(lines.Length + 4);
		List<BlockKind> stack = new List<BlockKind>();
		List<string> inserted = new List<string>();
		List<string> removed = new List<string>();
		foreach (string rawLine in lines)
		{
			string stripped = StripComment(rawLine).Trim();
			if (stripped.Length == 0)
			{
				output.Add(rawLine);
				continue;
			}
			BlockKind open = OpenerKind(stripped);
			if (open != BlockKind.None)
			{
				stack.Add(open);
				output.Add(rawLine);
				continue;
			}
			BlockKind close = CloserKind(stripped);
			if (close == BlockKind.None)
			{
				output.Add(rawLine);
				continue;
			}
			if (stack.Count > 0 && stack[stack.Count - 1] == close)
			{
				stack.RemoveAt(stack.Count - 1);
				output.Add(rawLine);
				continue;
			}
			int idx = stack.LastIndexOf(close);
			if (idx >= 0)
			{
				string indent = LeadingWhitespace(rawLine);
				while (stack.Count - 1 > idx)
				{
					BlockKind inner = stack[stack.Count - 1];
					stack.RemoveAt(stack.Count - 1);
					string name = CloserName(inner);
					output.Add(indent + name);
					if (!inserted.Contains(name))
					{
						inserted.Add(name);
					}
				}
				stack.RemoveAt(stack.Count - 1);
				output.Add(rawLine);
			}
			else
			{
				output.Add(LeadingWhitespace(rawLine) + "' [Clov3r] " + stripped);
				if (!removed.Contains(stripped))
				{
					removed.Add(stripped);
				}
			}
		}
		bool trailingEmpty = (output.Count > 0 && output[output.Count - 1] == "" && lines.Length > 1);
		if (trailingEmpty)
		{
			output.RemoveAt(output.Count - 1);
		}
		while (stack.Count > 0)
		{
			BlockKind b = stack[stack.Count - 1];
			stack.RemoveAt(stack.Count - 1);
			string name = CloserName(b);
			output.Add(name);
			if (!inserted.Contains(name))
			{
				inserted.Add(name);
			}
		}
		if (trailingEmpty)
		{
			output.Add("");
		}
		if (inserted.Count == 0 && removed.Count == 0)
		{
			return null;
		}
		List<string> parts = new List<string>();
		if (inserted.Count > 0)
		{
			string names = string.Join(", ", inserted);
			parts.Add(L("добавлены недостающие закрывающие блоки: " + names, "додано відсутні закриваючі блоки: " + names, "missing closing blocks added: " + names));
		}
		if (removed.Count > 0)
		{
			string names = string.Join(", ", removed);
			parts.Add(L("закомментированы лишние закрывающие блоки: " + names, "закоментовано зайві закриваючі блоки: " + names, "extra closing blocks commented out: " + names));
		}
		summary = string.Join("; ", parts);
		return string.Join(newline, output.ToArray());
	}

	private static string ExtractTag(string message)
	{
		if (string.IsNullOrWhiteSpace(message))
		{
			return "";
		}
		Match m = TagRegex.Match(message.Trim());
		if (!m.Success)
		{
			return "";
		}
		return m.Groups[1].Value.Trim();
	}

	private static bool TryCorrectIdentifier(string raw, out string corrected)
	{
		corrected = raw;
		if (string.IsNullOrWhiteSpace(raw))
		{
			return false;
		}
		string tag = raw.Trim();
		if (tag.IndexOf(' ') >= 0)
		{
			return false;
		}
		string[] parts = tag.Split('.');
		if (parts.Length < 2)
		{
			return false;
		}
		bool changed = false;
		string first;
		if (!ObjectNames.TryGetValue(parts[0], out first))
		{
			return false;
		}
		if (first != parts[0])
		{
			parts[0] = first;
			changed = true;
		}
		for (int i = 1; i < parts.Length; i++)
		{
			string p = parts[i];
			if (p.Length == 0)
			{
				return false;
			}
			if (i == parts.Length - 1)
			{
				string method;
				if (!MethodNames.TryGetValue(p, out method))
				{
					return false;
				}
				if (method != p)
				{
					parts[i] = method;
					changed = true;
				}
			}
			else if (p.Length == 1 && char.IsLetter(p[0]))
			{
				string up = char.ToUpperInvariant(p[0]).ToString();
				if (up != p)
				{
					parts[i] = up;
					changed = true;
				}
			}
			else
			{
				return false;
			}
		}
		corrected = string.Join(".", parts);
		return changed;
	}

	private static string DigitsCode(string code)
	{
		if (string.IsNullOrEmpty(code))
		{
			return "";
		}
		StringBuilder sb = new StringBuilder();
		foreach (char c in code)
		{
			if (char.IsDigit(c))
			{
				sb.Append(c);
			}
		}
		return sb.ToString();
	}

	private static string StructureMeaning(string digits, int line)
	{
		switch (digits)
		{
		case "1012":
			return L("Конструкция If ... Then в строке " + line + " не закрыта: компилятор дошёл до конца программы (или внешнего блока) и не нашёл EndIf.", "Конструкція If ... Then у рядку " + line + " не закрита: компілятор дійшов до кінця програми (або зовнішнього блоку) і не знайшов EndIf.", "The If ... Then block at line " + line + " is not closed: the compiler reached the end of the program (or an outer block) without finding EndIf.");
		case "1013":
			return L("Цикл For ... To ... в строке " + line + " не закрыт: не хватает EndFor.", "Цикл For ... To ... у рядку " + line + " не закритий: бракує EndFor.", "The For ... To ... loop at line " + line + " is not closed: EndFor is missing.");
		case "1014":
			return L("Цикл While в строке " + line + " не закрыт: не хватает EndWhile.", "Цикл While у рядку " + line + " не закритий: бракує EndWhile.", "The While loop at line " + line + " is not closed: EndWhile is missing.");
		case "1028":
			return L("Определение функции Function в строке " + line + " не закрыто: не хватает EndFunction.", "Визначення функції Function у рядку " + line + " не закрито: бракує EndFunction.", "The Function definition at line " + line + " is not closed: EndFunction is missing.");
		case "1003":
			return L("Структура If закрыта неправильно: компилятор встретил не тот закрывающий блок (или вложенный блок не закрыт перед EndIf).", "Структура If закрита неправильно: компілятор зустрів не той закриваючий блок (або вкладений блок не закритий перед EndIf).", "The If structure is closed incorrectly: the compiler met a wrong closing block (or a nested block is not closed before EndIf).");
		case "1005":
			return L("Структура For закрыта неправильно: перед EndFor не закрыт вложенный блок или вместо EndFor стоит другой блок.", "Структура For закрита неправильно: перед EndFor не закритий вкладений блок або замість EndFor стоїть інший блок.", "The For structure is closed incorrectly: a nested block is not closed before EndFor, or another block is used instead of EndFor.");
		case "1007":
			return L("Структура While закрыта неправильно: перед EndWhile не закрыт вложенный блок или вместо EndWhile стоит другой блок.", "Структура While закрита неправильно: перед EndWhile не закритий вкладений блок або замість EndWhile стоїть інший блок.", "The While structure is closed incorrectly: a nested block is not closed before EndWhile, or another block is used instead of EndWhile.");
		case "1010":
			return L("Лишний EndFunction/EndSub: закрывающий блок есть, а открывающего Function для него нет.", "Зайвий EndFunction/EndSub: закриваючий блок є, а відкриваючого Function для нього немає.", "Extra EndFunction/EndSub: there is a closing block without a matching Function.");
		default:
			return L("Закрывающий блок (EndIf/EndWhile/EndFor/EndFunction) в строке " + line + " не имеет соответствующего открывающего блока.", "Закриваючий блок (EndIf/EndWhile/EndFor/EndFunction) у рядку " + line + " не має відповідного відкриваючого блоку.", "The closing block (EndIf/EndWhile/EndFor/EndFunction) at line " + line + " has no matching opening block.");
		}
	}

	/// <summary>Analyzes the error and, when possible, builds the fully corrected program.</summary>
	public static ErrorAnalysis Analyze(ErrorInfo info)
	{
		ErrorAnalysis a = new ErrorAnalysis();
		if (info == null)
		{
			return a;
		}
		string digits = DigitsCode(info.Code);
		int line = info.Line;
		string message = info.Message ?? "";
		if (digits == "1001")
		{
			a.Meaning = L("В строке " + line + " компилятор обнаружил проблему со скобками или кавычками (код 1001 «Лишняя скобка»): открывающая «(» не закрыта, закрывающих «)» больше, чем открывающих, либо не закрыта двойная кавычка.", "У рядку " + line + " компілятор виявив проблему з дужками або лапками (код 1001 «Зайва дужка»): відкриваюча «(» не закрита, закриваючих «)» більше, ніж відкриваючих, або не закрита подвійна лапка.", "On line " + line + " the compiler found a bracket or quote problem (code 1001 \"Extra bracket\"): an opening \"(\" is not closed, there are more \")\" than \"(\", or a double quote is not closed.");
			a.Fix = L("Проверьте строку " + line + ": каждой «(» должна соответствовать «)»; текст в кавычках должен быть закрыт: \"текст\"; аргументы разделяются запятыми. Пример: LCD.Write(20, 40, \"Hello\").", "Перевірте рядок " + line + ": кожній «(» повинна відповідати «)»; текст у лапках має бути закритий: \"текст\"; аргументи розділяються комами. Приклад: LCD.Write(20, 40, \"Hello\").", "Check line " + line + ": every \"(\" must have a matching \")\"; quoted text must be closed: \"text\"; arguments are separated by commas. Example: LCD.Write(20, 40, \"Hello\").");
			string fixedLine;
			if (TryFixBrackets(info.SourceLine, out fixedLine) && fixedLine != null)
			{
				if (info.FromEditor && !string.IsNullOrEmpty(info.ProgramText))
				{
					a.FixedProgram = ReplaceLine(info.ProgramText, line, fixedLine);
					a.Summary = L("исправлена строка " + line + " (сбалансированы скобки и кавычки)", "виправлено рядок " + line + " (збалансовано дужки та лапки)", "line " + line + " fixed (brackets and quotes balanced)");
				}
				a.Fix += "\n" + L("Исправленная строка " + line + ": ", "Виправлений рядок " + line + ": ", "Fixed line " + line + ": ") + fixedLine.Trim();
			}
			return a;
		}
		if (StructureCodes.Contains(digits))
		{
			a.Meaning = StructureMeaning(digits, line);
			a.Fix = L("Проверьте парность блоков: If ... Then — EndIf, While ... — EndWhile, For ... — EndFor, Function ... — EndFunction. Вложенные блоки должны закрываться в обратном порядке; отступы не влияют на структуру, но помогают её увидеть.", "Перевірте парність блоків: If ... Then — EndIf, While ... — EndWhile, For ... — EndFor, Function ... — EndFunction. Вкладені блоки мають закриватися у зворотному порядку; відступи не впливають на структуру, але допомагають її побачити.", "Check that blocks are paired: If ... Then — EndIf, While ... — EndWhile, For ... — EndFor, Function ... — EndFunction. Nested blocks must be closed in reverse order; indentation does not affect the structure but helps to see it.");
			string summary;
			string fixedText = TryFixStructure(info.ProgramText, out summary);
			if (fixedText != null && fixedText != info.ProgramText)
			{
				if (info.FromEditor)
				{
					a.FixedProgram = fixedText;
					a.Summary = summary;
				}
				else if (!string.IsNullOrEmpty(summary))
				{
					a.Fix += "\n" + L("Что нужно сделать: ", "Що потрібно зробити: ", "What to change: ") + summary + ".";
				}
			}
			return a;
		}
		if (digits == "1806" || digits == "1301")
		{
			string tag = ExtractTag(message);
			bool isFunction = (digits == "1806");
			if (isFunction)
			{
				a.Meaning = (tag.Length > 0)
					? L("Функция или процедура «" + tag + "» не найдена. Bplus не знает такого имени: возможно, опечатка, неверный регистр букв или функция не определена/не подключена.", "Функцію або процедуру «" + tag + "» не знайдено. Bplus не знає такого імені: можливо, друкарська помилка, неправильний регістр літер або функція не визначена/не підключена.", "Function or procedure \"" + tag + "\" was not found. Bplus does not know this name: likely a typo, wrong letter case, or the function is not defined/imported.")
					: L("Функция или процедура не найдена: возможно, опечатка, неверный регистр букв или функция не определена/не подключена.", "Функцію або процедуру не знайдено: можливо, друкарська помилка, неправильний регістр літер або функція не визначена/не підключена.", "Function or procedure was not found: likely a typo, wrong letter case, or the function is not defined/imported.");
				a.Fix = L("Проверьте написание и регистр имён (Bplus различает регистр: Motor.Start, а не motor.start). Убедитесь, что функция определена в этой программе или в подключённом модуле/файле Include и вызывается с правильным числом аргументов.", "Перевірте написання та регістр імен (Bplus розрізняє регістр: Motor.Start, а не motor.start). Переконайтеся, що функція визначена в цій програмі або в підключеному модулі/файлі Include і викликається з правильною кількістю аргументів.", "Check spelling and letter case (Bplus is case-sensitive: Motor.Start, not motor.start). Make sure the function is defined in this program or in an imported module/Include file and is called with the right number of arguments.");
			}
			else
			{
				a.Meaning = (tag.Length > 0)
					? L("Метод «" + tag + "» не найден у объекта. Bplus не знает такого метода: возможны опечатка, неверный регистр букв или неподходящий объект.", "Метод «" + tag + "» не знайдено в об'єкта. Bplus не знає такого методу: можливі друкарська помилка, неправильний регістр літер або невідповідний об'єкт.", "Method \"" + tag + "\" was not found on the object. Bplus does not know this method: likely a typo, wrong letter case, or wrong object.")
					: L("Метод не найден у объекта: возможны опечатка, неверный регистр букв или неподходящий объект.", "Метод не знайдено в об'єкта: можливі друкарська помилка, неправильний регістр літер або невідповідний об'єкт.", "Method was not found on the object: likely a typo, wrong letter case, or wrong object.");
				a.Fix = L("Проверьте имя объекта и метода и регистр букв (Bplus различает регистр: Motor.Start, LCD.Write, EV3.SetLEDColor). Список методов объекта ищите в справке Clov3r (клавиша F1).", "Перевірте ім'я об'єкта та методу і регістр літер (Bplus розрізняє регістр: Motor.Start, LCD.Write, EV3.SetLEDColor). Список методів об'єкта шукайте в довідці Clov3r (клавіша F1).", "Check the object and method names and letter case (Bplus is case-sensitive: Motor.Start, LCD.Write, EV3.SetLEDColor). See the Clov3r help (F1) for the object's method list.");
			}
			string corrected;
			if (tag.Length > 0 && TryCorrectIdentifier(tag, out corrected) && corrected != tag)
			{
				a.Fix += "\n" + L("Возможно, имелось в виду: ", "Можливо, малося на увазі: ", "Did you mean: ") + "`" + corrected + "`.";
				int idx = info.SourceLine.IndexOf(tag, StringComparison.Ordinal);
				if (idx < 0)
				{
					idx = info.SourceLine.IndexOf(tag, StringComparison.OrdinalIgnoreCase);
				}
				if (idx >= 0)
				{
					string fixedLine = info.SourceLine.Substring(0, idx) + corrected + info.SourceLine.Substring(idx + tag.Length);
					if (info.FromEditor && !string.IsNullOrEmpty(info.ProgramText))
					{
						a.FixedProgram = ReplaceLine(info.ProgramText, line, fixedLine);
						a.Summary = L("исправлен регистр/написание: " + tag + " → " + corrected, "виправлено регістр/написання: " + tag + " → " + corrected, "fixed name/case: " + tag + " → " + corrected);
					}
					a.Fix += "\n" + L("Исправленная строка " + line + ": ", "Виправлений рядок " + line + ": ", "Fixed line " + line + ": ") + fixedLine.Trim();
				}
			}
			return a;
		}
		if (digits == "1809")
		{
			string name = "";
			string[] tokens = message.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (tokens.Length > 0)
			{
				name = tokens[tokens.Length - 1];
			}
			a.Meaning = L("Функция с таким именем и количеством параметров уже определена" + (name.Length > 0 ? " (" + name + ")" : "") + ". В одной программе нельзя дважды объявлять функцию с одинаковым именем и одинаковым числом параметров.", "Функція з таким іменем і кількістю параметрів уже визначена" + (name.Length > 0 ? " (" + name + ")" : "") + ". В одній програмі не можна двічі оголошувати функцію з однаковим іменем і однаковою кількістю параметрів.", "A function with the same name and the same number of parameters is already defined" + (name.Length > 0 ? " (" + name + ")" : "") + ". A program cannot declare two functions with the same name and parameter count.");
			a.Fix = L("Переименуйте одну из функций или удалите лишнее определение Function ... EndFunction. Если это основная программа, помните, что Function Main() может быть только одна.", "Перейменуйте одну з функцій або видаліть зайве визначення Function ... EndFunction. Якщо це основна програма, пам'ятайте, що Function Main() може бути лише одна.", "Rename one of the functions or remove the extra Function ... EndFunction definition. Remember that a program can have only one main Function Main().");
			return a;
		}
		if (digits == "1805")
		{
			a.Meaning = L("В строке " + line + " недопустимо записано параметры функции (список в скобках после имени Function).", "У рядку " + line + " неприпустимо записано параметри функції (список у дужках після імені Function).", "The function parameters on line " + line + " are invalid (the list in parentheses after the Function name).");
			a.Fix = L("Каждый параметр описывается с направлением и типом: Function Name(in number a, in string text, out number result). Проверьте, что у каждого параметра указаны in или out и тип (number, string и т. п.), а параметры разделены запятыми.", "Кожен параметр описується з напрямком і типом: Function Name(in number a, in string text, out number result). Перевірте, що в кожного параметра вказані in або out і тип (number, string тощо), а параметри розділені комами.", "Each parameter is declared with direction and type: Function Name(in number a, in string text, out number result). Make sure every parameter has in or out and a type (number, string, etc.), and parameters are separated by commas.");
			return a;
		}
		if (digits == "1601")
		{
			a.Meaning = L("Неверное определение процедуры в строке " + line + ". Bplus поддерживает функции в виде Function Name(...) ... EndFunction; запись Sub ... EndSub не подходит.", "Неправильне визначення процедури в рядку " + line + ". Bplus підтримує функції у вигляді Function Name(...) ... EndFunction; запис Sub ... EndSub не підходить.", "Invalid procedure definition on line " + line + ". Bplus uses Function Name(...) ... EndFunction; Sub ... EndSub is not supported.");
			a.Fix = L("Замените Sub Name(...) на Function Name(...), а EndSub — на EndFunction.", "Замініть Sub Name(...) на Function Name(...), а EndSub — на EndFunction.", "Replace Sub Name(...) with Function Name(...) and EndSub with EndFunction.");
			return a;
		}
		string detail = (message.Length > 0) ? message : L("без текстового описания", "без текстового опису", "no description");
		a.Meaning = L("Компилятор Bplus сообщил об ошибке в строке " + line + (info.Code.Length > 0 ? " (код " + info.Code + ")" : "") + ": " + detail + ".", "Компілятор Bplus повідомив про помилку в рядку " + line + (info.Code.Length > 0 ? " (код " + info.Code + ")" : "") + ": " + detail + ".", "The Bplus compiler reported an error on line " + line + (info.Code.Length > 0 ? " (code " + info.Code + ")" : "") + ": " + detail + ".");
		a.Fix = L("Проверьте строку " + line + " и соседние строки: синтаксис, скобки, кавычки, регистр имён. Дважды кликните по ошибке в списке вывода, чтобы перейти к нужной строке.", "Перевірте рядок " + line + " і сусідні рядки: синтаксис, дужки, лапки, регістр імен. Двічі клікніть по помилці у списку виводу, щоб перейти до потрібного рядка.", "Check line " + line + " and the surrounding lines: syntax, brackets, quotes, letter case. Double-click the error in the output list to jump to that line.");
		return a;
	}

	/// <summary>Formatted explanation: meaning of the error, the source line and how to fix it (without the full program text).</summary>
	public static string Explain(ErrorInfo info)
	{
		if (info == null)
		{
			return "";
		}
		ErrorAnalysis a = Analyze(info);
		info.FixedProgram = a.FixedProgram;
		StringBuilder sb = new StringBuilder();
		sb.AppendLine(AiText.ErrorHeader(info.Line, info.Code, info.Message));
		if (!string.IsNullOrEmpty(info.ProgramName))
		{
			sb.AppendLine(AiText.ErrorProgramLabel + info.ProgramName);
		}
		sb.AppendLine();
		sb.AppendLine(a.Meaning);
		string src = (info.SourceLine ?? "").TrimEnd();
		if (src.Length > 0)
		{
			if (src.Length > 400)
			{
				src = src.Substring(0, 400) + "…";
			}
			sb.AppendLine();
			sb.AppendLine(AiText.ErrorSourceLine);
			sb.AppendLine("    " + src.Trim());
		}
		sb.AppendLine();
		sb.AppendLine(AiText.ErrorHowToFix);
		sb.AppendLine(a.Fix);
		if (!string.IsNullOrEmpty(a.FixedProgram))
		{
			if (!string.IsNullOrEmpty(a.Summary))
			{
				sb.AppendLine();
				sb.AppendLine(AiText.ErrorFixedSummary(a.Summary + "."));
			}
			sb.AppendLine();
			sb.AppendLine(AiText.ErrorApplyHint);
		}
		else
		{
			sb.AppendLine();
			sb.AppendLine(AiText.ErrorNoAutoFix);
		}
		return sb.ToString().TrimEnd();
	}
}
