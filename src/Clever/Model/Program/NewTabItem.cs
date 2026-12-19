using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Clever.Model.Utils;
using Clever.View.Controls.Editors;
using Clever.View.Dialogs;
using Clever.ViewModel;

namespace Clever.Model.Program;

internal class NewTabItem
{
	public TabItem Create(Dictionary<string, ProgramData> items, out string name, out string path)
	{
		string prgN = "Program" + GetProgramNumber(items) + MainWindowVM.ext;
		string modN = "Module" + GetModuleNumber(items) + ".bpm";
		string incN = "Include" + GetIncludeNumber(items) + ".bpi";
		string text = "";
		SetNames setNames = new SetNames(prgN, modN, incN);
		if (setNames.ShowDialog() == true)
		{
			text = setNames.GetName;
			string text2 = text.Substring(text.Length - 3);
			string text3 = "";
			text3 = ((!(text2 == ".bp")) ? ("." + text2) : ".bp");
			string text4 = new SaveFile().Save("", text, text3);
			if (text4 == "")
			{
				name = "";
				path = "";
				return null;
			}
			int startIndex = text4.LastIndexOf(Path.DirectorySeparatorChar) + 1;
			text = text4.Substring(startIndex);
			path = text4.Substring(0, text4.Length - text.Length - 1);
			TabItem tabItem = new TabItem();
			tabItem.IsSelected = true;
			tabItem.Loaded += TextEditorEvents.Editor_Loaded;
			tabItem.MouseLeftButtonUp += TextEditorEvents.EditorName_MouseLeftButtonUp;
			EditorHeader editorHeader = new EditorHeader();
			Editor editor = new Editor();
			editor.GetTextEditor.EventsAdd();
			editor.GetTextEditor.TextArea.Text = "";
			editor.GetTextEditor.Menu = editor.GetTextEditorPopup;
			editor.GetTextEditor.ToolsWindow = editor.GetTextEditorTools;
			editorHeader.HeaderName = text;
			name = editorHeader.HeaderName;
			editorHeader.HeaderChange = "";
			tabItem.Header = editorHeader;
			tabItem.Content = editor;
			tabItem.Style = (Style)Application.Current.Resources["FirstTabItem"];
			if (items.Count == 0)
			{
				new Elements().SetCloseButtonlMargin(tabItem, 1.0);
			}
			return tabItem;
		}
		name = "";
		path = "";
		return null;
	}

	public TabItem Create(Dictionary<string, ProgramData> items, string text, string itemName)
	{
		TabItem tabItem = new TabItem();
		tabItem.IsSelected = true;
		tabItem.Loaded += TextEditorEvents.Editor_Loaded;
		tabItem.MouseLeftButtonUp += TextEditorEvents.EditorName_MouseLeftButtonUp;
		EditorHeader editorHeader = new EditorHeader();
		Editor editor = new Editor();
		editor.GetTextEditor.TextArea.Text = text;
		editor.GetTextEditor.EventsAdd();
		editor.GetTextEditor.Menu = editor.GetTextEditorPopup;
		editor.GetTextEditor.ToolsWindow = editor.GetTextEditorTools;
		editor.GetTextEditor.Lexer.SetFolding();
		editorHeader.HeaderName = itemName;
		editorHeader.HeaderChange = "";
		tabItem.Header = editorHeader;
		tabItem.Content = editor;
		tabItem.Style = (Style)Application.Current.Resources["FirstTabItem"];
		if (items.Count == 0)
		{
			new Elements().SetCloseButtonlMargin(tabItem, 1.0);
		}
		return tabItem;
	}

	public TabItem Create(string text, string itemName)
	{
		TabItem obj = new TabItem
		{
			IsSelected = true
		};
		EditorHeader editorHeader = new EditorHeader();
		Editor editor = new Editor();
		editor.GetTextEditor.TextArea.Text = text;
		editorHeader.HeaderName = itemName;
		editorHeader.HeaderChange = "";
		obj.Header = editorHeader;
		obj.Content = editor;
		return obj;
	}

	private int GetProgramNumber(Dictionary<string, ProgramData> items)
	{
		int num = 1;
		string key = "Program" + num + MainWindowVM.ext;
		if (items.Count > 0)
		{
			while (items.ContainsKey(key))
			{
				num++;
				key = "Program" + num + MainWindowVM.ext;
			}
		}
		return num;
	}

	private int GetModuleNumber(Dictionary<string, ProgramData> items)
	{
		int num = 1;
		string key = "Module" + num + ".bpm";
		if (items.Count > 0)
		{
			while (items.ContainsKey(key))
			{
				num++;
				key = "Module" + num + ".bpm";
			}
		}
		return num;
	}

	private int GetIncludeNumber(Dictionary<string, ProgramData> items)
	{
		int num = 1;
		string key = "Include" + num + ".bpi";
		if (items.Count > 0)
		{
			while (items.ContainsKey(key))
			{
				num++;
				key = "Include" + num + ".bpi";
			}
		}
		return num;
	}
}
