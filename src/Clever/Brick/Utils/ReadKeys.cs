using System;
using System.Collections.Generic;
using System.IO;

namespace Clever.Brick.Utils;

internal class ReadKeys
{
	public ReadKeys()
	{
		Keys.FolderKey = "";
		Keys.FolderName = "";
		if (Keys.ImageList == null)
		{
			Keys.ImageList = new List<string>();
		}
		else
		{
			Keys.ImageList.Clear();
		}
		if (Keys.SoundList == null)
		{
			Keys.SoundList = new List<string>();
		}
		else
		{
			Keys.SoundList.Clear();
		}
		if (Keys.ImagePath == null)
		{
			Keys.ImagePath = new List<string>();
		}
		else
		{
			Keys.ImagePath.Clear();
		}
		if (Keys.SoundPath == null)
		{
			Keys.SoundPath = new List<string>();
		}
		else
		{
			Keys.SoundPath.Clear();
		}
		if (Keys.ImageFullName == null)
		{
			Keys.ImageFullName = new List<string>();
		}
		else
		{
			Keys.ImageFullName.Clear();
		}
		if (Keys.SoundFullName == null)
		{
			Keys.SoundFullName = new List<string>();
		}
		else
		{
			Keys.SoundFullName.Clear();
		}
		if (Keys.FileList == null)
		{
			Keys.FileList = new List<string>();
		}
		else
		{
			Keys.FileList.Clear();
		}
		if (Keys.FilePath == null)
		{
			Keys.FilePath = new List<string>();
		}
		else
		{
			Keys.FilePath.Clear();
		}
		if (Keys.FileFullName == null)
		{
			Keys.FileFullName = new List<string>();
		}
		else
		{
			Keys.FileFullName.Clear();
		}
	}

	public void Read(string file)
	{
		string[] array = File.ReadAllLines(file);
		foreach (string text in array)
		{
			if (text.IndexOf("FOLDER_KEY") != -1)
			{
				Keys.FolderKey = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[1].Trim().ToUpper();
			}
			else if (text.IndexOf("FOLDER_NAME") != -1)
			{
				Keys.FolderName = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[1].Trim();
			}
			else if (text.IndexOf("IMAGE") != -1 && text.IndexOf("IMAGE_LIST ") == -1)
			{
				string[] array2 = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				Keys.ImageList.Add(array2[1].Trim());
				Keys.ImagePath.Add(array2[2].Trim());
				Keys.ImageFullName.Add(array2[3].Trim());
			}
			else if (text.IndexOf("SOUND") != -1 && text.IndexOf("SOUND_LIST ") == -1)
			{
				string[] array3 = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				Keys.SoundList.Add(array3[1].Trim());
				Keys.SoundPath.Add(array3[2].Trim());
				Keys.SoundFullName.Add(array3[3].Trim());
			}
			else if (text.IndexOf("FILE") != -1 && text.IndexOf("FILE_LIST ") == -1)
			{
				string[] array4 = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				Keys.FileList.Add(array4[1].Trim());
				Keys.FilePath.Add(array4[2].Trim());
				Keys.FileFullName.Add(array4[3].Trim());
			}
		}
	}
}
