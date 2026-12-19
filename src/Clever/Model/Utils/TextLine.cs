using System.Collections.Generic;
using Clever.Model.Bplus.BPInterpreter;

namespace Clever.Model.Utils;

internal struct TextLine
{
	internal List<Word> Words { get; private set; }

	internal int Number { get; private set; }

	internal string IndentString { get; private set; }

	internal bool Header { get; private set; }

	internal TextLine(List<Word> words, int number, string indentString, bool header)
	{
		Words = words;
		Number = number;
		IndentString = indentString;
		Header = header;
	}

	internal string LineTextToString()
	{
		string text = "";
		foreach (Word word in Words)
		{
			text = text + word.OriginText + " ";
		}
		return text.TrimEnd();
	}

	internal string LineTokensToString()
	{
		string text = "";
		foreach (Word word in Words)
		{
			text = text + word.Token.ToString() + " ";
		}
		return text.TrimEnd();
	}
}
