using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Clever.View.Controls.Intellisense;

public partial class HeaderEvent : UserControl, IComponentConnector
{



	public string Text
	{
		get
		{
			return hoText.Text;
		}
		set
		{
			hoText.Text = value;
		}
	}

	public HeaderEvent()
	{
		InitializeComponent();
	}

}