using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using Clever.CommonData;
using Clever.Model.Utils;
using Clever.Properties;
using Clever.View.Controls.Helps;
using Clever.ViewModel;
using Clever.ViewModel.PanelsVM;
using ScintillaNET;

namespace Clever.Model.Bplus;

public class BpLexer : IDisposable
{
	private TextEditor sbDocument;

	private Scintilla textArea;

	private int linesCount = 999;

	private int STYLE_UNKNOWN_NEW;

	private int STYLE_COMMENT_NEW = 1;

	private int STYLE_STRING_NEW = 2;

	private int STYLE_OPERATOR_NEW = 3;

	private int STYLE_KEYWORD_1_NEW = 4;

	private int STYLE_KEYWORD_2_NEW = 5;

	private int STYLE_KEYWORD_3_NEW = 6;

	private int STYLE_KEYWORD_4_NEW = 7;

	private int STYLE_OBJECT_NEW = 8;

	private int STYLE_METHOD_NEW = 9;

	private int STYLE_VARIABLE_NEW = 10;

	private int STYLE_SUBROUTINE_NEW = 11;

	private int STYLE_LABEL_NEW = 12;

	private int STYLE_LITERAL_NEW = 13;

	private int STYLE_NUMBER_NEW = 14;

	private int STYLE_MODULE_NEW = 15;

	private int STYLE_REGION_OPEN = 16;

	private int STYLE_REGION_CLOSE = 17;

	private HashSet<string> _keywords1;

	private HashSet<string> _keywords2;

	private HashSet<string> _keywords3;

	private HashSet<string> _keywords4;

	private HashSet<string> _bpObject;

	private Dictionary<int, int> _indent;

	private int LastLineCount;

	private string lastObject = "";

	private int AutoCMode;

	private string AutoCData = "";

	private string spaces = "";

	private Timer AutoCTimer;

	internal BpObjects bpObjects = new BpObjects();

	internal int toolTipPosition;

	private string keywords = "Sub|EndSub|For|To|Step|EndFor|If|Then|Else|ElseIf|EndIf|While|EndWhile|Goto|include|import|Or|And|folder|Function|EndFunction|in|out|number|string|break|continue";

	private Regex keyword1 = new Regex("^[\\W](IF|SUB|WHILE|FOR|FUNCTION)[\\W]");

	private Regex keyword2 = new Regex("^[\\W](ENDIF|ENDSUB|ENDWHILE|ENDFOR|ENDFUNCTION)[\\W]");

	private Regex keyword3 = new Regex("^[\\W](ELSE|ELSEIF)[\\W]");

	private Regex keyword4 = new Regex("^[\\W](#REGION)[\\W]");

	private Regex keyword5 = new Regex("^[\\W](#ENDREGION)[\\W]");

	private int pos;

	internal BpLexer(TextEditor sbDocument, Scintilla textArea)
	{
		_indent = new Dictionary<int, int>();
		this.sbDocument = sbDocument;
		this.textArea = textArea;
		SetMethods();
		InitSyntaxColoring();
		InitAutoComplete();
	}

	internal void EventsRemove()
	{
		if (textArea != null)
		{
			textArea.CharAdded -= OnCharAdded;
			textArea.StyleNeeded -= OnStyleNeeded;
			textArea.TextChanged -= OnTextChanged;
			textArea.DwellStart -= OnDwellStart;
			textArea.DwellEnd -= OnDwellEnd;
			textArea.AutoCSelection -= OnAutoCSelection;
			textArea.AutoCCompleted -= OnAutoCCompleted;
			textArea.UpdateUI -= OnUpdateUI;
			textArea.MouseDoubleClick -= TextArea_MouseDoubleClick;
			textArea.MarginClick -= TextArea_MarginClick;
			textArea.MouseClick -= TextArea_MouseClick;
		}
	}

	internal void EventsAdd()
	{
		textArea.CharAdded += OnCharAdded;
		textArea.StyleNeeded += OnStyleNeeded;
		textArea.TextChanged += OnTextChanged;
		textArea.MouseDwellTime = 100;
		textArea.DwellStart += OnDwellStart;
		textArea.DwellEnd += OnDwellEnd;
		textArea.AutoCSelection += OnAutoCSelection;
		textArea.AutoCCompleted += OnAutoCCompleted;
		textArea.UpdateUI += OnUpdateUI;
		textArea.MouseDoubleClick += TextArea_MouseDoubleClick;
		textArea.MarginClick += TextArea_MarginClick;
		textArea.MouseClick += TextArea_MouseClick;
		AutoCTimer = new Timer();
		AutoCTimer.Enabled = false;
		AutoCTimer.Interval = 100;
		AutoCTimer.Tick += AutoCTimerCallback;
	}

	private void TextArea_MouseClick(object sender, System.Windows.Forms.MouseEventArgs e)
	{
		HelperPanelVM.Get.OpenHelp();
	}

	private void TextArea_MarginClick(object sender, MarginClickEventArgs e)
	{
		int index = textArea.LineFromPosition(e.Position);
		string text = textArea.Lines[index].Text;
		int position = textArea.Lines[index].Position;
		int endPosition = textArea.Lines[index].EndPosition;
		if (text.Trim().ToLower().IndexOf("#region") == 0)
		{
			string text2 = " " + text.Trim().Replace("#region ", "").Replace("#", "") + " ";
			if (text2.Trim() == "")
			{
				text2 = " Region ";
			}
			if (textArea.Lines[index].Expanded)
			{
				textArea.StartStyling(position);
				textArea.SetStyling(endPosition - position, STYLE_REGION_CLOSE);
			}
			else
			{
				textArea.StartStyling(position);
				textArea.SetStyling(endPosition - position, STYLE_REGION_OPEN);
			}
			textArea.Lines[index].ToggleFoldShowText(text2);
		}
		else
		{
			textArea.Lines[index].ToggleFoldShowText("...");
		}
	}

	private void OnUpdateUI(object sender, UpdateUIEventArgs e)
	{
		pos = textArea.CurrentPosition;
		if ((e.Change & UpdateChange.Selection) > (UpdateChange)0 && MainWindowVM.highlightAll)
		{
			sbDocument.searchManager.HighLight(textArea.SelectedText);
		}
	}

