using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Clever.View.Controls.Buttons.BrickButtons;

namespace Clever.View.Controls.Helps;

public partial class View : UserControl, IComponentConnector
{
	private static TextBox _edtFileContents;

	private static Popup _previewPopup;





	public static Popup GetPreviewPopup => _previewPopup;

	public View()
	{
		InitializeComponent();
		_edtFileContents = edtFileContents;
		_previewPopup = previewPopup;
	}

	public static TextBox GetEditFileContents()
	{
		return _edtFileContents;
	}

	private void edtFileContents_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		previewPopup.IsOpen = true;
	}

}