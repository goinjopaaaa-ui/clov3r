using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Clever.View.Controls.Helps;

namespace Clever.View.Controls.Buttons.CompileButtons;

public partial class ButtonConnect : UserControl, IComponentConnector
{
	private static ToggleButton _toggleButton;



	public static ToggleButton GetButton => _toggleButton;

	public ButtonConnect()
	{
		InitializeComponent();
		_toggleButton = toggleButton;
	}

	private void toggleButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		EV3Brick.GetEV3Brick.EV3SwitchDevice_PreviewMouseLeftButtonDown(sender, e);
	}

}