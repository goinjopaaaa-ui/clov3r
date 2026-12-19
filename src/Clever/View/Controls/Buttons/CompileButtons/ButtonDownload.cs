using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Clever.View.Controls.Helps;

namespace Clever.View.Controls.Buttons.CompileButtons;

public partial class ButtonDownload : UserControl, IComponentConnector
{
	private static Button _button;



	public static Button GetButton => _button;

	public ButtonDownload()
	{
		InitializeComponent();
		_button = button;
	}

	private void button_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		EV3Brick.GetEV3Brick.Download_PreviewMouseLeftButtonDown(sender, e);
	}

}