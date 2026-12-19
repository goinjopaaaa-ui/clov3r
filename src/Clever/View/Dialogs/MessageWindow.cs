using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.ViewModel;

namespace Clever.View.Dialogs;

public partial class MessageWindow : Window, IComponentConnector
{





	public MessageWindow(string defaultAnswer = "")
	{
		InitializeComponent();
		txtException.Text = MainWindowVM.GetLocalization["dException"];
		txtAnswer.Text = defaultAnswer;
		butText.Text = MainWindowVM.GetLocalization["dButClose"];
	}

	private void btnDialogClose_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

}