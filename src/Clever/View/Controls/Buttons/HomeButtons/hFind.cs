using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Clever.Model.Utils;
using Clever.ViewModel;

namespace Clever.View.Controls.Buttons.HomeButtons;

public partial class hFind : UserControl, IComponentConnector
{


	public hFind()
	{
		InitializeComponent();
	}

	private void FindFile_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return && MainWindowVM.Project.Count != 0)
		{
			string key = MainWindowVM.Project.SelectedItemName();
			ProgramData programData = MainWindowVM.Project.GetDictionary()[key];
			ProgramData programData2 = MainWindowVM.Project.GetProgramData(programData.Item);
			if (programData2 != null && FindFile.Text != "")
			{
				programData2.Editor.searchManager.Find(next: true, FindFile.Text);
			}
		}
	}

}