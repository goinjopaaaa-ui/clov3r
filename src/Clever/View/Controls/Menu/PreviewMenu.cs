using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using Clever.View.Controls.Helps;

namespace Clever.View.Controls.Menu;

public partial class PreviewMenu : UserControl, IComponentConnector
{

	public PreviewMenu()
	{
		InitializeComponent();
	}

	private void Copy_Click(object sender, RoutedEventArgs e)
	{
		Clever.View.Controls.Helps.View.GetEditFileContents().Copy();
		Clever.View.Controls.Helps.View.GetPreviewPopup.IsOpen = false;
	}

}