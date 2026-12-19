using System.IO;

namespace Clever.Brick;

public class PCDirectory : DirectoryEntry
{
	public readonly DirectoryInfo directoryinfo;

	public PCDirectory(DirectoryInfo directoryinfo)
		: base(directoryinfo.Name, 0L, directory: true)
	{
		this.directoryinfo = directoryinfo;
	}
}
