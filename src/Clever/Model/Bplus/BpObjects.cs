using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Clever.Model.Bplus.BPInterpreter;
using Clever.Model.Intellisense;
using Clever.Model.Utils;

namespace Clever.Model.Bplus;

internal class BpObjects
{
	internal static List<BPObject> objects = new List<BPObject>();

	internal static List<Member> keywords = new List<Member>();

	internal static List<string> methods = new List<string>();

	internal static bool UpdateWork = false;

	internal static int TimeT = 0;

	internal string GetKeywords(string input)
	{
		string text = "";
		List<string> list = new List<string>();
		foreach (Member keyword in keywords)
		{
			if (keyword.name.ToUpper().StartsWith(input.ToUpper()))
			{
				list.Add(keyword.name + "?0");
			}
		}
		list = list.Distinct().ToList();
		list.Sort();
		foreach (string item in list)
		{
			text = text + item + " ";
		}
		return text;
	}

	internal string GetObjects(string input)
	{
		string text = "";
		List<string> list = new List<string>();
		foreach (BPObject @object in objects)
		{
			if (@object.name.ToUpper().StartsWith(input.ToUpper()))
			{
				list.Add(@object.name + "?1");
			}
		}
		list = list.Distinct().ToList();
		list.Sort();
		foreach (string item in list)
		{
			text = text + item + " ";
		}
		return text;
	}

	internal string GetModuleObjects(string input, string name)
	{
		string text = "";
		List<string> list = new List<string>();
		if (IntellisenseParser.Data.ContainsKey(name))
		{
			foreach (KeyValuePair<string, Clever.Model.Bplus.BPInterpreter.Module> import in IntellisenseParser.Data[name].Map.Imports)
			{
				if (import.Key.StartsWith(input.ToLower()))
				{
					list.Add(import.Value.OriginName.Replace(".bpm", "") + "?8");
				}
			}
		}
		list = list.Distinct().ToList();
		list.Sort();
		foreach (string item in list)
		{
			text = text + item + " ";
		}
		return text;
	}

	internal string GetMembers(string obj, string input)
	{
		string text = "";
		input = input.ToUpper();
		List<string> list = new List<string>();
		foreach (BPObject @object in objects)
		{
			if (!(obj.ToUpper() == @object.name.ToUpper()))
			{
				continue;
			}
			foreach (Member member in @object.members)
			{
				if (member.name.ToUpper().StartsWith(input.ToUpper()))
				{
					switch (member.type)
					{
					case MemberTypes.Method:
						list.Add(member.name + "?2");
						break;
					case MemberTypes.Property:
						list.Add(member.name + "?3");
						break;
					case MemberTypes.Event:
						list.Add(member.name + "?4");
						break;
					}
				}
			}
			break;
		}
		list = list.Distinct().ToList();
		foreach (string item in list)
		{
			text = text + item + " ";
		}
		return text;
	}

	internal string GetModuleMembers(string obj, string input, string name)
	{
		string text = "";
		input = input.ToUpper();
		List<string> list = new List<string>();
		if (IntellisenseParser.Data.ContainsKey(name))
		{
			List<string> moduleVariables = IntellisenseParser.Data[name].Map.GetModuleVariables(obj, name);
			List<string> moduleMethods = IntellisenseParser.Data[name].Map.GetModuleMethods(obj, name);
			if (moduleVariables.Count > 0)
			{
				foreach (string item in moduleVariables)
				{
					if (item.ToLower().StartsWith(input.ToLower()))
					{
						list.Add(item + "?3");
					}
				}
			}
			if (moduleMethods.Count > 0)
			{
				foreach (string item2 in moduleMethods)
				{
					if (item2.ToLower().StartsWith(input.ToLower()))
					{
						list.Add(item2 + "?2");
					}
				}
			}
		}
		foreach (string item3 in list)
		{
			text = text + item3 + " ";
		}
		return text;
	}

	internal string GetVariables(string input, int lineNumber, string name)
	{
		string text = "";
		if (IntellisenseParser.Data.ContainsKey(name))
		{
			List<string> variables = IntellisenseParser.Data[name].Map.GetVariables(lineNumber, name);
			if (variables.Count > 0)
			{
				List<string> list = new List<string>();
				foreach (string item in variables)
				{
					if (item.ToLower().StartsWith(input.ToLower()))
					{
						list.Add(item + "?5");
					}
				}
				foreach (string item2 in list)
				{
					text = text + item2 + " ";
				}
			}
		}
		return text;
	}

