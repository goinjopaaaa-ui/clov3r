using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using Clever.ViewModel;

namespace Clever.View.Controls.Editors;

public partial class EditorHeader : UserControl, IComponentConnector
{
	private static TextBlock _header;

	public static string CloseName = "";









	public static string Header
	{
		get
		{
			return _header.Text;
		}
		set
		{
			_header.Text = value;
		}
	}

	public string HeaderName
	{
		get
		{
			return hdrText.Text;
		}
		set
		{
			hdrText.Text = value;
		}
	}

	public string HeaderChange
	{
		get
		{
			return hdrChanges.Text;
		}
		set
		{
			hdrChanges.Text = value;
		}
	}

	public Brush HeaderColor
	{
		get
		{
			return hdrChanges.Foreground;
		}
		set
		{
			hdrChanges.Foreground = value;
		}
	}

	public string MyToolTip
	{
		get
		{
			return HeaderToolTip.Text;
		}
		set
		{
			HeaderToolTip.Text = value;
		}
	}

	public Thickness LabelMargin
	{
		get
		{
			return lClose.Margin;
		}
		set
		{
			lClose.Margin = value;
		}
	}

	public double GetWidth => HeaderGrid.DesiredSize.Width;

	public EditorHeader()
	{
		InitializeComponent();
		_header = hdrChanges;
		MyToolTip = MainWindowVM.GetLocalization["tHeaderToolTip"];
	}

	private void Hyperlink_Click(object sender, RoutedEventArgs e)
	{
		CloseName = HeaderName;
	}

}