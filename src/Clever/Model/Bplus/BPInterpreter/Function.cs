using System.Collections.Generic;

namespace Clever.Model.Bplus.BPInterpreter;

internal class Function
{
	internal string Name { get; private set; }

	internal bool Private { get; private set; }

	internal int ParamCount { get; private set; }

	internal List<string> Summary { get; private set; }

	internal Function(string name, bool priv, int count)
	{
		Name = name;
		Private = priv;
		ParamCount = count;
		Summary = new List<string>();
	}
}
