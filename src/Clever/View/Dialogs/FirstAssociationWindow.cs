using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.CommonData;
using Clever.ViewModel;

namespace Clever.View.Dialogs;

public partial class FirstAssociationWindow : Window, IComponentConnector
{










	public FirstAssociationWindow()
	{
		InitializeComponent();
		txtAnswer.Text = MainWindowVM.GetLocalization["prgAssociation"];
		butTextYes.Text = MainWindowVM.GetLocalization["prgYes"];
		butTextNo.Text = MainWindowVM.GetLocalization["prgNo"];
		butTextCancel.Text = MainWindowVM.GetLocalization["dButCancel"];
		txtNotShow.Text = MainWindowVM.GetLocalization["winNotShow"];
		notShow.IsChecked = Configurations.Get.Association_NotShow;
	}

	private void notShow_Click(object sender, RoutedEventArgs e)
	{
		if (notShow.IsChecked == true)
		{
			Configurations.Get.Association_NotShow = true;
		}
		else
		{
			Configurations.Get.Association_NotShow = false;
		}
	}

	private void butNo_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

	private void butYes_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

	private void butCancel_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = false;
	}

}