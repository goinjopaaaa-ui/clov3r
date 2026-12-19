using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Clever.AI;
using Clever.CommonData;

namespace Clever.View.Dialogs;

public partial class RecoveryWindow : Window
{
	private readonly List<CheckBox> _checks = new List<CheckBox>();

	public List<AutoSaveService.DraftInfo> SelectedDrafts { get; private set; } = new List<AutoSaveService.DraftInfo>();

	public bool DeleteAll { get; private set; }

	public RecoveryWindow(List<AutoSaveService.DraftInfo> drafts)
	{
		InitializeComponent();
		base.Title = AiText.RecoveryTitle;
		titleText.Text = AiText.RecoveryTitle;
		hintText.Text = AiText.RecoveryHint;
		restoreText.Text = AiText.RecoveryRestore;
		deleteText.Text = AiText.RecoveryDeleteAll;
		laterText.Text = AiText.RecoveryLater;
		if (drafts != null)
		{
			foreach (AutoSaveService.DraftInfo draft in drafts)
			{
				CheckBox box = new CheckBox
				{
					Style = (Style)FindResource("RecoveryCheck"),
					IsChecked = true,
					Tag = draft,
					Margin = new Thickness(0.0, 0.0, 0.0, 9.0),
					Content = BuildContent(draft)
				};
				_checks.Add(box);
				draftPanel.Children.Add(box);
			}
		}
	}

	private StackPanel BuildContent(AutoSaveService.DraftInfo draft)
	{
		StackPanel panel = new StackPanel();
		TextBlock name = new TextBlock
		{
			Text = draft.Name + "  ·  " + draft.SavedAt.ToString("dd.MM.yyyy HH:mm"),
			FontFamily = new FontFamily("Calibri"),
			FontSize = 13.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = (Brush)FindResource("th_text")
		};
		string path = string.IsNullOrEmpty(draft.OriginalPath) ? AiText.RecoveryNoPath : draft.OriginalPath;
		TextBlock info = new TextBlock
		{
			Text = path,
			FontFamily = new FontFamily("Calibri"),
			FontSize = 11.5,
			Foreground = (Brush)FindResource("ai_sub"),
			TextTrimming = TextTrimming.CharacterEllipsis,
			MaxWidth = 460
		};
		panel.Children.Add(name);
		panel.Children.Add(info);
		return panel;
	}

	private void RestoreButton_Click(object sender, RoutedEventArgs e)
	{
		SelectedDrafts = new List<AutoSaveService.DraftInfo>();
		foreach (CheckBox box in _checks)
		{
			if (box.IsChecked == true && box.Tag is AutoSaveService.DraftInfo draft)
			{
				SelectedDrafts.Add(draft);
			}
		}
		base.DialogResult = SelectedDrafts.Count > 0;
	}

	private void DeleteButton_Click(object sender, RoutedEventArgs e)
	{
		DeleteAll = true;
		SelectedDrafts = new List<AutoSaveService.DraftInfo>();
		base.DialogResult = true;
	}

	private void LaterButton_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}
}
