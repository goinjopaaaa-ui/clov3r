using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.ViewModel.PanelsVM;

namespace Clever.View.Panels;

public partial class HelperPanel : UserControl, IComponentConnector
{

	public HelperPanel()
	{
		base.DataContext = (HelperPanelVM.Get = new HelperPanelVM());
		InitializeComponent();
	}

}