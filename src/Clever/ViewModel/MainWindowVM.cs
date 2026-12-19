using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Clever.CommonData;
using Clever.Model.Bplus;
using Clever.Model.Intellisense;
using Clever.Model.Program;
using Clever.Model.Utils;
using Clever.View.Controls;
using Clever.View.Controls.Editors;
using Clever.View.Dialogs;
using Clever.ViewModel.BaseVM;
using Clever.ViewModel.PanelsVM;
using ScintillaNET;

namespace Clever.ViewModel;

internal class MainWindowVM : INotifyPropertyChanged
{
	public static ProjectData Project;

	public static string ext = ".bp";

	private static string currentPath = "";

	private Elements elements;

	private BPInterop interop;

	public static SearchFlags searchFlags = SearchFlags.None;

	public static bool highlightAll = false;

	private static ObservableCollection<TabItem> _programNameList;

	private static TabItem _currentProgram;

	private static ContentControl _currentInfo;

	private static string _textFind = "";

	private static ObservableCollection<string> _prgName = new ObservableCollection<string>();

	private static bool _showNumber;

	private static bool _showLine;

	private static bool _showSpace;

	private static bool _showWrap;

	private static bool _brickConnect;

	private static double _spWidth;

	private static double _spWidthCl;

	private static double _widthHelpPanel;

	private static double _heightHelpPanel;

	private static Visibility _hiddenProgramButton;

	private static Visibility _fileNewV;

	private static Visibility _fileOpenV;

	private static Visibility _fileCloseAllV;

	private static Visibility _fileSaveV;

	private static Visibility _fileSaveAllV;

	private static Visibility _fileSaveAsV;

	private static Visibility _fileDV;

	private static Visibility _editCopyV;

	private static Visibility _editCutV;

	private static Visibility _editFormatV;

	private static Visibility _editPasteV;

	private static Visibility _editRedoV;

	private static Visibility _editSelectAllV;

	private static Visibility _editShowLineV;

	private static Visibility _editShowNumberV;

	private static Visibility _editShowSpaceV;

	private static Visibility _editUndoV;

	private static Visibility _editWrapV;

	private static Visibility _editFindV;

	private static Visibility _editDV1;

	private static Visibility _editDV2;

	private static Visibility _editDV3;

	private static Visibility _editDV4;

	private static Visibility _compileV;

	private static Visibility _compileAndRunV;

	private static Visibility _connectV;

	private static Visibility _downloadV;

	private static Visibility _stopV;

	public ICommand FileNewCommand { get; set; }

	public ICommand FileOpenCommand { get; set; }

	public ICommand FileSaveCommand { get; set; }

	public ICommand FileSaveAllCommand { get; set; }

	public ICommand FileSaveAsCommand { get; set; }

	public ICommand FileCloseAllCommand { get; set; }

	public ICommand EditCopyCommand { get; set; }

	public ICommand EditPasteCommand { get; set; }

	public ICommand EditCutCommand { get; set; }

	public ICommand EditUndoCommand { get; set; }

	public ICommand EditRedoCommand { get; set; }

	public ICommand EditSelectAllCommand { get; set; }

	public ICommand EditFormatCommand { get; set; }

	public ICommand EditShowLineCommand { get; set; }

	public ICommand EditShowNumberCommand { get; set; }

	public ICommand EditShowSpaceCommand { get; set; }

	public ICommand EditWrapCommand { get; set; }

	public ICommand EditShowLineMenuCommand { get; set; }

	public ICommand EditShowNumberMenuCommand { get; set; }

	public ICommand EditShowSpaceMenuCommand { get; set; }

	public ICommand EditWrapMenuCommand { get; set; }

	public ICommand EditCommentCommand { get; set; }

	public ICommand EditUnCommentCommand { get; set; }

	public ICommand EditFoldAllCommand { get; set; }

	public ICommand EditUnFoldAllCommand { get; set; }

	public ICommand EditFoldFuncCommand { get; set; }

	public ICommand EditUnFoldFuncCommand { get; set; }

	public ICommand EditGotoLineCommand { get; set; }

	public ICommand EditAskAiCommand { get; set; }

	public ICommand CloseProgramCommand { get; set; }

	public ICommand FindCommand { get; set; }

	public ICommand GetProgramNamesCommand { get; set; }

	public ICommand AboutCommand { get; set; }

	public static ObservableCollection<TabItem> ProgramNameList
	{
		get
		{
			return _programNameList;
		}
		set
		{
			_programNameList = value;
			if (_programNameList.Count <= 1)
			{
				OnStaticPropertyChanged("ProgramNameList");
				return;
			}
			double num = 150.0;
			for (int i = 0; i < _programNameList.Count; i++)
			{
				TabItem tabItem = _programNameList[i];
				EditorHeader editorHeader = (EditorHeader)tabItem.Header;
				if (i == 0 && editorHeader.GetWidth == 0.0)
				{
					num += editorHeader.GetWidth + 1.0;
				}
				else if (i > 0)
				{
					num += editorHeader.GetWidth + 1.0;
				}
				if (num <= MainWindow.GetWidthGrid - 50.0)
				{
					tabItem.Visibility = Visibility.Visible;
					HiddenProgramButton = Visibility.Hidden;
				}
				else
				{
					tabItem.Visibility = Visibility.Collapsed;
					HiddenProgramButton = Visibility.Visible;
				}
			}
			OnStaticPropertyChanged("ProgramNameList");
		}
	}

	public static TabItem CurrentProgram
	{
		get
		{
			return _currentProgram;
		}
		set
		{
			_currentProgram = value;
			OnStaticPropertyChanged("CurrentProgram");
			if (_currentProgram != null)
			{
				BpObjects.UpdateWork = false;
				Project.UpdateColor();
				string headerName = (_currentProgram.Header as EditorHeader).HeaderName;
				if (Project.ContainsKey(headerName))
				{
					CurrentName = headerName;
					IntellisenseParser.UpdateMap(CurrentName);
				}
				else
				{
					CurrentName = "";
				}
			}
			else
			{
				CurrentName = "";
			}
		}
	}

