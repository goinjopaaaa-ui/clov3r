using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Controls;
using System.Windows.Input;
using Clever.CommonData;
using Clever.Model.Utils;
using Clever.ViewModel.BaseVM;

namespace Clever.ViewModel.PanelsVM;

internal class StatusPanelVM : BaseViewModel
{
	private ObservableCollection<string> _status;

	private bool _statusMenuOpen;

	public ICommand ClearStatusCommand { get; set; }

	public string ClearStatusLine => GUILanguage.GetItem("tClearStatus");

	public ObservableCollection<string> Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
			OnPropertyChanged("Status");
		}
	}

	public bool StatusMenuOpen
	{
		get
		{
			return _statusMenuOpen;
		}
		set
		{
			_statusMenuOpen = value;
			OnPropertyChanged("StatusMenuOpen");
		}
	}

	internal StatusPanelVM()
	{
		SetSetting();
	}

	private void ClearStatus()
	{
		Status.Clear();
		StatusMenuOpen = false;
	}

	private void Status_StatusChanged(object sender, EventArgs e)
	{
		ObservableCollection<string> status = sender as ObservableCollection<string>;
		Status = status;
	}

	internal void StatusMessage_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (MainWindowVM.Project.Count == 0)
		{
			return;
		}
		string text = (string)((ListBox)sender).SelectedItem;
		if (text == null || text.IndexOf("file:") == -1 || text.IndexOf("line:") == -1 || text.IndexOf("| code:") == -1)
		{
			return;
		}
		int num = text.IndexOf("file:") + 5;
		int num2 = text.IndexOf("line:") - 1;
		int num3 = text.IndexOf("line:") + 5;
		int num4 = text.IndexOf("| code:") - 1;
		string text2 = text.Substring(num, num2 - num).Trim();
		string value = text.Substring(num3, num4 - num3).Trim();
		string name = GetName(text2);
		if (MainWindowVM.Project.GetDictionary().ContainsKey(name))
		{
			ProgramData programData = MainWindowVM.Project.GetDictionary()[name];
			programData.Item.IsSelected = true;
			programData.Editor.SelectLine(Convert.ToInt32(value) - 1);
		}
		else if (text2 != "")
		{
			if (File.Exists(text2.Replace("/", "\\")))
			{
				MainWindowVM.FileNew(text2.Replace("/", "\\"), start: false);
			}
			if (MainWindowVM.Project.GetDictionary().ContainsKey(name))
			{
				ProgramData programData2 = MainWindowVM.Project.GetDictionary()[name];
				programData2.Item.IsSelected = true;
				programData2.Editor.SelectLine(Convert.ToInt32(value) - 1);
				return;
			}
			Status.Add(MainWindowVM.GetLocalization["prepRead1"] + " " + text2.Replace("/", "\\") + " (" + name + ") " + MainWindowVM.GetLocalization["prepRead2"]);
		}
	}

	internal void StatusMessage_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		StatusMenuOpen = true;
	}

	private void SetSetting()
	{
		Status = new ObservableCollection<string>();
		Clever.CommonData.Status.Items = Status;
		Clever.CommonData.Status.StatusChanged += Status_StatusChanged;
		StatusMenuOpen = false;
		SetCommand();
	}

	private void SetCommand()
	{
		ClearStatusCommand = new RelayCommand(delegate
		{
			ClearStatus();
		}, canExecute: true);
	}

	private string GetName(string word)
	{
		int startIndex = word.Replace("/", "\\").LastIndexOf("\\") + 1;
		return word.Substring(startIndex);
	}
}
