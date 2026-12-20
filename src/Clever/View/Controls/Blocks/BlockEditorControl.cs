using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Clever.AI;
using Clever.CommonData;
using Clever.Model.Bplus;
using Clever.Model.Utils;
using Clever.ViewModel;
using Microsoft.Win32;

namespace Clever.View.Controls.Blocks;

public sealed class BlockInstance
{
	public string Kind { get; set; }

	public Dictionary<string, string> Params { get; set; }
}

public sealed class BlockSchemeFile
{
	public int Version { get; set; }

	public List<BlockInstance> Blocks { get; set; }
}

/// <summary>
/// Visual Bplus block builder shown in the "Block builder" tab of the settings dialog.
/// Blocks are stored as JSON in a .clblocks file next to a saved program (or in %APPDATA%\Clov3r\&lt;version&gt;\Blocks),
/// and can be exported to .bp or applied to the active editor tab as a single undo step.
/// </summary>
public partial class BlockEditorControl : UserControl
{
	private sealed class ParamSpec
	{
		public string Key;

		public string Default;

		public ParamSpec(string key, string def)
		{
			Key = key;
			Default = def;
		}
	}

	private sealed class KindDef
	{
		public string Kind;

		public string Category;

		public ParamSpec[] Params;
	}

	private sealed class ParamMeta
	{
		public bool IsBool;

		public bool Multiline;

		public double Width;

		public string Tip;
	}

	private sealed class GenResult
	{
		public string Code = "";

		public List<string> MissedClosers = new List<string>();

		public List<string> SkippedClosers = new List<string>();
	}

	private static readonly string[] CategoryOrder = new string[] { "motion", "display", "control", "data", "files", "wireless", "ends" };

	private static readonly List<KindDef> KindList = BuildKinds();

	private static readonly Dictionary<string, KindDef> KindMap = KindList.ToDictionary(k => k.Kind, k => k);

	private static readonly Dictionary<string, ParamMeta> ParamMetaMap = BuildParamMeta();

	private readonly List<BlockInstance> _blocks = new List<BlockInstance>();

	private bool _loaded;

	private bool _dirty;

	private bool _building;

	private int _selected = -1;

	private string _hint = "";

	private string _schemePath = "";

	public BlockEditorControl()
	{
		InitializeComponent();
		ApplyLocalization();
		BuildPalette();
		Loaded += delegate
		{
			EnsureLoaded();
		};
	}

	private static List<KindDef> BuildKinds()
	{
		return new List<KindDef>
		{
			new KindDef { Kind = "MotorStart", Category = "motion", Params = new[] { new ParamSpec("ports", "A"), new ParamSpec("speed", "50") } },
			new KindDef { Kind = "MotorStop", Category = "motion", Params = new[] { new ParamSpec("ports", "A"), new ParamSpec("brake", "True") } },
			new KindDef { Kind = "MotorMove", Category = "motion", Params = new[] { new ParamSpec("ports", "A"), new ParamSpec("speed", "50"), new ParamSpec("degrees", "360"), new ParamSpec("brake", "True") } },
			new KindDef { Kind = "MotorSteer", Category = "motion", Params = new[] { new ParamSpec("ports", "AB"), new ParamSpec("speed", "50"), new ParamSpec("turn", "0"), new ParamSpec("degrees", "720"), new ParamSpec("brake", "True") } },
			// v1.2.0 (#14): encoder movement
			new KindDef { Kind = "MotorResetCount", Category = "motion", Params = new[] { new ParamSpec("ports", "A") } },
			new KindDef { Kind = "MotorGetCount", Category = "motion", Params = new[] { new ParamSpec("mport", "A"), new ParamSpec("variable", "count") } },
			new KindDef { Kind = "MotorMoveEncoder", Category = "motion", Params = new[] { new ParamSpec("ports", "A"), new ParamSpec("speed", "50"), new ParamSpec("counts", "360"), new ParamSpec("brake", "True") } },
			new KindDef { Kind = "MotorWait", Category = "motion", Params = new[] { new ParamSpec("ports", "A") } },
			new KindDef { Kind = "LcdClear", Category = "display", Params = new ParamSpec[0] },
			new KindDef { Kind = "LcdWrite", Category = "display", Params = new[] { new ParamSpec("x", "10"), new ParamSpec("y", "20"), new ParamSpec("text", "Hello") } },
			new KindDef { Kind = "SpeakerTone", Category = "display", Params = new[] { new ParamSpec("volume", "50"), new ParamSpec("frequency", "500"), new ParamSpec("duration", "500"), new ParamSpec("wait", "True") } },
			new KindDef { Kind = "LedColor", Category = "display", Params = new[] { new ParamSpec("color", "GREEN"), new ParamSpec("effect", "NORMAL") } },
			new KindDef { Kind = "Delay", Category = "control", Params = new[] { new ParamSpec("ms", "1000") } },
			new KindDef { Kind = "ButtonsWait", Category = "control", Params = new ParamSpec[0] },
			new KindDef { Kind = "WhileStart", Category = "control", Params = new[] { new ParamSpec("condition", "True") } },
			new KindDef { Kind = "ForStart", Category = "control", Params = new[] { new ParamSpec("variable", "i"), new ParamSpec("from", "1"), new ParamSpec("to", "10") } },
			new KindDef { Kind = "IfStart", Category = "control", Params = new[] { new ParamSpec("condition", "Sensor.ReadPercent(1) > 50") } },
			new KindDef { Kind = "ElseIf", Category = "control", Params = new[] { new ParamSpec("condition", "Sensor.ReadPercent(1) < 15") } },
			new KindDef { Kind = "Else", Category = "control", Params = new ParamSpec[0] },
			// v1.2.0 (#14): Switch/Case (compiled to If/ElseIf/EndIf) and PID regulator
			new KindDef { Kind = "SwitchStart", Category = "control", Params = new[] { new ParamSpec("variable", "sw"), new ParamSpec("expr", "Sensor.ReadPercent(1)") } },
			new KindDef { Kind = "Case", Category = "control", Params = new[] { new ParamSpec("value", "1") } },
			new KindDef { Kind = "PidStep", Category = "control", Params = new[] { new ParamSpec("input", "Sensor.ReadPercent(1)"), new ParamSpec("setpoint", "50"), new ParamSpec("kp", "1.2"), new ParamSpec("ki", "0.0"), new ParamSpec("kd", "0.3"), new ParamSpec("dt", "0.05"), new ParamSpec("output", "u") } },
			new KindDef { Kind = "PidReset", Category = "control", Params = new[] { new ParamSpec("output", "u") } },
			new KindDef { Kind = "VarAssign", Category = "data", Params = new[] { new ParamSpec("name", "x"), new ParamSpec("value", "0") } },
			new KindDef { Kind = "SensorRead", Category = "data", Params = new[] { new ParamSpec("variable", "distance"), new ParamSpec("port", "1") } },
			// v1.2.0 (#14): color calibration and raw sensor modes
			new KindDef { Kind = "SensorSetMode", Category = "data", Params = new[] { new ParamSpec("port", "2"), new ParamSpec("mode", "2") } },
			new KindDef { Kind = "ColorNumber", Category = "data", Params = new[] { new ParamSpec("port", "2"), new ParamSpec("variable", "color") } },
			new KindDef { Kind = "ColorRgb", Category = "data", Params = new[] { new ParamSpec("port", "2"), new ParamSpec("rvar", "red"), new ParamSpec("gvar", "green"), new ParamSpec("bvar", "blue") } },
			new KindDef { Kind = "SensorReadRaw", Category = "data", Params = new[] { new ParamSpec("port", "2"), new ParamSpec("index", "0"), new ParamSpec("variable", "raw") } },
			// v1.2.0 (#14): files on the EV3 brick
			new KindDef { Kind = "FileOpen", Category = "files", Params = new[] { new ParamSpec("mode", "write"), new ParamSpec("file", "log.txt"), new ParamSpec("handle", "f") } },
			new KindDef { Kind = "FileWriteLine", Category = "files", Params = new[] { new ParamSpec("handle", "f"), new ParamSpec("text", "Hello EV3") } },
			new KindDef { Kind = "FileReadLine", Category = "files", Params = new[] { new ParamSpec("handle", "f"), new ParamSpec("variable", "line") } },
			new KindDef { Kind = "FileWriteByte", Category = "files", Params = new[] { new ParamSpec("handle", "f"), new ParamSpec("byte", "65") } },
			new KindDef { Kind = "FileReadByte", Category = "files", Params = new[] { new ParamSpec("handle", "f"), new ParamSpec("variable", "byte") } },
			new KindDef { Kind = "FileConvert", Category = "files", Params = new[] { new ParamSpec("text", "txt"), new ParamSpec("variable", "num") } },
			new KindDef { Kind = "FileClose", Category = "files", Params = new[] { new ParamSpec("handle", "f") } },
			// v1.2.0 (#14): Bluetooth messages via Mailbox
			new KindDef { Kind = "MailboxCreate", Category = "wireless", Params = new[] { new ParamSpec("box", "box1"), new ParamSpec("mode", "text") } },
			new KindDef { Kind = "MailboxConnect", Category = "wireless", Params = new[] { new ParamSpec("brick", "EV3") } },
			new KindDef { Kind = "MailboxSend", Category = "wireless", Params = new[] { new ParamSpec("brick", "EV3"), new ParamSpec("box", "box1"), new ParamSpec("message", "Hello") } },
			new KindDef { Kind = "MailboxSendNumber", Category = "wireless", Params = new[] { new ParamSpec("brick", "EV3"), new ParamSpec("box", "box1"), new ParamSpec("number", "42") } },
			new KindDef { Kind = "MailboxReceive", Category = "wireless", Params = new[] { new ParamSpec("box", "box1"), new ParamSpec("variable", "msg") } },
			new KindDef { Kind = "MailboxReceiveNumber", Category = "wireless", Params = new[] { new ParamSpec("box", "box1"), new ParamSpec("variable", "num") } },
			new KindDef { Kind = "MailboxIsAvailable", Category = "wireless", Params = new[] { new ParamSpec("box", "box1"), new ParamSpec("variable", "flag") } },
			new KindDef { Kind = "RawCode", Category = "data", Params = new[] { new ParamSpec("code", "' комментарий") } },
			new KindDef { Kind = "WhileEnd", Category = "ends", Params = new ParamSpec[0] },
			new KindDef { Kind = "ForEnd", Category = "ends", Params = new ParamSpec[0] },
			new KindDef { Kind = "EndIf", Category = "ends", Params = new ParamSpec[0] },
			new KindDef { Kind = "SwitchEnd", Category = "ends", Params = new ParamSpec[0] }
		};
	}