	private void InitSyntaxColoring()
	{
		Color fore_Color = BpColors.Fore_Color;
		Color back_Color = BpColors.Back_Color;
		textArea.StyleResetDefault();
		// v1.2.0: editor font and size come from the settings (Setting.ini lines 75-76), "Consolas" 12 pt by default.
		string editorFont = Configurations.SafeEditorFont();
		int editorSize = Configurations.SafeEditorFontSize();
		textArea.Styles[32].Font = editorFont;
		textArea.Styles[32].Size = editorSize;
		textArea.Styles[32].BackColor = back_Color;
		textArea.Styles[32].ForeColor = fore_Color;
		textArea.Styles[33].Font = editorFont;
		textArea.Styles[33].Bold = false;
		textArea.Styles[33].Italic = false;
		textArea.Styles[33].Size = editorSize;
		textArea.Styles[38].Font = editorFont;
		textArea.Styles[38].Size = 8;
		textArea.CaretForeColor = fore_Color;
		textArea.TabWidth = 2;
		spaces = "";
		for (int i = 0; i < textArea.TabWidth; i++)
		{
			spaces += " ";
		}
		textArea.StyleClearAll();
		textArea.Styles[33].ForeColor = BpColors.Fore_Margin_Color;
		textArea.Styles[33].BackColor = BpColors.Back_Margin_Color;
		textArea.Styles[37].ForeColor = BpColors.Fore_Folding_Color;
		textArea.Styles[37].BackColor = BpColors.Back_Folding_Color;
		textArea.Styles[STYLE_UNKNOWN_NEW].ForeColor = BpColors.Fore_Color;
		textArea.Styles[STYLE_COMMENT_NEW].ForeColor = BpColors.Comment_Color;
		textArea.Styles[STYLE_STRING_NEW].ForeColor = BpColors.String_Color;
		textArea.Styles[STYLE_OPERATOR_NEW].ForeColor = BpColors.Operator_Color;
		textArea.Styles[STYLE_KEYWORD_1_NEW].ForeColor = BpColors.Keyword_1_Color;
		textArea.Styles[STYLE_KEYWORD_2_NEW].ForeColor = BpColors.Keyword_2_Color;
		textArea.Styles[STYLE_KEYWORD_3_NEW].ForeColor = BpColors.Keyword_3_Color;
		textArea.Styles[STYLE_KEYWORD_4_NEW].ForeColor = BpColors.Keyword_4_Color;
		textArea.Styles[STYLE_OBJECT_NEW].ForeColor = BpColors.Object_Color;
		textArea.Styles[STYLE_METHOD_NEW].ForeColor = BpColors.Method_Color;
		textArea.Styles[STYLE_SUBROUTINE_NEW].ForeColor = BpColors.Sub_Color;
		textArea.Styles[STYLE_LABEL_NEW].ForeColor = BpColors.Label_Color;
		textArea.Styles[STYLE_VARIABLE_NEW].ForeColor = BpColors.Var_Color;
		textArea.Styles[STYLE_LITERAL_NEW].ForeColor = BpColors.Literal_Color;
		textArea.Styles[STYLE_NUMBER_NEW].ForeColor = BpColors.Number_Color;
		textArea.Styles[STYLE_MODULE_NEW].ForeColor = BpColors.Module_Color;
		textArea.Styles[STYLE_REGION_OPEN].ForeColor = BpColors.Region_Open_Color;
		textArea.Styles[STYLE_REGION_CLOSE].ForeColor = BpColors.Region_Close_Color;
		textArea.Styles[STYLE_REGION_CLOSE].Visible = false;
		textArea.Styles[STYLE_COMMENT_NEW].Italic = true;
		textArea.Styles[STYLE_KEYWORD_1_NEW].Bold = true;
		textArea.Styles[STYLE_KEYWORD_2_NEW].Bold = true;
		textArea.Styles[STYLE_KEYWORD_3_NEW].Bold = true;
		textArea.Styles[STYLE_KEYWORD_4_NEW].Bold = true;
		textArea.Styles[STYLE_SUBROUTINE_NEW].Bold = true;
		textArea.Styles[STYLE_LABEL_NEW].Bold = true;
		textArea.Styles[STYLE_OBJECT_NEW].Bold = true;
		textArea.Styles[STYLE_METHOD_NEW].Bold = true;
		textArea.Styles[STYLE_MODULE_NEW].Bold = true;
		_keywords1 = new HashSet<string> { "SUB", "ENDSUB", "FUNCTION", "ENDFUNCTION", "GOTO", "IN", "OUT" };
		_keywords2 = new HashSet<string> { "NUMBER", "STRING", "NUMBER[]", "STRING[]", "BREAK", "CONTINUE" };
		_keywords3 = new HashSet<string> { "FOLDER", "INCLUDE", "IMPORT", "PRIVATE" };
		_keywords4 = new HashSet<string>
		{
			"IF", "THEN", "ELSE", "ELSEIF", "ENDIF", "FOR", "TO", "STEP", "ENDFOR", "OR",
			"AND", "WHILE", "ENDWHILE"
		};
		textArea.Lexer = Lexer.Container;
		textArea.DirectMessage(2205, new IntPtr(ColorTranslator.ToWin32(BpColors.Back_Calltip_Color)), IntPtr.Zero);
		textArea.DirectMessage(2206, new IntPtr(ColorTranslator.ToWin32(BpColors.Fore_Calltip_Color)), IntPtr.Zero);
		textArea.Styles[38].BackColor = BpColors.Back_Calltip_Color;
		textArea.Styles[38].ForeColor = BpColors.Fore_Calltip_Color;
		textArea.CallTipSetForeHlt(BpColors.Fore_Calltip_Color);
	}

	internal void ReapplyColors()
	{
		textArea.Lexer = Lexer.Null;
		InitSyntaxColoring();
		textArea.Lexer = Lexer.Container;
	}

	private void InitAutoComplete()
	{
		textArea.AutoCIgnoreCase = true;
		textArea.AutoCMaxHeight = 10;
		textArea.AutoCMaxWidth = 0;
		textArea.AutoCOrder = Order.Presorted;
		textArea.AutoCAutoHide = true;
		textArea.AutoCCancelAtStart = true;
		textArea.AutoCChooseSingle = false;
		textArea.AutoCDropRestOfWord = false;
		textArea.RegisterRgbaImage(0, new Bitmap(Resources.IntellisenseKeyword));
		textArea.RegisterRgbaImage(1, new Bitmap(Resources.IntellisenseObject));
		textArea.RegisterRgbaImage(2, new Bitmap(Resources.IntellisenseMethod));
		textArea.RegisterRgbaImage(3, new Bitmap(Resources.IntellisenseProperty));
		textArea.RegisterRgbaImage(4, new Bitmap(Resources.IntellisenseEvent));
		textArea.RegisterRgbaImage(5, new Bitmap(Resources.IntellisenseVariable));
		textArea.RegisterRgbaImage(6, new Bitmap(Resources.IntellisenseSubroutine));
		textArea.RegisterRgbaImage(7, new Bitmap(Resources.IntellisenseLabel));
		textArea.RegisterRgbaImage(8, new Bitmap(Resources.IntellisenseObject_yellow));
	}

