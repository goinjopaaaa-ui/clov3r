using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.ViewModel;

namespace Clever.View.Dialogs;

public partial class UnAssociationWindow : Window, IComponentConnector
{








	public UnAssociationWindow()
	{
		InitializeComponent();
		txtAnswer.Text = MainWindowVM.GetLocalization["prgUnAssociation"];
		butTextYes.Text = MainWindowVM.GetLocalization["prgYes"];
		butTextNo.Text = MainWindowVM.GetLocalization["prgNo"];
		butTextCancel.Text = MainWindowVM.GetLocalization["dButCancel"];
	}

	private void btnDialogYes_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

	private void btnDialogNo_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

	private void btnDialogCancel_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

}