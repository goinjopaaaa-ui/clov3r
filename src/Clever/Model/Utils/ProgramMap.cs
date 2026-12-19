using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Clever.Model.Bplus.BPInterpreter;
using Clever.Model.Enums;
using Clever.Model.Intellisense;

namespace Clever.Model.Utils;

internal class ProgramMap
{
	private string separator = Path.DirectorySeparatorChar.ToString();

	internal BPType Type { get; set; }

	internal List<Variable> Variables { get; private set; }

	internal List<Function> Subroutines { get; private set; }

	internal List<Label> Labels { get; private set; }

	internal Dictionary<string, Include> Includes { get; set; }

	internal Dictionary<string, Module> Imports { get; set; }

	internal Dictionary<int, bool> Map { get; private set; }

	internal List<string> Summary { get; private set; }

	internal string MainName { get; set; }

	internal string MainPath { get; set; }

	internal ProgramMap(BPType type)
	{
		Type = type;
		Variables = new List<Variable>();
		Subroutines = new List<Function>();
		Labels = new List<Label>();
		Includes = new Dictionary<string, Include>();
		Imports = new Dictionary<string, Module>();
		Map = new Dictionary<int, bool>();
		Summary = new List<string>();
		MainName = "";
		MainPath = "";
	}

	internal void Clear()
	{
		Variables.Clear();
		Subroutines.Clear();
		Labels.Clear();
		Includes.Clear();
		Imports.Clear();
		Map.Clear();
		Summary.Clear();
		MainName = "";
		MainPath = "";
	}

	internal void SetMainFullPath(string name, string path)
	{
		name = name.Replace("\"", "").Trim().Replace("\\", separator)
			.Replace("/", separator);
		path = path.Replace("\"", "").Trim().Replace("\\", separator)
			.Replace("/", separator);
		MainName = GetName(name);
		MainPath = GetPath(name, path);
	}

	private string GetName(string name)
	{
		string result = name;
		int num = name.LastIndexOf(separator);
		if (num != -1 && num + 1 < name.Length)
		{
			result = name.Substring(num + 1);
		}
		return result;
	}

