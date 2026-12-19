using Clever.ViewModel;
using ScintillaNET;

namespace Clever.Model.Bplus;

public class SearchManager
{
	public Scintilla TextArea;

	public string LastHighLight = "";

	public void Find(bool next, string search)
	{
		if (search.Length <= 0)
		{
			return;
		}
		if (next)
		{
			TextArea.TargetStart = TextArea.CurrentPosition;
			TextArea.TargetEnd = TextArea.TextLength;
			TextArea.SearchFlags = MainWindowVM.searchFlags;
			if (TextArea.SearchInTarget(search) == -1)
			{
				TextArea.TargetStart = 0;
				TextArea.TargetEnd = TextArea.TextLength;
				if (TextArea.SearchInTarget(search) == -1)
				{
					TextArea.ClearSelections();
					return;
				}
			}
		}
		else
		{
			TextArea.TargetStart = TextArea.CurrentPosition - 1;
			TextArea.TargetEnd = 0;
			TextArea.SearchFlags = MainWindowVM.searchFlags;
			if (TextArea.SearchInTarget(search) == -1)
			{
				TextArea.TargetStart = TextArea.TextLength;
				TextArea.TargetEnd = 0;
				if (TextArea.SearchInTarget(search) == -1)
				{
					TextArea.ClearSelections();
					return;
				}
			}
		}
		TextArea.SetSelection(TextArea.TargetEnd, TextArea.TargetStart);
		TextArea.ScrollCaret();
		HighLight(MainWindowVM.highlightAll ? search : "");
	}

	public void HighLight(string search)
	{
		LastHighLight = search;
		TextArea.IndicatorClearRange(0, TextArea.TextLength);
		if (search.Length <= 0)
		{
			return;
		}
		TextArea.Indicators[0].ForeColor = BpColors.Find_Highlight_Color;
		TextArea.Indicators[0].Style = IndicatorStyle.RoundBox;
		TextArea.TargetStart = 0;
		TextArea.TargetEnd = TextArea.TextLength;
		TextArea.SearchFlags = MainWindowVM.searchFlags;
		while (TextArea.SearchInTarget(search) != -1)
		{
			if (TextArea.TargetStart != TextArea.SelectionStart)
			{
				TextArea.IndicatorFillRange(TextArea.TargetStart, TextArea.TargetEnd - TextArea.TargetStart);
			}
			int targetEnd = TextArea.TargetEnd;
			TextArea.TargetStart = targetEnd;
			if (TextArea.TargetStart == targetEnd)
			{
				TextArea.TargetEnd = TextArea.TextLength;
				continue;
			}
			break;
		}
	}
}