	internal static string CurrentName { get; private set; }

	public static ContentControl CurrentInfo
	{
		get
		{
			return _currentInfo;
		}
		set
		{
			_currentInfo = value;
			OnStaticPropertyChanged("CurrentInfo");
		}
	}

	public static string TextFind
	{
		get
		{
			return _textFind;
		}
		set
		{
			_textFind = value;
			OnStaticPropertyChanged("TextFind");
		}
	}

	public static ObservableCollection<string> ProgramName
	{
		get
		{
			return _prgName;
		}
		set
		{
			_prgName = value;
			OnStaticPropertyChanged("ProgramName");
		}
	}

	public static bool ShowNumber
	{
		get
		{
			return _showNumber;
		}
		set
		{
			_showNumber = value;
			Configurations.Get.ShowNumber = _showNumber;
			OnStaticPropertyChanged("ShowNumber");
		}
	}

	public static bool ShowLine
	{
		get
		{
			return _showLine;
		}
		set
		{
			_showLine = value;
			Configurations.Get.ShowLine = _showLine;
			OnStaticPropertyChanged("ShowLine");
		}
	}

	public static bool ShowSpace
	{
		get
		{
			return _showSpace;
		}
		set
		{
			_showSpace = value;
			Configurations.Get.ShowSpace = _showSpace;
			OnStaticPropertyChanged("ShowSpace");
		}
	}

	public static bool ShowWrap
	{
		get
		{
			return _showWrap;
		}
		set
		{
			_showWrap = value;
			Configurations.Get.Wrap = _showWrap;
			OnStaticPropertyChanged("ShowWrap");
		}
	}

	public static bool BrickConnect
	{
		get
		{
			return _brickConnect;
		}
		set
		{
			_brickConnect = value;
			OnStaticPropertyChanged("BrickConnect");
		}
	}

	public static double SpWidth
	{
		get
		{
			return _spWidth;
		}
		set
		{
			_spWidth = value;
			HelperPanelVM.Get.SpWidth = value;
		}
	}

	public static double SpWidthCl
	{
		get
		{
			return _spWidthCl;
		}
		set
		{
			_spWidthCl = value;
			HelperPanelVM.Get.SpWidthCl = value;
		}
	}

	public static double WidthHelpPanel
	{
		get
		{
			return _widthHelpPanel;
		}
		set
		{
			_widthHelpPanel = value;
			HelperPanelVM.Get.WidthHelpPanel = value;
			OnStaticPropertyChanged("WidthHelpPanel");
		}
	}

	public static double HeightHelpPanel
	{
		get
		{
			return _heightHelpPanel;
		}
		set
		{
			_heightHelpPanel = value;
			HelperPanelVM.Get.HeightHelpPanel = value;
			OnStaticPropertyChanged("HeightHelpPanel");
		}
	}

	public static Dictionary<string, string> GetLocalization => GUILanguage.Items;

	public static Dictionary<string, string> GetErrors => App.Errors;

	public static Visibility HiddenProgramButton
	{
		get
		{
			return _hiddenProgramButton;
		}
		set
		{
			_hiddenProgramButton = value;
			OnStaticPropertyChanged("HiddenProgramButton");
		}
	}

	public static Visibility FileNewV
	{
		get
		{
			return _fileNewV;
		}
		set
		{
			_fileNewV = value;
			OnStaticPropertyChanged("FileNewV");
			FileDVisibility();
		}
	}

	public static Visibility FileOpenV
	{
		get
		{
			return _fileOpenV;
		}
		set
		{
			_fileOpenV = value;
			OnStaticPropertyChanged("FileOpenV");
			FileDVisibility();
		}
	}

	public static Visibility FileCloseAllV
	{
		get
		{
			return _fileCloseAllV;
		}
		set
		{
			_fileCloseAllV = value;
			OnStaticPropertyChanged("FileCloseAllV");
			FileDVisibility();
		}
	}

	public static Visibility FileSaveV
	{
		get
		{
			return _fileSaveV;
		}
		set
		{
			_fileSaveV = value;
			OnStaticPropertyChanged("FileSaveV");
			FileDVisibility();
		}
	}

	public static Visibility FileSaveAllV
	{
		get
		{
			return _fileSaveAllV;
		}
		set
		{
			_fileSaveAllV = value;
			OnStaticPropertyChanged("FileSaveAllV");
			FileDVisibility();
		}
	}

	public static Visibility FileSaveAsV
	{
		get
		{
			return _fileSaveAsV;
		}
		set
		{
			_fileSaveAsV = value;
			OnStaticPropertyChanged("FileSaveAsV");
			FileDVisibility();
		}
	}

	public static Visibility FileDV
	{
		get
		{
			return _fileDV;
		}
		set
		{
			_fileDV = value;
			OnStaticPropertyChanged("FileDV");
		}
	}

	public static Visibility EditCopyV
	{
		get
		{
			return _editCopyV;
		}
		set
		{
			_editCopyV = value;
			OnStaticPropertyChanged("EditCopyV");
			EditDV1isibility();
		}
	}

	public static Visibility EditCutV
	{
		get
		{
			return _editCutV;
		}
		set
		{
			_editCutV = value;
			OnStaticPropertyChanged("EditCutV");
			EditDV1isibility();
		}
	}

	public static Visibility EditFormatV
	{
		get
		{
			return _editFormatV;
		}
		set
		{
			_editFormatV = value;
			OnStaticPropertyChanged("EditFormatV");
			EditDV2isibility();
		}
	}

	public static Visibility EditPasteV
	{
		get
		{
			return _editPasteV;
		}
		set
		{
			_editPasteV = value;
			OnStaticPropertyChanged("EditPasteV");
			EditDV1isibility();
		}
	}

	public static Visibility EditRedoV
	{
		get
		{
			return _editRedoV;
		}
		set
		{
			_editRedoV = value;
			OnStaticPropertyChanged("EditRedoV");
			EditDV4isibility();
		}
	}

