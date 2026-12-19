using System;
using System.Collections.Generic;

namespace Clever.Model.Bplus.BPInterpreter;

internal class LineBuilder
{
	private HashSet<string> _className;

	private HashSet<string> _keywords;

	internal LineBuilder(HashSet<string> className, HashSet<string> keywords)
	{
		_className = className;
		_keywords = keywords;
	}

	internal List<Word> GetWords(string strLine)
	{
		List<string> list = new List<string>();
		string text = "";
		list.Clear();
		int num = strLine.IndexOf("'");
		if (num == -1)
		{
			text = strLine.Trim();
		}
		else if (num > 0)
		{
			string text2 = "";
			for (int i = 0; i < num; i++)
			{
				text2 += strLine[i];
			}
			text = text2.Trim();
		}
		string[] array = new string[0];
		if (text.IndexOf("\"") != -1)
		{
			List<string> list2 = new List<string>();
			bool flag = false;
			string text3 = "";
			string text4 = text;
			for (int j = 0; j < text4.Length; j++)
			{
				char c = text4[j];
				if (!flag)
				{
					if (c == '"')
					{
						flag = true;
						if (text3 != "")
						{
							string[] array2 = text3.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
							foreach (string item in array2)
							{
								list2.Add(item);
							}
						}
						text3 = "\"";
					}
					else
					{
						text3 += c;
					}
				}
				else if (c == '"')
				{
					flag = false;
					text3 += c;
					list2.Add(text3);
					text3 = "";
				}
				else
				{
					text3 += c;
				}
			}
			if (text3 != "")
			{
				string[] array2 = text3.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string item2 in array2)
				{
					list2.Add(item2);
				}
			}
			array = list2.ToArray();
		}
		else
		{
			array = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		}
		List<string> list3 = new List<string>();
		for (int l = 0; l < array.Length; l++)
		{
			string text5 = "";
			if (array[l].IndexOf("\"") != -1)
			{
				list3.Add(array[l]);
				continue;
			}
			for (int m = 0; m < array[l].Length; m++)
			{
				char c2 = array[l][m];
				if (c2 == '+' || c2 == '-' || c2 == '/' || c2 == '*' || c2 == '(' || c2 == ')' || c2 == '{' || c2 == '}' || c2 == ',' || c2 == '=' || c2 == '<' || c2 == '>' || c2 == '!' || c2 == '|' || c2 == '&' || c2 == '[' || c2 == ']' || c2 == '#' || c2 == ';' || c2 == '%' || c2 == '^' || c2 == '@')
				{
					if (text5 != "")
					{
						if (c2 == '[' && (text5.ToLower() == "string" || text5.ToLower() == "number" || text5.ToLower() == "bool"))
						{
							text5 += c2;
							continue;
						}
						if (c2 == ']' && (text5.ToLower() == "string[" || text5.ToLower() == "number[" || text5.ToLower() == "bool["))
						{
							text5 += c2;
							continue;
						}
						list3.Add(text5);
						text5 = "";
					}
					list3.Add(c2.ToString());
				}
				else
				{
					text5 += c2;
				}
			}
			if (text5 != "")
			{
				list3.Add(text5);
			}
		}
		for (int n = 0; n < list3.Count; n++)
		{
			if (n < list3.Count - 1)
			{
				if ((list3[n] == "<" || list3[n] == ">" || list3[n] == "=" || list3[n] == "!" || list3[n] == "+" || list3[n] == "-" || list3[n] == "/" || list3[n] == "*") && list3[n + 1] == "=")
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
				if (list3[n] == "&" && list3[n + 1] == "&")
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
				if (list3[n] == "|" && list3[n + 1] == "|")
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
				if (list3[n] == "(" && list3[n + 1] == ")")
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
				if (list3[n] == "{" && list3[n + 1] == "}")
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
				if (list3[n] == "[" && list3[n + 1] == "]")
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
				if (list3[n] == "+" && list3[n + 1] == "+")
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
				if (list3[n] == "-" && list3[n + 1] == "-" && n + 2 == list3.Count)
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
				if (list3[n] == "<" && list3[n + 1] == ">")
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
				if (list3[n] == "@")
				{
					list.Add(list3[n] + list3[n + 1]);
					n++;
					continue;
				}
			}
			list.Add(list3[n]);
		}
		List<Word> list4 = new List<Word>();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (num2 == 0)
			{
				if (num2 < list.Count - 1)
				{
					list4.Add(new Word(list[num2], list[num2].ToLower(), new TokenBuilder(_className, _keywords).GetToken(list[num2].ToLower(), "", list[num2 + 1], strLine.Trim().ToLower())));
				}
				else
				{
					list4.Add(new Word(list[num2], list[num2].ToLower(), new TokenBuilder(_className, _keywords).GetToken(list[num2].ToLower(), "", "", strLine.Trim().ToLower())));
				}
			}
			else if (num2 < list.Count - 1)
			{
				list4.Add(new Word(list[num2], list[num2].ToLower(), new TokenBuilder(_className, _keywords).GetToken(list[num2].ToLower(), list[num2 - 1], list[num2 + 1], strLine.Trim().ToLower())));
			}
			else
			{
				list4.Add(new Word(list[num2], list[num2].ToLower(), new TokenBuilder(_className, _keywords).GetToken(list[num2].ToLower(), list[num2 - 1], "", strLine.Trim().ToLower())));
			}
		}
		return list4;
	}
}
