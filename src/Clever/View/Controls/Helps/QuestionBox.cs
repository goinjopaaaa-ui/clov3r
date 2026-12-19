using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.ViewModel;

namespace Clever.View.Controls.Helps;

public partial class QuestionBox : Window, IComponentConnector
{






	public string Answer => txtAnswer.Text;

	public QuestionBox(string question, string defaultAnswer = "")
	{
		InitializeComponent();
		lblQuestion.Text = question;
		txtAnswer.Text = defaultAnswer;
		butTextCreate.Text = MainWindowVM.GetLocalization["dButCreate"];
		butTextCancel.Text = MainWindowVM.GetLocalization["dButCancel"];
	}

	private void btnDialogOk_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
	}

	private void Window_ContentRendered(object sender, EventArgs e)
	{
		txtAnswer.SelectAll();
		txtAnswer.Focus();
	}

}