	private void OnCharAdded(object sender, CharAddedEventArgs e)
	{
		if (AutoCMode == 0)
		{
			HelperPanelVM.Get.OpenHelp();
		}
		if (e.Char == 10)
		{
			int foldLevel = textArea.Lines[0].FoldLevel;
			int currentLine = textArea.CurrentLine;
			int num = _indent[currentLine] - foldLevel;
			int num2 = _indent[currentLine - 1] - foldLevel;
			string text = "";
			for (int i = 0; i < num; i++)
			{
				text += spaces;
			}
			textArea.AddText(text);
			text = "";
			for (int j = 0; j < num2; j++)
			{
				text += spaces;
			}
			int position = textArea.Lines[currentLine - 1].Position;
			string text2 = textArea.Lines[currentLine - 1].Text;
			int k;
			for (k = 0; k < text2.Length && char.IsWhiteSpace(text2[k]) && text2[k] != '\r' && text2[k] != '\n'; k++)
			{
			}
			textArea.SetTargetRange(position, position + k);
			textArea.ReplaceTarget(text);
		}
		else if (e.Char == 40)
		{
			textArea.AddText(")");
			textArea.GotoPosition(textArea.CurrentPosition - 1);
		}
		else if (e.Char == 91)
		{
			textArea.AddText("]");
			textArea.GotoPosition(textArea.CurrentPosition - 1);
		}
		else if (e.Char == 34)
		{
			textArea.AddText("\"");
			textArea.GotoPosition(textArea.CurrentPosition - 1);
		}
		int currentPosition = textArea.CurrentPosition;
		Line line = textArea.Lines[textArea.LineFromPosition(currentPosition)];
		string text3 = line.Text;
		bool flag = false;
		bool flag2 = false;
		if (!string.IsNullOrEmpty(text3))
		{
			text3 = text3.Substring(0, currentPosition - line.Position);
			string text4 = text3;
			for (int l = 0; l < text4.Length; l++)
			{
				switch (text4[l])
				{
				case '\'':
					break;
				case '"':
					flag2 = !flag2;
					continue;
				default:
					continue;
				}
				flag = true;
				break;
			}
		}
		if (flag2 || flag)
		{
			return;
		}
		int num3 = textArea.WordStartPosition(currentPosition, onlyWordCharacters: true);
		string wordFromPosition = textArea.GetWordFromPosition(num3);
		int num4 = currentPosition - num3;
		textArea.AutoCSetFillUps("");
		textArea.AutoCStops("");
		if (num3 > 1 && textArea.GetCharAt(num3 - 1) == 46)
		{
			textArea.AutoCSetFillUps("(");
			textArea.AutoCStops(" ");
			currentPosition = num3 - 2;
			num3 = textArea.WordStartPosition(currentPosition, onlyWordCharacters: true);
			lastObject = textArea.GetWordFromPosition(num3);
			if (_bpObject.Contains(lastObject.ToLower()))
			{
				AutoCData = bpObjects.GetMembers(lastObject, wordFromPosition).Trim();
			}
			else
			{
				AutoCData = bpObjects.GetModuleMembers(lastObject, wordFromPosition, sbDocument.ProgramName).Trim();
			}
			textArea.AutoCShow(num4, AutoCData);
			AutoCMode = 2;
			AutoCTimer.Enabled = true;
		}
		else if (num4 > 0)
		{
			BpObjects.UpdateWork = true;
			int displayIndex = textArea.Lines[textArea.CurrentLine].DisplayIndex;
			string programName = sbDocument.ProgramName;
			string variables = bpObjects.GetVariables(wordFromPosition, displayIndex, programName);
			string labels = bpObjects.GetLabels(wordFromPosition, displayIndex, programName);
			string moduleObjects = bpObjects.GetModuleObjects(wordFromPosition, programName);
			string subroutines = bpObjects.GetSubroutines(wordFromPosition, programName);
			BpObjects.UpdateWork = false;
			textArea.AutoCSetFillUps(".");
			textArea.AutoCStops(" ");
			AutoCData = (bpObjects.GetKeywords(wordFromPosition) + bpObjects.GetObjects(wordFromPosition) + moduleObjects + subroutines + variables + labels).Trim();
			textArea.AutoCShow(num4, AutoCData);
			lastObject = "";
			AutoCMode = 1;
			AutoCTimer.Enabled = true;
		}
	}

	private void OnStyleNeeded(object sender, StyleNeededEventArgs e)
	{
		int endStyled = textArea.GetEndStyled();
		int position = e.Position;
		SetStyle(endStyled, position, textArea);
	}

	internal void OnTextChanged(object sender, EventArgs e)
	{
		TextEditorEvents.Editor_Change(sender, new RoutedEventArgs());
		if (textArea.Lines.Count != LastLineCount)
		{
			SetFolding();
		}
		int count = textArea.Lines.Count;
		if (count > 1000 && count > linesCount)
		{
			textArea.Margins[1].Width = textArea.TextWidth(33, new string('9', count.ToString().Length + 1)) + 2;
			linesCount = count;
		}
	}