	public static Visibility EditSelectAllV
	{
		get
		{
			return _editSelectAllV;
		}
		set
		{
			_editSelectAllV = value;
			OnStaticPropertyChanged("EditSelectAllV");
			EditDV1isibility();
		}
	}

	public static Visibility EditShowLineV
	{
		get
		{
			return _editShowLineV;
		}
		set
		{
			_editShowLineV = value;
			OnStaticPropertyChanged("EditShowLineV");
			EditDV2isibility();
		}
	}

	public static Visibility EditShowNumberV
	{
		get
		{
			return _editShowNumberV;
		}
		set
		{
			_editShowNumberV = value;
			OnStaticPropertyChanged("EditShowNumberV");
			EditDV2isibility();
		}
	}

	public static Visibility EditShowSpaceV
	{
		get
		{
			return _editShowSpaceV;
		}
		set
		{
			_editShowSpaceV = value;
			OnStaticPropertyChanged("EditShowSpaceV");
			EditDV2isibility();
		}
	}

	public static Visibility EditUndoV
	{
		get
		{
			return _editUndoV;
		}
		set
		{
			_editUndoV = value;
			OnStaticPropertyChanged("EditUndoV");
			EditDV4isibility();
		}
	}

	public static Visibility EditWrapV
	{
		get
		{
			return _editWrapV;
		}
		set
		{
			_editWrapV = value;
			OnStaticPropertyChanged("EditWrapV");
			EditDV2isibility();
		}
	}

	public static Visibility EditFindV
	{
		get
		{
			return _editFindV;
		}
		set
		{
			_editFindV = value;
			OnStaticPropertyChanged("EditFindV");
			EditDV3isibility();
		}
	}

	public static Visibility EditDV1
	{
		get
		{
			return _editDV1;
		}
		set
		{
			_editDV1 = value;
			OnStaticPropertyChanged("EditDV1");
		}
	}

	public static Visibility EditDV2
	{
		get
		{
			return _editDV2;
		}
		set
		{
			_editDV2 = value;
			OnStaticPropertyChanged("EditDV2");
		}
	}

	public static Visibility EditDV3
	{
		get
		{
			return _editDV3;
		}
		set
		{
			_editDV3 = value;
			OnStaticPropertyChanged("EditDV3");
		}
	}

	public static Visibility EditDV4
	{
		get
		{
			return _editDV4;
		}
		set
		{
			_editDV4 = value;
			OnStaticPropertyChanged("EditDV4");
		}
	}

	public static Visibility CompileV
	{
		get
		{
			return _compileV;
		}
		set
		{
			_compileV = value;
			OnStaticPropertyChanged("CompileV");
		}
	}

	public static Visibility CompileAndRunV
	{
		get
		{
			return _compileAndRunV;
		}
		set
		{
			_compileAndRunV = value;
			OnStaticPropertyChanged("CompileAndRunV");
		}
	}

	public static Visibility ConnectV
	{
		get
		{
			return _connectV;
		}
		set
		{
			_connectV = value;
			OnStaticPropertyChanged("ConnectV");
		}
	}

	public static Visibility DownloadV
	{
		get
		{
			return _downloadV;
		}
		set
		{
			_downloadV = value;
			OnStaticPropertyChanged("DownloadV");
		}
	}

