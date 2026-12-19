using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;

namespace Clever.View.Controls.Editors;

public partial class ProgramNamePanel : UserControl, IComponentConnector
{
	public static string CloseName = "";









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

	public Label GetLabel => nameLabel;

	public Border GetBorder => xBorder;

	public TextBlock GetTextBlock => hdrText;

	public ProgramNamePanel()
	{
		InitializeComponent();
	}

	private void Hyperlink_Click(object sender, RoutedEventArgs e)
	{
		CloseName = HeaderName;
		EditorHeader.CloseName = HeaderName;
	}

}