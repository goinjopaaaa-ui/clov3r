using System;
using Clever.Model.Bplus;

namespace Clever.Model.Utils;

public enum CodeApplyMode
{
	ReplaceSelection,
	InsertAtCaret,
	ReplaceAll
}

public sealed class CodeApplyPlan
{
	public int Start;

	public int Length;

	public int Caret;

	public string Code = "";

	public CodeApplyMode Mode;
}

/// <summary>Applies generated or corrected Bplus code to a text editor as a single undoable edit.</summary>
public static class CodeApplyHelper
{
	public static CodeApplyPlan BuildPlan(string document, int selStart, int selEnd, int caret, string code, CodeApplyMode mode)
	{
		string text = (code ?? "").Replace("\r\n", "\n").Replace('\r', '\n');
		string doc = document ?? "";
		if (doc.Contains("\r\n"))
		{
			text = text.Replace("\n", "\r\n");
		}
		int len = doc.Length;
		int a = Math.Max(0, Math.Min(len, Math.Min(selStart, selEnd)));
		int b = Math.Max(0, Math.Min(len, Math.Max(selStart, selEnd)));
		CodeApplyPlan plan = new CodeApplyPlan
		{
			Code = text,
			Mode = mode
		};
		switch (mode)
		{
		case CodeApplyMode.ReplaceAll:
			plan.Start = 0;
			plan.Length = len;
			plan.Caret = text.Length;
			break;
		case CodeApplyMode.ReplaceSelection:
			plan.Start = a;
			plan.Length = b - a;
			plan.Caret = a + text.Length;
			break;
		default:
			plan.Start = Math.Max(0, Math.Min(len, caret));
			plan.Length = 0;
			plan.Caret = plan.Start + text.Length;
			break;
		}
		return plan;
	}

	public static bool Apply(TextEditor editor, CodeApplyPlan plan)
	{
		if (editor == null || editor.TextArea == null || plan == null)
		{
			return false;
		}
		try
		{
			ScintillaNET.Scintilla area = editor.TextArea;
			int len = area.TextLength;
			int start = Math.Max(0, Math.Min(len, plan.Start));
			int end = Math.Max(start, Math.Min(len, plan.Start + plan.Length));
			area.BeginUndoAction();
			try
			{
				area.SetTargetRange(start, end);
				area.ReplaceTarget(plan.Code ?? "");
				int caret = Math.Max(0, Math.Min(area.TextLength, plan.Caret));
				area.GotoPosition(caret);
				area.ScrollCaret();
			}
			finally
			{
				area.EndUndoAction();
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool ReplaceAll(TextEditor editor, string text)
	{
		if (editor == null || editor.TextArea == null)
		{
			return false;
		}
		string doc = editor.TextArea.Text ?? "";
		CodeApplyPlan plan = BuildPlan(doc, 0, doc.Length, 0, text ?? "", CodeApplyMode.ReplaceAll);
		plan.Caret = 0;
		return Apply(editor, plan);
	}
}
