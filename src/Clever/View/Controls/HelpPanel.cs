using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.ViewModel;

namespace Clever.View.Controls;

public partial class HelpPanel : UserControl, IComponentConnector
{
	private static UserControl _control;

	private static TabControl _tcHelps;

	private static TabItem _tiView;












	public HelpPanel()
	{
		InitializeComponent();
		_control = this;
		_tcHelps = TcHelps;
		_tiView = TiView;
	}

	private void Grid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		double width = e.NewSize.Width;
		MainWindowVM.SpWidth = width - 55.0;
		MainWindowVM.SpWidthCl = width - 50.0;
		double height = e.NewSize.Height;
		MainWindowVM.WidthHelpPanel = width;
		MainWindowVM.HeightHelpPanel = height;
	}

	private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		MainWindowVM.HeightHelpPanel = base.DesiredSize.Height;
		MainWindowVM.WidthHelpPanel = base.DesiredSize.Width;
	}

	public static TabControl GetTabControlHelps()
	{
		return _tcHelps;
	}

	public static TabItem GetTabItemView()
	{
		return _tiView;
	}

}