	internal string GetSubroutines(string input, string name)
	{
		string text = "";
		List<string> list = new List<string>();
		if (IntellisenseParser.Data.ContainsKey(name))
		{
			List<string> subroutines = IntellisenseParser.Data[name].Map.GetSubroutines(name);
			if (subroutines.Count > 0)
			{
				foreach (string item in subroutines)
				{
					if (item.ToLower().StartsWith(input.ToLower()))
					{
						list.Add(item + "?6");
					}
				}
			}
		}
		list = list.Distinct().ToList();
		list.Sort();
		foreach (string item2 in list)
		{
			text = text + item2 + " ";
		}
		return text;
	}

	internal string GetSubSymmary(string input, string name, string lineText, bool parseLine)
	{
		string text = "";
		List<string> list = new List<string>();
		List<(string, int)> list2 = new List<(string, int)>();
		if (IntellisenseParser.Data.ContainsKey(name))
		{
			List<Function> subroutines = IntellisenseParser.Data[name].Map.Subroutines;
			Dictionary<string, Include> includes = IntellisenseParser.Data[name].Map.Includes;
			if (subroutines.Count > 0)
			{
				foreach (Function item3 in subroutines)
				{
					(string, int) item = (item3.Name.ToLower(), item3.ParamCount);
					if (list2.Contains(item))
					{
						continue;
					}
					if (item3.Name.ToLower() == input.ToLower())
					{
						if (list.Count > 0 && item3.Summary.Count > 0)
						{
							list.Add('\n'.ToString());
						}
						foreach (string item4 in item3.Summary)
						{
							list.Add(item4);
						}
					}
					list2.Add(item);
				}
			}
			if (includes.Count > 0)
			{
				foreach (KeyValuePair<string, Include> item5 in includes)
				{
					string originName = item5.Value.OriginName;
					if (!IntellisenseParser.Data.ContainsKey(originName))
					{
						continue;
					}
					List<Function> subroutines2 = IntellisenseParser.Data[originName].Map.Subroutines;
					if (subroutines2.Count <= 0)
					{
						continue;
					}
					foreach (Function item6 in subroutines2)
					{
						(string, int) item2 = (item6.Name.ToLower(), item6.ParamCount);
						if (list2.Contains(item2))
						{
							continue;
						}
						if (item6.Name.ToLower() == input.ToLower())
						{
							if (list.Count > 0 && item6.Summary.Count > 0)
							{
								list.Add('\n'.ToString());
							}
							foreach (string item7 in item6.Summary)
							{
								list.Add(item7);
							}
						}
						list2.Add(item2);
					}
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			text += list[i];
			if (i < list.Count - 1)
			{
				text += "\n";
			}
		}
		return text;
	}

	internal string GetModuleSymmary(string input)
	{
		string text = "";
		List<string> list = new List<string>();
		if (IntellisenseParser.Data.ContainsKey(input + ".bpm"))
		{
			ProgramMap map = IntellisenseParser.Data[input + ".bpm"].Map;
			if (map.Summary.Count > 0)
			{
				list.Add(input + "\n");
				foreach (string item in map.Summary)
				{
					list.Add(item);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			text += list[i];
			if (i < list.Count - 1)
			{
				text += "\n";
			}
		}
		return text;
	}

	internal string GetVarSummary(string input, string name)
	{
		string text = "";
		List<string> list = new List<string>();
		if (IntellisenseParser.Data.ContainsKey(name))
		{
			List<Variable> variables = IntellisenseParser.Data[name].Map.Variables;
			if (variables.Count > 0)
			{
				foreach (Variable item in variables)
				{
					if (!(item.Name.ToLower() == input.ToLower()))
					{
						continue;
					}
					foreach (string item2 in item.Summary)
					{
						list.Add(item2);
					}
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			text += list[i];
			if (i < list.Count - 1)
			{
				text += "\n";
			}
		}
		return text;
	}

	internal string GetLabels(string input, int lineNumber, string name)
	{
		string text = "";
		if (IntellisenseParser.Data.ContainsKey(name))
		{
			List<string> labels = IntellisenseParser.Data[name].Map.GetLabels(lineNumber);
			if (labels.Count > 0)
			{
				List<string> list = new List<string>();
				foreach (string item in labels)
				{
					if (item.ToLower().StartsWith(input.ToLower()))
					{
						list.Add(item + "?5");
					}
				}
				foreach (string item2 in list)
				{
					text = text + item2 + " ";
				}
			}
		}
		return text;
	}
}
