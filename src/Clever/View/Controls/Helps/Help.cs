using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.Model.Intellisense;

namespace Clever.View.Controls.Helps;

public partial class Help : UserControl, IComponentConnector
{
	private static TreeView _helpTree;



	public static TreeView GetHelpTree => _helpTree;

	public Help()
	{
		InitializeComponent();
		_helpTree = HelpTreeView;
		new IntellisenseInfo().GetInfo();
	}

}