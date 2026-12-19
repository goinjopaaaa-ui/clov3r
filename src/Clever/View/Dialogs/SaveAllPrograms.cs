using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.ViewModel;

namespace Clever.View.Dialogs;

public partial class SaveAllPrograms : Window, IComponentConnector
{








	public SaveAllPrograms(string defaultAnswer = "")
	{
		InitializeComponent();
		txtAnswer.Text = defaultAnswer;
		butTextYes.Text = MainWindowVM.GetLocalization["dButYes"];
		butTextNo.Text = MainWindowVM.GetLocalization["dButNo"];
		butTextCancel.Text = MainWindowVM.GetLocalization["dButCancel"];
	}

	private void btnDialogYes_Click(object sender, RoutedEventArgs e)
	{
		MainWindowVM.SaveAllAndClose();
		base.DialogResult = true;
	}

	private void btnDialogNo_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

	private void btnDialogCancel_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

}