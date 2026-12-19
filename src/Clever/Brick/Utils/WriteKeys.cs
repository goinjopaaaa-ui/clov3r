using System.IO;

namespace Clever.Brick.Utils;

internal class WriteKeys
{
	public void Write(string path, string name)
	{
		string contents = SetText();
		File.WriteAllText(path + "\\~" + name.Replace(".bp", "") + "\\" + name.Replace(".bp", ".info"), contents);
	}

	private string SetText()
	{
		string text = "";
		text = text + "FOLDER_KEY " + Keys.FolderKey + "\n";
		text = text + "FOLDER_NAME " + Keys.FolderName + "\n";
		if (Keys.ImageList != null)
		{
			text = text + "IMAGE_LIST " + Keys.ImageList.Count + "\n";
		}
		if (Keys.ImageList != null && Keys.ImageList.Count > 0)
		{
			for (int i = 0; i < Keys.ImageList.Count; i++)
			{
				text = text + "IMAGE ; " + Keys.ImageList[i] + " ; " + Keys.ImagePath[i] + " ; " + Keys.ImageFullName[i] + "\n";
			}
		}
		if (Keys.SoundList != null)
		{
			text = text + "SOUND_LIST " + Keys.SoundList.Count + "\n";
		}
		if (Keys.SoundList != null && Keys.SoundList.Count > 0)
		{
			for (int j = 0; j < Keys.SoundList.Count; j++)
			{
				text = text + "SOUND ; " + Keys.SoundList[j] + " ; " + Keys.SoundPath[j] + " ; " + Keys.SoundFullName[j] + "\n";
			}
		}
		if (Keys.FileList != null)
		{
			text = text + "FILE_LIST " + Keys.FileList.Count + "\n";
		}
		if (Keys.FileList != null && Keys.FileList.Count > 0)
		{
			for (int k = 0; k < Keys.FileList.Count; k++)
			{
				text = text + "FILE ; " + Keys.FileList[k] + " ; " + Keys.FilePath[k] + " ; " + Keys.FileFullName[k] + "\n";
			}
		}
		return text;
	}
}
