using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.CommonData;
using Clever.ViewModel;

namespace Clever.View.Dialogs;

public partial class LanguageWindow : Window, IComponentConnector
{
	private List<string> Items = new List<string>();

	private Dictionary<string, string> Lang = new Dictionary<string, string>();






	public LanguageWindow()
	{
		InitializeComponent();
		string[] array = File.ReadAllLines(Path.Combine(AppPaths.LocalizationDir, "setting.txt"));
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
			Items.Add(array2[0].Trim());
			Lang.Add(array2[0].Trim(), array2[1].Trim());
		}
		txtAnsver.Text = MainWindowVM.GetLocalization["lAnsver"];
		butText.Text = MainWindowVM.GetLocalization["dButClose"];
		Combo.ItemsSource = Items;
		Combo.SelectedIndex = 0;
		txtAnsver.Visibility = Visibility.Hidden;
	}

	private void butClose_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

	private void Combo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (Lang.Count > 0 && Lang.ContainsKey(Items[Combo.SelectedIndex]))
		{
			Configurations.Get.Language = Lang[Items[Combo.SelectedIndex]];
		}
		txtAnsver.Visibility = Visibility.Visible;
	}

}