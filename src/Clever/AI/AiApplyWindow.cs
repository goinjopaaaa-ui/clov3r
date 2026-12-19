using System;
using System.Windows;
using Clever.CommonData;

namespace Clever.AI;

public partial class AiApplyWindow : Window
{
	private readonly string _document;

	private readonly int _selStart;

	private readonly int _selEnd;

	private readonly int _caret;

	private readonly string _code;

	private bool _syncing;

	public AiApplyMode Mode { get; private set; }

	public AiApplyPlan Plan { get; private set; }

	public AiApplyWindow(string programName, string document, int selStart, int selEnd, int caret, string code)
	{
		InitializeComponent();
		_document = document ?? "";
		_selStart = selStart;
		_selEnd = selEnd;
		_caret = caret;
		_code = code ?? "";
		base.Title = AiText.ApplyDialogTitle;
		headerText.Text = AiText.ApplyHeaderFor(programName ?? "");
		hintText.Text = AiText.ApplyHint;
		selectionRadio.Content = AiText.ApplyModeSelection;
		insertRadio.Content = AiText.ApplyModeInsert;
		allRadio.Content = AiText.ApplyModeAll;
		beforeLabel.Text = AiText.ApplyBefore;
		afterLabel.Text = AiText.ApplyAfter;
		applyButton.Content = AiText.ApplyConfirm;
		cancelButton.Content = AiText.ApplyCancel;
		bool hasSelection = _selEnd > _selStart;
		selectionRadio.IsEnabled = hasSelection;
		Mode = (hasSelection ? AiApplyMode.ReplaceSelection : AiApplyMode.InsertAtCaret);
		_syncing = true;
		try
		{
			if (hasSelection)
			{
				selectionRadio.IsChecked = true;
			}
			else
			{
				insertRadio.IsChecked = true;
			}
		}
		finally
		{
			_syncing = false;
		}
		UpdatePreview();
	}

	private void ModeRadio_Checked(object sender, RoutedEventArgs e)
	{
		if (_syncing)
		{
			return;
		}
		if (sender == selectionRadio)
		{
			Mode = AiApplyMode.ReplaceSelection;
		}
		else if (sender == allRadio)
		{
			Mode = AiApplyMode.ReplaceAll;
		}
		else
		{
			Mode = AiApplyMode.InsertAtCaret;
		}
		UpdatePreview();
	}

	private void UpdatePreview()
	{
		Plan = AiEditHelper.BuildPlan(_document, _selStart, _selEnd, _caret, _code, Mode);
		beforeBox.Text = Plan.Before;
		afterBox.Text = Plan.After;
		summaryText.Text = AiText.ApplySummary(Plan.Before.Length, Plan.After.Length);
	}

	private void ApplyButton_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}
}
