using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.Model.Utils;
using Clever.ViewModel;

namespace Clever.View.Dialogs;

public partial class SetNamesOld : Window, IComponentConnector
{












	public string GetName { get; set; }

	public SetNamesOld(string prgN, string modN)
	{
		InitializeComponent();
		programName.Text = prgN.Replace(".bp", "");
		includeName.Text = modN.Replace(".bpi", "");
		butTextPrg.Text = MainWindowVM.GetLocalization["winCreate"];
		butTextMod.Text = MainWindowVM.GetLocalization["winCreate"];
		butTextClose.Text = MainWindowVM.GetLocalization["winCancel"];
		txtToolTip.Text = MainWindowVM.GetLocalization["winToolTip"];
		txtProgramName.Text = MainWindowVM.GetLocalization["winProgName"] + ":";
		txtIncludeName.Text = MainWindowVM.GetLocalization["winIncName"] + ":";
	}

	private void butCreatePrg_Click(object sender, RoutedEventArgs e)
	{
		GetName = programName.Text + ".bp";
		if (ValidName(".bp"))
		{
			base.DialogResult = true;
		}
	}

	private void butCreateInc_Click(object sender, RoutedEventArgs e)
	{
		GetName = includeName.Text + ".bpi";
		if (ValidName(".bpi"))
		{
			base.DialogResult = true;
		}
	}

	private void butClose_Click(object sender, RoutedEventArgs e)
	{
		GetName = "";
		base.DialogResult = false;
	}

	private bool ValidName(string ext)
	{
		return new ValidName().Valid(GetName.Replace(ext, ""));
	}

}