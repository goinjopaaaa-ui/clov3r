using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;

namespace Clever.View.Dialogs;

public partial class About : Window, IComponentConnector
{

	public About()
	{
		InitializeComponent();
	}

	private void Atom_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(((Hyperlink)sender).NavigateUri.ToString());
		base.DialogResult = true;
	}

	private void Optimum_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(((Hyperlink)sender).NavigateUri.ToString());
		base.DialogResult = true;
	}

	private void Robomaks_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(((Hyperlink)sender).NavigateUri.ToString());
		base.DialogResult = true;
	}

}