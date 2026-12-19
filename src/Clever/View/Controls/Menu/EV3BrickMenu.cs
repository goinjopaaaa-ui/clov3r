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

public partial class EV3BrickMenu : UserControl, IComponentConnector
{

	public EV3BrickMenu()
	{
		InitializeComponent();
	}

	private void Menu_Click(object sender, RoutedEventArgs e)
	{
		EV3Brick.GetEV3Brick.EV3RefreshList();
	}

}