	public static Visibility StopV
	{
		get
		{
			return _stopV;
		}
		set
		{
			_stopV = value;
			OnStaticPropertyChanged("StopV");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public static event PropertyChangedEventHandler StaticPropertyChanged;

	public MainWindowVM()
	{
		CurrentName = "";
		Project = new ProjectData();
		BrickConnect = false;
		elements = new Elements();
		_programNameList = new ObservableCollection<TabItem>();
		FileNewCommand = new RelayCommand(delegate
		{
			FileNew();
		}, canExecute: true);
		FileOpenCommand = new RelayCommand(delegate
		{
			FileOpen();
		}, canExecute: true);
		FileSaveCommand = new RelayCommand(delegate
		{
			FileSave();
		}, canExecute: true);
		FileSaveAllCommand = new RelayCommand(delegate
		{
			FileSaveAll();
		}, canExecute: true);
		FileSaveAsCommand = new RelayCommand(delegate
		{
			FileSaveAs();
		}, canExecute: true);
		FileCloseAllCommand = new RelayCommand(delegate
		{
			FileCloseAll();
		}, canExecute: true);
		EditCopyCommand = new RelayCommand(delegate
		{
			EditCopy();
		}, canExecute: true);
		EditPasteCommand = new RelayCommand(delegate
		{
			EditPaste();
		}, canExecute: true);
		EditCutCommand = new RelayCommand(delegate
		{
			EditCut();
		}, canExecute: true);
		EditUndoCommand = new RelayCommand(delegate
		{
			EditUndo();
		}, canExecute: true);
		EditRedoCommand = new RelayCommand(delegate
		{
			EditRedo();
		}, canExecute: true);
		EditSelectAllCommand = new RelayCommand(delegate
		{
			EditSelectAll();
		}, canExecute: true);
		EditFormatCommand = new RelayCommand(delegate
		{
			EditFormat();
		}, canExecute: true);
		EditShowLineCommand = new RelayCommand(delegate
		{
			EditShowLine();
		}, canExecute: true);
		EditShowNumberCommand = new RelayCommand(delegate
		{
			EditShowNumber();
		}, canExecute: true);
		EditShowSpaceCommand = new RelayCommand(delegate
		{
			EditShowSpace();
		}, canExecute: true);
		EditWrapCommand = new RelayCommand(delegate
		{
			EditWrap();
		}, canExecute: true);
		EditShowLineMenuCommand = new RelayCommand(delegate
		{
			EditShowLineMenu();
		}, canExecute: true);
		EditShowNumberMenuCommand = new RelayCommand(delegate
		{
			EditShowNumberMenu();
		}, canExecute: true);
		EditShowSpaceMenuCommand = new RelayCommand(delegate
		{
			EditShowSpaceMenu();
		}, canExecute: true);
		EditWrapMenuCommand = new RelayCommand(delegate
		{
			EditWrapMenu();
		}, canExecute: true);
		EditCommentCommand = new RelayCommand(delegate
		{
			EditComment();
		}, canExecute: true);
		EditUnCommentCommand = new RelayCommand(delegate
		{
			EditUnComment();
		}, canExecute: true);
		EditFoldAllCommand = new RelayCommand(delegate
		{
			EditFoldAll();
		}, canExecute: true);
		EditUnFoldAllCommand = new RelayCommand(delegate
		{
			EditUnFoldAll();
		}, canExecute: true);
		EditFoldFuncCommand = new RelayCommand(delegate
		{
			EditFoldFunc();
		}, canExecute: true);
		EditUnFoldFuncCommand = new RelayCommand(delegate
		{
			EditUnFoldFunc();
		}, canExecute: true);
		EditGotoLineCommand = new RelayCommand(delegate
		{
			ShowGotoLineDialog();
		}, canExecute: true);
		EditAskAiCommand = new RelayCommand(delegate
		{
			AskAiAboutSelection();
		}, canExecute: true);
		CloseProgramCommand = new RelayCommand(delegate
		{
			CloseProgram();
		}, canExecute: true);
		FindCommand = new RelayCommand(delegate
		{
			FindText();
		}, canExecute: true);
		GetProgramNamesCommand = new RelayCommand(delegate
		{
			SetProgramName();
		}, canExecute: true);
		AboutCommand = new RelayCommand(delegate
		{
			About();
		}, canExecute: true);
		ShowNumber = Configurations.Get.ShowNumber;
		EditShowNumber();
		ShowLine = Configurations.Get.ShowLine;
		EditShowLine();
		ShowSpace = Configurations.Get.ShowSpace;
		EditShowSpace();
		ShowWrap = Configurations.Get.Wrap;
		EditWrap();
		interop = new BPInterop();
		SpWidth = 300.0;
		if (Configurations.Get.File_New)
		{
			FileNewV = Visibility.Visible;
		}
		else
		{
			FileNewV = Visibility.Collapsed;
		}
		if (Configurations.Get.File_Open)
		{
			FileOpenV = Visibility.Visible;
		}
		else
		{
			FileOpenV = Visibility.Collapsed;
		}
		if (Configurations.Get.File_CloseAll)
		{
			FileCloseAllV = Visibility.Visible;
		}
		else
		{
			FileCloseAllV = Visibility.Collapsed;
		}
		if (Configurations.Get.File_Save)
		{
			FileSaveV = Visibility.Visible;
		}
		else
		{
			FileSaveV = Visibility.Collapsed;
		}
		if (Configurations.Get.File_SaveAll)
		{
			FileSaveAllV = Visibility.Visible;
		}
		else
		{
			FileSaveAllV = Visibility.Collapsed;
		}
		if (Configurations.Get.File_SaveAs)
		{
			FileSaveAsV = Visibility.Visible;
		}
		else
		{
			FileSaveAsV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_Copy)
		{
			EditCopyV = Visibility.Visible;
		}
		else
		{
			EditCopyV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_Paste)
		{
			EditPasteV = Visibility.Visible;
		}
		else
		{
			EditPasteV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_Cut)
		{
			EditCutV = Visibility.Visible;
		}
		else
		{
			EditCutV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_Undo)
		{
			EditUndoV = Visibility.Visible;
		}
		else
		{
			EditUndoV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_Redo)
		{
			EditRedoV = Visibility.Visible;
		}
		else
		{
			EditRedoV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_SelectAll)
		{
			EditSelectAllV = Visibility.Visible;
		}
		else
		{
			EditSelectAllV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_Format)
		{
			EditFormatV = Visibility.Visible;
		}
		else
		{
			EditFormatV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_ShowLine)
		{
			EditShowLineV = Visibility.Visible;
		}
		else
		{
			EditShowLineV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_ShowNumber)
		{
			EditShowNumberV = Visibility.Visible;
		}
		else
		{
			EditShowNumberV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_ShowSpace)
		{
			EditShowSpaceV = Visibility.Visible;
		}
		else
		{
			EditShowSpaceV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_Wrap)
		{
			EditWrapV = Visibility.Visible;
		}
		else
		{
			EditWrapV = Visibility.Collapsed;
		}
		if (Configurations.Get.Edit_Find)
		{
			EditFindV = Visibility.Visible;
		}
		else
		{
			EditFindV = Visibility.Collapsed;
		}
		if (Configurations.Get.Brick_Compile)
		{
			CompileV = Visibility.Visible;
		}
		else
		{
			CompileV = Visibility.Collapsed;
		}
		if (Configurations.Get.Brick_CompileAndRun)
		{
			CompileAndRunV = Visibility.Visible;
		}
		else
		{
			CompileAndRunV = Visibility.Collapsed;
		}
		if (Configurations.Get.Brick_Connect)
		{
			ConnectV = Visibility.Visible;
		}
		else
		{
			ConnectV = Visibility.Collapsed;
		}
		if (Configurations.Get.Brick_Download)
		{
			DownloadV = Visibility.Visible;
		}
		else
		{
			DownloadV = Visibility.Collapsed;
		}
		if (Configurations.Get.Brick_Stop)
		{
			StopV = Visibility.Visible;
		}
		else
		{
			StopV = Visibility.Collapsed;
		}
		HiddenProgramButton = Visibility.Hidden;
		IntellisenseParser.Install();
		Topmost();
	}

	private static void Topmost()
	{
		Application.Current.MainWindow.Topmost = true;
		Application.Current.MainWindow.Topmost = false;
	}

	private static void StartNewServer()
	{
		new CleverServer().Start();
	}

	public void FileNew()
	{
		MainWindow.UpdateSize();
		string name = "";
		string path = "";
		TabItem tabItem = new NewTabItem().Create(Project.GetDictionary(), out name, out path);
		if (tabItem == null)
		{
			return;
		}
		ProgramData programData = new ProgramData();
		programData.OldName = name;
		programData.ClosedName = name;
		programData.Name = name;
		programData.Path = path;
		programData.FullPath = Path.Combine(path, name);
		programData.Item = tabItem;
		programData.TextChange = false;
		if (Project.Add(name, programData))
		{
			ObservableCollection<TabItem> observableCollection = new ObservableCollection<TabItem>();
			observableCollection.Add(programData.Item);
			foreach (TabItem programName in ProgramNameList)
			{
				programName.Style = (System.Windows.Style)Application.Current.Resources["NextTabItem"];
				observableCollection.Add(programName);
			}
			ProgramNameList = observableCollection;
			CurrentProgram = programData.Item;
		}
		ButtonsPanel.GetFilePopup.IsOpen = false;
	}

	public static void FileNew(string path, bool start)
	{
		ProgramData programData = null;
		bool textChange = false;
		if (CurrentProgram != null)
		{
			programData = Project.GetProgramData(CurrentProgram);
			textChange = programData.TextChange;
		}
		FileInfo fileInfo = new FileInfo(path);
		if (Project.ContainsKey(fileInfo.Name))
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(GetLocalization["prgFindName1"] + " " + fileInfo.Name + " " + GetLocalization["prgFindName2"]);
			Topmost();
			if (start)
			{
				StartNewServer();
			}
			return;
		}
		if (fileInfo.Extension != ext && fileInfo.Extension != ".bpm" && fileInfo.Extension != ".bpi")
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(GetLocalization["prgInvalidExt1"] + " " + fileInfo.Extension + " " + GetLocalization["prgInvalidExt2"]);
			Topmost();
			if (start)
			{
				StartNewServer();
			}
			return;
		}
		if (Project != null && Project.Count != 0)
		{
			MainWindow.UpdateSize();
		}
		string text = File.ReadAllText(path);
		TabItem item = new NewTabItem().Create(Project.GetDictionary(), text, fileInfo.Name);
		ProgramData programData2 = new ProgramData();
		programData2.OldName = fileInfo.Name;
		programData2.ClosedName = fileInfo.Name;
		programData2.Name = fileInfo.Name;
		programData2.Path = fileInfo.DirectoryName;
		programData2.FullPath = fileInfo.FullName;
		programData2.Item = item;
		programData2.TextChange = false;
		currentPath = fileInfo.FullName;
		if (Project.Add(programData2.Name, programData2))
		{
			ObservableCollection<TabItem> observableCollection = new ObservableCollection<TabItem>();
			observableCollection.Add(programData2.Item);
			foreach (TabItem programName in ProgramNameList)
			{
				programName.Style = (System.Windows.Style)Application.Current.Resources["NextTabItem"];
				observableCollection.Add(programName);
			}
			ProgramNameList = observableCollection;
			CurrentProgram = programData2.Item;
		}
		if (programData != null)
		{
			programData.TextChange = textChange;
		}
		Topmost();
		if (start)
		{
			StartNewServer();
		}
	}

