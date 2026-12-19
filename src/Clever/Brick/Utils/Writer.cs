using System.Collections.Generic;
using System.IO;

namespace Clever.Brick.Utils;

internal class Writer
{
	public void WriteFile(string path, string name, List<string> text, string suf)
	{
		string text2 = "~";
		int num = name.IndexOf('.');
		for (int i = 0; i < num; i++)
		{
			text2 += name[i];
		}
		string text3 = text2;
		text2 += suf;
		DirectoryInfo directoryInfo = new DirectoryInfo(path + text3);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		string text4 = "";
		for (int j = 0; j < text.Count; j++)
		{
			text4 += text[j];
			if (j < text.Count - 1)
			{
				text4 += "\n";
			}
		}
		File.WriteAllText(directoryInfo.FullName + "\\" + text2, text4);
	}
}
