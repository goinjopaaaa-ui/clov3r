using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using Clever.CommonData;
using Clever.Model.Bplus.BPInterpreter;
using Clever.Model.Utils;
using Clever.ViewModel;
using Microsoft.Win32;

namespace Clever.Model.Program;

internal class OpenFile
{
	public string Open(string path, out string fullPath, out string directory, out string name)
	{
		string text = "";
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Basic plus file (*" + MainWindowVM.ext + ";*.bpm;*.bpi)|*" + MainWindowVM.ext + ";*.bpm;*.bpi";
		if (openFileDialog.ShowDialog() == true)
		{
			text = File.ReadAllText(openFileDialog.FileName);
			FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
			fullPath = fileInfo.FullName;
			directory = fileInfo.DirectoryName;
			name = fileInfo.Name;
		}
		else
		{
			text = null;
			fullPath = null;
			directory = null;
			name = null;
		}
		return text;
	}

	internal static void IncludeFileOpen(ProgramMap map, Dictionary<string, ProgramData> data, HashSet<string> namesI)
	{
		Dictionary<string, Include> dictionary = new Dictionary<string, Include>();
		foreach (KeyValuePair<string, Include> include in map.Includes)
		{
			if (!namesI.Contains(include.Value.OriginName))
			{
				namesI.Add(include.Value.OriginName);
				dictionary.Add(include.Key, include.Value);
			}
		}
		foreach (KeyValuePair<string, Include> item2 in dictionary)
		{
			string originName = item2.Value.OriginName;
			string text = item2.Value.Path + originName;
			if (File.Exists(text))
			{
				if (data.ContainsKey(originName) && text != data[originName].FullPath)
				{
					data.Remove(originName);
				}
				if (!data.ContainsKey(originName))
				{
					string text2 = File.ReadAllText(text);
					TabItem item = new NewTabItem().Create(text2, originName);
					ProgramData programData = new ProgramData();
					programData.ParseName = originName;
					programData.ClosedName = originName;
					programData.OldName = originName;
					programData.Name = originName;
					programData.AddToObjects = false;
					programData.Item = item;
					programData.Path = item2.Value.Path;
					programData.FullPath = text;
					programData.TextChange = false;
					data.Add(originName, programData);
				}
			}
			else
			{
				if (data.ContainsKey(originName))
				{
					data.Remove(originName);
				}
				map.Includes.Remove(originName.ToLower());
			}
		}
	}

	internal static void ImportFileOpen(ProgramMap map, Dictionary<string, ProgramData> data, HashSet<string> namesM)
	{
		Dictionary<string, Module> dictionary = new Dictionary<string, Module>();
		foreach (KeyValuePair<string, Module> import in map.Imports)
		{
			if (!namesM.Contains(import.Value.OriginName))
			{
				namesM.Add(import.Value.OriginName);
				dictionary.Add(import.Key, import.Value);
			}
		}
		foreach (KeyValuePair<string, Module> item2 in dictionary)
		{
			string originName = item2.Value.OriginName;
			string text = item2.Value.Path + originName;
			if (File.Exists(text))
			{
				if (data.ContainsKey(originName) && text != data[originName].FullPath)
				{
					data.Remove(originName);
				}
				if (!data.ContainsKey(originName))
				{
					string text2 = File.ReadAllText(text);
					TabItem item = new NewTabItem().Create(text2, originName);
					ProgramData programData = new ProgramData();
					programData.ParseName = originName;
					programData.ClosedName = originName;
					programData.OldName = originName;
					programData.Name = originName;
					programData.AddToObjects = false;
					programData.Item = item;
					programData.Path = item2.Value.Path;
					programData.FullPath = text;
					programData.TextChange = false;
					data.Add(originName, programData);
				}
			}
			else
			{
				if (data.ContainsKey(originName))
				{
					data.Remove(originName);
				}
				map.Imports.Remove(originName.ToLower());
			}
		}
	}

	internal static void MainFileOpen(ProgramMap map, Dictionary<string, ProgramData> data)
	{
		string mainName = map.MainName;
		string text = map.MainPath + mainName;
		if (File.Exists(text))
		{
			if (data.ContainsKey(mainName) && text != data[mainName].FullPath)
			{
				Status.Add(text + "  " + data[mainName].FullPath);
				data.Remove(mainName);
			}
			if (!data.ContainsKey(mainName))
			{
				string text2 = File.ReadAllText(text);
				TabItem item = new NewTabItem().Create(text2, mainName);
				ProgramData programData = new ProgramData();
				programData.ParseName = mainName;
				programData.ClosedName = mainName;
				programData.OldName = mainName;
				programData.Name = mainName;
				programData.AddToObjects = false;
				programData.Item = item;
				programData.Path = map.MainPath;
				programData.FullPath = text;
				programData.TextChange = false;
				data.Add(mainName, programData);
			}
		}
		else
		{
			if (data.ContainsKey(mainName))
			{
				data.Remove(mainName);
			}
			map.MainName = "";
		}
	}
}