	public static void FindAndReplaceFile(string name, string path)
	{
		string text = "~" + name;
		if (Project.ContainsKey(text))
		{
			ProgramData programData = Project.GetDictionary()[text];
			if (programData.FullPath == path + text.Replace(ext, "") + "\\" + text)
			{
				string text2 = File.ReadAllText(programData.FullPath);
				programData.Editor.TextArea.Text = text2;
				programData.TextChange = false;
			}
		}
		Project.GetProgramData(CurrentProgram).TextChange = false;
	}

	/// <summary>Creates a tab from a recovery draft (used by the startup draft recovery dialog).</summary>
	public static bool RestoreDraft(AutoSaveService.DraftInfo draft)
	{
		if (draft == null || Project == null)
		{
			return false;
		}
		try
		{
			MainWindow.UpdateSize();
			string name = draft.Name;
			if (string.IsNullOrWhiteSpace(name) || Project.ContainsKey(name))
			{
				return false;
			}
			if (IntellisenseParser.Data.ContainsKey(name))
			{
				IntellisenseParser.Data.Remove(name);
			}
			TabItem item = new NewTabItem().Create(Project.GetDictionary(), draft.Text, name);
			ProgramData programData = new ProgramData();
			programData.OldName = name;
			programData.ClosedName = name;
			programData.Name = name;
			programData.Path = (string.IsNullOrEmpty(draft.OriginalPath) ? "" : Path.GetDirectoryName(draft.OriginalPath));
			programData.FullPath = "";
			programData.Item = item;
			programData.TextChange = false;
			programData.FullPath = (draft.OriginalPath ?? "");
			if (Project.Add(name, programData))
			{
				ObservableCollection<TabItem> list = new ObservableCollection<TabItem>();
				list.Add(programData.Item);
				foreach (TabItem programName in ProgramNameList)
				{
					programName.Style = (System.Windows.Style)Application.Current.Resources["NextTabItem"];
					list.Add(programName);
				}
				ProgramNameList = list;
				CurrentProgram = programData.Item;
				programData.TextChange = true;
				AutoSaveService.DeleteDraft(draft);
				return true;
			}
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
		return false;
	}

	public void FileOpen()
	{
		try
		{
			MainWindow.UpdateSize();
			string name = "";
			string directory = "";
			string fullPath = "";
			bool flag = false;
			ProgramData programData = ((CurrentProgram == null) ? null : Project.GetProgramData(CurrentProgram));
			if (programData != null && programData.TextChange)
			{
				flag = true;
			}
			string text = new OpenFile().Open(currentPath, out fullPath, out directory, out name);
			if (text != null)
			{
				if (Project.Count > 0 && Project.ContainsKey(name))
				{
					Clever.CommonData.Status.Clear();
					Clever.CommonData.Status.Add(GetLocalization["prgFindName1"] + " " + name + " " + GetLocalization["prgFindName2"]);
					return;
				}
				if (IntellisenseParser.Data.ContainsKey(name))
				{
					IntellisenseParser.Data.Remove(name);
				}
				TabItem item = new NewTabItem().Create(Project.GetDictionary(), text, name);
				ProgramData programData2 = new ProgramData();
				programData2.OldName = name;
				programData2.ClosedName = name;
				programData2.Name = name;
				programData2.Path = directory;
				programData2.FullPath = fullPath;
				programData2.Item = item;
				programData2.TextChange = false;
				if (Project.Add(programData2.Name, programData2))
				{
					ObservableCollection<TabItem> observableCollection = new ObservableCollection<TabItem>();
					observableCollection.Add(programData2.Item);
					foreach (TabItem programName in ProgramNameList)
					{
						programName.Style = (System.Windows.Style)Application.Current.Resources["NextTabItem"];
						observableCollection.Add(programName);
					}
					ProgramNameList = observableCollection;
					CurrentProgram = programData2.Item;
					if (!flag && programData != null)
					{
						programData.TextChange = false;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
		ButtonsPanel.GetFilePopup.IsOpen = false;
	}

	public void FileSave()
	{
		if (ProgramNameList.Count == 0)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(GetLocalization["prgNotPrograms"]);
			return;
		}
		try
		{
			if (Project.SelectedItemName() != "")
			{
				ProgramData programData = Project.GetProgramData(CurrentProgram);
				if (programData != null && programData.FullPath != "")
				{
					new SaveFile().Save(programData);
					AutoSaveService.DeleteDraft(programData);
					programData.TextChange = false;
				}
				else
				{
					FileSaveAsOther();
				}
			}
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
		ButtonsPanel.GetFilePopup.IsOpen = false;
	}

	public static void SaveAllAndClose()
	{
		if (ProgramNameList.Count == 0)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(GetLocalization["prgNotPrograms"]);
			return;
		}
		try
		{
			foreach (TabItem programName in ProgramNameList)
			{
				ProgramData programData = Project.GetProgramData(programName);
				if ((programData == null || !programData.TextChange) && !(programData.GetHeaderChangeText != ""))
				{
					continue;
				}
				if (programData.FullPath != "")
				{
					new SaveFile().Save(programData);
				}
				else
				{
					string text = "";
					for (int i = programData.Name.IndexOf('.'); i < programData.Name.Length; i++)
					{
						text += programData.Name[i];
					}
					new SaveFile().Save(programData.Editor.TextArea.Text, programData.Name, text);
				}
				AutoSaveService.DeleteDraft(programData);
				programData.TextChange = false;
			}
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
	}

	private void FileSaveAll()
	{
		if (ProgramNameList.Count == 0)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(GetLocalization["prgNotPrograms"]);
			return;
		}
		try
		{
			foreach (TabItem programName in ProgramNameList)
			{
				ProgramData programData = Project.GetProgramData(programName);
				if (programData == null)
				{
					continue;
				}
				if (programData.FullPath != "")
				{
					new SaveFile().Save(programData);
					AutoSaveService.DeleteDraft(programData);
					programData.TextChange = false;
					continue;
				}
				string text = "";
				for (int i = programData.Name.IndexOf('.'); i < programData.Name.Length; i++)
				{
					text += programData.Name[i];
				}
				string text2 = new SaveFile().Save(programData.Editor.TextArea.Text, programData.Name, text);
				if (text2 != "")
				{
					FileInfo fileInfo = new FileInfo(text2);
					string name = programData.Name;
					Project.Remove(name);
					AutoSaveService.DeleteDraftByName(name);
					ProgramData programData2 = new ProgramData
					{
						Item = programName
					};
					programData2.Name = fileInfo.Name;
					programData2.Path = fileInfo.DirectoryName;
					programData2.FullPath = fileInfo.FullName;
					programData2.TextChange = false;
					Project.Add(programData2.Name, programData2);
					currentPath = fileInfo.FullName;
				}
			}
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
		ButtonsPanel.GetFilePopup.IsOpen = false;
	}

	private void FileSaveAs()
	{
		if (ProgramNameList.Count == 0)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(GetLocalization["prgNotPrograms"]);
			return;
		}
		try
		{
			ProgramData programData = Project.GetProgramData(CurrentProgram);
			string text = "";
			for (int i = programData.Name.IndexOf('.'); i < programData.Name.Length; i++)
			{
				text += programData.Name[i];
			}
			string text2 = new SaveFile().Save(programData.Editor.TextArea.Text, programData.Name, "");
			if (text2 != "")
			{
				FileInfo fileInfo = new FileInfo(text2);
				string name = programData.Name;
				Project.Remove(name);
				AutoSaveService.DeleteDraftByName(name);
				ProgramData programData2 = new ProgramData
				{
					Item = CurrentProgram
				};
				programData2.Name = fileInfo.Name;
				programData2.Path = fileInfo.DirectoryName;
				programData2.FullPath = fileInfo.FullName;
				programData2.TextChange = false;
				Project.Add(programData2.Name, programData2);
				currentPath = fileInfo.FullName;
			}
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
		ButtonsPanel.GetFilePopup.IsOpen = false;
	}

	private void FileSaveAsOther()
	{
		if (ProgramNameList.Count == 0)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(GetLocalization["prgNotPrograms"]);
			return;
		}
		try
		{
			ProgramData programData = Project.GetProgramData(CurrentProgram);
			string text = "";
			for (int i = programData.Name.IndexOf('.'); i < programData.Name.Length; i++)
			{
				text += programData.Name[i];
			}
			string text2 = new SaveFile().Save(programData.Editor.TextArea.Text, programData.Name, text);
			if (text2 != "")
			{
				FileInfo fileInfo = new FileInfo(text2);
				string name = programData.Name;
				Project.Remove(name);
				AutoSaveService.DeleteDraftByName(name);
				ProgramData programData2 = new ProgramData
				{
					Item = CurrentProgram
				};
				programData2.Name = fileInfo.Name;
				programData2.Path = fileInfo.DirectoryName;
				programData2.FullPath = fileInfo.FullName;
				programData2.TextChange = false;
				Project.Add(programData2.Name, programData2);
				currentPath = fileInfo.FullName;
			}
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
		ButtonsPanel.GetFilePopup.IsOpen = false;
	}

	public void EditCopy()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.Copy();
			programData.Menu.IsOpen = false;
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	public void EditPaste()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.Paste();
			programData.Menu.IsOpen = false;
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	public void EditCut()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.Cut();
			programData.Menu.IsOpen = false;
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	public void EditUndo()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.Undo();
			programData.Menu.IsOpen = false;
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	public void EditRedo()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.Redo();
			programData.Menu.IsOpen = false;
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	private void EditSelectAll()
	{
		highlightAll = true;
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.SelectAll();
			programData.Menu.IsOpen = false;
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	private void EditFormat()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.Lexer.Format();
			programData.Menu.IsOpen = false;
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	private void EditShowLine()
	{
		if (ProgramNameList.Count > 0)
		{
			foreach (TabItem programName in ProgramNameList)
			{
				ProgramData programData = Project.GetProgramData(programName);
				if (programData != null)
				{
					programData.Editor.IndentationGuides = (ShowLine ? IndentView.LookBoth : IndentView.None);
				}
			}
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	private void EditShowNumber()
	{
		if (ProgramNameList.Count > 0)
		{
			foreach (TabItem programName in ProgramNameList)
			{
				ProgramData programData = Project.GetProgramData(programName);
				if (programData != null)
				{
					programData.Editor.TextArea.Margins[1].Width = (ShowNumber ? Math.Max(50, 10 * (int)Math.Log10(programData.Editor.TextArea.Lines.Count)) : 0);
				}
			}
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	private void EditShowSpace()
	{
		if (ProgramNameList.Count > 0)
		{
			foreach (TabItem programName in ProgramNameList)
			{
				ProgramData programData = Project.GetProgramData(programName);
				if (programData != null)
				{
					programData.Editor.ViewWhitespace = (ShowSpace ? WhitespaceMode.VisibleAlways : WhitespaceMode.Invisible);
				}
			}
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	private void EditWrap()
	{
		if (ProgramNameList.Count > 0)
		{
			foreach (TabItem programName in ProgramNameList)
			{
				ProgramData programData = Project.GetProgramData(programName);
				if (programData != null)
				{
					programData.Editor.WrapMode = (ShowWrap ? WrapMode.Whitespace : WrapMode.None);
				}
			}
		}
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	private void FindText()
	{
		FindNext();
		ButtonsPanel.GetEditPopup.IsOpen = false;
	}

	private void EditComment()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.Comment(bComment: true);
			programData.Menu.IsOpen = false;
		}
	}

	private void EditUnComment()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.Comment(bComment: false);
			programData.Menu.IsOpen = false;
		}
	}

	public void GotoLineDialog(TextEditor editor)
	{
		if (editor == null)
		{
			return;
		}
		try
		{
			int maxLine = Math.Max(1, editor.TextArea.Lines.Count);
			GotoLineWindow dlg = new GotoLineWindow(editor.TextArea.CurrentLine + 1, maxLine);
			MainWindow main = MainWindow.GetContext;
			if (main != null && main.IsVisible)
			{
				dlg.Owner = main;
			}
			if (dlg.ShowDialog() == true)
			{
				editor.GotoLine(dlg.LineNumber);
			}
		}
		catch
		{
		}
	}

	private void ShowGotoLineDialog()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Menu.IsOpen = false;
			GotoLineDialog(programData.Editor);
		}
	}

	public void AskAiAboutSelection()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		string code = "";
		if (programData != null)
		{
			try
			{
				code = programData.Editor.TextArea.SelectedText;
			}
			catch
			{
			}
			programData.Menu.IsOpen = false;
		}
		Clever.AI.AiChatWindow.AskAbout(code);
	}

	private void EditFoldAll()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.FoldAll();
			programData.Menu.IsOpen = false;
		}
	}

	private void EditUnFoldAll()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.FoldAll();
			programData.Menu.IsOpen = false;
		}
	}

	private void EditFoldFunc()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.FoldFunc();
			programData.Menu.IsOpen = false;
		}
	}