	private static Dictionary<string, ParamMeta> BuildParamMeta()
	{
		Dictionary<string, ParamMeta> m = new Dictionary<string, ParamMeta>();
		m["ports"] = new ParamMeta { Width = 62, Tip = AiText.BlockParamTip("ports") };
		m["speed"] = new ParamMeta { Width = 52, Tip = AiText.BlockParamTip("speed") };
		m["degrees"] = new ParamMeta { Width = 62, Tip = AiText.Pick("Угол поворота в градусах", "Кут повороту в градусах", "Rotation angle in degrees") };
		m["brake"] = new ParamMeta { IsBool = true, Tip = AiText.BlockParamTip("brake") };
		m["turn"] = new ParamMeta { Width = 52, Tip = AiText.BlockParamTip("turn") };
		m["ms"] = new ParamMeta { Width = 72, Tip = AiText.Pick("Задержка в миллисекундах (1000 = 1 секунда)", "Затримка в мілісекундах (1000 = 1 секунда)", "Delay in milliseconds (1000 = 1 second)") };
		m["x"] = new ParamMeta { Width = 48, Tip = null };
		m["y"] = new ParamMeta { Width = 48, Tip = null };
		m["text"] = new ParamMeta { Width = 150, Tip = AiText.BlockParamTip("text") };
		m["volume"] = new ParamMeta { Width = 48, Tip = AiText.Pick("Громкость 0–100", "Гучність 0–100", "Volume 0–100") };
		m["frequency"] = new ParamMeta { Width = 62, Tip = AiText.Pick("Частота 250–10000 Гц", "Частота 250–10000 Гц", "Frequency 250–10000 Hz") };
		m["duration"] = new ParamMeta { Width = 62, Tip = AiText.Pick("Длительность 50–60000 мс", "Тривалість 50–60000 мс", "Duration 50–60000 ms") };
		m["wait"] = new ParamMeta { IsBool = true, Tip = AiText.Pick("Ждать окончания звука (Speaker.Wait)", "Чекати завершення звуку (Speaker.Wait)", "Wait until the tone finishes (Speaker.Wait)") };
		m["color"] = new ParamMeta { Width = 76, Tip = AiText.BlockParamTip("color") };
		m["effect"] = new ParamMeta { Width = 76, Tip = AiText.BlockParamTip("effect") };
		m["condition"] = new ParamMeta { Width = 232, Tip = AiText.BlockParamTip("condition") };
		m["variable"] = new ParamMeta { Width = 92, Tip = AiText.Pick("Имя переменной", "Ім'я змінної", "Variable name") };
		m["from"] = new ParamMeta { Width = 52, Tip = AiText.Pick("Начальное значение", "Початкове значення", "Start value") };
		m["to"] = new ParamMeta { Width = 52, Tip = AiText.Pick("Конечное значение", "Кінцеве значення", "End value") };
		m["name"] = new ParamMeta { Width = 92, Tip = AiText.Pick("Имя переменной", "Ім'я змінної", "Variable name") };
		m["value"] = new ParamMeta { Width = 120, Tip = AiText.Pick("Значение или выражение Bplus", "Значення або вираз Bplus", "Bplus value or expression") };
		m["port"] = new ParamMeta { Width = 44, Tip = AiText.Pick("Номер порта датчика: 1–4", "Номер порту датчика: 1–4", "Sensor port number: 1–4") };
		m["code"] = new ParamMeta { Multiline = true, Width = 400, Tip = AiText.BlockParamTip("code") };
		// v1.2.0 (#14): parameters of the extended block set
		m["mport"] = new ParamMeta { Width = 44, Tip = AiText.BlockParamTip("mport") };
		m["expr"] = new ParamMeta { Width = 190, Tip = AiText.BlockParamTip("expr") };
		m["kp"] = new ParamMeta { Width = 46, Tip = AiText.BlockParamTip("kp") };
		m["ki"] = new ParamMeta { Width = 46, Tip = AiText.BlockParamTip("ki") };
		m["kd"] = new ParamMeta { Width = 46, Tip = AiText.BlockParamTip("kd") };
		m["dt"] = new ParamMeta { Width = 52, Tip = AiText.BlockParamTip("dt") };
		m["input"] = new ParamMeta { Width = 170, Tip = AiText.BlockParamTip("input") };
		m["setpoint"] = new ParamMeta { Width = 64, Tip = AiText.BlockParamTip("setpoint") };
		m["output"] = new ParamMeta { Width = 70, Tip = AiText.BlockParamTip("output") };
		m["mode"] = new ParamMeta { Width = 64, Tip = AiText.BlockParamTip("mode") };
		m["index"] = new ParamMeta { Width = 44, Tip = AiText.BlockParamTip("index") };
		m["counts"] = new ParamMeta { Width = 64, Tip = AiText.BlockParamTip("counts") };
		m["rvar"] = new ParamMeta { Width = 74, Tip = AiText.BlockParamTip("rvar") };
		m["gvar"] = new ParamMeta { Width = 74, Tip = AiText.BlockParamTip("gvar") };
		m["bvar"] = new ParamMeta { Width = 74, Tip = AiText.BlockParamTip("bvar") };
		m["file"] = new ParamMeta { Width = 120, Tip = AiText.BlockParamTip("file") };
		m["handle"] = new ParamMeta { Width = 70, Tip = AiText.BlockParamTip("handle") };
		m["byte"] = new ParamMeta { Width = 52, Tip = AiText.BlockParamTip("byte") };
		m["box"] = new ParamMeta { Width = 84, Tip = AiText.BlockParamTip("box") };
		m["brick"] = new ParamMeta { Width = 84, Tip = AiText.BlockParamTip("brick") };
		m["message"] = new ParamMeta { Width = 150, Tip = AiText.BlockParamTip("message") };
		m["number"] = new ParamMeta { Width = 64, Tip = AiText.BlockParamTip("number") };
		return m;
	}

