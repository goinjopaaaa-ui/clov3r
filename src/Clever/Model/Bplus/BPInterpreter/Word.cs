namespace Clever.Model.Bplus.BPInterpreter;

internal struct Word
{
	internal string OriginText { get; private set; }

	internal string Text { get; private set; }

	internal Tokens Token { get; private set; }

	internal Word(string originText, string text, Tokens token)
	{
		OriginText = originText;
		Text = text;
		Token = token;
	}
}
