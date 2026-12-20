using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using Clever.CommonData;
using Clever.Model.Utils;
using Clever.View.Controls;
using Clever.View.Controls.Editors;
using Clever.View.Controls.Helps;
using Clever.View.Dialogs;
using Clever.ViewModel;

namespace Clever;

public partial class MainWindow : Window, IComponentConnector
{
	private static MainWindowVM context;

	private static double _widthGrid;

	private static Grid _eidtorGrid;

	private static MainWindow _main;

	private WinterOverlay _winter;





	public static MainWindow GetContext => _main;

	public static double GetWidthGrid => _widthGrid;

	public static Grid GetEditorGrid => _eidtorGrid;

	public MainWindow()
	{
		InitializeComponent();
		base.DataContext = new MainWindowVM();
		context = (MainWindowVM)base.DataContext;
		_eidtorGrid = docGrid;
		_main = this;
		// v1.2.0: New Year decoration (snow + garland). The overlay ignores mouse input and is configured in the settings popup.
		_winter = new WinterOverlay();
		Grid.SetRowSpan(_winter, mainGrid.RowDefinitions.Count);
		Grid.SetColumnSpan(_winter, mainGrid.ColumnDefinitions.Count);
		System.Windows.Controls.Panel.SetZIndex(_winter, 5000);
		mainGrid.Children.Add(_winter);
		_winter.ApplyFromConfig();
		App.SplashScreen.Close(new TimeSpan(0, 0, 1));
	}

	/// <summary>Re-reads the winter effect settings (snow, garland, snow density) and updates the overlay live.</summary>
	public void ApplyWinterSettings()
	{
		if (_winter != null)
		{
			_winter.ApplyFromConfig();
		}
	}

	private void Window_Closing(object sender, CancelEventArgs e)
	{
		if (MainWindowVM.Project.Count == 0)
		{
			System.Windows.Application.Current.Shutdown();
		}
		bool flag = false;
		foreach (ProgramData value in MainWindowVM.Project.GetDictionary().Values)
		{
			if (value.GetHeaderChangeText != "" || value.TextChange)
			{
				value.TextChange = true;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			switch (DoYouWantToClose())
			{
			case 1:
				e.Cancel = false;
				break;
			case -1:
				e.Cancel = false;
				break;
			default:
				e.Cancel = true;
				break;
			}
		}
	}

	private int DoYouWantToClose()
	{
		if (new SaveAllPrograms(MainWindowVM.GetLocalization["dSaveAll1"] + " " + MainWindowVM.GetLocalization["dSaveAll2"]).ShowDialog() == true)
		{
			return -1;
		}
		return 0;
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		Configurations.Save();
		int id = Process.GetCurrentProcess().Id;
		Process[] processesByName = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName);
		if (processesByName.Length != 0)
		{
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				if (process.Id != id)
				{
					process.Kill();
				}
			}
		}
		base.OnClosing(e);
	}

	private void WindowWPF_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.N && e.KeyboardDevice.Modifiers == ModifierKeys.Control)
		{
			context.FileNew();
			e.Handled = true;
		}
		else if (e.Key == Key.O && e.KeyboardDevice.Modifiers == ModifierKeys.Control)
		{
			context.FileOpen();
			e.Handled = true;
		}
		else if (e.Key == Key.S && e.KeyboardDevice.Modifiers == ModifierKeys.Control)
		{
			context.FileSave();
			e.Handled = true;
		}
		else if (e.Key == Key.F4)
		{
			EV3Brick.GetEV3Brick.Compile_PreviewMouseLeftButtonDown(null, null);
		}
		else if (e.Key == Key.F5)
		{
			EV3Brick.GetEV3Brick.CompileAndRun_PreviewMouseLeftButtonDown(null, null);
		}
		else if (e.Key == Key.F6)
		{
			EV3Brick.GetEV3Brick.BrickStop_PreviewMouseLeftButtonDown(null, null);
		}
	}

	public static void WindowForm_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
		if (e.KeyCode == Keys.F4)
		{
			EV3Brick.GetEV3Brick.Compile_PreviewMouseLeftButtonDown(null, null);
		}
		else if (e.KeyCode == Keys.F5)
		{
			EV3Brick.GetEV3Brick.CompileAndRun_PreviewMouseLeftButtonDown(null, null);
		}
		else if (e.KeyCode == Keys.F6)
		{
			EV3Brick.GetEV3Brick.BrickStop_PreviewMouseLeftButtonDown(null, null);
		}
	}

	private void EditorPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		_widthGrid = docGrid.Children[0].DesiredSize.Width;
		_eidtorGrid = docGrid;
		ChangeSize();
	}

	public static void UpdateSize()
	{
		_widthGrid = _eidtorGrid.Children[0].DesiredSize.Width;
	}

	public void UpdateGridSize()
	{
		_widthGrid = docGrid.Children[0].DesiredSize.Width;
		_eidtorGrid = docGrid;
		if (_widthGrid <= 1.0)
		{
			_widthGrid = Configurations.Get.Grid_Column0.Value;
		}
	}

	public void ChangeSize()
	{
		if (MainWindowVM.ProgramNameList == null || MainWindowVM.ProgramNameList.Count == 0)
		{
			return;
		}
		double num = 150.0;
		for (int i = 0; i < MainWindowVM.ProgramNameList.Count; i++)
		{
			TabItem tabItem = MainWindowVM.ProgramNameList[i];
			EditorHeader editorHeader = (EditorHeader)tabItem.Header;
			if (i == 0 && editorHeader.GetWidth == 0.0)
			{
				num += editorHeader.GetWidth + 1.0;
			}
			else if (i > 0)
			{
				num += editorHeader.GetWidth + 1.0;
			}
			if (num <= _eidtorGrid.Children[0].DesiredSize.Width - 50.0)
			{
				tabItem.Visibility = Visibility.Visible;
				MainWindowVM.HiddenProgramButton = Visibility.Hidden;
			}
			else
			{
				tabItem.Visibility = Visibility.Collapsed;
				MainWindowVM.HiddenProgramButton = Visibility.Visible;
			}
		}
	}

}