	private void ApplyLocalization()
	{
		titleText.Text = AiText.BlocksTitle;
		hintText.Text = AiText.BlocksHint;
		paletteLabel.Text = AiText.BlocksPalette;
		programLabel.Text = AiText.BlocksProgram;
		previewLabel.Text = AiText.BlocksPreview;
		clearButton.Content = AiText.BlocksClear;
		clearButton.ToolTip = AiText.BlocksClearTip;
		exportButton.Content = AiText.BlocksExport;
		exportButton.ToolTip = AiText.BlocksExportTip;
		saveButton.Content = AiText.BlocksSaveToCode;
		saveButton.ToolTip = AiText.BlocksSaveToCodeTip;
	}

	private Brush Res(string key)
	{
		try
		{
			Brush b = TryFindResource(key) as Brush;
			if (b != null)
			{
				return b;
			}
		}
		catch
		{
		}
		return Brushes.Gray;
	}

	private static Brush CategoryBrush(string category)
	{
		string hex;
		switch (category)
		{
		case "motion":
			hex = "#3B82F6";
			break;
		case "display":
			hex = "#10B981";
			break;
		case "control":
			hex = "#F59E0B";
			break;
		case "data":
			hex = "#A855F7";
			break;
		case "files":
			hex = "#0EA5E9";
			break;
		case "wireless":
			hex = "#EC4899";
			break;
		case "ends":
			hex = "#EF4444";
			break;
		default:
			hex = "#6B7280";
			break;
		}
		SolidColorBrush brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
		brush.Freeze();
		return brush;
	}

	private static string CategoryOf(string kind)
	{
		KindDef def;
		return (KindMap.TryGetValue(kind, out def) && def != null) ? def.Category : "";
	}

	private void BuildPalette()
	{
		palettePanel.Children.Clear();
		Style btnStyle = TryFindResource("BlockBtn") as Style;
		foreach (string category in CategoryOrder)
		{
			List<KindDef> kinds = KindList.Where(k => k.Category == category).ToList();
			if (kinds.Count == 0)
			{
				continue;
			}
			StackPanel group = new StackPanel
			{
				Margin = new Thickness(0, 6, 0, 2)
			};
			DockPanel head = new DockPanel
			{
				Margin = new Thickness(2, 0, 0, 5)
			};
			Border dot = new Border
			{
				Width = 4,
				Height = 14,
				CornerRadius = new CornerRadius(2),
				Background = CategoryBrush(category),
				Margin = new Thickness(0, 0, 6, 0),
				VerticalAlignment = VerticalAlignment.Center
			};
			DockPanel.SetDock(dot, Dock.Left);
			head.Children.Add(dot);
			head.Children.Add(new TextBlock
			{
				Text = AiText.BlockCategory(category),
				FontFamily = new FontFamily("Segoe UI"),
				FontSize = 12,
				FontWeight = FontWeights.SemiBold,
				Foreground = Res("th_text")
			});
			group.Children.Add(head);
			WrapPanel wrap = new WrapPanel
			{
				Orientation = Orientation.Horizontal
			};
			foreach (KindDef def in kinds)
			{
				string kind = def.Kind;
				Button btn = new Button
				{
					Content = AiText.BlockName(kind),
					Style = btnStyle,
					Margin = new Thickness(0, 0, 5, 5),
					Padding = new Thickness(8, 4, 8, 4),
					FontSize = 12,
					Tag = kind,
					ToolTip = AiText.BlockTip(kind)
				};
				AutomationProperties.SetAutomationId(btn, "palette_" + kind);
				AutomationProperties.SetName(btn, AiText.BlockName(kind));
				btn.Click += delegate
				{
					AddBlock(kind);
				};
				wrap.Children.Add(btn);
			}
			group.Children.Add(wrap);
			palettePanel.Children.Add(group);
		}
	}

	public void EnsureLoaded()
	{
		if (!_loaded)
		{
			LoadScheme();
		}
	}

	private static ProgramData GetCurrentProgramData()
	{
		try
		{
			System.Windows.Controls.TabItem tab = MainWindowVM.CurrentProgram;
			if (tab == null || MainWindowVM.Project == null)
			{
				return null;
			}
			return MainWindowVM.Project.GetProgramData(tab);
		}
		catch
		{
			return null;
		}
	}

