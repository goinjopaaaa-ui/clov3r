using System.IO;
using Clever.Model.Utils;
using Microsoft.Win32;

namespace Clever.Model.Program;

internal class SaveFile
{
	public string Save(string text, string name, string ext)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.AddExtension = true;
		if (ext == "")
		{
			string text2 = "";
			for (int i = name.IndexOf('.'); i < name.Length; i++)
			{
				text2 += name[i];
			}
			switch (text2)
			{
			case ".bp":
				saveFileDialog.Filter = "Basic plus import files (*.bp)|*.bp|Basic plus import files (*.bpm)|*.bpm|Basic plus import files (*.bpi)|*.bpi";
				break;
			case ".bpm":
				saveFileDialog.Filter = "Basic plus import files (*.bpm)|*.bpm|Basic plus import files (*.bp)|*.bp|Basic plus import files (*.bpi)|*.bpi";
				break;
			case ".bpi":
				saveFileDialog.Filter = "Basic plus import files (*.bpi)|*.bpi|Basic plus import files (*.bp)|*.bp|Basic plus import files (*.bpm)|*.bpm";
				break;
			}
		}
		else
		{
			saveFileDialog.Filter = "Basic plus file (*" + ext + ")|*" + ext;
		}
		string text3 = "";
		bool flag = true;
		do
		{
			saveFileDialog.FileName = name;
			if (saveFileDialog.ShowDialog() == true)
			{
				if (new ValidName().Valid(ReplaceName(saveFileDialog.SafeFileName)))
				{
					text3 = saveFileDialog.FileName;
					flag = false;
					File.WriteAllText(text3, text);
				}
			}
			else
			{
				flag = false;
			}
		}
		while (flag);
		return text3;
	}

	public void Save(ProgramData data)
	{
		File.WriteAllText(data.FullPath, data.Editor.TextArea.Text);
	}

	private string ReplaceName(string name)
	{
		string text = "";
		for (int i = 0; i < name.Length; i++)
		{
			char c = name[i];
			if (c == '.')
			{
				break;
			}
			text += c;
		}
		return text;
	}
}
