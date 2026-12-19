using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using Clever.CommonData;

namespace Clever.Model.Bplus.BPInterpreter;

internal class Module
{
	private string separator = System.IO.Path.DirectorySeparatorChar.ToString();

	internal string OriginName { get; private set; }

	internal string Name { get; private set; }

	internal string Path { get; private set; }

	internal List<string> Summary { get; private set; }

	internal Module(string name, string mainPath)
	{
		string text = AppPaths.BaseDir + separator;
		name = name.Replace("\"", "").Trim().Replace("\\", separator)
			.Replace("/", separator);
		mainPath = mainPath.Replace("\"", "").Trim().Replace("\\", separator)
			.Replace("/", separator);
		if (name.IndexOf("Clov3r:" + separator + separator) == 0 || name.IndexOf("Clev3r:" + separator + separator) == 0 || name.IndexOf("Clever:" + separator + separator) == 0)
		{
			Path = text + "Lib" + separator + "Modules" + separator;
		}
		else
		{
			Path = GetPath(name, mainPath).Replace(separator + separator, separator);
		}
		OriginName = GetName(name);
		Name = OriginName.ToLower();
		Summary = new List<string>();
	}

	private string GetName(string name)
	{
		string result = name + ".bpm";
		int num = name.LastIndexOf(separator);
		if (num != -1 && num + 1 < name.Length)
		{
			result = name.Substring(num + 1) + ".bpm";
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
}
