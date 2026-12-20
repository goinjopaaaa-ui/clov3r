using System;
using System.Linq;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using Clever.CommonData;
using Clever.View.Panels;
using Clever.ViewModel;
using ScintillaNET;

namespace Clever.Model.Bplus;

public class TextEditor : IDisposable
{
	private Scintilla textArea;

	private BpLexer lexer;

	private string filepath = "";

	public SearchManager searchManager = new SearchManager();

	public LineStack lineStack = new LineStack();

	public Popup Menu;

	internal Popup ToolsWindow;

	public const int NUMBER_MARGIN = 1;

	private const int FOLDING_MARGIN = 2;

	internal string ProgramName { get; set; }

	public Scintilla TextArea => textArea;

	public BpLexer Lexer => lexer;

	public int Zoom
	{
		get
		{
			return (textArea != null) ? textArea.Zoom : 0;
		}
		set
		{
			if (textArea == null)
			{
				return;
			}
			int z = Math.Max(-10, Math.Min(20, value));
			if (textArea.Zoom != z)
			{
				textArea.Zoom = z;
			}
			UpdateCaretStatus();
		}
	}

	public string Filepath
	{
		get
		{
			return filepath;
		}
		set
		{
			filepath = value;
		}
	}

	public WrapMode WrapMode
	{
		set
		{
			textArea.WrapMode = value;
		}
	}

	public IndentView IndentationGuides
	{
		set
		{
			textArea.IndentationGuides = value;
		}
	}

	public WhitespaceMode ViewWhitespace
	{
		set
		{
			textArea.ViewWhitespace = value;
		}
	}

	public TextEditor()
	{
		textArea = new Scintilla();
		textArea.Lexer = ScintillaNET.Lexer.Null;
		lexer = new BpLexer(this, textArea);
		textArea.Dock = DockStyle.Fill;
		textArea.BorderStyle = BorderStyle.None;
		textArea.UsePopup(enablePopup: false);
		ProgramName = "";
		textArea.WrapMode = WrapMode.None;
		textArea.IndentationGuides = (MainWindowVM.ShowLine ? IndentView.LookBoth : IndentView.None);
		textArea.ViewWhitespace = (MainWindowVM.ShowSpace ? WhitespaceMode.VisibleAlways : WhitespaceMode.Invisible);
		textArea.WrapMode = (MainWindowVM.ShowWrap ? WrapMode.Whitespace : WrapMode.None);
		textArea.Margins[1].Width = textArea.TextWidth(33, new string('9', 4)) + 2;
		textArea.ScrollWidth = 1;
		textArea.WhitespaceSize = 2;
		textArea.Zoom = Configurations.Get.Zoom;
		InitColors();
		InitNumberMargin();
		InitCodeFolding();
		InitDragDropFile();
		InitHotkeys();
		searchManager.TextArea = textArea;
		textArea.CaretLineBackColor = BpColors.Carret_Line_Color;
		textArea.CaretLineVisible = true;
		DarkTitleBar.ApplyControlTheme(textArea.Handle, ThemeManager.IsDark);
	}

	internal void EventsRemove()
	{
		lexer.EventsRemove();
		if (textArea != null)
		{
			textArea.PreviewKeyDown -= TextArea_PreviewKeyDown;
			textArea.KeyPress -= TextArea_KeyPress;
			textArea.MouseDown -= TextArea_MouseDown;
			textArea.ZoomChanged -= TextArea_ZoomChanged;
			textArea.UpdateUI -= TextArea_UpdateUI;
		}
	}

	internal void EventsAdd()
	{
		lexer.EventsAdd();
		textArea.PreviewKeyDown += TextArea_PreviewKeyDown;
		textArea.KeyPress += TextArea_KeyPress;
		textArea.MouseDown += TextArea_MouseDown;
		textArea.ZoomChanged += TextArea_ZoomChanged;
		textArea.UpdateUI += TextArea_UpdateUI;
		UpdateCaretStatus();
	}

	private void TextArea_UpdateUI(object sender, UpdateUIEventArgs e)
	{
		UpdateCaretStatus();
	}

