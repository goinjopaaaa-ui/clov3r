using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Clever.View.Controls.Editors;
using Clever.ViewModel;

namespace Clever.Model.Utils;

internal static class TextEditorEvents
{
	internal static void Editor_Change(object sender, RoutedEventArgs e)
	{
		string key = MainWindowVM.Project.SelectedItemName();
		if (MainWindowVM.Project.ContainsKey(key))
		{
			MainWindowVM.Project.GetDictionary()[key].TextChange = true;
		}
	}

	internal static void EditorName_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		((sender as TabItem).Content as Editor).GetTextEditor.TextArea.Focus();
	}

	internal static void Editor_Loaded(object sender, RoutedEventArgs e)
	{
		TabItem tabItem = sender as TabItem;
		(tabItem.Content as Editor).GetTextEditor.TextArea.Focus();
		EditorHeader obj = tabItem.Header as EditorHeader;
		ProgramData programData = MainWindowVM.Project.GetProgramData(tabItem);
		programData.ToolTip = programData.FullPath;
		obj.MyToolTip = programData.ToolTip;
	}
}
