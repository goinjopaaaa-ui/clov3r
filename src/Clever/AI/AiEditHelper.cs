using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Clever.Model.Bplus;

namespace Clever.AI;

public enum AiApplyMode
{
	ReplaceSelection,
	InsertAtCaret,
	ReplaceAll
}

public sealed class AiApplyPlan
{
	public int Start { get; set; }

	public int Length { get; set; }

	public string Replacement { get; set; }

	public string Before { get; set; }

	public string After { get; set; }
}

/// <summary>Helpers that extract a code block from an AI answer and apply it to a Scintilla document.</summary>
public static class AiEditHelper
{
	private static readonly Regex FenceRegex = new Regex("```[^\\r\\n]*\\r?\\n(.*?)(?:\\r?\\n)?```", RegexOptions.Singleline | RegexOptions.Compiled);

	/// <summary>Returns the largest fenced code block, or the answer itself when it looks like Bplus code.</summary>
	public static string ExtractCode(string answer)
	{
		if (string.IsNullOrWhiteSpace(answer))
		{
			return null;
		}
		string text = answer.Replace("\r\n", "\n").Replace('\r', '\n');
		MatchCollection matches = FenceRegex.Matches(text);
		if (matches.Count > 0)
		{
			string best = null;
			foreach (Match m in matches)
			{
				string code = m.Groups[1].Value.Trim('\n');
				if (!string.IsNullOrWhiteSpace(code) && (best == null || code.Length > best.Length))
				{
					best = code;
				}
			}
			return best;
		}
		if (LooksLikeBplus(text))
		{
			return text.Trim('\n');
		}
		return null;
	}

	private static bool LooksLikeBplus(string text)
	{
		string[] lines = text.Split('\n');
		int total = 0;
		int code = 0;
		foreach (string raw in lines)
		{
			string line = raw.Trim();
			if (line.Length == 0)
			{
				continue;
			}
			total++;
			string lower = line.ToLowerInvariant();
			if (lower.StartsWith("'") || lower.StartsWith("--") || lower.StartsWith("//"))
			{
				code++;
				continue;
			}
			if (Regex.IsMatch(lower, "^(if|elseif|else|endif|while|endwhile|for|next|do|until|loop|exit|sub|function|end|call|return|print|import|module|goto|gosub|select|case|endselect)\\b"))
			{
				code++;
				continue;
			}
			if (Regex.IsMatch(line, "^[A-Za-z_][A-Za-z0-9_]*\\s*(\\.|\\[|=|\\()") || lower.EndsWith(" then") || lower.EndsWith(":"))
			{
				code++;
			}
		}
		return total > 0 && code * 10 >= total * 6;
	}

	/// <summary>Normalizes code line endings to CRLF for Scintilla.</summary>
	public static string NormalizeCode(string code)
	{
		return (code ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
	}

	/// <summary>Builds the preview/apply plan for the chosen mode. All positions are relative to the current document text.</summary>
	public static AiApplyPlan BuildPlan(string document, int selStart, int selEnd, int caret, string rawCode, AiApplyMode mode)
	{
		string doc = document ?? "";
		selStart = Math.Max(0, Math.Min(doc.Length, Math.Min(selStart, selEnd)));
		selEnd = Math.Max(0, Math.Min(doc.Length, Math.Max(selStart, selEnd)));
		caret = Math.Max(0, Math.Min(doc.Length, caret));
		string code = NormalizeCode(rawCode);
		AiApplyPlan plan = new AiApplyPlan
		{
			Before = doc
		};
		switch (mode)
		{
		case AiApplyMode.ReplaceSelection:
			plan.Start = selStart;
			plan.Length = selEnd - selStart;
			plan.Replacement = code;
			break;
		case AiApplyMode.ReplaceAll:
			plan.Start = 0;
			plan.Length = doc.Length;
			plan.Replacement = code;
			break;
		default:
		{
			// Insert at caret. If the caret is inside a non-empty line, put the snippet on its own lines.
			int lineStart = (caret > 0) ? doc.LastIndexOf('\n', caret - 1) + 1 : 0;
			string before = doc.Substring(lineStart, caret - lineStart);
			int lineEnd = doc.IndexOf('\n', caret);
			if (lineEnd < 0)
			{
				lineEnd = doc.Length;
			}
			string after = doc.Substring(caret, lineEnd - caret);
			string prefix = (before.Trim().Length > 0) ? "\r\n" : "";
			string suffix = (after.Trim().Length > 0) ? "\r\n" : "";
			int effectiveCaret = caret;
			if (prefix.Length > 0 && effectiveCaret > 0 && doc[effectiveCaret - 1] == '\r')
			{
				effectiveCaret--;
			}
			plan.Start = effectiveCaret;
			plan.Length = 0;
			plan.Replacement = prefix + code + suffix;
			break;
		}
		}
		plan.After = doc.Substring(0, plan.Start) + plan.Replacement + doc.Substring(plan.Start + plan.Length);
		return plan;
	}

	/// <summary>Applies the plan to the editor as a single undo step and marks the program as modified.</summary>
	public static bool Apply(TextEditor editor, AiApplyPlan plan)
	{
		if (editor == null || editor.TextArea == null || plan == null)
		{
			return false;
		}
		ScintillaNET.Scintilla area = editor.TextArea;
		area.BeginUndoAction();
		try
		{
			area.SetTargetRange(plan.Start, plan.Start + plan.Length);
			area.ReplaceTarget(plan.Replacement ?? "");
			int newCaret = plan.Start + (plan.Replacement ?? "").Length;
			area.SetSelection(newCaret, newCaret);
			area.GotoPosition(newCaret);
		}
		finally
		{
			area.EndUndoAction();
		}
		return true;
	}
}
