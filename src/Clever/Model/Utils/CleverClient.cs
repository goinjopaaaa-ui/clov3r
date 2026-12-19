using System.IO;
using System.IO.Pipes;

namespace Clever.Model.Utils;

internal class CleverClient
{
	private string _path = "";

	public CleverClient(string path)
	{
		_path = path;
	}

	public void StartClient()
	{
		using NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream("clever_pipe");
		namedPipeClientStream.Connect();
		using StreamWriter streamWriter = new StreamWriter(namedPipeClientStream);
		streamWriter.AutoFlush = true;
		streamWriter.WriteLine(_path);
	}
}