	private void EditUnFoldFunc()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null)
		{
			programData.Editor.FoldFunc();
			programData.Menu.IsOpen = false;
		}
	}

	public void FindNext()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null && TextFind != "")
		{
			programData.Editor.searchManager.Find(next: true, TextFind);
		}
	}

	private void FindPrevious()
	{
		ProgramData programData = Project.GetProgramData(CurrentProgram);
		if (programData != null && TextFind != "")
		{
			programData.Editor.searchManager.Find(next: false, TextFind);
		}
	}

	private void FileCloseAll()
	{
		if (ProgramNameList.Count == 0)
		{
			return;
		}
		try
		{
			int res = 0;
			ObservableCollection<TabItem> observableCollection = new ObservableCollection<TabItem>();
			foreach (TabItem programName in ProgramNameList)
			{
				string name = Project.GetProgramData(programName).Name;
				new CloseProgram().CloseAll(ProgramNameList, name, out res);
				if (res == -1)
				{
					observableCollection.Add(programName);
				}
				else
				{
					Project.Remove(name);
				}
			}
			if (observableCollection.Count > 0)
			{
				observableCollection[0].Style = (System.Windows.Style)Application.Current.Resources["FirstTabItem"];
				ProgramNameList = observableCollection;
				CurrentProgram = observableCollection[0];
			}
			else
			{
				CurrentProgram = null;
				ProgramNameList.Clear();
				IntellisenseParser.Data.Clear();
			}
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
		ButtonsPanel.GetFilePopup.IsOpen = false;
	}

	private void CloseProgram()
	{
		try
		{
			int res = 0;
			ObservableCollection<TabItem> programNameList = ProgramNameList;
			string closeName = EditorHeader.CloseName;
			ProgramNameList = new CloseProgram().Close(programNameList, closeName, out res);
			if (res == 0)
			{
				Project.Remove(closeName);
			}
			if (ProgramNameList.Count > 0)
			{
				CurrentProgram = ProgramNameList[0];
				ProgramNameList[0].Style = (System.Windows.Style)Application.Current.Resources["FirstTabItem"];
			}
			else
			{
				IntellisenseParser.Data.Clear();
			}
			EditorPanel.GetPopup.IsOpen = false;
		}
		catch (Exception ex)
		{
			Clever.CommonData.Status.Clear();
			Clever.CommonData.Status.Add(ex.Message);
		}
	}

	private static void FileDVisibility()
	{
		if (FileNewV != 0 && FileOpenV != 0 && FileCloseAllV != 0 && FileSaveV != 0 && FileSaveAllV != 0 && FileSaveAsV != 0)
		{
			FileDV = Visibility.Collapsed;
		}
		else
		{
			FileDV = Visibility.Visible;
		}
	}

	private static void EditDV1isibility()
	{
		if (_editSelectAllV != 0 && EditCopyV != 0 && EditPasteV != 0 && EditCutV != 0)
		{
			EditDV1 = Visibility.Collapsed;
		}
		else
		{
			EditDV1 = Visibility.Visible;
		}
	}

	private static void EditDV2isibility()
	{
		if (EditShowLineV != 0 && EditShowNumberV != 0 && EditShowSpaceV != 0 && EditWrapV != 0 && EditFormatV != 0)
		{
			EditDV2 = Visibility.Collapsed;
		}
		else
		{
			EditDV2 = Visibility.Visible;
		}
	}

	private static void EditDV3isibility()
	{
		if (EditFindV != 0)
		{
			EditDV3 = Visibility.Collapsed;
		}
		else
		{
			EditDV3 = Visibility.Visible;
		}
	}

	private static void EditDV4isibility()
	{
		if (EditUndoV != 0 && EditRedoV != 0)
		{
			EditDV4 = Visibility.Collapsed;
		}
		else
		{
			EditDV4 = Visibility.Visible;
		}
	}

	private void EditShowLineMenu()
	{
		ShowLine = !ShowLine;
		EditShowLine();
	}

	private void EditShowNumberMenu()
	{
		ShowNumber = !ShowNumber;
		EditShowNumber();
	}

	private void EditShowSpaceMenu()
	{
		ShowSpace = !ShowSpace;
		EditShowSpace();
	}

	private void EditWrapMenu()
	{
		ShowWrap = !ShowWrap;
		EditWrap();
	}

	private static void SetProgramName()
	{
		StackPanel stackPanel = new StackPanel();
		ScrollViewer scrollViewer = new ScrollViewer();
		scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
		scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
		for (int i = 0; i < ProgramNameList.Count; i++)
		{
			TabItem tabItem = ProgramNameList[i];
			if (tabItem.Visibility != 0)
			{
				ProgramNamePanel programNamePanel = new ProgramNamePanel();
				string name = Project.GetProgramData(tabItem).Name;
				programNamePanel.HeaderName = name;
				programNamePanel.GetTextBlock.PreviewMouseLeftButtonDown += Cbi_PreviewMouseLeftButtonDown;
				if (i == 0)
				{
					programNamePanel.GetBorder.BorderThickness = new Thickness(0.0, 0.0, 0.0, 0.5);
				}
				else if (i == ProgramNameList.Count - 1)
				{
					programNamePanel.GetBorder.BorderThickness = new Thickness(0.0, 0.5, 0.0, 0.0);
				}
				if (ProgramNameList.Count == 1)
				{
					programNamePanel.GetBorder.BorderThickness = new Thickness(0.0, 0.0, 0.0, 0.0);
				}
				stackPanel.Children.Add(programNamePanel);
			}
		}
		scrollViewer.Content = stackPanel;
		if (ProgramNameList.Count > 20)
		{
			EditorPanel.GetPopup.Width = 200.0;
			EditorPanel.GetPopup.HorizontalOffset = -200.0;
		}
		else
		{
			EditorPanel.GetPopup.Width = 180.0;
			EditorPanel.GetPopup.HorizontalOffset = -180.0;
		}
		EditorPanel.GetPopup.Child = scrollViewer;
		EditorPanel.GetPopup.IsOpen = true;
	}

	private static void Cbi_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (ProgramNameList.Count < 2)
		{
			return;
		}
		string text = ((TextBlock)sender).Text;
		int num = ProgramNameList.IndexOf(Project.GetDictionary()[text].Item);
		TabItem tabItem = ProgramNameList[num];
		TabItem tabItem2 = ProgramNameList[0];
		Visibility visibility = tabItem2.Visibility;
		Visibility visibility2 = tabItem.Visibility;
		tabItem2.Visibility = visibility2;
		tabItem.Visibility = visibility;
		ObservableCollection<TabItem> observableCollection = new ObservableCollection<TabItem>();
		tabItem.Style = (System.Windows.Style)Application.Current.Resources["FirstTabItem"];
		observableCollection.Add(tabItem);
		for (int i = 0; i < ProgramNameList.Count; i++)
		{
			if (i != num)
			{
				TabItem tabItem3 = ProgramNameList[i];
				tabItem3.Style = (System.Windows.Style)Application.Current.Resources["NextTabItem"];
				observableCollection.Add(tabItem3);
			}
		}
		ProgramNameList = observableCollection;
		ProgramNameList[0].IsSelected = true;
		CurrentProgram = ProgramNameList[0];
		EditorPanel.GetPopup.IsOpen = false;
	}

	private void About()
	{
		new About().ShowDialog();
	}

	public void OnPropertyChanged([CallerMemberName] string prop = "")
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(prop));
		}
	}

	private static void OnStaticPropertyChanged(string propertyName)
	{
		MainWindowVM.StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(propertyName));
	}
}
