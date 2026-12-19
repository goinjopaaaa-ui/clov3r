using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Clever.Model.Bplus;
using Clever.Model.Utils;

namespace Clever.View.Controls.Editors;

public partial class Editor : System.Windows.Controls.UserControl, IComponentConnector
{
	private TextEditor te;







	public TextEditor GetTextEditor => te;

	public Popup GetTextEditorPopup => editorPopup;

	public Popup GetTextEditorTools => editorTools;

	public string SetTextEditorToolsText
	{
		get
		{
			return editorToolsText.Text;
		}
		set
		{
			editorToolsText.Text = value;
		}
	}

	public WindowsFormsHost GetHost => wfh;

	public event RoutedEventHandler EditorTextChange;

	internal void ApplyThemeColors()
	{
		System.Drawing.Color back_Margin_Color = BpColors.Back_Margin_Color;
		edit.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(back_Margin_Color.A, back_Margin_Color.R, back_Margin_Color.G, back_Margin_Color.B));
	}

	public Editor()
	{
		InitializeComponent();
		ApplyThemeColors();
		te = new TextEditor();
		te.TextArea.BorderStyle = BorderStyle.None;
		wfh.Child = te.TextArea;
	}

	private void edit_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		editorPopup.IsOpen = true;
	}

	private void UserControl_Unloaded(object sender, RoutedEventArgs e)
	{
		EditorTextChange -= TextEditorEvents.Editor_Change;
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		EditorTextChange += TextEditorEvents.Editor_Change;
	}

}