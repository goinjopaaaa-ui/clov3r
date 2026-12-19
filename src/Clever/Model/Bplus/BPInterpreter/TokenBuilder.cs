using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Clever.Model.Bplus.BPInterpreter;

internal class TokenBuilder
{
	private static HashSet<string> _className;

	private HashSet<string> _keywords;

	private Regex _regex;

	internal TokenBuilder(HashSet<string> className, HashSet<string> keywords)
	{
		_className = className;
		_keywords = keywords;
		_regex = new Regex("[0-9a-zA-Z_]");
	}

	internal Tokens GetToken(string word, string prevWord, string follWord, string line)
	{
		if (prevWord.ToLower() == "region")
		{
			return Tokens.NON;
		}
		if (word.IndexOf("\"") != -1 && word.LastIndexOf("\"") != -1 && word.LastIndexOf("\"") > word.IndexOf("\""))
		{
			return Tokens.STRING;
		}
		if (word.IndexOf(".") != -1)
		{
			if (new Regex("[0-9.]").Matches(word).Count != word.Length)
			{
				string text = word.Substring(0, word.IndexOf("."));
				if (_className.Contains(text.ToLower()))
				{
					return Tokens.METHOD;
				}
				return Tokens.MODULEMETHOD;
			}
			return Tokens.NUMBER;
		}
		if (_keywords.Contains(word))
		{
			return Tokens.KEYWORD;
		}
		if (line.IndexOf("sub") == 0 && line.Length > 3 && line[3] == ' ')
		{
			switch (word)
			{
			case "sub":
			case "endsub":
				return Tokens.KEYWORD;
			case "(":
				return Tokens.BRACKETLEFT;
			case ")":
				return Tokens.BRACKETRIGHT;
			case "()":
				return Tokens.DOUBLEBRACKET;
			}
			if (_regex.Matches(word).Count == word.Length)
			{
				if (prevWord.ToLower() == "sub")
				{
					return Tokens.SUBNAME;
				}
			}
			else if (word.Trim() == ",")
			{
				return Tokens.COMMA;
			}
		}
		else if (line.IndexOf("function") == 0 && line.Length > 8 && line[8] == ' ')
		{
			switch (word)
			{
			case "function":
			case "endfunction":
				return Tokens.KEYWORD;
			case "(":
				return Tokens.BRACKETLEFT;
			case ")":
				return Tokens.BRACKETRIGHT;
			case "()":
				return Tokens.DOUBLEBRACKET;
			}
			if (_regex.Matches(word).Count == word.Length)
			{
				if (prevWord.ToLower() == "function")
				{
					return Tokens.FUNCNAME;
				}
				if (word.Length > 0 && ((word[0] >= 'A' && word[0] <= 'Z') || (word[0] >= 'a' && word[0] <= 'z')) && (prevWord.ToLower() == "number" || prevWord.ToLower() == "number[]" || prevWord.ToLower() == "string" || prevWord.ToLower() == "string[]"))
				{
					return Tokens.VARIABLE;
				}
			}
			else if (word.Trim() == ",")
			{
				return Tokens.COMMA;
			}
		}
		else
		{
			if (word.IndexOf(":") != -1)
			{
				return Tokens.LABELNAME;
			}
			if (word.IndexOfAny(new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' }) != -1)
			{
				if (new Regex("[0-9]").Matches(word).Count == word.Length)
				{
					return Tokens.NUMBER;
				}
				if (word.Length > 1 && word[0] == '@')
				{
					return Tokens.VARIABLE;
				}
				if (_regex.Matches(word).Count == word.Length)
				{
					if (follWord != "" && follWord.IndexOfAny(new char[1] { '(' }) != -1)
					{
						return Tokens.NON;
					}
					if (line.IndexOf("thread.run") == -1)
					{
						if (follWord.ToLower() == ":")
						{
							return Tokens.LABELNAME;
						}
						return Tokens.VARIABLE;
					}
					int num = line.IndexOf("thread.run");
					int num2 = line.IndexOf("=");
					int num3 = line.IndexOf(word);
					if (num2 != -1 && num < num2)
					{
						return Tokens.NON;
					}
				}
			}
			else
			{
				if (word.IndexOfAny(new char[4] { '+', '-', '*', '/' }) != -1)
				{
					switch (word)
					{
					case "++":
					case "--":
						return Tokens.DOUBLEMATH;
					case "+=":
					case "-=":
					case "*=":
					case "/=":
						return Tokens.EQUMATH;
					default:
						return Tokens.MATHOPERATOR;
					}
				}
				switch (word)
				{
				case "<>":
				case "<=":
				case ">=":
				case "<":
				case ">":
					return Tokens.BOOLOPERATOR;
				}
				if (word.IndexOfAny(new char[4] { '(', ')', '[', ']' }) != -1)
				{
					switch (word)
					{
					case "()":
						return Tokens.DOUBLEBRACKET;
					case "[]":
						return Tokens.DOUBLEBRACKETARRAY;
					case "(":
						return Tokens.BRACKETLEFT;
					case ")":
						return Tokens.BRACKETRIGHT;
					case "[":
						return Tokens.BRACKETLEFTARRAY;
					case "]":
						return Tokens.BRACKETRIGHTARRAY;
					}
				}
				else
				{
					if (word.Trim() == ",")
					{
						return Tokens.COMMA;
					}
					if (word == "=")
					{
						return Tokens.EQU;
					}
					if (word.Length > 1 && word[0] == '@')
					{
						return Tokens.VARIABLE;
					}
					if (_regex.Matches(word).Count == word.Length)
					{
						if (follWord != "" && follWord.IndexOfAny(new char[1] { '(' }) != -1)
						{
							return Tokens.NON;
						}
						if (line.IndexOf("thread.run") == -1)
						{
							if (follWord.ToLower() == ":")
							{
								return Tokens.LABELNAME;
							}
							return Tokens.VARIABLE;
						}
						int num4 = line.IndexOf("thread.run");
						int num5 = line.IndexOf("=");
						int num6 = line.IndexOf(word);
						if (num5 != -1 && num4 < num5)
						{
							return Tokens.NON;
						}
					}
				}
			}
		}
		return Tokens.NON;
	}
}