	private void UpdateCaretStatus()
	{
		if (textArea == null)
		{
			return;
		}
		try
		{
			int line = textArea.CurrentLine + 1;
			int column = textArea.GetColumn(textArea.CurrentPosition) + 1;
			int selected = Math.Abs(textArea.SelectionEnd - textArea.SelectionStart);
			StatusPanel.UpdateCaret(line, column, selected, textArea.Zoom);
		}
		catch
		{
		}
	}

	private void TextArea_ZoomChanged(object sender, EventArgs e)
	{
		int zoom = textArea.Zoom;
		Configurations.Get.Zoom = zoom;
		UpdateCaretStatus();
		int count = textArea.Lines.Count;
		textArea.Margins[1].Width = textArea.TextWidth(33, new string('9', count.ToString().Length + 1)) + 2;
		textArea.Styles[38].Size = 8;
	}

	private void TextArea_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\v' || e.KeyChar == '\u000e' || e.KeyChar == '\u000f' || e.KeyChar == '\u0010' || e.KeyChar == '\u0012' || e.KeyChar == '\u0013' || e.KeyChar == '\u0016')
		{
			e.Handled = true;
		}
	}

	private void TextArea_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
		MainWindow.WindowForm_PreviewKeyDown(sender, e);
	}

	private void InitColors()
	{
		textArea.SetSelectionBackColor(use: true, BpColors.Select_Color);
	}

	/// <summary>Applies the editor font family and size from the settings to this editor (v1.2.0).</summary>
	internal void ApplyFontSettings()
	{
		if (textArea == null)
		{
			return;
		}
		lexer.ReapplyColors();
		InitColors();
		int lines = Math.Max(1, textArea.Lines.Count);
		textArea.Margins[1].Width = textArea.TextWidth(33, new string('9', lines.ToString().Length + 1)) + 2;
		textArea.Refresh();
	}

	internal void ReapplyColors()
	{
		lexer.ReapplyColors();
		InitColors();
		DarkTitleBar.ApplyControlTheme(textArea.Handle, ThemeManager.IsDark);
		textArea.CaretLineBackColor = BpColors.Carret_Line_Color;
		textArea.SetFoldMarginColor(use: true, BpColors.Back_Folding_Color);
		textArea.SetFoldMarginHighlightColor(use: true, BpColors.Back_Folding_Color);
		for (int i = 25; i <= 31; i++)
		{
			textArea.Markers[i].SetForeColor(BpColors.Back_Folding_Color);
			textArea.Markers[i].SetBackColor(BpColors.Fore_Folding_Color);
		}
		textArea.Refresh();
	}

	private void InitHotkeys()
	{
		MainWindowVM @object = MainWindow.GetContext.DataContext as MainWindowVM;
		HotKeyManager.AddHotKey(textArea, ClearSelection, Keys.Escape);
		HotKeyManager.AddHotKey(textArea, GoBackwards, Keys.B, ctrl: true);
		HotKeyManager.AddHotKey(textArea, GoForwards, Keys.B, ctrl: true, shift: true);
		HotKeyManager.AddHotKey(textArea, Lexer.Format, Keys.F, ctrl: true);
		HotKeyManager.AddHotKey(textArea, SelectAll, Keys.A, ctrl: true);
		HotKeyManager.AddHotKey(textArea, CommentFile, Keys.Q, ctrl: true);
		HotKeyManager.AddHotKey(textArea, UnCommentFile, Keys.W, ctrl: true);
		HotKeyManager.AddHotKey(textArea, GotoLineDialog, Keys.G, ctrl: true);
		HotKeyManager.AddHotKey(textArea, FoldAll, Keys.G, ctrl: true, shift: true);
		HotKeyManager.AddHotKey(textArea, FoldFunc, Keys.D, ctrl: true);
		HotKeyManager.AddHotKey(textArea, @object.FileNew, Keys.N, ctrl: true);
		HotKeyManager.AddHotKey(textArea, @object.FileOpen, Keys.O, ctrl: true);
		HotKeyManager.AddHotKey(textArea, @object.FileSave, Keys.S, ctrl: true);
		HotKeyManager.AddHotKey(textArea, lexer.SetSnippets, Keys.Return, ctrl: true);
		textArea.ClearCmdKey(Keys.N | Keys.Control);
		textArea.ClearCmdKey(Keys.O | Keys.Control);
		textArea.ClearCmdKey(Keys.S | Keys.Control);
		textArea.ClearCmdKey(Keys.F | Keys.Control);
		textArea.ClearCmdKey(Keys.H | Keys.Control);
		textArea.ClearCmdKey(Keys.W | Keys.Shift | Keys.Control);
		textArea.ClearCmdKey(Keys.W | Keys.Control);
		textArea.ClearCmdKey(Keys.Escape);
		textArea.ClearCmdKey(Keys.B | Keys.Control);
		textArea.ClearCmdKey(Keys.B | Keys.Shift | Keys.Control);
		textArea.ClearCmdKey(Keys.E | Keys.Control);
		textArea.ClearCmdKey(Keys.G | Keys.Control);
		textArea.ClearCmdKey(Keys.G | Keys.Shift | Keys.Control);
		textArea.ClearCmdKey(Keys.D | Keys.Control);
		textArea.ClearCmdKey(Keys.A | Keys.Control);
		textArea.ClearCmdKey(Keys.Q | Keys.Control);
		textArea.ClearCmdKey(Keys.U | Keys.Control);
		textArea.ClearCmdKey(Keys.I | Keys.Control);
		textArea.ClearCmdKey(Keys.Return | Keys.Control);
	}

	private void InitNumberMargin()
	{
		Margin margin = textArea.Margins[1];
		margin.Width = (MainWindowVM.ShowNumber ? 50 : 0);
		margin.Type = MarginType.Number;
		margin.Sensitive = false;
		margin.Mask = 0u;
	}

	private void InitCodeFolding()
	{
		textArea.SetFoldMarginColor(use: true, BpColors.Back_Folding_Color);
		textArea.SetFoldMarginHighlightColor(use: true, BpColors.Back_Folding_Color);
		textArea.FoldDisplayTextSetStyle(FoldDisplayText.Boxed);
		textArea.SetProperty("fold", "1");
		textArea.SetProperty("fold.compact", "1");
		textArea.Margins[2].Type = MarginType.Symbol;
		textArea.Margins[2].Mask = 4261412864u;
		textArea.Margins[2].Sensitive = true;
		textArea.Margins[2].Width = 20;
		for (int i = 25; i <= 31; i++)
		{
			textArea.Markers[i].SetForeColor(BpColors.Back_Folding_Color);
			textArea.Markers[i].SetBackColor(BpColors.Fore_Folding_Color);
		}
		textArea.Markers[30].Symbol = MarkerSymbol.BoxPlus;
		textArea.Markers[31].Symbol = MarkerSymbol.BoxMinus;
		textArea.Markers[25].Symbol = MarkerSymbol.BoxPlusConnected;
		textArea.Markers[27].Symbol = MarkerSymbol.TCorner;
		textArea.Markers[26].Symbol = MarkerSymbol.BoxMinusConnected;
		textArea.Markers[29].Symbol = MarkerSymbol.VLine;
		textArea.Markers[28].Symbol = MarkerSymbol.LCorner;
	}

	private void TextArea_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right)
		{
			lineStack.bActive = true;
			Menu.IsOpen = true;
		}
	}

	public void InitDragDropFile()
	{
		textArea.AllowDrop = true;
		textArea.DragEnter += delegate(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				e.Effect = DragDropEffects.Copy;
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
		};
		textArea.DragDrop += delegate(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				Array array = (Array)e.Data.GetData(DataFormats.FileDrop);
				if (array != null)
				{
					MainWindowVM.FileNew(array.GetValue(0).ToString(), start: false);
				}
			}
		};
	}

	public void Cut()
	{
		textArea.Cut();
	}

	public void Copy()
	{
		textArea.Copy();
	}

	public void Paste()
	{
		System.Windows.Input.Cursor overrideCursor = Mouse.OverrideCursor;
		Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
		textArea.Paste();
		Mouse.OverrideCursor = overrideCursor;
	}

	public void Delete()
	{
		textArea.DeleteRange(textArea.SelectionStart, textArea.SelectionEnd - textArea.SelectionStart);
	}

	public void Undo()
	{
		textArea.Undo();
	}

	public void Redo()
	{
		textArea.Redo();
	}

	public void SelectAll()
	{
		textArea.SelectAll();
	}

	public void SelectLine()
	{
		Line line = textArea.Lines[textArea.CurrentLine];
		textArea.SetSelection(line.Position, line.Position + line.Length);
		textArea.ScrollCaret();
	}

	private void GotoLineDialog()
	{
		if (MainWindow.GetContext.DataContext is MainWindowVM vm)
		{
			vm.GotoLineDialog(this);
		}
	}

	public bool GotoLine(int lineNumber)
	{
		if (textArea == null || textArea.Lines.Count == 0)
		{
			return false;
		}
		int count = textArea.Lines.Count;
		if (lineNumber < 1)
		{
			lineNumber = 1;
		}
		if (lineNumber > count)
		{
			lineNumber = count;
		}
		Line line = textArea.Lines[lineNumber - 1];
		textArea.SetEmptySelection(line.Position);
		textArea.ScrollCaret();
		textArea.Focus();
		UpdateCaretStatus();
		return true;
	}

	public void SelectLine(int iLine)
	{
		Line line = textArea.Lines[iLine];
		textArea.SetSelection(line.Position, line.Position + line.Length);
		textArea.ScrollCaret();
	}

	public void SetEmptySelection()
	{
		textArea.SetEmptySelection(0);
	}

	public void FoldAll()
	{
		foreach (Line line in textArea.Lines)
		{
			if (line.FoldLevelFlags == FoldLevelFlags.Header)
			{
				Lexer.FoldLine(line.Position);
			}
		}
	}

	public void FoldFunc()
	{
		foreach (Line line in textArea.Lines)
		{
			if (line.FoldLevelFlags == FoldLevelFlags.Header)
			{
				int index = textArea.LineFromPosition(line.Position);
				string text = textArea.Lines[index].Text.Trim().ToLower();
				if (text.IndexOf("function ") == 0 || text.IndexOf("sub ") == 0)
				{
					Lexer.FoldLine(line.Position);
				}
			}
		}
	}

	private void CommentFile()
	{
		Comment(bComment: true);
	}

	private void UnCommentFile()
	{
		Comment(bComment: false);
	}

	public void Comment(bool bComment)
	{
		int num = textArea.LineFromPosition(textArea.SelectionStart);
		int num2 = textArea.LineFromPosition(textArea.SelectionEnd);
		if (num2 < num)
		{
			int num3 = num;
			num = num2;
			num2 = num3;
		}
		if (num2 > num && textArea.SelectionEnd == textArea.Lines[num2 - 1].EndPosition)
		{
			num2--;
		}
		int position = textArea.Lines[num].Position;
		int endPosition = textArea.Lines[num2].EndPosition;
		string text = "";
		for (int i = num; i <= num2; i++)
		{
			string text2 = textArea.Lines[i].Text;
			int num4 = text2.TakeWhile((char c) => char.IsWhiteSpace(c)).Count();
			if (num4 < text2.Length)
			{
				if (bComment)
				{
					text2 = text2.Insert(num4, "'");
				}
				else if (!bComment && text2[num4] == '\'')
				{
					text2 = text2.Remove(num4, 1);
				}
			}
			text += text2;
		}
		textArea.SetTargetRange(position, endPosition);
		textArea.ReplaceTarget(text);
	}

	public void ClearSelection()
	{
		textArea.ClearSelections();
	}

	public void GoBackwards()
	{
		int backwards = lineStack.GetBackwards();
		if (backwards >= 0 && backwards < textArea.Lines.Count)
		{
			textArea.GotoPosition(textArea.Lines[backwards].Position);
			SelectLine();
		}
	}

	public void GoForwards()
	{
		int forwards = lineStack.GetForwards();
		if (forwards >= 0 && forwards < textArea.Lines.Count)
		{
			textArea.GotoPosition(textArea.Lines[forwards].Position);
			SelectLine();
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		lexer.Dispose();
		try
		{
			if (textArea != null)
			{
				textArea.Dispose();
			}
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}
}
