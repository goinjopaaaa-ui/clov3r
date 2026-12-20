using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.AI;

namespace Clever.View.Dialogs;

public partial class ConfigWindow : Window, IComponentConnector
{
	public ConfigWindow()
	{
		InitializeComponent();
		base.Title = AiText.SettingsWindowTitle;
		colorsTab.Header = AiText.SettingsTabColors;
		blocksTab.Header = AiText.SettingsTabBlocks;
		saveText.Text = AiText.Pick("Сохранить", "Зберегти", "Save");
		defaultColorText.Text = AiText.Pick("Цвета по умолчанию", "Кольори за замовчуванням", "Default colors");
		base.Closing += ConfigWindow_Closing;
	}

	private void ConfigWindow_Closing(object sender, CancelEventArgs e)
	{
		try
		{
			blockEditor?.SaveSchemeIfDirty();
		}
		catch
		{
		}
		base.DialogResult = true;
	}
}
