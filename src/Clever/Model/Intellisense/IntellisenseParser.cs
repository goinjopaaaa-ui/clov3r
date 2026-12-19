using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Controls;
using Clever.CommonData;
using Clever.Model.Bplus.BPInterpreter;
using Clever.Model.Enums;
using Clever.Model.Program;
using Clever.Model.Utils;
using Clever.ViewModel;
using ScintillaNET;

namespace Clever.Model.Intellisense;

internal static class IntellisenseParser
{
	private static Task taskP;

	private static bool newActionP = false;

	private static bool dataAdded = false;

	internal static LineBuilder Builder;

	internal static HashSet<string> BPObjects;

	internal static HashSet<string> BPKeywords;

	private static bool firstOpen = true;

	internal static Dictionary<string, ProgramData> Data { get; set; }

	internal static void Install()
	{
		SetHashSets();
		Builder = new LineBuilder(BPObjects, BPKeywords);
		Data = new Dictionary<string, ProgramData>();
	}

	internal static void UpdateMap(string name)
	{
		if (firstOpen)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add("PLEASE WAIT PROJECT UPLOADED ... 0 %");
		}
		if (taskP != null)
		{
			if (taskP.IsCompleted)
			{
				newActionP = false;
				taskP = SetVSLAsync(name);
			}
			else
			{
				newActionP = true;
			}
		}
		else
		{
			newActionP = false;
			taskP = SetVSLAsync(name);
		}
	}

	internal static void SetVSLSync(ProgramData pData)
	{
		ProgramMap map = new ProgramMap(pData.Map.Type);
		LineCollection lines = pData.Editor.TextArea.Lines;
		SetVSL(pData.Path, lines, map);
		pData.Map = map;
		if (Data.ContainsKey(pData.ParseName))
		{
			Data[pData.ParseName] = pData;
		}
		else
		{
			Data.Add(pData.ParseName, pData);
		}
	}

	private static async Task SetVSLAsync(string name)
	{
		Dictionary<string, ProgramData> prjData = MainWindowVM.Project.GetDictionary();
		if (!prjData.ContainsKey(name))
		{
			return;
		}
		ProgramData pData = prjData[name];
		ProgramMap map = new ProgramMap(pData.Map.Type);
		LineCollection lines = pData.Editor.TextArea.Lines;
		string path = pData.Path;
		await Task.Run(delegate
		{
			SetVSL(path, lines, map);
		});
		if (firstOpen)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add("PLEASE WAIT PROJECT UPLOADED ... 15 %");
		}
		if (map.Type == BPType.PROGRAM)
		{
			IncludeFileOpen(map);
			Dictionary<string, Module> dictionary = new Dictionary<string, Module>();
			foreach (KeyValuePair<string, Module> import in map.Imports)
			{
				if (!dictionary.ContainsKey(import.Key))
				{
					dictionary.Add(import.Key, import.Value);
				}
			}
			foreach (KeyValuePair<string, Include> include in map.Includes)
			{
				if (!Data.ContainsKey(include.Value.OriginName))
				{
					continue;
				}
				foreach (KeyValuePair<string, Module> import2 in Data[include.Value.OriginName].Map.Imports)
				{
					if (!dictionary.ContainsKey(import2.Key))
					{
						dictionary.Add(import2.Key, import2.Value);
					}
				}
			}
			map.Imports = dictionary;
			ImportFileOpen(map);
		}
		else if (map.Type == BPType.MODULE)
		{
			map.Includes.Clear();
			Dictionary<string, Module> dictionary2 = new Dictionary<string, Module>();
			foreach (KeyValuePair<string, Module> import3 in map.Imports)
			{
				if (!dictionary2.ContainsKey(import3.Key))
				{
					dictionary2.Add(import3.Key, import3.Value);
				}
			}
			map.Imports = dictionary2;
			ImportFileOpen(map);
		}
		else if (map.Type == BPType.INCLUDE)
		{
			if (map.MainName != "")
			{
				MainFileOpen(map);
			}
			if (Data.ContainsKey(map.MainName))
			{
				ProgramMap map2 = Data[map.MainName].Map;
				string text = name.ToLower();
				if (map2.Includes.ContainsKey(text))
				{
					Dictionary<string, Include> dictionary3 = new Dictionary<string, Include>();
					foreach (KeyValuePair<string, Include> include2 in map2.Includes)
					{
						if (!dictionary3.ContainsKey(include2.Key) && include2.Key != text)
						{
							dictionary3.Add(include2.Key, include2.Value);
						}
					}
					map.Includes = dictionary3;
					IncludeFileOpen(map);
					Dictionary<string, Module> dictionary4 = new Dictionary<string, Module>();
					foreach (KeyValuePair<string, Module> import4 in map2.Imports)
					{
						if (!dictionary4.ContainsKey(import4.Key))
						{
							dictionary4.Add(import4.Key, import4.Value);
						}
					}
					foreach (KeyValuePair<string, Module> import5 in map.Imports)
					{
						if (!dictionary4.ContainsKey(import5.Key))
						{
							dictionary4.Add(import5.Key, import5.Value);
						}
					}
					foreach (KeyValuePair<string, Include> include3 in map.Includes)
					{
						if (!Data.ContainsKey(include3.Value.OriginName))
						{
							continue;
						}
						foreach (KeyValuePair<string, Module> import6 in Data[include3.Value.OriginName].Map.Imports)
						{
							if (!dictionary4.ContainsKey(import6.Key))
							{
								dictionary4.Add(import6.Key, import6.Value);
							}
						}
					}
					map.Imports = dictionary4;
					ImportFileOpen(map);
					map.Variables.AddRange(map2.Variables);
					map.Subroutines.AddRange(map2.Subroutines);
					map.Labels.AddRange(map2.Labels);
				}
			}
		}
		if (firstOpen)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add("PLEASE WAIT PROJECT UPLOADED ... 95 %");
		}
		pData.Map = map;
		prjData[name] = pData;
		if (Data.ContainsKey(name))
		{
			Data[name] = pData;
		}
		else
		{
			Data.Add(name, pData);
		}
		if (firstOpen)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add("PLEASE WAIT PROJECT UPLOADED ... 100 %");
			Clever.CommonData.Status.Add("PROJECT IS LOADED AND READY.");
			firstOpen = false;
		}
	}

	private static void SetVSL(string path, LineCollection lines, ProgramMap map)
	{
		bool flag = false;
		bool priv = false;
		bool flag2 = false;
		int num = -1;
		int num2 = -1;
		map.Map.Clear();
		map.Variables.Clear();
		map.Includes.Clear();
		map.Imports.Clear();
		map.Subroutines.Clear();
		int num3 = 0;
		List<string> list = new List<string>();
		foreach (Line line in lines)
		{
			num3++;
			string text = line.Text.Trim();
			if (num3 == 1 && map.Type == BPType.INCLUDE && text.IndexOf("'") == 0 && text.IndexOf("''''") == -1)
			{
				string[] array = text.Replace("'", "").Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2 && array[0].ToLower() == "#main")
				{
					map.SetMainFullPath(array[1].Replace(".bp", "") + ".bp", path);
				}
			}
			List<Word> words = Builder.GetWords(line.Text.Trim());
			if (text.IndexOf("''''") == 0)
			{
				list.Add(text.Replace("''''", "").Trim());
				if (num3 == 1)
				{
					flag2 = true;
				}
			}
			else if (words.Count >= 1)
			{
				string text2 = words[0].Text.ToLower();
				_ = words[0].Token;
				if (words.Count == 2)
				{
					if (text2 == "include")
					{
						Include include = new Include(words[1].OriginText, path);
						if (!map.Includes.ContainsKey(include.Name) && map.Type == BPType.PROGRAM)
						{
							map.Includes.Add(include.Name, include);
						}
						list.Clear();
					}
					else if (text2 == "import")
					{
						Module module = new Module(words[1].OriginText, path);
						if (!map.Imports.ContainsKey(module.Name))
						{
							map.Imports.Add(module.Name, module);
						}
						list.Clear();
					}
				}
				switch (text2)
				{
				case "function":
				{
					flag = true;
					num = line.DisplayIndex;
					if (num2 != -1)
					{
						break;
					}
					for (int i = num - 1; i < lines.Count; i++)
					{
						if (!string.IsNullOrEmpty(lines[i].Text) && lines[i].Text.Trim().ToLower() == "endfunction")
						{
							num2 = lines[i].DisplayIndex;
							break;
						}
						if (i == lines.Count - 1)
						{
							num2 = lines[i].DisplayIndex;
						}
					}
					break;
				}
				case "endfunction":
					flag = false;
					num = -1;
					num2 = -1;
					list.Clear();
					break;
				case "private":
					priv = true;
					list.Clear();
					break;
				default:
					if (text.IndexOf("''''") == -1 && text2 != "number" && text2 != "number[]" && text2 != "string" && text2 != "string[]" && text2 != "sub")
					{
						list.Clear();
					}
					break;
				}
			}
			else
			{
				if (list.Count > 0 && flag2)
				{
					foreach (string item2 in list)
					{
						map.Summary.Add(item2);
					}
					flag2 = false;
				}
				list.Clear();
			}
			map.Map.Add(line.DisplayIndex, flag);
			foreach (Word item3 in words)
			{
				if (words.Count > 1 && (words[0].Text == "function" || words[0].Text == "sub") && (item3.Token == Tokens.SUBNAME || item3.Token == Tokens.FUNCNAME))
				{
					int paramCount = GetParamCount(words);
					Function function = new Function(item3.OriginText, priv, paramCount);
					if (list.Count > 0)
					{
						function.Summary.Add(line.Text.Replace(words[0].OriginText, "").Trim());
						foreach (string item4 in list)
						{
							function.Summary.Add(item4);
						}
						list.Clear();
					}
					if (!map.IsContains(function))
					{
						map.Subroutines.Add(function);
					}
				}
				else if (item3.Token == Tokens.LABELNAME)
				{
					Clever.Model.Bplus.BPInterpreter.Label item = new Clever.Model.Bplus.BPInterpreter.Label(item3.OriginText.Replace(":", ""), priv, flag, num, num2);
					map.Labels.Add(item);
				}
				else
				{
					if (item3.Token != Tokens.VARIABLE)
					{
						continue;
					}
					Variable variable = new Variable(item3.OriginText, priv, flag, num, num2);
					map.Variables.Add(variable);
					if (list.Count <= 0)
					{
						continue;
					}
					switch (words[0].Text.Trim().ToLower())
					{
					case "number":
					case "number[]":
					case "string":
					case "string[]":
						variable.Summary.Add(line.Text.Replace(words[0].OriginText, "").Trim());
						foreach (string item5 in list)
						{
							variable.Summary.Add(item5);
						}
						list.Clear();
						break;
					}
				}
			}
		}
	}

	private static int GetParamCount(List<Word> words)
	{
		int num = 0;
		int num2 = 0;
		if (words.Count > 0)
		{
			string text = words[0].Text.ToLower();
			if (text == "sub" || text == "thread.run")
			{
				num2 = -1;
			}
		}
		foreach (Word word in words)
		{
			if (word.Token == Tokens.DOUBLEBRACKET && num == 0)
			{
				num2 = -1;
				break;
			}
			if (word.Token == Tokens.BRACKETLEFT)
			{
				num++;
			}
			else if (word.Token == Tokens.BRACKETRIGHT)
			{
				num--;
			}
			if (word.Token == Tokens.COMMA && num == 1)
			{
				num2++;
			}
		}
		if (num2 >= 0)
		{
			return num2 + 1;
		}
		return 0;
	}

	internal static void MainFileOpen(ProgramMap map)
	{
		string mainName = map.MainName;
		string text = map.MainPath + mainName;
		if (File.Exists(text))
		{
			if (Data.ContainsKey(mainName) && text != Data[mainName].FullPath)
			{
				Data.Remove(mainName);
			}
			if (!Data.ContainsKey(mainName))
			{
				string text2 = File.ReadAllText(text);
				TabItem item = new NewTabItem().Create(text2, mainName);
				SetVSLSync(new ProgramData
				{
					ParseName = mainName,
					ClosedName = mainName,
					OldName = mainName,
					Name = mainName,
					AddToObjects = false,
					Item = item,
					Path = map.MainPath,
					FullPath = text,
					TextChange = false
				});
			}
		}
		else
		{
			if (Data.ContainsKey(mainName))
			{
				Data.Remove(mainName);
			}
			map.MainName = "";
		}
	}

	internal static void IncludeFileOpen(ProgramMap map)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, Include> include in map.Includes)
		{
			string originName = include.Value.OriginName;
			string text = include.Value.Path + originName;
			if (File.Exists(text))
			{
				if (Data.ContainsKey(originName) && text != Data[originName].FullPath)
				{
					Data.Remove(originName);
				}
				if (!Data.ContainsKey(originName))
				{
					string text2 = File.ReadAllText(text);
					TabItem item = new NewTabItem().Create(text2, originName);
					SetVSLSync(new ProgramData
					{
						ParseName = originName,
						ClosedName = originName,
						OldName = originName,
						Name = originName,
						AddToObjects = false,
						Item = item,
						Path = include.Value.Path,
						FullPath = text,
						TextChange = false
					});
				}
			}
			else
			{
				if (Data.ContainsKey(originName))
				{
					Data.Remove(originName);
				}
				hashSet.Add(include.Key);
			}
		}
		foreach (string item2 in hashSet)
		{
			map.Includes.Remove(item2);
		}
	}

	internal static void ImportFileOpen(ProgramMap map)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, Module> import in map.Imports)
		{
			string originName = import.Value.OriginName;
			string text = import.Value.Path + originName;
			if (File.Exists(text))
			{
				if (Data.ContainsKey(originName) && text != Data[originName].FullPath)
				{
					Data.Remove(originName);
				}
				if (!Data.ContainsKey(originName))
				{
					string text2 = File.ReadAllText(text);
					TabItem item = new NewTabItem().Create(text2, originName);
					SetVSLSync(new ProgramData
					{
						ParseName = originName,
						ClosedName = originName,
						OldName = originName,
						Name = originName,
						AddToObjects = false,
						Item = item,
						Path = import.Value.Path,
						FullPath = text,
						TextChange = false
					});
				}
			}
			else
			{
				if (Data.ContainsKey(originName))
				{
					Data.Remove(originName);
				}
				hashSet.Add(import.Key);
			}
		}
		foreach (string item2 in hashSet)
		{
			map.Imports.Remove(item2);
		}
	}

	private static void SetHashSets()
	{
		BPKeywords = new HashSet<string>
		{
			"for", "endfor", "if", "then", "endif", "else", "elseif", "while", "endwhile", "and",
			"or", "sub", "endsub", "goto", "step", "to", "import", "include", "folder", "in",
			"out", "function", "endfunction", "number", "number[]", "string", "string[]", "region", "endregion", "private",
			"break", "continue"
		};
		BPObjects = new HashSet<string>
		{
			"assert", "buttons", "byte", "ev3", "ev3file", "lcd", "mailbox", "math", "motor", "motora",
			"motorab", "motorac", "motorad", "motorb", "motorbc", "motorbd", "motorc", "motorcd", "motord", "program",
			"row", "sensor", "sensor1", "sensor2", "sensor3", "sensor4", "speaker", "text", "thread", "time",
			"vector"
		};
	}
}
