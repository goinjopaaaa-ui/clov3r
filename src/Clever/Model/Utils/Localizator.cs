using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using Clever.CommonData;

namespace Clever.Model.Utils;

internal class Localizator
{
	public Dictionary<string, string> ReadInterface()
	{
		string text = AppPaths.LocalizationDir + "\\";
		string language = Configurations.Get.Language;
		text = text + language + "\\interface_" + language + ".txt";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = File.ReadAllLines(text);
		foreach (string text2 in array)
		{
			if (text2 != "")
			{
				string[] array2 = text2.Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
				dictionary.Add(array2[0].Trim(), array2[1].Trim());
			}
		}
		return dictionary;
	}

	public Dictionary<string, string> ReadErrors()
	{
		string text = AppPaths.LocalizationDir + "\\";
		string language = Configurations.Get.Language;
		text = text + language + "\\errors_" + language + ".txt";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!new FileInfo(text).Exists)
		{
			return null;
		}
		string[] array = File.ReadAllLines(text);
		foreach (string text2 in array)
		{
			if (text2 != "")
			{
				string[] array2 = text2.Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
				dictionary.Add(array2[0].Trim(), array2[1].Trim());
			}
		}
		return dictionary;
	}
}
