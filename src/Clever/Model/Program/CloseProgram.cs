using System;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using Clever.CommonData;
using Clever.Model.Bplus;
using Clever.Model.Utils;
using Clever.View.Controls.Editors;
using Clever.View.Dialogs;
using Clever.ViewModel;

namespace Clever.Model.Program;

internal class CloseProgram
{
	private int result;

	public ObservableCollection<TabItem> Close(ObservableCollection<TabItem> programs, string name, out int res)
	{
		ObservableCollection<TabItem> observableCollection = new ObservableCollection<TabItem>();
		Elements elements = new Elements();
		result = 0;
		foreach (TabItem program in programs)
		{
			if (elements.GetTabItemHeaderName(program) != name)
			{
				observableCollection.Add(program);
				continue;
			}
			ProgramData programData = MainWindowVM.Project.GetProgramData(program);
			if (programData.TextChange && DoYouWantToDelete(name))
			{
				if (programData.FullPath != "")
				{
					new SaveFile().Save(programData);
				}
				else
				{
					string text = "";
					for (int i = name.IndexOf('.'); i < name.Length; i++)
					{
						text += name[i];
					}
					new SaveFile().Save(programData.Editor.TextArea.Text, name, text);
				}
			}
			AutoSaveService.DeleteDraft(programData);
			if (result == -1)
			{
				observableCollection.Add(program);
				continue;
			}
			TextEditor getTextEditor = ((Editor)program.Content).GetTextEditor;
			try
			{
				getTextEditor.TextArea.TextChanged -= getTextEditor.Lexer.OnTextChanged;
				getTextEditor.EventsRemove();
				program.Loaded -= TextEditorEvents.Editor_Loaded;
				program.MouseLeftButtonUp -= TextEditorEvents.EditorName_MouseLeftButtonUp;
			}
			catch (Exception ex)
			{
				Status.Clear();
				Status.Add(ex.Message);
			}
			getTextEditor.Dispose();
		}
		res = result;
		return observableCollection;
	}

	public void CloseAll(ObservableCollection<TabItem> programs, string name, out int res)
	{
		Elements elements = new Elements();
		result = 0;
		foreach (TabItem program in programs)
		{
			if (!(elements.GetTabItemHeaderName(program) == name))
			{
				continue;
			}
			ProgramData programData = MainWindowVM.Project.GetProgramData(program);
			if (programData.TextChange && DoYouWantToDelete(name))
			{
				if (programData.FullPath != "")
				{
					new SaveFile().Save(programData);
				}
				else
				{
					string text = "";
					for (int i = name.IndexOf('.'); i < name.Length; i++)
					{
						text += name[i];
					}
					new SaveFile().Save(programData.Editor.TextArea.Text, name, text);
				}
			}
			AutoSaveService.DeleteDraft(programData);
			if (result != -1)
			{
				TextEditor getTextEditor = ((Editor)program.Content).GetTextEditor;
				try
				{
					getTextEditor.TextArea.TextChanged -= getTextEditor.Lexer.OnTextChanged;
					getTextEditor.EventsRemove();
					program.Loaded -= TextEditorEvents.Editor_Loaded;
					program.MouseLeftButtonUp -= TextEditorEvents.EditorName_MouseLeftButtonUp;
				}
				catch (Exception ex)
				{
					Status.Clear();
					Status.Add(ex.Message);
				}
				getTextEditor.Dispose();
			}
		}
		res = result;
	}

	private bool DoYouWantToDelete(string name)
	{
		SaveOneProgram saveOneProgram = new SaveOneProgram(MainWindowVM.GetLocalization["dSaveOne"] + " " + name + "?");
		if (saveOneProgram.ShowDialog() == true)
		{
			return true;
		}
		result = saveOneProgram.GetResult;
		return false;
	}
}
