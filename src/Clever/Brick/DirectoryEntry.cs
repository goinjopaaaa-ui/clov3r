using System;
using Clever.ViewModel;

namespace Clever.Brick;

public class DirectoryEntry
{
	private string name;

	private long size;

	private bool directory;

	public string FileName => name;

	public string FileSize
	{
		get
		{
			object obj;
			if (!directory)
			{
				obj = size.ToString();
				if (obj == null)
				{
					return "";
				}
			}
			else
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string FileType
	{
		get
		{
			if (directory)
			{
				return "Folder";
			}
			if (name.EndsWith(MainWindowVM.ext, StringComparison.InvariantCultureIgnoreCase))
			{
				return "Basic";
			}
			if (name.EndsWith(".lmsb", StringComparison.InvariantCultureIgnoreCase))
			{
				return "Assembler";
			}
			if (name.EndsWith(".rbf", StringComparison.InvariantCultureIgnoreCase))
			{
				return "Executable";
			}
			if (name.EndsWith(".rgf", StringComparison.InvariantCultureIgnoreCase))
			{
				return "Bitmap";
			}
			if (name.EndsWith(".rsf", StringComparison.InvariantCultureIgnoreCase))
			{
				return "Sound";
			}
			return "";
		}
	}

	public bool IsDirectory => directory;

	public bool IsCompileable
	{
		get
		{
			if (!directory)
			{
				if (!name.EndsWith(MainWindowVM.ext, StringComparison.InvariantCultureIgnoreCase))
				{
					return name.EndsWith(".lmsb", StringComparison.InvariantCultureIgnoreCase);
				}
				return true;
			}
			return false;
		}
	}

	public bool IsRunable
	{
		get
		{
			if (!directory)
			{
				return name.EndsWith(".rbf", StringComparison.InvariantCultureIgnoreCase);
			}
			return false;
		}
	}

	public DirectoryEntry(string name, long size, bool directory)
	{
		this.name = name;
		this.size = size;
		this.directory = directory;
	}
}
