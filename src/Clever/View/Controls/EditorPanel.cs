using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using Clever.View.Controls.Editors;

namespace Clever.View.Controls;

public partial class EditorPanel : UserControl, IComponentConnector
{
	private static TabControl _tabControl;

	private static Popup _popup;




	public static TabItem GetSelectedItem
	{
		get
		{
			if (_tabControl.Items.Count > 0)
			{
				return (TabItem)_tabControl.Items[_tabControl.SelectedIndex];
			}
			return null;
		}
	}

	public static TabControl GetTabControl => _tabControl;

	public static string SelectedItemHeaderName
	{
		get
		{
			if (_tabControl.Items.Count > 0)
			{
				return ((EditorHeader)((TabItem)_tabControl.Items[_tabControl.SelectedIndex]).Header).HeaderName;
			}
			return null;
		}
		set
		{
			if (_tabControl.Items.Count > 0)
			{
				((EditorHeader)((TabItem)_tabControl.Items[_tabControl.SelectedIndex]).Header).HeaderName = value;
			}
		}
	}

	public static Brush SelectedItemHeaderChangeColor
	{
		get
		{
			if (_tabControl.Items.Count > 0)
			{
				return ((EditorHeader)((TabItem)_tabControl.Items[_tabControl.SelectedIndex]).Header).HeaderColor;
			}
			return null;
		}
		set
		{
			if (_tabControl.Items.Count > 0)
			{
				((EditorHeader)((TabItem)_tabControl.Items[_tabControl.SelectedIndex]).Header).HeaderColor = value;
			}
		}
	}

	public static string SelectedItemHeaderChange
	{
		get
		{
			if (_tabControl.Items.Count > 0)
			{
				return ((EditorHeader)((TabItem)_tabControl.Items[_tabControl.SelectedIndex]).Header).HeaderChange;
			}
			return null;
		}
		set
		{
			if (_tabControl.Items.Count > 0)
			{
				((EditorHeader)((TabItem)_tabControl.Items[_tabControl.SelectedIndex]).Header).HeaderChange = value;
			}
		}
	}

	public static Popup GetPopup => _popup;

	public EditorPanel()
	{
		InitializeComponent();
		_tabControl = EditorTabControl;
		_popup = PopUp;
	}

	public static void AddItem(TabItem item)
	{
		_tabControl.Items.Add(item);
		_tabControl.SelectedIndex = _tabControl.Items.Count - 1;
	}

}