	public void Format()
	{
		System.Windows.Input.Cursor overrideCursor = Mouse.OverrideCursor;
		Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
		for (int i = 0; i < textArea.Lines.Count; i++)
		{
			string text = textArea.Lines[i].Text.TrimEnd();
			if (i < textArea.Lines.Count - 1)
			{
				text += "\r\n";
			}
			if (text != textArea.Lines[i].Text)
			{
				textArea.SetTargetRange(textArea.Lines[i].Position, textArea.Lines[i].EndPosition);
				textArea.ReplaceTarget(text);
			}
		}
		for (int num = textArea.Lines.Count - 1; num > 0; num--)
		{
			if (string.IsNullOrWhiteSpace(textArea.Lines[num].Text) && string.IsNullOrWhiteSpace(textArea.Lines[num - 1].Text))
			{
				textArea.SetTargetRange(textArea.Lines[num - 1].Position, textArea.Lines[num - 1].EndPosition);
				textArea.ReplaceTarget("");
			}
		}
		int foldLevel = textArea.Lines[0].FoldLevel;
		int num2 = foldLevel;
		int num3 = 0;
		_indent.Clear();
		for (int j = 0; j < textArea.Lines.Count; j++)
		{
			textArea.Lines[j].FoldLevel = num2;
			textArea.Lines[j].FoldLevelFlags = (FoldLevelFlags)0;
			if (num3 > 0)
			{
				_indent.Add(j, num2 - num3);
			}
			else
			{
				_indent.Add(j, num2);
			}
			string text2 = textArea.Lines[j].Text.Trim().ToUpper();
			if (keyword1.Match((" " + text2 + " ").ToUpper()).Value.Length > 0)
			{
				num2++;
				textArea.Lines[j].FoldLevelFlags = FoldLevelFlags.Header;
			}
			else if (keyword2.Match((" " + text2 + " ").ToUpper()).Value.Length > 0)
			{
				num2--;
				if (num2 < foldLevel)
				{
					num2 = foldLevel;
				}
				textArea.Lines[j].FoldLevel = num2;
				textArea.Lines[j].FoldLevelFlags = FoldLevelFlags.White;
				if (num3 > 0)
				{
					_indent[j] = num2 - num3;
				}
				else
				{
					_indent[j] = num2;
				}
			}
			else if (keyword3.Match((" " + text2 + " ").ToUpper()).Value.Length > 0)
			{
				textArea.Lines[j].FoldLevel--;
				textArea.Lines[j].FoldLevelFlags = FoldLevelFlags.White;
				if (num3 > 0)
				{
					_indent[j] = textArea.Lines[j].FoldLevel - num3;
				}
				else
				{
					_indent[j] = textArea.Lines[j].FoldLevel;
				}
			}
			else if (keyword4.Match((" " + text2 + " ").ToUpper()).Value.Length > 0)
			{
				num2++;
				textArea.Lines[j].FoldLevelFlags = FoldLevelFlags.Header;
				num3++;
			}
			else if (keyword5.Match((" " + text2 + " ").ToUpper()).Value.Length > 0)
			{
				num2--;
				if (num2 < foldLevel)
				{
					num2 = foldLevel;
				}
				textArea.Lines[j].FoldLevel = num2;
				textArea.Lines[j].FoldLevelFlags = FoldLevelFlags.White;
				num3--;
				if (num3 > 0)
				{
					_indent[j] = num2 - num3;
				}
				else
				{
					_indent[j] = num2;
				}
			}
			int num4 = _indent[j] - foldLevel;
			string text3 = "";
			for (int k = 0; k < num4; k++)
			{
				text3 += spaces;
			}
			int position = textArea.Lines[j].Position;
			string text4 = textArea.Lines[j].Text;
			int l;
			for (l = 0; l < text4.Length && char.IsWhiteSpace(text4[l]) && text4[l] != '\r' && text4[l] != '\n'; l++)
			{
			}
			textArea.SetTargetRange(position, position + l);
			textArea.ReplaceTarget(text3);
		}
		string[] array = keywords.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text5 in array)
		{
			int num5 = 0;
			Match match = Regex.Match(" " + textArea.Text.Substring(num5).ToUpper() + " ", "[\\W](" + text5.ToUpper() + ")[\\W]");
			while (match.Success)
			{
				int num6 = Math.Max(0, num5 + match.Index);
				int num7 = match.Length - 2;
				int styleAt = sbDocument.TextArea.GetStyleAt(num6);
				if (styleAt == STYLE_KEYWORD_1_NEW || styleAt == STYLE_KEYWORD_2_NEW || styleAt == STYLE_KEYWORD_3_NEW || styleAt == STYLE_KEYWORD_4_NEW)
				{
					sbDocument.TextArea.SetTargetRange(num6, num6 + num7);
					sbDocument.TextArea.ReplaceTarget(text5);
				}
				num5 += match.Index + num7;
				if (num5 >= textArea.Text.Length)
				{
					break;
				}
				match = Regex.Match(" " + textArea.Text.Substring(num5).ToUpper() + " ", "[\\W](" + text5.ToUpper() + ")[\\W]");
			}
		}
		Mouse.OverrideCursor = overrideCursor;
	}

	private void OnDwellStart(object sender, DwellEventArgs e)
	{
		int position = e.Position;
		if (position < 0)
		{
			return;
		}
		if (AutoCMode == 0)
		{
			HelperPanelVM.Get.OpenHelp();
		}
		int num = textArea.WordStartPosition(position, onlyWordCharacters: true);
		string wordFromPosition = textArea.GetWordFromPosition(num);
		string text = "";
		string text2 = textArea.Lines[textArea.LineFromPosition(position)].Text;
		if (textArea.GetCharAt(num - 1) == 46)
		{
			text = textArea.GetWordFromPosition(textArea.WordStartPosition(num - 2, onlyWordCharacters: true));
		}
		if (position > num)
		{
			lastObject = textArea.GetWordFromPosition(num);
		}
		if ((wordFromPosition != "" && bpObjects.GetObjects(wordFromPosition) != "") || (text != "" && wordFromPosition != "" && bpObjects.GetMembers(text, wordFromPosition) != "") || (wordFromPosition != "" && bpObjects.GetKeywords(wordFromPosition) != "") || !(wordFromPosition != ""))
		{
			return;
		}
		string text3 = "";
		BpObjects.UpdateWork = true;
		if (text == "")
		{
			text3 = bpObjects.GetModuleSymmary(wordFromPosition);
			if (text3 == "")
			{
				text3 = bpObjects.GetSubSymmary(wordFromPosition, sbDocument.ProgramName, text2, parseLine: true);
				if (text3 == "")
				{
					text3 = bpObjects.GetVarSummary(wordFromPosition, sbDocument.ProgramName);
				}
			}
		}
		else
		{
			text3 = bpObjects.GetSubSymmary(wordFromPosition, text + ".bpm", text2, parseLine: true);
			if (text3 == "")
			{
				text3 = bpObjects.GetVarSummary(wordFromPosition, text + ".bpm");
			}
		}
		BpObjects.UpdateWork = false;
		if (text3 != "")
		{
			if (e.Position >= 0)
			{
				sbDocument.TextArea.CallTipShow(e.Position, CallTipFormat(text3));
				sbDocument.TextArea.CallTipSetHlt(0, text3.Length);
			}
			else
			{
				HelpToolTipModel.Summary = text3;
				HelperPanelVM.Get.OpenToolTip();
			}
		}
	}

	private void TextArea_MouseDoubleClick(object sender, System.Windows.Forms.MouseEventArgs e)
	{
		HelperPanelVM.Get.OpenHelp();
		int selectionStart = textArea.SelectionStart;
		if (selectionStart >= 0)
		{
			int num = textArea.WordStartPosition(selectionStart, onlyWordCharacters: true);
			string wordFromPosition = textArea.GetWordFromPosition(num);
			string text = "";
			if (textArea.GetCharAt(num - 1) == 46)
			{
				text = textArea.GetWordFromPosition(textArea.WordStartPosition(num - 2, onlyWordCharacters: true));
			}
			if (text == "")
			{
				ViewTreeInfo(wordFromPosition, "");
			}
			else
			{
				ViewTreeInfo(text, wordFromPosition);
			}
		}
	}

	private void showObjectData(string currentWord, bool showViewInfo, int Position = -1)
	{
		int num = 0;
		foreach (Member keyword in BpObjects.keywords)
		{
			if (keyword.name.ToUpper() == currentWord.ToUpper())
			{
				num = 1;
				if (showViewInfo)
				{
					ViewTreeInfo(keyword.name, "");
				}
				if (Position >= 0)
				{
					sbDocument.TextArea.CallTipShow(Position, CallTipFormat(keyword.summary));
					sbDocument.TextArea.CallTipSetHlt(0, keyword.summary.Length);
				}
				else
				{
					HelpToolTipModel.Summary = keyword.name + "\n" + keyword.summary;
					HelperPanelVM.Get.OpenToolTip();
				}
				break;
			}
		}
		if (num == 0)
		{
			foreach (BPObject @object in BpObjects.objects)
			{
				if (@object.name.ToUpper() == currentWord.ToUpper())
				{
					num = 1;
					if (showViewInfo)
					{
						ViewTreeInfo(@object.name, "");
					}
					if (Position >= 0)
					{
						sbDocument.TextArea.CallTipShow(Position, CallTipFormat(@object.summary));
						sbDocument.TextArea.CallTipSetHlt(0, @object.summary.Length);
					}
					else
					{
						HelpToolTipModel.Summary = @object.name + "\n" + @object.summary;
						HelperPanelVM.Get.OpenToolTip();
					}
					break;
				}
			}
		}
		if (num == 0 && currentWord != "")
		{
			int currentPosition = textArea.CurrentPosition;
			string text = textArea.Lines[textArea.LineFromPosition(currentPosition)].Text;
			string text2 = "";
			text2 = bpObjects.GetModuleSymmary(currentWord);
			if (text2 == "")
			{
				text2 = bpObjects.GetSubSymmary(currentWord, sbDocument.ProgramName, text, parseLine: true);
			}
			if (text2 != "")
			{
				num = 1;
				if (Position >= 0)
				{
					sbDocument.TextArea.CallTipShow(Position, CallTipFormat(text2));
					sbDocument.TextArea.CallTipSetHlt(0, text2.Length);
				}
				else
				{
					HelpToolTipModel.Summary = text2;
					HelperPanelVM.Get.OpenToolTip();
				}
			}
		}
		if (num == 0)
		{
			HelperPanelVM.Get.OpenHelp();
		}
	}

	private void showMethodData(string lastWord, string currentWord, bool showViewInfo, bool parseLine, int Position = -1)
	{
		int num = 0;
		foreach (BPObject @object in BpObjects.objects)
		{
			if (!(@object.name.ToUpper() == lastWord.ToUpper()))
			{
				continue;
			}
			foreach (Member member in @object.members)
			{
				if (!(member.name.ToUpper() == currentWord.ToUpper()))
				{
					continue;
				}
				num = 1;
				if (showViewInfo)
				{
					ViewTreeInfo(@object.name, member.name);
				}
				string text = "";
				switch (member.type)
				{
				case MemberTypes.Custom:
					text = member.name;
					break;
				case MemberTypes.Method:
					text = member.name;
					if (member.arguments.Count > 0)
					{
						text += "(";
						for (int i = 0; i < member.arguments.Count; i++)
						{
							text += member.arguments.Keys.ElementAt(i);
							if (i < member.arguments.Count - 1)
							{
								text += ",";
							}
						}
						text += ")";
					}
					else
					{
						text += "()";
					}
					break;
				case MemberTypes.Property:
					text = member.name;
					break;
				case MemberTypes.Event:
					text = member.name;
					break;
				}
				if (Position >= 0)
				{
					sbDocument.TextArea.CallTipShow(Position, text + "\n" + CallTipFormat(member.summary));
					sbDocument.TextArea.CallTipSetHlt(0, text.Length);
				}
				else
				{
					HelpToolTipModel.Summary = text + "\n" + member.summary;
					HelperPanelVM.Get.OpenToolTip();
				}
				break;
			}
			break;
		}
		if (num == 0 && currentWord != "")
		{
			int currentPosition = textArea.CurrentPosition;
			string text2 = textArea.Lines[textArea.LineFromPosition(currentPosition)].Text;
			string text3 = "";
			if (lastWord == "")
			{
				text3 = bpObjects.GetModuleSymmary(currentWord);
				if (text3 == "")
				{
					text3 = bpObjects.GetSubSymmary(currentWord, sbDocument.ProgramName, text2, parseLine);
				}
			}
			else
			{
				text3 = bpObjects.GetSubSymmary(currentWord, lastWord + ".bpm", text2, parseLine);
				if (text3 == "")
				{
					text3 = bpObjects.GetVarSummary(currentWord, lastWord + ".bpm");
				}
			}
			if (text3 != "")
			{
				num = 1;
				HelpToolTipModel.Summary = text3;
				HelperPanelVM.Get.OpenToolTip();
			}
		}
		if (num == 0)
		{
			HelperPanelVM.Get.OpenHelp();
		}
	}

	private string CallTipFormat(string text)
	{
		if (text.Contains('\n'))
		{
			return text;
		}
		string text2 = "";
		string[] array = text.Split(new char[1] { ' ' }, StringSplitOptions.None);
		string text3 = "";
		string[] array2 = array;
		foreach (string text4 in array2)
		{
			text3 = text3 + text4 + " ";
			if (text3.Length > 50)
			{
				text2 = text2 + text3 + "\n";
				text3 = "";
			}
		}
		text2 += text3;
		return text2.Trim();
	}

	private void OnDwellEnd(object sender, DwellEventArgs e)
	{
		textArea.CallTipCancel();
	}

	private void AutoCTimerCallback(object sender, EventArgs e)
	{
		try
		{
			if (AutoCMode == 0)
			{
				HelperPanelVM.Get.OpenHelp();
				return;
			}
			int autoCCurrent = textArea.AutoCCurrent;
			if (autoCCurrent >= 0)
			{
				string text = AutoCData.Split(' ')[autoCCurrent];
				text = text.Substring(0, text.IndexOf('?'));
				if (AutoCMode == 1)
				{
					showObjectData(text, showViewInfo: false);
				}
				else if (AutoCMode == 2)
				{
					showMethodData(lastObject, text, showViewInfo: false, parseLine: false);
				}
			}
		}
		catch
		{
		}
	}

	private void OnAutoCSelection(object sender, AutoCSelectionEventArgs e)
	{
		AutoCTimer.Enabled = false;
		AutoCMode = 0;
		HelperPanelVM.Get.OpenHelp();
	}

	private void OnAutoCCompleted(object sender, AutoCSelectionEventArgs e)
	{
		AutoCTimer.Enabled = false;
		AutoCMode = 0;
		HelperPanelVM.Get.OpenHelp();
	}

	private static Color IntToColor(int rgb)
	{
		return Color.FromArgb(255, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && AutoCTimer != null)
		{
			try
			{
				AutoCTimer.Dispose();
			}
			catch (Exception ex)
			{
				Clever.CommonData.Status.Clear();
				Clever.CommonData.Status.Add(ex.Message);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void ViewTreeInfo(string nameO, string nameM)
	{
		System.Windows.Controls.TreeView getHelpTree = Clever.View.Controls.Helps.Help.GetHelpTree;
		if ("Sub|EndSub|For|To|Step|EndFor|If|Then|Else|ElseIf|EndIf|While|EndWhile|Goto|include|import|And|Or|folder|function|endfunction|in|out|number|string|private|break|continue".ToUpper().IndexOf(nameO.ToUpper()) != -1 && nameM == "")
		{
			nameM = nameO;
			nameO = "Keywords";
		}
		foreach (TreeViewItem item in (IEnumerable)getHelpTree.Items)
		{
			if (item.Name.ToUpper() == nameO.ToUpper())
			{
				item.IsExpanded = true;
				double num = MainWindowVM.HeightHelpPanel - 100.0;
				if (num < 0.0)
				{
					num = 0.0;
				}
				item.BringIntoView(new Rect(new System.Windows.Size
				{
					Width = MainWindowVM.WidthHelpPanel,
					Height = num
				}));
				if (!(nameM != ""))
				{
					continue;
				}
				foreach (object item2 in (IEnumerable)item.Items)
				{
					if (item2.GetType() == item.GetType())
					{
						TreeViewItem treeViewItem2 = item2 as TreeViewItem;
						if (treeViewItem2.Name.ToUpper() == nameM.Replace("_", "robomaks").ToUpper())
						{
							treeViewItem2.IsExpanded = true;
							treeViewItem2.BringIntoView(new Rect(treeViewItem2.DesiredSize));
						}
						else
						{
							treeViewItem2.IsExpanded = false;
						}
					}
				}
			}
			else
			{
				item.IsExpanded = false;
			}
		}
	}

	internal void SetFolding()
	{
		int currentPosition = textArea.CurrentPosition;
		int num = 0;
		_indent.Clear();
		int foldLevel = textArea.Lines[0].FoldLevel;
		int num2 = foldLevel;
		for (int i = 0; i < textArea.Lines.Count; i++)
		{
			textArea.Lines[i].FoldLevel = num2;
			textArea.Lines[i].FoldLevelFlags = (FoldLevelFlags)0;
			string text = textArea.Lines[i].Text.Trim().ToUpper();
			if (num > 0)
			{
				_indent.Add(i, num2 - num);
			}
			else
			{
				_indent.Add(i, num2);
			}
			if (keyword1.Match(("\n" + text + "\n").ToUpper()).Value.Length > 0)
			{
				num2++;
				textArea.Lines[i].FoldLevelFlags = FoldLevelFlags.Header;
			}
			else if (keyword2.Match(("\n" + text + "\n").ToUpper()).Value.Length > 0)
			{
				num2--;
				if (num2 < foldLevel)
				{
					num2 = foldLevel;
				}
				textArea.Lines[i].FoldLevel = num2;
				textArea.Lines[i].FoldLevelFlags = FoldLevelFlags.White;
				if (num > 0)
				{
					_indent[i] = num2 - num;
				}
				else
				{
					_indent[i] = num2;
				}
			}
			else if (keyword3.Match(("\n" + text + "\n").ToUpper()).Value.Length > 0)
			{
				textArea.Lines[i].FoldLevel--;
				textArea.Lines[i].FoldLevelFlags = FoldLevelFlags.White;
				if (num > 0)
				{
					_indent[i] = textArea.Lines[i].FoldLevel - num;
				}
				else
				{
					_indent[i] = textArea.Lines[i].FoldLevel;
				}
			}
			else if (keyword4.Match(("\n" + text + "\n").ToUpper()).Value.Length > 0)
			{
				num2++;
				textArea.Lines[i].FoldLevelFlags = FoldLevelFlags.Header;
				num++;
			}
			else if (keyword5.Match(("\n" + text + "\n").ToUpper()).Value.Length > 0)
			{
				num2--;
				if (num2 < foldLevel)
				{
					num2 = foldLevel;
				}
				textArea.Lines[i].FoldLevel = num2;
				textArea.Lines[i].FoldLevelFlags = FoldLevelFlags.White;
				num--;
				if (num > 0)
				{
					_indent[i] = num2 - num;
				}
				else
				{
					_indent[i] = num2;
				}
			}
		}
		textArea.CurrentPosition = currentPosition;
		LastLineCount = textArea.Lines.Count;
	}

	private void SetMethods()
	{
		_bpObject = new HashSet<string>();
		_bpObject.Add("assert");
		_bpObject.Add("buttons");
		_bpObject.Add("byte");
		_bpObject.Add("ev3");
		_bpObject.Add("ev3file");
		_bpObject.Add("lcd");
		_bpObject.Add("mailbox");
		_bpObject.Add("math");
		_bpObject.Add("motor");
		_bpObject.Add("motora");
		_bpObject.Add("motorab");
		_bpObject.Add("motorac");
		_bpObject.Add("motorad");
		_bpObject.Add("motorb");
		_bpObject.Add("motorbc");
		_bpObject.Add("motorbd");
		_bpObject.Add("motorc");
		_bpObject.Add("motorcd");
		_bpObject.Add("motord");
		_bpObject.Add("program");
		_bpObject.Add("row");
		_bpObject.Add("sensor");
		_bpObject.Add("sensor1");
		_bpObject.Add("sensor2");
		_bpObject.Add("sensor3");
		_bpObject.Add("sensor4");
		_bpObject.Add("speaker");
		_bpObject.Add("text");
		_bpObject.Add("thread");
		_bpObject.Add("time");
		_bpObject.Add("vector");
	}

	internal void SetSnippets()
	{
		textArea.AutoCCancel();
		int currentLine = textArea.CurrentLine;
		string text = textArea.Lines[currentLine].Text.TrimEnd().Replace("\r", "").Replace("\n", "")
			.Replace("\r\n", "")
			.Replace("\n\r", "");
		string text2 = text.Trim().ToLower();
		int foldLevel = textArea.Lines[0].FoldLevel;
		int num = textArea.Lines[currentLine].FoldLevel - foldLevel;
		int count = textArea.Lines.Count;
		string text3 = "";
		for (int i = 0; i < num; i++)
		{
			text3 += spaces;
		}
		string text4 = text3 + spaces;
		string text5 = text3;
		if (text2.IndexOf("function") == 0)
		{
			textArea.SetTargetRange(textArea.Lines[currentLine].Position, textArea.Lines[currentLine].EndPosition);
			textArea.ReplaceTarget(text + "\r\n");
			int endPosition = textArea.Lines[currentLine].EndPosition;
			textArea.GotoPosition(endPosition);
			if (currentLine < count - 1)
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndFunction\r\n");
			}
			else
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndFunction");
			}
			textArea.GotoPosition(endPosition + text4.Length);
		}
		else if (text2.IndexOf("sub") == 0)
		{
			textArea.SetTargetRange(textArea.Lines[currentLine].Position, textArea.Lines[currentLine].EndPosition);
			textArea.ReplaceTarget(text + "\r\n");
			int endPosition2 = textArea.Lines[currentLine].EndPosition;
			textArea.GotoPosition(endPosition2);
			if (currentLine < count - 1)
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndSub\r\n");
			}
			else
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndSub");
			}
			textArea.GotoPosition(endPosition2 + text4.Length);
		}
		else if (text2.IndexOf("if") == 0)
		{
			textArea.SetTargetRange(textArea.Lines[currentLine].Position, textArea.Lines[currentLine].EndPosition);
			textArea.ReplaceTarget(text + "\r\n");
			int endPosition3 = textArea.Lines[currentLine].EndPosition;
			textArea.GotoPosition(endPosition3);
			if (currentLine < count - 1)
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndIf\r\n");
			}
			else
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndIf");
			}
			textArea.GotoPosition(endPosition3 + text4.Length);
		}
		else if (text2.IndexOf("for") == 0)
		{
			textArea.SetTargetRange(textArea.Lines[currentLine].Position, textArea.Lines[currentLine].EndPosition);
			textArea.ReplaceTarget(text + "\r\n");
			int endPosition4 = textArea.Lines[currentLine].EndPosition;
			textArea.GotoPosition(endPosition4);
			if (currentLine < count - 1)
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndFor\r\n");
			}
			else
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndFor");
			}
			textArea.GotoPosition(endPosition4 + text4.Length);
		}
		else if (text2.IndexOf("while") == 0)
		{
			textArea.SetTargetRange(textArea.Lines[currentLine].Position, textArea.Lines[currentLine].EndPosition);
			textArea.ReplaceTarget(text + "\r\n");
			int endPosition5 = textArea.Lines[currentLine].EndPosition;
			textArea.GotoPosition(endPosition5);
			if (currentLine < count - 1)
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndWhile\r\n");
			}
			else
			{
				textArea.AddText(text4 + "\r\n" + text5 + "EndWhile");
			}
			textArea.GotoPosition(endPosition5 + text4.Length);
		}
		else if (text2.IndexOf("#region") == 0)
		{
			textArea.SetTargetRange(textArea.Lines[currentLine].Position, textArea.Lines[currentLine].EndPosition);
			textArea.ReplaceTarget(text + "\r\n");
			int endPosition6 = textArea.Lines[currentLine].EndPosition;
			textArea.GotoPosition(endPosition6);
			if (currentLine < count - 1)
			{
				textArea.AddText(text3 + "\r\n" + text3 + "#endregion\r\n");
			}
			else
			{
				textArea.AddText(text3 + "\r\n" + text3 + "#endregion");
			}
			textArea.GotoPosition(endPosition6 + text3.Length);
		}
	}

	internal void FoldLine(int position)
	{
		int index = textArea.LineFromPosition(position);
		string text = textArea.Lines[index].Text;
		int position2 = textArea.Lines[index].Position;
		int endPosition = textArea.Lines[index].EndPosition;
		if (text.Trim().ToLower().IndexOf("#region") == 0)
		{
			string text2 = " " + text.Trim().Replace("#region ", "").Replace("#", "") + " ";
			if (text2.Trim() == "")
			{
				text2 = " Region ";
			}
			if (textArea.Lines[index].Expanded)
			{
				textArea.StartStyling(position2);
				textArea.SetStyling(endPosition - position2, STYLE_REGION_CLOSE);
			}
			else
			{
				textArea.StartStyling(position2);
				textArea.SetStyling(endPosition - position2, STYLE_REGION_OPEN);
			}
			textArea.Lines[index].ToggleFoldShowText(text2);
		}
		else
		{
			textArea.Lines[index].ToggleFoldShowText("...");
		}
	}

	private void SetStyle(int startStyling, int endStyling, Scintilla textEditor)
	{
		int num = textEditor.LineFromPosition(startStyling);
		int num2 = textEditor.LineFromPosition(endStyling);
		for (int i = num; i <= num2; i++)
		{
			int style = STYLE_UNKNOWN_NEW;
			string text = textEditor.Lines[i].Text + " ";
			string text2 = "";
			int num3 = textEditor.Lines[i].Position;
			int position = textEditor.Lines[i].Position;
			int endPosition = textEditor.Lines[i].EndPosition;
			textEditor.StartStyling(num3);
			textEditor.SetStyling(endPosition - num3, style);
			textEditor.StartStyling(num3);
			Regex regex = new Regex("[0-9]");
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			try
			{
				if (text == null || text.Trim().Length == 0)
				{
					continue;
				}
				for (int j = 0; j < text.Length; j++)
				{
					char c = text[j];
					if (char.IsLetterOrDigit(c) || c == '.' || c == '_')
					{
						if (j > 0 && text[j - 1] == ' ' && !flag2 && !flag && !flag3)
						{
							text2 = "";
						}
						text2 += c;
						if (!flag && !flag2 && !flag3)
						{
							MatchCollection matchCollection = regex.Matches(text2);
							if (text2.Length == 1)
							{
								num3 = position + j;
							}
							if (matchCollection.Count == text2.Length)
							{
								style = STYLE_LITERAL_NEW;
							}
							else if (_keywords1.Contains(text2.ToUpper()))
							{
								style = STYLE_KEYWORD_1_NEW;
							}
							else if (_keywords2.Contains(text2.ToUpper()))
							{
								style = STYLE_KEYWORD_2_NEW;
							}
							else if (_keywords3.Contains(text2.ToUpper()))
							{
								style = STYLE_KEYWORD_3_NEW;
							}
							else if (_keywords4.Contains(text2.ToUpper()))
							{
								style = STYLE_KEYWORD_4_NEW;
							}
							else if (text.Trim().ToLower().IndexOf("goto ") == 0 && text.Length > 5)
							{
								style = STYLE_LABEL_NEW;
							}
							else if (text.Trim().ToLower().IndexOf("sub ") == 0 && text.Length > 4)
							{
								style = STYLE_SUBROUTINE_NEW;
							}
							else if (text.Trim().ToLower().IndexOf("function ") == 0 && text.Length > 9)
							{
								style = ((text.Trim().IndexOf("(") < num3) ? STYLE_UNKNOWN_NEW : STYLE_SUBROUTINE_NEW);
							}
							else if (text2.IndexOf(".") == -1)
							{
								style = ((text.Trim().ToLower().IndexOf("thread.run") != 0 || text.IndexOf("=") <= 0) ? STYLE_UNKNOWN_NEW : STYLE_SUBROUTINE_NEW);
							}
							else
							{
								if (text2.Length <= 1 || matchCollection.Count != text2.Length - 1)
								{
									int num4 = text2.IndexOf(".");
									string text3 = text2.Substring(0, num4);
									string text4 = "";
									if (num4 < text2.Length)
									{
										text4 = text2.Substring(num4 + 1);
									}
									textEditor.StartStyling(num3);
									if (_bpObject.Contains(text3.ToLower()))
									{
										textEditor.SetStyling(text3.Length, STYLE_OBJECT_NEW);
									}
									else
									{
										textEditor.SetStyling(text3.Length, STYLE_MODULE_NEW);
									}
									textEditor.SetStyling(1, STYLE_UNKNOWN_NEW);
									if (text4.Length > 0)
									{
										textEditor.SetStyling(text4.Length, STYLE_METHOD_NEW);
									}
									continue;
								}
								style = STYLE_LITERAL_NEW;
							}
							if (text2.Length > 0)
							{
								textEditor.StartStyling(num3);
								textEditor.SetStyling(text2.Length, style);
							}
						}
						else
						{
							if (flag)
							{
								textEditor.StartStyling(num3);
								textEditor.SetStyling(position + j - num3, style);
							}
							if (flag3 && !flag && !flag2)
							{
								textEditor.StartStyling(num3);
								textEditor.SetStyling(position + j - num3, style);
							}
							if (flag2 && !flag && !flag3)
							{
								if (textEditor.Lines[i].Expanded)
								{
									style = STYLE_REGION_OPEN;
									textEditor.StartStyling(num3);
									textEditor.SetStyling(position + j - num3, style);
								}
								else
								{
									style = STYLE_REGION_CLOSE;
									textEditor.StartStyling(num3);
									textEditor.SetStyling(position + j - num3, style);
								}
							}
						}
					}
					else
					{
						if (c == '\'' && !flag)
						{
							style = STYLE_COMMENT_NEW;
							num3 = position + j;
							textEditor.StartStyling(num3);
							textEditor.SetStyling(position + j - num3, style);
							textEditor.StartStyling(num3);
							flag = true;
						}
						else if (c == '"' && !flag && !flag2)
						{
							if (!flag3)
							{
								style = STYLE_STRING_NEW;
								num3 = position + j;
								textEditor.StartStyling(num3);
								textEditor.SetStyling(position + j - num3, style);
								textEditor.StartStyling(num3);
								flag3 = true;
							}
							else
							{
								style = STYLE_STRING_NEW;
								textEditor.StartStyling(num3);
								textEditor.SetStyling(position + j - num3 + 1, style);
								flag3 = false;
							}
						}
						else if (c == '#' && !flag && !flag3)
						{
							flag2 = true;
							num3 = position + j;
							if (text.Trim().ToLower().IndexOf("#region") != 0)
							{
								if (text.Trim().ToLower().IndexOf("#endregion") == 0)
								{
									style = STYLE_REGION_OPEN;
									textEditor.StartStyling(num3);
									textEditor.SetStyling(position + j - num3, style);
								}
								else
								{
									style = STYLE_REGION_OPEN;
									num3 = position + j;
									textEditor.StartStyling(num3);
									textEditor.SetStyling(position + j - num3, style);
								}
								continue;
							}
							if (textEditor.Lines[i].Expanded)
							{
								style = STYLE_REGION_OPEN;
								textEditor.StartStyling(num3);
								textEditor.SetStyling(position + j - num3, style);
							}
							else
							{
								style = STYLE_REGION_CLOSE;
								textEditor.StartStyling(num3);
								textEditor.SetStyling(position + j - num3, style);
							}
						}
						else if (c == '(' && !flag && !flag3 && !flag3)
						{
							if (text2.IndexOf(".") == -1 && !_keywords4.Contains(text2.Trim().ToUpper()))
							{
								textEditor.StartStyling(num3);
								textEditor.SetStyling(text2.Length, STYLE_SUBROUTINE_NEW);
							}
						}
						else if (c == ':' && !flag && !flag3 && !flag3)
						{
							if (text2.IndexOf(".") == -1)
							{
								textEditor.StartStyling(num3);
								textEditor.SetStyling(text2.Length, STYLE_LABEL_NEW);
							}
						}
						else if ((c == '+' || c == '-' || c == '/' || c == '*' || c == '=' || c == '<' || c == '>') && !flag && !flag3 && !flag3)
						{
							num3 = position + j;
							textEditor.StartStyling(num3);
							textEditor.SetStyling(1, STYLE_OPERATOR_NEW);
						}
						if (c != ' ')
						{
							text2 = "";
						}
					}
					if (flag)
					{
						textEditor.StartStyling(num3);
						textEditor.SetStyling(position + j - num3, style);
					}
					if (flag3 && !flag && !flag2)
					{
						textEditor.StartStyling(num3);
						textEditor.SetStyling(position + j - num3, style);
					}
					if (flag2 && !flag && !flag3)
					{
						if (textEditor.Lines[i].Expanded)
						{
							style = STYLE_REGION_OPEN;
							textEditor.StartStyling(num3);
							textEditor.SetStyling(position + j - num3, style);
						}
						else
						{
							style = STYLE_REGION_CLOSE;
							textEditor.StartStyling(num3);
							textEditor.SetStyling(position + j - num3, style);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Clever.CommonData.Status.Text = ex.Message;
			}
		}
	}
}
