using System;
using System.Collections.Generic;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Clever.AI;
using Clever.CommonData;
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
		explainErrorButton.Content = AiText.ExplainErrorButton;
		explainErrorButton.ToolTip = AiText.ExplainErrorButtonTip;
		AutomationProperties.SetAutomationId(explainErrorButton, "explainErrorButton");
		AutomationProperties.SetName(explainErrorButton, AiText.ExplainErrorButton);
		Loaded += delegate
		{
			RefreshExplainState();
		};
		Clever.CommonData.Status.StatusChanged += delegate
		{
			RefreshExplainState();
		};
	}

	internal static void RefreshExplainState()
	{
		StatusPanel panel = _instance;
		if (panel == null)
		{
			return;
		}
		try
		{
			if (!panel.Dispatcher.CheckAccess())
			{
				panel.Dispatcher.BeginInvoke(new Action(delegate
				{
					RefreshExplainState();
				}));
				return;
			}
			bool hasError = false;
			IEnumerable<string> items = Clever.CommonData.Status.Items;
			if (items != null)
			{
				foreach (string item in items)
				{
					if (ErrorHelper.IsErrorLine(item))
					{
						hasError = true;
						break;
					}
				}
			}
			panel.explainErrorButton.Visibility = (hasError ? Visibility.Visible : Visibility.Collapsed);
		}
		catch
		{
		}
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

	private void ExplainErrorButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			StatusPanelVM vm = base.DataContext as StatusPanelVM;
			List<string> lines;
			if (vm != null && vm.Status != null)
			{
				lines = vm.Status.ToList();
			}
			else if (Clever.CommonData.Status.Items != null)
			{
				lines = Clever.CommonData.Status.Items.ToList();
			}
			else
			{
				lines = new List<string>();
			}
			string selected = statusMessage.SelectedItem as string;
			ErrorInfo info = ErrorHelper.PickError(lines, selected);
			if (info == null)
			{
				return;
			}
			ErrorHelper.ResolveContext(info);
			if (info.ProgramTab != null)
			{
				try
				{
					info.ProgramTab.IsSelected = true;
				}
				catch
				{
				}
			}
			Clever.View.Dialogs.ErrorWindow.ShowFor(info, Window.GetWindow(this));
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
