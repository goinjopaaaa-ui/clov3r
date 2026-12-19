using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Clever.Model.Bplus;
using Clever.View.Controls.Editors;

namespace Clever.Model.Utils;

internal class Elements
{
	public string GetTabItemHeaderName(TabItem item)
	{
		return ((EditorHeader)item.Header).HeaderName;
	}

	public void SetTabItemHeaderName(TabItem item, string text)
	{
		((EditorHeader)item.Header).HeaderName = text;
	}

	public string GetTabItemHeaderChange(TabItem item)
	{
		return ((EditorHeader)item.Header).HeaderChange;
	}

	public void SetTabItemHeaderChange(TabItem item, string text)
	{
		((EditorHeader)item.Header).HeaderChange = text;
	}

	public TextEditor GetTextEditor(TabItem item)
	{
		return ((Editor)item.Content).GetTextEditor;
	}

	public void SetTextEditor(TabItem item, TextEditor textEditor)
	{
		_ = (Editor)item.Content;
	}

	public string GetTextEditorText(TabItem item)
	{
		return ((Editor)item.Content).GetTextEditor.TextArea.Text;
	}

	public void SetTextEditorText(TabItem item, string text)
	{
		((Editor)item.Content).GetTextEditor.TextArea.Text = text;
	}

	public Thickness GetCloseButtonlMargin(TabItem item)
	{
		return ((EditorHeader)item.Header).LabelMargin;
	}

	public void SetCloseButtonlMargin(TabItem item, double right)
	{
		((EditorHeader)item.Header).LabelMargin = new Thickness(0.0, 0.0, right, 0.0);
	}

	public Brush GetColor(TabItem item)
	{
		return ((EditorHeader)item.Header).HeaderColor;
	}

	public void SetColor(TabItem item, Brush color)
	{
		((EditorHeader)item.Header).HeaderColor = color;
	}
}
