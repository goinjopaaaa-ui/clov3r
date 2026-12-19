using System.IO;

namespace Clever.Brick;

public class PCFile : DirectoryEntry
{
	public readonly FileInfo fileinfo;

	public PCFile(FileInfo fileinfo)
		: base(fileinfo.Name, fileinfo.Length, directory: false)
	{
		this.fileinfo = fileinfo;
	}
}
