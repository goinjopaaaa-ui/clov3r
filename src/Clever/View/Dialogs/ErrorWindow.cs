using System;
using System.Windows;
using System.Windows.Automation;
using Clever.AI;

namespace Clever.View.Dialogs;

/// <summary>Standalone offline dialog that explains a Bplus compiler error and can apply a rule-based fix.</summary>
public partial class ErrorWindow : Window
{
	private static ErrorWindow _current;

	private readonly ErrorInfo _info;

	public ErrorWindow(ErrorInfo info)
	{
		InitializeComponent();
		_info = info;
		base.Title = AiText.ErrorWindowTitle;
		AutomationProperties.SetAutomationId(this, "errorWindow");
		headerText.Text = AiText.ErrorHeader(info.Line, info.Code, info.Message);
		string sub = AiText.ErrorWindowSub;
		if (!string.IsNullOrEmpty(info.ProgramName))
		{
			sub = sub + "  ·  " + AiText.ErrorProgramLabel + info.ProgramName;
		}
		subText.Text = sub;
		sourceHeader.Text = AiText.ErrorSourceLine;
		string src = (info.SourceLine ?? "").Trim();
		if (src.Length == 0)
		{
			sourcePanel.Visibility = Visibility.Collapsed;
		}
		else
		{
			sourceText.Text = src;
		}
		ErrorAnalysis analysis = ErrorHelper.Analyze(info);
		info.FixedProgram = analysis.FixedProgram;
		fixHeader.Text = AiText.ErrorHowToFix;
		bodyText.Text = (analysis.Meaning ?? "").Trim() + "\n\n" + (analysis.Fix ?? "").Trim();
		closeButton.Content = AiText.ErrorCloseButton;
		AutomationProperties.SetName(closeButton, AiText.ErrorCloseButton);
		if (!string.IsNullOrEmpty(info.FixedProgram))
		{
			applyButton.Content = AiText.ErrorApplyButton;
			AutomationProperties.SetName(applyButton, AiText.ErrorApplyButton);
			fixedPanel.Visibility = Visibility.Visible;
			fixedHeader.Text = AiText.ErrorFixApplied;
			string summary = (analysis.Summary ?? "").TrimEnd('.');
			fixedSummaryText.Text = AiText.ErrorFixedSummary(summary + ".");
		}
		else
		{
			applyButton.Visibility = Visibility.Collapsed;
			fixedPanel.Visibility = Visibility.Visible;
			fixedHeader.Text = AiText.ErrorNoAutoFix;
			fixedSummaryText.Visibility = Visibility.Collapsed;
		}
	}

	public static void ShowFor(ErrorInfo info, Window owner)
	{
		if (info == null)
		{
			return;
		}
		try
		{
			if (_current != null)
			{
				try
				{
					_current.Close();
				}
				catch
				{
				}
				_current = null;
			}
			ErrorWindow win = new ErrorWindow(info);
			MainWindow main = (owner as MainWindow) ?? MainWindow.GetContext;
			if (main != null && main.IsVisible && !object.ReferenceEquals(main, win))
			{
				win.Owner = main;
				win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
			}
			else
			{
				win.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			}
			_current = win;
			win.Closed += delegate
			{
				if (object.ReferenceEquals(_current, win))
				{
					_current = null;
				}
			};
			win.ShowDialog();
		}
		catch
		{
		}
	}

	private void ApplyButton_Click(object sender, RoutedEventArgs e)
	{
		if (ErrorHelper.ApplyFix(_info))
		{
			applyButton.IsEnabled = false;
			statusText.Text = AiText.ErrorAppliedText;
			statusText.Visibility = Visibility.Visible;
		}
		else
		{
			statusText.Text = AiText.ErrorApplyFailedText;
			statusText.Visibility = Visibility.Visible;
		}
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
