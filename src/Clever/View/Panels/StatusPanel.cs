using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Clever.AI;
using Clever.ViewModel.PanelsVM;

namespace Clever.View.Panels;

public partial class StatusPanel : UserControl, IComponentConnector
{



	private static StatusPanel _instance;

	public StatusPanel()
	{
		InitializeComponent();
		_instance = this;
		base.DataContext = new StatusPanelVM();
	}

	internal static void UpdateCaret(int line, int column, int selected, int zoom)
	{
		StatusPanel panel = _instance;
		if (panel == null)
		{
			return;
		}
		try
		{
			panel.caretText.Text = AiText.StatusCaret(line, column, selected, zoom);
		}
		catch
		{
		}
	}

	private void StatusMessage_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		(base.DataContext as StatusPanelVM).StatusMessage_PreviewMouseDoubleClick(sender, e);
	}

	private void StatusMessage_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		(base.DataContext as StatusPanelVM).StatusMessage_PreviewMouseRightButtonUp(sender, e);
	}

}