	private string GetPath(string name, string mainPath)
	{
		string text = "";
		string[] array = mainPath.Split(new string[1] { separator }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = name.Split(new string[1] { separator }, StringSplitOptions.RemoveEmptyEntries);
		if (array2.Length > 1)
		{
			int num = 0;
			string text2 = "";
			for (int i = 0; i < array2.Length - 1; i++)
			{
				string text3 = array2[i];
				if (text3 == "..")
				{
					num++;
				}
				else
				{
					text2 = text2 + text3 + separator;
				}
			}
			if (num > 0)
			{
				for (int j = 0; j < array.Length - num; j++)
				{
					text = text + array[j] + separator;
				}
				return text + text2;
			}
			return mainPath + separator + text2;
		}
		return mainPath + separator;
	}

	internal List<string> GetVariables(int lineNumber, string name)
	{
		List<string> list = new List<string>();
		if (Map.ContainsKey(lineNumber))
		{
			if (!Map[lineNumber])
			{
				foreach (Variable variable in Variables)
				{
					if (!variable.FromFunction)
					{
						list.Add(variable.Name);
					}
				}
				Dictionary<string, ProgramData> data = IntellisenseParser.Data;
				GetIncludeVars(list, Includes, data);
			}
			else
			{
				foreach (Variable variable2 in Variables)
				{
					if (variable2.FromFunction)
					{
						int item = variable2.Interval.Item1;
						int item2 = variable2.Interval.Item2;
						if (lineNumber >= item && lineNumber < item2)
						{
							list.Add(variable2.Name);
						}
						continue;
					}
					Type = BPType.PROGRAM;
					if (name.IndexOf(".bpi") != -1)
					{
						Type = BPType.INCLUDE;
					}
					else if (name.IndexOf(".bpm") != -1)
					{
						Type = BPType.MODULE;
					}
					if (Type == BPType.MODULE)
					{
						list.Add(variable2.Name);
					}
				}
			}
		}
		list = list.Distinct().ToList();
		list.Sort();
		return list;
	}

	internal List<string> GetSubroutines(string name)
	{
		List<string> list = new List<string>();
		foreach (Function subroutine in Subroutines)
		{
			list.Add(subroutine.Name);
		}
		Dictionary<string, ProgramData> data = IntellisenseParser.Data;
		GetIncludeSubs(list, Includes, data);
		list = list.Distinct().ToList();
		list.Sort();
		return list;
	}

	internal List<string> GetLabels(int lineNumber)
	{
		List<string> list = new List<string>();
		if (Map.ContainsKey(lineNumber))
		{
			if (!Map[lineNumber])
			{
				foreach (Label label in Labels)
				{
					if (!label.FromFunction)
					{
						list.Add(label.Name);
					}
				}
				Dictionary<string, ProgramData> data = IntellisenseParser.Data;
				GetIncludeLabels(list, Includes, data);
			}
			else
			{
				foreach (Label label2 in Labels)
				{
					if (label2.FromFunction)
					{
						int item = label2.Interval.Item1;
						int item2 = label2.Interval.Item2;
						if (lineNumber >= item && lineNumber < item2)
						{
							list.Add(label2.Name);
						}
					}
				}
			}
		}
		list = list.Distinct().ToList();
		list.Sort();
		return list;
	}

	internal List<string> GetModuleVariables(string moduleName, string fileName)
	{
		moduleName += ".bpm";
		List<string> list = new List<string>();
		if (IntellisenseParser.Data.ContainsKey(moduleName))
		{
			ProgramMap map = IntellisenseParser.Data[moduleName].Map;
			if (moduleName == fileName)
			{
				foreach (Variable variable in map.Variables)
				{
					if (!variable.FromFunction)
					{
						list.Add(variable.Name);
					}
				}
			}
			else if (Imports.ContainsKey(moduleName.ToLower()))
			{
				foreach (Variable variable2 in map.Variables)
				{
					if (!variable2.Private && !variable2.FromFunction)
					{
						list.Add(variable2.Name);
					}
				}
			}
		}
		list = list.Distinct().ToList();
		list.Sort();
		return list;
	}

	internal List<string> GetModuleMethods(string moduleName, string fileName)
	{
		moduleName += ".bpm";
		List<string> list = new List<string>();
		if (IntellisenseParser.Data.ContainsKey(moduleName))
		{
			ProgramMap map = IntellisenseParser.Data[moduleName].Map;
			if (moduleName == fileName)
			{
				foreach (Function subroutine in map.Subroutines)
				{
					list.Add(subroutine.Name);
				}
			}
			else if (Imports.ContainsKey(moduleName.ToLower()))
			{
				foreach (Function subroutine2 in map.Subroutines)
				{
					if (!subroutine2.Private)
					{
						list.Add(subroutine2.Name);
					}
				}
			}
		}
		list = list.Distinct().ToList();
		list.Sort();
		return list;
	}

	internal bool IsContains(Function func)
	{
		bool result = false;
		foreach (Function subroutine in Subroutines)
		{
			if (subroutine.Name == func.Name && subroutine.ParamCount == func.ParamCount)
			{
				result = true;
			}
		}
		return result;
	}

	internal void GetIncludeVars(List<string> data, Dictionary<string, Include> includes, Dictionary<string, ProgramData> obj)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Include> include in includes)
		{
			string originName = include.Value.OriginName;
			if (list.Contains(originName) || !obj.ContainsKey(originName))
			{
				continue;
			}
			list.Add(originName);
			foreach (Variable variable in obj[originName].Map.Variables)
			{
				if (!variable.FromFunction)
				{
					data.Add(variable.Name);
				}
			}
		}
	}

	internal void GetIncludeSubs(List<string> data, Dictionary<string, Include> includes, Dictionary<string, ProgramData> obj)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Include> include in includes)
		{
			string originName = include.Value.OriginName;
			if (list.Contains(originName) || !obj.ContainsKey(originName))
			{
				continue;
			}
			list.Add(originName);
			foreach (Function subroutine in obj[originName].Map.Subroutines)
			{
				data.Add(subroutine.Name);
			}
		}
	}

	internal void GetIncludeLabels(List<string> data, Dictionary<string, Include> includes, Dictionary<string, ProgramData> obj)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Include> include in includes)
		{
			string originName = include.Value.OriginName;
			if (list.Contains(originName) || !obj.ContainsKey(originName))
			{
				continue;
			}
			list.Add(originName);
			foreach (Label label in obj[originName].Map.Labels)
			{
				if (!label.FromFunction)
				{
					data.Add(label.Name);
				}
			}
		}
	}
}
