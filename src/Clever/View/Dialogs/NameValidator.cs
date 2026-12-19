using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.ViewModel;

namespace Clever.View.Dialogs;

public partial class NameValidator : Window, IComponentConnector
{




	public NameValidator(string defaultAnswer = "")
	{
		InitializeComponent();
		txtAnswer.Text = defaultAnswer;
		butText.Text = MainWindowVM.GetLocalization["dButClose"];
	}

	private void btnDialogClose_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

}