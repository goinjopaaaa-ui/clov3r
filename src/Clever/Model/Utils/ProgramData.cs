using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Clever.Model.Bplus;
using Clever.Model.Enums;
using Clever.Model.Intellisense;
using Clever.View.Controls.Editors;

namespace Clever.Model.Utils;

internal class ProgramData
{
	private Elements elements;

	internal List<string> Subroutines = new List<string>();

	internal bool AddToObjects = true;

	internal int Number;

	private string _fullPath;

	private TabItem _item;

	private bool _textChange;

	internal ProgramMap Map { get; set; }

	internal string ParseName { get; set; }

	internal string ClosedName { get; set; }

	public string Name
	{
		get
		{
			if (header != null)
			{
				return header.HeaderName;
			}
			return ClosedName;
		}
		set
		{
			if (header != null)
			{
				header.HeaderName = value;
				ParseName = value;
				if (value != OldName)
				{
					if (AddToObjects && IntellisenseParser.Data.ContainsKey(OldName))
					{
						IntellisenseParser.Data.Remove(OldName);
					}
					if (AddToObjects && !IntellisenseParser.Data.ContainsKey(value))
					{
						IntellisenseParser.Data.Add(value, this);
					}
					OldName = value;
				}
				if (Editor != null)
				{
					Editor.ProgramName = value;
				}
				Map.Type = BPType.PROGRAM;
				if (value.IndexOf(".bpi") != -1)
				{
					Map.Type = BPType.INCLUDE;
				}
				else if (value.IndexOf(".bpm") != -1)
				{
					Map.Type = BPType.MODULE;
				}
			}
			else
			{
				ClosedName = value;
				Map.Type = BPType.PROGRAM;
				if (value.IndexOf(".bpi") != -1)
				{
					Map.Type = BPType.INCLUDE;
				}
				else if (value.IndexOf(".bpm") != -1)
				{
					Map.Type = BPType.MODULE;
				}
			}
		}
	}

	internal string OldName { get; set; }

	public string Path { get; set; }

	public string FullPath
	{
		get
		{
			return _fullPath;
		}
		set
		{
			_fullPath = value;
			if (_fullPath != "")
			{
				ToolTip = _fullPath;
				if (header != null)
				{
					header.MyToolTip = ToolTip;
				}
			}
		}
	}

	internal string ToolTip { get; set; }

	public TextEditor Editor { get; set; }

	private EditorHeader header { get; set; }

	public Popup Menu { get; set; }

	public TabItem Item
	{
		get
		{
			return _item;
		}
		set
		{
			_item = value;
			if (_item != null)
			{
				header = _item.Header as EditorHeader;
				Editor editor = _item.Content as Editor;
				Editor = editor.GetTextEditor;
				Name = elements.GetTabItemHeaderName(_item);
				Editor.ProgramName = Name;
				Menu = editor.GetTextEditorPopup;
				TextChange = false;
				if (AddToObjects && !IntellisenseParser.Data.ContainsKey(Name))
				{
					IntellisenseParser.Data.Add(Name, this);
				}
			}
		}
	}

	public bool TextChange
	{
		get
		{
			return _textChange;
		}
		set
		{
			_textChange = value;
			if (_textChange)
			{
				SetChangeToHeaderYes();
				if (AddToObjects)
				{
					IntellisenseParser.UpdateMap(ParseName);
				}
			}
			else
			{
				SetChangeToHeaderNo();
			}
		}
	}

	public string GetHeaderChangeText
	{
		get
		{
			return header.HeaderChange;
		}
		set
		{
			header.HeaderChange = value;
		}
	}

	public ProgramData()
	{
		ClosedName = "";
		Map = new ProgramMap(BPType.PROGRAM);
		elements = new Elements();
		Path = "";
		FullPath = "";
		ToolTip = "";
		OldName = "";
	}

	private void SetChangeToHeaderYes()
	{
		header.HeaderChange = "●";
		SetHeaderColorText();
	}

	private void SetChangeToHeaderNo()
	{
		header.HeaderChange = "";
		SetHeaderColorText();
	}

	public void SetHeaderColorText()
	{
		if (_item != null)
		{
			if (_item.IsSelected)
			{
				header.HeaderColor = new SolidColorBrush(Color.FromRgb(238, 55, 36));
			}
			else
			{
				header.HeaderColor = new SolidColorBrush(Color.FromRgb(96, 105, 133));
			}
		}
	}
}
