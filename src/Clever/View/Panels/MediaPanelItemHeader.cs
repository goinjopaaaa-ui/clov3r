using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace Clever.View.Panels;

public partial class MediaPanelItemHeader : UserControl, IComponentConnector
{



	internal ImageSource Image
	{
		get
		{
			return _image.Source;
		}
		set
		{
			_image.Source = value;
		}
	}

	internal string Text
	{
		get
		{
			return _text.Text;
		}
		set
		{
			_text.Text = value;
		}
	}

	public MediaPanelItemHeader()
	{
		InitializeComponent();
	}

}