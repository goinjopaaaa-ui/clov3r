using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Clever.View.Dialogs;

public partial class ConfigWindow : Window, IComponentConnector
{



	public ConfigWindow()
	{
		InitializeComponent();
		base.Closing += ConfigWindow_Closing;
	}

	private void ConfigWindow_Closing(object sender, CancelEventArgs e)
	{
		base.DialogResult = true;
	}

}