	private static string GetBlocksDir()
	{
		string root = null;
		try
		{
			if (Configurations.Get != null)
			{
				string full = Configurations.Get.FullPath;
				if (!string.IsNullOrWhiteSpace(full))
				{
					root = Path.GetDirectoryName(full);
				}
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(root))
		{
			root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Clov3r", UpdateChecker.CurrentVersionText);
		}
		string dir = Path.Combine(root, "Blocks");
		try
		{
			Directory.CreateDirectory(dir);
		}
		catch
		{
		}
		return dir;
	}

	private static string SafeFileName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return "Program";
		}
		StringBuilder sb = new StringBuilder();
		char[] invalid = Path.GetInvalidFileNameChars();
		foreach (char c in name.Trim())
		{
			sb.Append((Array.IndexOf(invalid, c) >= 0) ? '_' : c);
		}
		string res = sb.ToString();
		return (res.Length == 0) ? "Program" : res;
	}

	private static string GetSchemePath()
	{
		ProgramData pd = GetCurrentProgramData();
		if (pd != null)
		{
			string full = (pd.FullPath ?? "").Trim();
			if (full.Length > 0)
			{
				try
				{
					string dir = Path.GetDirectoryName(full);
					if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
					{
						return Path.ChangeExtension(full, ".clblocks");
					}
				}
				catch
				{
				}
			}
			string name = Path.GetFileNameWithoutExtension(pd.Name ?? "");
			return Path.Combine(GetBlocksDir(), SafeFileName(name) + ".clblocks");
		}
		return Path.Combine(GetBlocksDir(), "untitled.clblocks");
	}

	private void LoadScheme()
	{
		_loaded = true;
		_dirty = false;
		_hint = "";
		_blocks.Clear();
		_selected = -1;
		try
		{
			_schemePath = GetSchemePath();
			if (File.Exists(_schemePath))
			{
				string json = File.ReadAllText(_schemePath, Encoding.UTF8);
				if (!string.IsNullOrWhiteSpace(json))
				{
					JavaScriptSerializer ser = new JavaScriptSerializer
					{
						MaxJsonLength = 4194304
					};
					BlockSchemeFile file = ser.Deserialize<BlockSchemeFile>(json);
					if (file != null && file.Blocks != null)
					{
						foreach (BlockInstance b in file.Blocks)
						{
							if (b == null || string.IsNullOrEmpty(b.Kind))
							{
								continue;
							}
							KindDef def;
							if (!KindMap.TryGetValue(b.Kind, out def) || def == null)
							{
								continue;
							}
							BlockInstance inst = new BlockInstance
							{
								Kind = def.Kind,
								Params = new Dictionary<string, string>()
							};
							foreach (ParamSpec spec in def.Params)
							{
								string v;
								if (b.Params != null && b.Params.TryGetValue(spec.Key, out v) && v != null)
								{
									inst.Params[spec.Key] = v;
								}
								else
								{
									inst.Params[spec.Key] = spec.Default ?? "";
								}
							}
							_blocks.Add(inst);
						}
					}
				}
			}
		}
		catch
		{
		}
		if (_blocks.Count > 0)
		{
			_selected = _blocks.Count - 1;
		}
		RebuildBlocks();
		UpdatePreview();
	}

	/// <summary>Writes the current block scheme to its .clblocks file.</summary>
	public bool SaveScheme()
	{
		return SaveSchemeInternal(force: true);
	}

	/// <summary>Writes the scheme only when the user has modified it.</summary>
	public void SaveSchemeIfDirty()
	{
		SaveSchemeInternal(force: false);
	}

	private bool SaveSchemeInternal(bool force)
	{
		if (!_loaded)
		{
			return false;
		}
		if (!force && !_dirty)
		{
			return true;
		}
		try
		{
			string path = GetSchemePath();
			BlockSchemeFile file = new BlockSchemeFile
			{
				Version = 1,
				Blocks = _blocks.Select(b => new BlockInstance
				{
					Kind = b.Kind,
					Params = new Dictionary<string, string>(b.Params ?? new Dictionary<string, string>())
				}).ToList()
			};
			JavaScriptSerializer ser = new JavaScriptSerializer();
			string json = ser.Serialize(file);
			string dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir))
			{
				Directory.CreateDirectory(dir);
			}
			File.WriteAllText(path, json, new UTF8Encoding(false));
			_schemePath = path;
			_dirty = false;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void MarkDirty()
	{
		_dirty = true;
		_hint = "";
	}

	private void AddBlock(string kind)
	{
		KindDef def;
		if (!KindMap.TryGetValue(kind, out def) || def == null)
		{
			return;
		}
		BlockInstance inst = new BlockInstance
		{
			Kind = def.Kind,
			Params = new Dictionary<string, string>()
		};
		foreach (ParamSpec spec in def.Params)
		{
			inst.Params[spec.Key] = spec.Default ?? "";
		}
		int idx = ((_selected >= 0 && _selected < _blocks.Count) ? (_selected + 1) : _blocks.Count);
		_blocks.Insert(idx, inst);
		_selected = idx;
		MarkDirty();
		RebuildBlocks();
		UpdatePreview();
		BringSelectedIntoView();
	}

	private void RemoveBlock(int index)
	{
		if (index < 0 || index >= _blocks.Count)
		{
			return;
		}
		_blocks.RemoveAt(index);
		if (_selected == index)
		{
			_selected = Math.Min(index, _blocks.Count - 1);
		}
		else if (_selected > index)
		{
			_selected--;
		}
		MarkDirty();
		RebuildBlocks();
		UpdatePreview();
	}

	private void MoveBlock(int index, int delta)
	{
		int target = index + delta;
		if (index < 0 || index >= _blocks.Count || target < 0 || target >= _blocks.Count)
		{
			return;
		}
		BlockInstance tmp = _blocks[index];
		_blocks[index] = _blocks[target];
		_blocks[target] = tmp;
		if (_selected == index)
		{
			_selected = target;
		}
		else if (_selected == target)
		{
			_selected = index;
		}
		MarkDirty();
		RebuildBlocks();
		UpdatePreview();
		BringSelectedIntoView();
	}

	private void SelectBlock(int index)
	{
		if (index < 0 || index >= _blocks.Count || _selected == index)
		{
			return;
		}
		_selected = index;
		UpdateCardSelection();
	}

	private void UpdateCardSelection()
	{
		Brush accent = Res("ai_accent");
		Brush border = Res("th_border");
		foreach (object child in blocksPanel.Children)
		{
			Border card = child as Border;
			if (card == null)
			{
				continue;
			}
			object tag = card.Tag;
			bool sel = (tag is int && (int)tag == _selected);
			card.BorderBrush = (sel ? accent : border);
			card.BorderThickness = new Thickness(sel ? 2 : 1);
		}
	}

	private void BringSelectedIntoView()
	{
		int idx = _selected;
		if (idx < 0)
		{
			return;
		}
		Dispatcher.BeginInvoke(new Action(delegate
		{
			try
			{
				foreach (object child in blocksPanel.Children)
				{
					FrameworkElement fe = child as FrameworkElement;
					if (fe != null && fe.Tag is int && (int)fe.Tag == idx)
					{
						fe.BringIntoView();
						break;
					}
				}
			}
			catch
			{
			}
		}), DispatcherPriority.Background);
	}

	private void RebuildBlocks()
	{
		_building = true;
		try
		{
			blocksPanel.Children.Clear();
			if (_blocks.Count == 0)
			{
				blocksPanel.Children.Add(new TextBlock
				{
					Text = AiText.BlocksEmpty,
					TextWrapping = TextWrapping.Wrap,
					Foreground = Res("ai_sub"),
					FontFamily = new FontFamily("Segoe UI"),
					FontSize = 12.5,
					LineHeight = 18,
					Margin = new Thickness(4, 8, 4, 8)
				});
				return;
			}
			for (int i = 0; i < _blocks.Count; i++)
			{
				blocksPanel.Children.Add(CreateCard(i));
			}
		}
		finally
		{
			_building = false;
		}
	}

	private Border CreateCard(int index)
	{
		BlockInstance inst = _blocks[index];
		KindDef def = KindMap[inst.Kind];
		string category = def.Category;
		bool selected = (index == _selected);
		Border card = new Border
		{
			Background = Res("ai_assistant_bubble"),
			BorderBrush = (selected ? Res("ai_accent") : Res("th_border")),
			BorderThickness = new Thickness(selected ? 2 : 1),
			CornerRadius = new CornerRadius(6),
			Margin = new Thickness(0, 6, 0, 0),
			Tag = index,
			Cursor = Cursors.Hand
		};
		AutomationProperties.SetAutomationId(card, "blockCard_" + index);
		AutomationProperties.SetName(card, AiText.BlockName(inst.Kind));
		int captured = index;
		card.PreviewMouseLeftButtonDown += delegate
		{
			SelectBlock(captured);
		};
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(4) });
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		Border accent = new Border
		{
			Background = CategoryBrush(category),
			CornerRadius = new CornerRadius(6, 0, 0, 6)
		};
		Grid.SetColumn(accent, 0);
		grid.Children.Add(accent);
		StackPanel body = new StackPanel
		{
			Margin = new Thickness(8, 5, 8, 7)
		};
		Grid.SetColumn(body, 1);
		grid.Children.Add(body);
		DockPanel header = new DockPanel();
		Button del = MakeMiniButton("×", AiText.BlockDelete, "blockDelete_" + index);
		del.Click += delegate
		{
			RemoveBlock(captured);
		};
		DockPanel.SetDock(del, Dock.Right);
		header.Children.Add(del);
		Button down = MakeMiniButton("↓", AiText.BlockMoveDown, "blockDown_" + index);
		down.Click += delegate
		{
			MoveBlock(captured, 1);
		};
		DockPanel.SetDock(down, Dock.Right);
		header.Children.Add(down);
		Button up = MakeMiniButton("↑", AiText.BlockMoveUp, "blockUp_" + index);
		up.Click += delegate
		{
			MoveBlock(captured, -1);
		};
		DockPanel.SetDock(up, Dock.Right);
		header.Children.Add(up);
		header.Children.Add(new TextBlock
		{
			Text = AiText.BlockName(inst.Kind),
			FontFamily = new FontFamily("Segoe UI"),
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = Res("th_text"),
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		});
		body.Children.Add(header);
		if (def.Params.Length > 0)
		{
			WrapPanel paramsPanel = new WrapPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(0, 4, 0, 0)
			};
			foreach (ParamSpec spec in def.Params)
			{
				ParamMeta meta;
				if (!ParamMetaMap.TryGetValue(spec.Key, out meta) || meta == null)
				{
					meta = new ParamMeta { Width = 90 };
				}
				paramsPanel.Children.Add(CreateParamEditor(inst, spec.Key, meta, index));
			}
			body.Children.Add(paramsPanel);
		}
		card.Child = grid;
		return card;
	}

	private Button MakeMiniButton(string glyph, string tip, string automationId)
	{
		Button btn = new Button
		{
			Content = glyph,
			Style = TryFindResource("MiniBtn") as Style,
			ToolTip = tip,
			Focusable = false
		};
		AutomationProperties.SetAutomationId(btn, automationId);
		AutomationProperties.SetName(btn, tip);
		return btn;
	}

	private FrameworkElement CreateParamEditor(BlockInstance inst, string key, ParamMeta meta, int cardIndex)
	{
		string value;
		if (!inst.Params.TryGetValue(key, out value) || value == null)
		{
			value = "";
		}
		if (meta.IsBool)
		{
			CheckBox cb = new CheckBox
			{
				Content = AiText.BlockParamLabel(key),
				Style = TryFindResource("BlockCheck") as Style,
				ToolTip = meta.Tip,
				IsChecked = string.Equals(value.Trim(), "True", StringComparison.OrdinalIgnoreCase),
				Margin = new Thickness(0, 3, 12, 0),
				Tag = key
			};
			AutomationProperties.SetAutomationId(cb, "blockParam_" + cardIndex + "_" + key);
			AutomationProperties.SetName(cb, AiText.BlockParamLabel(key));
			cb.Checked += delegate
			{
				if (!_building)
				{
					inst.Params[key] = "True";
					MarkDirty();
					UpdatePreview();
				}
			};
			cb.Unchecked += delegate
			{
				if (!_building)
				{
					inst.Params[key] = "False";
					MarkDirty();
					UpdatePreview();
				}
			};
			return cb;
		}
		StackPanel item = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0, 4, 10, 0)
		};
		if (!meta.Multiline)
		{
			item.Children.Add(new TextBlock
			{
				Text = AiText.BlockParamLabel(key),
				FontFamily = new FontFamily("Segoe UI"),
				FontSize = 11.5,
				Foreground = Res("ai_label"),
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0, 0, 5, 0)
			});
		}
		TextBox tb = new TextBox
		{
			Text = value,
			Style = TryFindResource("BlockInput") as Style,
			Width = meta.Width > 0 ? meta.Width : 90,
			ToolTip = meta.Tip,
			Tag = key
		};
		if (meta.Multiline)
		{
			tb.AcceptsReturn = true;
			tb.TextWrapping = TextWrapping.NoWrap;
			tb.Height = 62;
			tb.FontFamily = new FontFamily(Configurations.SafeEditorFont());
			tb.VerticalContentAlignment = VerticalAlignment.Top;
			tb.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
			tb.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
			tb.Margin = new Thickness(0, 3, 0, 0);
		}
		AutomationProperties.SetAutomationId(tb, "blockParam_" + cardIndex + "_" + key);
		AutomationProperties.SetName(tb, AiText.BlockParamLabel(key));
		tb.TextChanged += delegate
		{
			if (!_building)
			{
				inst.Params[key] = tb.Text ?? "";
				MarkDirty();
				UpdatePreview();
			}
		};
		item.Children.Add(tb);
		return item;
	}

	private static string Val(BlockInstance b, string key)
	{
		string v;
		if (b.Params != null && b.Params.TryGetValue(key, out v) && v != null)
		{
			return v;
		}
		return "";
	}

	private static string Quote(string s)
	{
		return "\"" + (s ?? "").Replace("\"", "'") + "\"";
	}

	private static string Ports(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return "A";
		}
		StringBuilder sb = new StringBuilder();
		foreach (char c in s)
		{
			if (char.IsLetterOrDigit(c))
			{
				sb.Append(char.ToUpperInvariant(c));
			}
		}
		string res = sb.ToString();
		return (res.Length == 0) ? "A" : res;
	}

	private static string IntVal(string s, int def, int min, int max)
	{
		int v;
		if (!int.TryParse((s ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v))
		{
			v = def;
		}
		if (v < min)
		{
			v = min;
		}
		if (v > max)
		{
			v = max;
		}
		return v.ToString(CultureInfo.InvariantCulture);
	}

	private static string BoolVal(string s)
	{
		string t = (s ?? "").Trim();
		if (string.Equals(t, "True", StringComparison.OrdinalIgnoreCase) || t == "1" || string.Equals(t, "yes", StringComparison.OrdinalIgnoreCase) || string.Equals(t, "да", StringComparison.OrdinalIgnoreCase))
		{
			return "True";
		}
		return "False";
	}

	private static string ColorVal(string s)
	{
		string t = (s ?? "").Trim().ToUpperInvariant();
		if (t == "OFF" || t == "GREEN" || t == "RED" || t == "ORANGE")
		{
			return t;
		}
		return "GREEN";
	}

	private static string EffectVal(string s)
	{
		string t = (s ?? "").Trim().ToUpperInvariant();
		if (t == "NORMAL" || t == "FLASH" || t == "PULSE")
		{
			return t;
		}
		return "NORMAL";
	}

	private static string Expr(string s, string def)
	{
		string t = (s ?? "").Trim();
		return (t.Length == 0) ? def : t;
	}

	private static string Condition(string s)
	{
		string t = (s ?? "").Trim();
		if (t.Length == 0)
		{
			return "\"True\"";
		}
		if (t.Length >= 2 && t.StartsWith("\"") && t.EndsWith("\""))
		{
			return t;
		}
		if (string.Equals(t, "true", StringComparison.OrdinalIgnoreCase))
		{
			return "\"True\"";
		}
		if (string.Equals(t, "false", StringComparison.OrdinalIgnoreCase))
		{
			return "\"False\"";
		}
		return t;
	}

	private static string VarName(string s, string def)
	{
		string t = (s ?? "").Trim();
		StringBuilder sb = new StringBuilder();
		foreach (char c in t)
		{
			if (char.IsLetterOrDigit(c) || c == '_')
			{
				sb.Append(c);
			}
		}
		if (sb.Length == 0)
		{
			return def;
		}
		if (char.IsDigit(sb[0]))
		{
			sb.Insert(0, 'v');
		}
		return sb.ToString();
	}

	private static string SinglePort(string s)
	{
		string p = Ports(s);
		return (p.Length > 1) ? p.Substring(0, 1) : p;
	}

	/// <summary>Text/number selector: "number" picks the number variant, everything else keeps the text variant.</summary>
	private static bool IsNumberMode(string s)
	{
		return string.Equals((s ?? "").Trim(), "number", StringComparison.OrdinalIgnoreCase) || string.Equals((s ?? "").Trim(), "число", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>File open mode for EV3File: read / write / append (unknown values fall back to write).</summary>
	private static string FileOpenMethod(string s)
	{
		string t = (s ?? "").Trim().ToLowerInvariant();
		if (t == "read" || t == "r" || t == "чтение")
		{
			return "OpenRead";
		}
		if (t == "append" || t == "a" || t == "дозапись")
		{
			return "OpenAppend";
		}
		return "OpenWrite";
	}

	/// <summary>Plain file name or path on the brick; control characters and quotes are dropped.</summary>
	private static string PathVal(string s, string def)
	{
		string t = (s ?? "").Trim().Replace("\"", "").Replace("'", "");
		StringBuilder sb = new StringBuilder();
		foreach (char c in t)
		{
			if (!char.IsControl(c))
			{
				sb.Append(c);
			}
		}
		string res = sb.ToString().Trim();
		return (res.Length == 0) ? def : res;
	}

	private static bool IsOpener(string kind)
	{
		return kind == "WhileStart" || kind == "ForStart" || kind == "IfStart" || kind == "SwitchStart";
	}

	private static bool IsCloser(string kind)
	{
		return kind == "WhileEnd" || kind == "ForEnd" || kind == "EndIf" || kind == "SwitchEnd";
	}

	private static string CloserFor(string opener)
	{
		if (opener == "WhileStart")
		{
			return "WhileEnd";
		}
		if (opener == "ForStart")
		{
			return "ForEnd";
		}
		if (opener == "SwitchStart")
		{
			return "SwitchEnd";
		}
		return "EndIf";
	}

	private static string OpenerFor(string closer)
	{
		if (closer == "WhileEnd")
		{
			return "WhileStart";
		}
		if (closer == "ForEnd")
		{
			return "ForStart";
		}
		if (closer == "SwitchEnd")
		{
			return "SwitchStart";
		}
		return "IfStart";
	}

	private static string CloserKeyword(string closer)
	{
		if (closer == "WhileEnd")
		{
			return "EndWhile";
		}
		if (closer == "ForEnd")
		{
			return "EndFor";
		}
		return "EndIf";
	}

	private List<string> EmitLines(BlockInstance b, int indent, string switchVar = null, bool caseElseIf = false)
	{
		List<string> res = new List<string>();
		string pad = new string(' ', Math.Max(0, indent) * 2);
		switch (b.Kind)
		{
		case "MotorStart":
			res.Add(pad + "Motor.Start(" + Quote(Ports(Val(b, "ports"))) + ", " + IntVal(Val(b, "speed"), 50, -100, 100) + ")");
			break;
		case "MotorStop":
			res.Add(pad + "Motor.Stop(" + Quote(Ports(Val(b, "ports"))) + ", " + Quote(BoolVal(Val(b, "brake"))) + ")");
			break;
		case "MotorMove":
			res.Add(pad + "Motor.Move(" + Quote(Ports(Val(b, "ports"))) + ", " + IntVal(Val(b, "speed"), 50, -100, 100) + ", " + IntVal(Val(b, "degrees"), 360, -100000, 100000) + ", " + Quote(BoolVal(Val(b, "brake"))) + ")");
			break;
		case "MotorSteer":
			res.Add(pad + "Motor.MoveSteer(" + Quote(Ports(Val(b, "ports"))) + ", " + IntVal(Val(b, "speed"), 50, -100, 100) + ", " + IntVal(Val(b, "turn"), 0, -100, 100) + ", " + IntVal(Val(b, "degrees"), 720, -100000, 100000) + ", " + Quote(BoolVal(Val(b, "brake"))) + ")");
			break;
		// v1.2.0 (#14): encoder movement
		case "MotorResetCount":
			res.Add(pad + "Motor.ResetCount(" + Quote(Ports(Val(b, "ports"))) + ")");
			break;
		case "MotorGetCount":
			res.Add(pad + VarName(Val(b, "variable"), "count") + " = Motor.GetCount(" + Quote(SinglePort(Val(b, "mport"))) + ")");
			break;
		case "MotorMoveEncoder":
		{
			string ports = Ports(Val(b, "ports"));
			string counts = IntVal(Val(b, "counts"), 360, -1000000, 1000000);
			res.Add(pad + "Motor.ResetCount(" + Quote(ports) + ")");
			res.Add(pad + "' энкодер: " + counts + " импульсов (360 импульсов = 1 оборот)");
			res.Add(pad + "Motor.Move(" + Quote(ports) + ", " + IntVal(Val(b, "speed"), 50, -100, 100) + ", " + counts + ", " + Quote(BoolVal(Val(b, "brake"))) + ")");
			break;
		}
		case "MotorWait":
			res.Add(pad + "Motor.Wait(" + Quote(Ports(Val(b, "ports"))) + ")");
			break;
		case "LcdClear":
			res.Add(pad + "LCD.Clear()");
			break;
		case "LcdWrite":
			res.Add(pad + "LCD.Write(" + IntVal(Val(b, "x"), 10, 0, 200) + ", " + IntVal(Val(b, "y"), 20, 0, 140) + ", " + Quote((Val(b, "text") ?? "").Trim()) + ")");
			break;
		case "SpeakerTone":
			res.Add(pad + "Speaker.Tone(" + IntVal(Val(b, "volume"), 50, 0, 100) + ", " + IntVal(Val(b, "frequency"), 500, 250, 10000) + ", " + IntVal(Val(b, "duration"), 500, 50, 60000) + ")");
			if (BoolVal(Val(b, "wait")) == "True")
			{
				res.Add(pad + "Speaker.Wait()");
			}
			break;
		case "LedColor":
			res.Add(pad + "EV3.SetLEDColor(" + Quote(ColorVal(Val(b, "color"))) + ", " + Quote(EffectVal(Val(b, "effect"))) + ")");
			break;
		case "Delay":
			res.Add(pad + "Program.Delay(" + IntVal(Val(b, "ms"), 1000, 0, 3600000) + ")");
			break;
		case "ButtonsWait":
			res.Add(pad + "Buttons.Wait()");
			break;
		case "WhileStart":
			res.Add(pad + "While " + Condition(Val(b, "condition")));
			break;
		case "ForStart":
			res.Add(pad + "For " + VarName(Val(b, "variable"), "i") + " = " + Expr(Val(b, "from"), "1") + " To " + Expr(Val(b, "to"), "10"));
			break;
		case "IfStart":
			res.Add(pad + "If " + Condition(Val(b, "condition")) + " Then");
			break;
		case "ElseIf":
			res.Add(pad + "ElseIf " + Condition(Val(b, "condition")) + " Then");
			break;
		case "Else":
			res.Add(pad + "Else");
			break;
		// v1.2.0 (#14): Switch/Case is compiled into If / ElseIf / EndIf over a temporary variable
		case "SwitchStart":
			res.Add(pad + VarName(Val(b, "variable"), "sw") + " = " + Expr(Val(b, "expr"), "0"));
			break;
		case "Case":
			res.Add(pad + (caseElseIf ? "ElseIf " : "If ") + VarName(switchVar, "sw") + " = " + Expr(Val(b, "value"), "0") + " Then");
			break;
		case "SwitchEnd":
			res.Add(pad + "EndIf");
			break;
		// v1.2.0 (#14): PID regulator (one step per call)
		case "PidStep":
		{
			string outv = VarName(Val(b, "output"), "u");
			string err = "pidErr_" + outv;
			string integral = "pidI_" + outv;
			string prev = "pidPrev_" + outv;
			string dt = Expr(Val(b, "dt"), "0.05");
			res.Add(pad + err + " = (" + Expr(Val(b, "setpoint"), "50") + ") - (" + Expr(Val(b, "input"), "Sensor.ReadPercent(1)") + ")");
			res.Add(pad + integral + " = " + integral + " + " + err + " * (" + dt + ")");
			res.Add(pad + outv + " = " + Expr(Val(b, "kp"), "1.2") + " * " + err + " + " + Expr(Val(b, "ki"), "0.0") + " * " + integral + " + " + Expr(Val(b, "kd"), "0.3") + " * (" + err + " - " + prev + ") / (" + dt + ")");
			res.Add(pad + prev + " = " + err);
			break;
		}
		case "PidReset":
		{
			string outv = VarName(Val(b, "output"), "u");
			res.Add(pad + "pidErr_" + outv + " = 0");
			res.Add(pad + "pidI_" + outv + " = 0");
			res.Add(pad + "pidPrev_" + outv + " = 0");
			break;
		}
		case "WhileEnd":
			res.Add(pad + "EndWhile");
			break;
		case "ForEnd":
			res.Add(pad + "EndFor");
			break;
		case "EndIf":
			res.Add(pad + "EndIf");
			break;
		case "VarAssign":
			res.Add(pad + VarName(Val(b, "name"), "x") + " = " + Expr(Val(b, "value"), "0"));
			break;
		case "SensorRead":
			res.Add(pad + VarName(Val(b, "variable"), "distance") + " = Sensor.ReadPercent(" + IntVal(Val(b, "port"), 1, 1, 4) + ")");
			break;
		// v1.2.0 (#14): sensor modes, color calibration, raw values
		case "SensorSetMode":
			res.Add(pad + "Sensor.SetMode(" + IntVal(Val(b, "port"), 1, 1, 4) + ", " + IntVal(Val(b, "mode"), 2, 0, 9) + ")");
			break;
		case "ColorNumber":
		{
			string cport = IntVal(Val(b, "port"), 2, 1, 4);
			res.Add(pad + "Sensor.SetMode(" + cport + ", 2)");
			res.Add(pad + VarName(Val(b, "variable"), "color") + " = Sensor.ReadRawValue(" + cport + ", 0)");
			break;
		}
		case "ColorRgb":
		{
			string cport = IntVal(Val(b, "port"), 2, 1, 4);
			res.Add(pad + "Sensor.SetMode(" + cport + ", 4)");
			res.Add(pad + VarName(Val(b, "rvar"), "red") + " = Sensor.ReadRawValue(" + cport + ", 0)");
			res.Add(pad + VarName(Val(b, "gvar"), "green") + " = Sensor.ReadRawValue(" + cport + ", 1)");
			res.Add(pad + VarName(Val(b, "bvar"), "blue") + " = Sensor.ReadRawValue(" + cport + ", 2)");
			break;
		}
		case "SensorReadRaw":
			res.Add(pad + VarName(Val(b, "variable"), "raw") + " = Sensor.ReadRawValue(" + IntVal(Val(b, "port"), 1, 1, 4) + ", " + IntVal(Val(b, "index"), 0, 0, 7) + ")");
			break;
		// v1.2.0 (#14): files on the EV3 brick (EV3File)
		case "FileOpen":
			res.Add(pad + VarName(Val(b, "handle"), "f") + " = EV3File." + FileOpenMethod(Val(b, "mode")) + "(" + Quote(PathVal(Val(b, "file"), "log.txt")) + ")");
			break;
		case "FileClose":
			res.Add(pad + "EV3File.Close(" + VarName(Val(b, "handle"), "f") + ")");
			break;
		case "FileWriteLine":
			res.Add(pad + "EV3File.WriteLine(" + VarName(Val(b, "handle"), "f") + ", " + Quote((Val(b, "text") ?? "").Trim()) + ")");
			break;
		case "FileReadLine":
			res.Add(pad + VarName(Val(b, "variable"), "line") + " = EV3File.ReadLine(" + VarName(Val(b, "handle"), "f") + ")");
			break;
		case "FileWriteByte":
			res.Add(pad + "EV3File.WriteByte(" + VarName(Val(b, "handle"), "f") + ", " + IntVal(Val(b, "byte"), 65, 0, 255) + ")");
			break;
		case "FileReadByte":
			res.Add(pad + VarName(Val(b, "variable"), "byte") + " = EV3File.ReadByte(" + VarName(Val(b, "handle"), "f") + ")");
			break;
		case "FileConvert":
			res.Add(pad + VarName(Val(b, "variable"), "num") + " = EV3File.ConvertToNumber(" + Expr(Val(b, "text"), "txt") + ")");
			break;
		// v1.2.0 (#14): Bluetooth messages between bricks (Mailbox)
		case "MailboxCreate":
			res.Add(pad + (IsNumberMode(Val(b, "mode")) ? "Mailbox.CreateForNumber(" : "Mailbox.Create(") + Quote(Val(b, "box") ?? "box1") + ")");
			break;
		case "MailboxConnect":
			res.Add(pad + "Mailbox.Connect(" + Quote(Val(b, "brick") ?? "EV3") + ")");
			break;
		case "MailboxSend":
			res.Add(pad + "Mailbox.Send(" + Quote(Val(b, "brick") ?? "EV3") + ", " + Quote(Val(b, "box") ?? "box1") + ", " + Quote((Val(b, "message") ?? "").Trim()) + ")");
			break;
		case "MailboxSendNumber":
			res.Add(pad + "Mailbox.SendNumber(" + Quote(Val(b, "brick") ?? "EV3") + ", " + Quote(Val(b, "box") ?? "box1") + ", " + Expr(Val(b, "number"), "0") + ")");
			break;
		case "MailboxReceive":
			res.Add(pad + VarName(Val(b, "variable"), "msg") + " = Mailbox.Receive(" + Quote(Val(b, "box") ?? "box1") + ")");
			break;
		case "MailboxReceiveNumber":
			res.Add(pad + VarName(Val(b, "variable"), "num") + " = Mailbox.ReceiveNumber(" + Quote(Val(b, "box") ?? "box1") + ")");
			break;
		case "MailboxIsAvailable":
			res.Add(pad + VarName(Val(b, "variable"), "flag") + " = Mailbox.IsAvailable(" + Quote(Val(b, "box") ?? "box1") + ")");
			break;
		case "RawCode":
		{
			string raw = (Val(b, "code") ?? "").Replace("\r\n", "\n").Replace('\r', '\n');
			if (raw.Trim().Length == 0)
			{
				res.Add(pad + "' ...");
				break;
			}
			foreach (string rl in raw.Split('\n'))
			{
				string t = rl.TrimEnd();
				res.Add((t.Trim().Length == 0) ? "" : (pad + t.TrimStart()));
			}
			break;
		}
		}
		return res;
	}

	/// <summary>Generates properly indented Bplus code from the block list, auto-closing missing blocks and skipping extra closers.</summary>
	private GenResult Generate()
	{
		GenResult r = new GenResult();
		List<string> lines = new List<string>();
		List<string> stack = new List<string>();
		List<string> switchVars = new List<string>();
		int indent = 0;
		foreach (BlockInstance b in _blocks)
		{
			if (b == null || string.IsNullOrEmpty(b.Kind) || !KindMap.ContainsKey(b.Kind))
			{
				continue;
			}
			string kind = b.Kind;
			if (kind == "SwitchStart")
			{
				lines.AddRange(EmitLines(b, indent));
				stack.Add("SwitchStart");
				switchVars.Add(VarName(Val(b, "variable"), "sw"));
				indent++;
				continue;
			}
			if (kind == "Case")
			{
				// The body of a case is indented one level deeper than the If/ElseIf line, like any other block.
				string top = (stack.Count > 0) ? stack[stack.Count - 1] : "";
				string swVar = (switchVars.Count > 0) ? switchVars[switchVars.Count - 1] : "sw";
				if (top == "SwitchStart")
				{
					stack.Add("Case");
					lines.AddRange(EmitLines(b, Math.Max(0, indent - 1), swVar));
				}
				else if (top == "Case" || top == "CaseElse")
				{
					stack[stack.Count - 1] = "Case";
					lines.AddRange(EmitLines(b, Math.Max(0, indent - 1), swVar, true));
				}
				else
				{
					r.SkippedClosers.Add(AiText.BlockName(kind));
				}
				continue;
			}
			if (kind == "Else")
			{
				string top = (stack.Count > 0) ? stack[stack.Count - 1] : "";
				if (top == "IfStart")
				{
					lines.AddRange(EmitLines(b, Math.Max(0, indent - 1)));
					continue;
				}
				if (top == "Case")
				{
					stack[stack.Count - 1] = "CaseElse";
					lines.AddRange(EmitLines(b, Math.Max(0, indent - 1)));
					continue;
				}
				r.SkippedClosers.Add(AiText.BlockName(kind));
				continue;
			}
			if (kind == "SwitchEnd")
			{
				string top = (stack.Count > 0) ? stack[stack.Count - 1] : "";
				bool hadCase = top == "Case" || top == "CaseElse";
				bool hadSwitch = hadCase ? (stack.Count > 1 && stack[stack.Count - 2] == "SwitchStart") : top == "SwitchStart";
				if (!hadSwitch)
				{
					r.SkippedClosers.Add(AiText.BlockName(kind));
					continue;
				}
				if (hadCase)
				{
					stack.RemoveAt(stack.Count - 1);
				}
				stack.RemoveAt(stack.Count - 1);
				if (switchVars.Count > 0)
				{
					switchVars.RemoveAt(switchVars.Count - 1);
				}
				indent = Math.Max(0, indent - 1);
				if (hadCase)
				{
					// a switch without any Case emits no If, so there is nothing to close in the code
					lines.AddRange(EmitLines(b, indent));
				}
				continue;
			}
			if (IsCloser(kind))
			{
				string expected = OpenerFor(kind);
				if (stack.Count > 0 && stack[stack.Count - 1] == expected)
				{
					stack.RemoveAt(stack.Count - 1);
					indent = Math.Max(0, indent - 1);
					lines.AddRange(EmitLines(b, indent));
				}
				else
				{
					r.SkippedClosers.Add(AiText.BlockName(kind));
				}
				continue;
			}
			if (kind == "ElseIf")
			{
				if (stack.Count > 0 && stack[stack.Count - 1] == "IfStart")
				{
					lines.AddRange(EmitLines(b, Math.Max(0, indent - 1)));
				}
				else
				{
					r.SkippedClosers.Add(AiText.BlockName(kind));
				}
				continue;
			}
			lines.AddRange(EmitLines(b, indent));
			if (IsOpener(kind))
			{
				stack.Add(kind);
				indent++;
			}
		}
		// Auto-close everything that is still open (including switches with cases).
		while (stack.Count > 0)
		{
			string top = stack[stack.Count - 1];
			if (top == "Case" || top == "CaseElse")
			{
				stack.RemoveAt(stack.Count - 1);
				bool hadSwitch = stack.Count > 0 && stack[stack.Count - 1] == "SwitchStart";
				if (hadSwitch)
				{
					stack.RemoveAt(stack.Count - 1);
					if (switchVars.Count > 0)
					{
						switchVars.RemoveAt(switchVars.Count - 1);
					}
				}
				indent = Math.Max(0, indent - 1);
				lines.Add(new string(' ', indent * 2) + "EndIf");
				r.MissedClosers.Add(AiText.BlockName("SwitchEnd"));
				continue;
			}
			stack.RemoveAt(stack.Count - 1);
			indent = Math.Max(0, indent - 1);
			string closer = CloserFor(top);
			if (closer == "SwitchEnd")
			{
				// a switch without any Case emits no If, so there is nothing to close in the code
				if (switchVars.Count > 0)
				{
					switchVars.RemoveAt(switchVars.Count - 1);
				}
				r.MissedClosers.Add(AiText.BlockName("SwitchEnd"));
				continue;
			}
			string pad = new string(' ', indent * 2);
			lines.Add(pad + CloserKeyword(closer));
			r.MissedClosers.Add(AiText.BlockName(closer));
		}
		if (lines.Count == 0)
		{
			r.Code = AiText.BlocksEmptyPreview;
			return r;
		}
		r.Code = AiText.BlocksCodeHeader + "\n" + string.Join("\n", lines.ToArray());
		return r;
	}

	private void UpdatePreview()
	{
		GenResult gen = Generate();
		previewBox.Text = gen.Code;
		ProgramData pd = GetCurrentProgramData();
		string name = ((pd != null && !string.IsNullOrWhiteSpace(pd.Name)) ? pd.Name : AiText.BlocksNoProgram);
		schemeText.Text = AiText.BlocksScheme(name);
		List<string> notes = new List<string>();
		if (!string.IsNullOrEmpty(_hint))
		{
			notes.Add(_hint);
		}
		if (gen.MissedClosers.Count > 0)
		{
			notes.Add(AiText.BlocksWarnUnclosed(string.Join(", ", gen.MissedClosers)));
		}
		if (gen.SkippedClosers.Count > 0)
		{
			notes.Add(AiText.BlocksWarnSkipped(string.Join(", ", gen.SkippedClosers)));
		}
		statusText.Text = string.Join("\n", notes.ToArray());
	}

	private void ClearButton_Click(object sender, RoutedEventArgs e)
	{
		if (_blocks.Count == 0)
		{
			return;
		}
		EnsureLoaded();
		_blocks.Clear();
		_selected = -1;
		MarkDirty();
		RebuildBlocks();
		UpdatePreview();
	}

	private static string ToCrlf(string code)
	{
		return (code ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
	}

	private void ExportButton_Click(object sender, RoutedEventArgs e)
	{
		EnsureLoaded();
		GenResult gen = Generate();
		if (_blocks.Count == 0)
		{
			_hint = AiText.BlocksEmpty;
			UpdatePreview();
			return;
		}
		try
		{
			ProgramData pd = GetCurrentProgramData();
			string suggested = (pd != null && !string.IsNullOrWhiteSpace(pd.Name)) ? pd.Name : "Program1.bp";
			if (!suggested.EndsWith(".bp", StringComparison.OrdinalIgnoreCase))
			{
				suggested += ".bp";
			}
			SaveFileDialog dlg = new SaveFileDialog
			{
				Title = AiText.BlocksExportDialogTitle,
				Filter = "Bplus (*.bp)|*.bp|All files (*.*)|*.*",
				FileName = suggested,
				DefaultExt = ".bp",
				AddExtension = true,
				OverwritePrompt = true
			};
			Window owner = Window.GetWindow(this);
			bool? ok = (owner != null) ? dlg.ShowDialog(owner) : dlg.ShowDialog();
			if (ok != true)
			{
				return;
			}
			File.WriteAllText(dlg.FileName, ToCrlf(gen.Code), new UTF8Encoding(false));
			SaveSchemeInternal(force: false);
			_hint = AiText.BlocksExported(dlg.FileName);
			UpdatePreview();
		}
		catch (Exception ex)
		{
			_hint = AiText.BlocksExportFailed + ex.Message;
			UpdatePreview();
		}
	}

	private void SaveButton_Click(object sender, RoutedEventArgs e)
	{
		EnsureLoaded();
		GenResult gen = Generate();
		if (_blocks.Count == 0)
		{
			_hint = AiText.BlocksEmpty;
			UpdatePreview();
			return;
		}
		try
		{
			ProgramData pd = GetCurrentProgramData();
			if (pd == null)
			{
				try
				{
					MainWindow main = MainWindow.GetContext;
					MainWindowVM vm = ((main != null) ? (main.DataContext as MainWindowVM) : null);
					if (vm != null)
					{
						vm.FileNew();
					}
				}
				catch
				{
				}
				pd = GetCurrentProgramData();
			}
			if (pd == null)
			{
				_hint = AiText.BlocksApplyFailed + AiText.ApplyNoProgram;
				UpdatePreview();
				return;
			}
			TextEditor editor = pd.Editor;
			ScintillaNET.Scintilla area = editor?.TextArea;
			if (editor == null || area == null)
			{
				_hint = AiText.BlocksApplyFailed + AiText.ApplyNoProgram;
				UpdatePreview();
				return;
			}
			string document = area.Text ?? "";
			CodeApplyPlan plan = CodeApplyHelper.BuildPlan(document, 0, document.Length, 0, gen.Code, CodeApplyMode.ReplaceAll);
			if (!CodeApplyHelper.Apply(editor, plan))
			{
				_hint = AiText.BlocksApplyFailed + AiText.ApplyNoProgram;
				UpdatePreview();
				return;
			}
			pd.TextChange = true;
			SaveSchemeInternal(force: true);
			try
			{
				// Write the generated code to disk right away so the saved program matches the editor.
				MainWindow mainForSave = MainWindow.GetContext;
				MainWindowVM vmForSave = ((mainForSave != null) ? (mainForSave.DataContext as MainWindowVM) : null);
				if (vmForSave != null && !string.IsNullOrEmpty(pd.FullPath))
				{
					vmForSave.FileSave();
				}
			}
			catch
			{
			}
			_hint = AiText.BlocksApplyDone(pd.Name);
			UpdatePreview();
			Window win = Window.GetWindow(this);
			if (win != null)
			{
				try
				{
					win.DialogResult = true;
				}
				catch
				{
					try
					{
						win.Close();
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			_hint = AiText.BlocksApplyFailed + ex.Message;
			UpdatePreview();
		}
	}
}
