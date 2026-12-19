using System;
using System.Windows;
using Clever.AI;

namespace Clever.View.Dialogs;

public partial class GotoLineWindow : Window
{
	private readonly int _maxLine;

	public int LineNumber { get; private set; }

	public GotoLineWindow(int currentLine, int maxLine)
	{
		InitializeComponent();
		_maxLine = Math.Max(1, maxLine);
		base.Title = AiText.GotoLineTitle;
		promptText.Text = AiText.GotoLinePrompt;
		okText.Text = AiText.GotoLineOk;
		cancelText.Text = AiText.GotoLineCancel;
		lineBox.Text = currentLine.ToString();
		Loaded += delegate
		{
			lineBox.Focus();
			lineBox.SelectAll();
		};
	}

	private void OkButton_Click(object sender, RoutedEventArgs e)
	{
		TryAccept();
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

	private void TryAccept()
	{
		int value;
		bool ok = int.TryParse(lineBox.Text.Trim(), out value);
		if (!ok || value < 1 || value > _maxLine)
		{
			errorText.Text = string.Format(AiText.GotoLineError, _maxLine);
			errorText.Visibility = Visibility.Visible;
			lineBox.Focus();
			lineBox.SelectAll();
			return;
		}
		LineNumber = value;
		base.DialogResult = true;
	}
}
