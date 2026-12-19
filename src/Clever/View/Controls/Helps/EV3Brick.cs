using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Clever.Brick;
using Clever.Brick.Communication;
using Clever.Brick.Utils;
using Clever.CommonData;
using Clever.Model.Program;
using Clever.Model.Utils;
using Clever.View.Controls.Buttons.BrickButtons;
using Clever.View.Controls.Buttons.CompileButtons;
using Clever.View.Controls.Buttons.HomeButtons;
using Clever.ViewModel;
using Interpreter;
using Microsoft.Win32;

namespace Clever.View.Controls.Helps;

public partial class EV3Brick : UserControl, IComponentConnector
{
	private EV3Connection connection;

	private static EV3Brick _ev3Brick;

	private static Popup _menuPopup;

	private double width;

	private double w1;

	private double w2;

	private double w3;

	private string ev3path;

	private byte[] ev3fileB;

	private string ev3fileS = "";

	private string ev3fileName = "";

	private string downloadPath = "";
























	public static string ProjectFolder { get; set; }

	public static string ProjectPath { get; set; }

	public static EV3Brick GetEV3Brick => _ev3Brick;

	public static Popup GetMenurPopup => _menuPopup;

	public EV3Brick()
	{
		InitializeComponent();
		ProjectFolder = "";
		ev3path = "/home/root/lms2012/prjs/";
		EV3Path.Text = ev3path;
		connection = null;
		width = 390.0;
		GetNewSize();
		AdjustDisabledStates();
		_ev3Brick = this;
		_menuPopup = menuPopup;
		ThemeManager.ThemeChanged += OnThemeChanged;
	}

	private void OnThemeChanged()
	{
		try
		{
			AdjustDisabledStates();
		}
		catch
		{
		}
	}

	private void DeviceName_focuslost(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (connection == null || !connection.IsOpen() || EV3DeviceName.Text.Length <= 0)
		{
			return;
		}
		try
		{
			SetEV3DeviceName(EV3DeviceName.Text);
			ReadEV3DeviceName();
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void DeviceName_keydown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			EV3Directory.Focus();
		}
	}

	private void EV3Directory_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			DirectoryEntry directoryEntry = (DirectoryEntry)EV3Directory.SelectedItem;
			if (directoryEntry != null && directoryEntry.IsDirectory)
			{
				string text = ev3path + directoryEntry.FileName + "/";
				if (!text.Equals("/proc/"))
				{
					ev3path = text;
					EV3Path.Text = text;
					ReadEV3Directory(resetposition: true);
				}
			}
			AdjustDisabledStates();
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Status.Add(MainWindowVM.GetLocalization["brkRetryConnect"]);
			Reconnect();
		}
	}

	public static EV3Connection GetSharedConnection()
	{
		try
		{
			EV3Brick brick = _ev3Brick;
			if (brick != null && brick.connection != null && brick.connection.IsOpen())
			{
				return brick.connection;
			}
		}
		catch
		{
		}
		return null;
	}

	private void Reconnect()
	{
		EV3MonitorService.ReleaseForBrick();
		if (connection != null)
		{
			connection.Close();
			connection = null;
		}
		MainWindowVM.BrickConnect = false;
		EV3Directory.Visibility = Visibility.Hidden;
		BrickNotFound.Visibility = Visibility.Visible;
		ev3path = "/home/root/lms2012/prjs/";
		EV3Path.Text = ev3path;
		EV3Directory.Items.Clear();
		try
		{
			connection = ConnectionFinder.CreateConnection(isUIThread: true, automaticallyUseSingleUSB: true);
			ReadEV3Directory(resetposition: true);
			ReadEV3DeviceName();
			MainWindowVM.BrickConnect = true;
		}
		catch (Exception)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkNotFound"]);
			MainWindowVM.BrickConnect = false;
		}
		EV3Directory.Visibility = Visibility.Visible;
		BrickNotFound.Visibility = Visibility.Hidden;
		AdjustDisabledStates();
	}

	private void AdjustDisabledStates()
	{
		if (connection != null && connection.IsOpen())
		{
			DirectoryEntry directoryEntry = (DirectoryEntry)EV3Directory.SelectedItem;
			CompileAndRun.IsEnabled = true;
			EV3NavigateUp.IsEnabled = !ev3path.Equals("/");
			EV3NavigateUp2.IsEnabled = !ev3path.Equals("/");
			BrickNotFound.Visibility = Visibility.Hidden;
			DeleteFile.IsEnabled = (directoryEntry != null && !directoryEntry.IsDirectory) || (EV3Directory.Items.Count == 0 && ev3path.Length > 1);
			NewFolder.IsEnabled = true;
			Upload.IsEnabled = directoryEntry != null && !directoryEntry.IsDirectory;
			Preview.IsEnabled = directoryEntry != null && !directoryEntry.IsDirectory;
			Download.IsEnabled = true;
			RunFile.IsEnabled = directoryEntry?.IsRunable ?? false;
			EV3DeviceName.IsReadOnly = false;
			EV3NavigateUp.Visibility = Visibility.Visible;
			EV3Path.Visibility = Visibility.Visible;
			EV3DeviceName.Foreground = ThemeManager.IsDark ? ThemeManager.Brush("th_text") : new SolidColorBrush(Color.FromRgb(0, 0, 0));
			StopPrg.IsEnabled = true;
			ButtonCompileAndRun.GetButton.IsEnabled = CompileAndRun.IsEnabled;
			ButtonDownload.GetButton.IsEnabled = Download.IsEnabled;
			ButtonStop.GetButton.IsEnabled = StopPrg.IsEnabled;
			hButtonCompileAndRun.GetButton.IsEnabled = CompileAndRun.IsEnabled;
			hButtonDownload.GetButton.IsEnabled = Download.IsEnabled;
			hButtonStop.GetButton.IsEnabled = StopPrg.IsEnabled;
		}
		else
		{
			CompileAndRun.IsEnabled = false;
			EV3NavigateUp.IsEnabled = false;
			EV3NavigateUp2.IsEnabled = false;
			BrickNotFound.Visibility = Visibility.Visible;
			DeleteFile.IsEnabled = false;
			NewFolder.IsEnabled = false;
			Upload.IsEnabled = false;
			RunFile.IsEnabled = false;
			Preview.IsEnabled = false;
			Download.IsEnabled = false;
			Compile.IsEnabled = true;
			EV3SwitchDevice.IsEnabled = true;
			EV3DeviceName.IsReadOnly = true;
			EV3NavigateUp.Visibility = Visibility.Hidden;
			EV3Path.Visibility = Visibility.Hidden;
			EV3DeviceName.Text = MainWindowVM.GetLocalization["tBrkNotFound"];
			EV3DeviceName.Foreground = ThemeManager.IsDark ? ThemeManager.Brush("th_text_muted") : new SolidColorBrush(Color.FromRgb(179, 179, 179));
			StopPrg.IsEnabled = false;
			ButtonCompileAndRun.GetButton.IsEnabled = CompileAndRun.IsEnabled;
			ButtonDownload.GetButton.IsEnabled = Download.IsEnabled;
			ButtonStop.GetButton.IsEnabled = StopPrg.IsEnabled;
			hButtonCompileAndRun.GetButton.IsEnabled = CompileAndRun.IsEnabled;
			hButtonDownload.GetButton.IsEnabled = Download.IsEnabled;
			hButtonStop.GetButton.IsEnabled = StopPrg.IsEnabled;
		}
	}

	public void EV3SwitchDevice_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		Status.Clear();
		if (connection != null && connection.IsOpen())
		{
			connection.Close();
			connection = null;
			AdjustDisabledStates();
			MainWindowVM.BrickConnect = false;
			Status.Add(MainWindowVM.GetLocalization["brkOff"]);
			EV3Directory.Items.Clear();
			return;
		}
		try
		{
			Status.Add(MainWindowVM.GetLocalization["brkConnect"]);
			EV3MonitorService.ReleaseForBrick();
			connection = ConnectionFinder.CreateConnection(isUIThread: true, automaticallyUseSingleUSB: true);
			ReadEV3Directory(resetposition: true);
			ReadEV3DeviceName();
			AdjustDisabledStates();
			MainWindowVM.BrickConnect = true;
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			MainWindowVM.BrickConnect = false;
		}
		Status.Clear();
		if (connection != null)
		{
			Status.Add(MainWindowVM.GetLocalization["brkConnectYes"]);
		}
		else
		{
			Status.Add(MainWindowVM.GetLocalization["brkConnectNo"]);
		}
		ButtonsPanel.GetBrickPopup.IsOpen = false;
	}

	private void DeleteFile_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		if (EV3Directory.Items.Count == 0 && ev3path.Length > 1)
		{
			try
			{
				DeleteCurrentEV3Directory();
				int num = ev3path.LastIndexOf('/', ev3path.Length - 2);
				if (num >= 0)
				{
					ev3path = ev3path.Substring(0, num + 1);
					EV3Path.Text = ev3path;
				}
				ReadEV3Directory(resetposition: true);
				AdjustDisabledStates();
				return;
			}
			catch (Exception ex)
			{
				Status.Clear();
				Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
				Reconnect();
				return;
			}
		}
		List<DirectoryEntry> list = new List<DirectoryEntry>();
		foreach (DirectoryEntry selectedItem in EV3Directory.SelectedItems)
		{
			if (selectedItem != null && !selectedItem.IsDirectory)
			{
				list.Add(selectedItem);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		try
		{
			foreach (DirectoryEntry item in list)
			{
				DeleteEV3File(item.FileName);
			}
			ReadEV3Directory(resetposition: false);
			AdjustDisabledStates();
		}
		catch (Exception ex2)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex2.Message);
			Reconnect();
		}
	}

	private void NewFolder_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		QuestionBox questionBox = new QuestionBox(MainWindowVM.GetLocalization["dNameNewFolder"]);
		if (questionBox.ShowDialog() != true)
		{
			return;
		}
		string answer = questionBox.Answer;
		if (!checkFileName(answer))
		{
			return;
		}
		try
		{
			CreateEV3Directory(answer);
			ReadEV3Directory(resetposition: false);
			AdjustDisabledStates();
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void Upload_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		List<DirectoryEntry> list = new List<DirectoryEntry>();
		foreach (DirectoryEntry selectedItem in EV3Directory.SelectedItems)
		{
			if (selectedItem != null && !selectedItem.IsDirectory)
			{
				list.Add(selectedItem);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		try
		{
			foreach (DirectoryEntry item in list)
			{
				byte[] array = null;
				array = connection.ReadEV3File(internalPath(ev3path) + item.FileName);
				if (array != null)
				{
					SaveFileDialog saveFileDialog = new SaveFileDialog();
					saveFileDialog.FileName = item.FileName;
					if (saveFileDialog.ShowDialog() == true)
					{
						FileStream fileStream = new FileStream(saveFileDialog.FileName, FileMode.Create, FileAccess.Write);
						fileStream.Write(array, 0, array.Length);
						fileStream.Close();
					}
				}
			}
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	public void Compile_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		CompileAndDownload(run: false);
		ButtonsPanel.GetBrickPopup.IsOpen = false;
	}

	public void CompileAndRun_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (connection == null || !connection.IsOpen())
		{
			ButtonsPanel.GetBrickPopup.IsOpen = false;
			AdjustDisabledStates();
			return;
		}
		try
		{
			if (EV3ProgramRun())
			{
				ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
				byteCodeBuffer.OP(2);
				byteCodeBuffer.CONST(1);
				connection.DirectCommand(byteCodeBuffer, 0, 0);
			}
			CompileAndDownload(run: true);
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
		ButtonsPanel.GetBrickPopup.IsOpen = false;
	}

	private void RunFile_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		try
		{
			if (EV3ProgramRun())
			{
				Status.Clear();
				Status.Add(MainWindowVM.GetLocalization["brkIsStartPrg"]);
				return;
			}
			DirectoryEntry directoryEntry = (DirectoryEntry)EV3Directory.SelectedItem;
			if (directoryEntry != null && directoryEntry.IsRunable)
			{
				RunEV3File(directoryEntry.FileName, ev3path);
			}
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private bool EV3ProgramRun()
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			return false;
		}
		bool result = false;
		ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
		byteCodeBuffer.OP(12);
		byteCodeBuffer.CONST(24);
		byteCodeBuffer.CONST(1);
		byteCodeBuffer.GLOBVAR(0);
		byte[] array = connection.DirectCommand(byteCodeBuffer, 1, 0);
		if (array == null || array.Length < 1 || array[0] < 0)
		{
			result = false;
		}
		else if (array[0] == 1)
		{
			result = true;
		}
		return result;
	}

	public void BrickStop_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (connection == null || !connection.IsOpen())
		{
			ButtonsPanel.GetBrickPopup.IsOpen = false;
			AdjustDisabledStates();
			return;
		}
		try
		{
			if (!EV3ProgramRun())
			{
				ButtonsPanel.GetBrickPopup.IsOpen = false;
				return;
			}
			ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
			byteCodeBuffer.OP(2);
			byteCodeBuffer.CONST(1);
			connection.DirectCommand(byteCodeBuffer, 0, 0);
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkStopPrg"]);
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
		ButtonsPanel.GetBrickPopup.IsOpen = false;
	}

	private void ReadEV3Directory(bool resetposition)
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryBuffer binaryBuffer = new BinaryBuffer();
			binaryBuffer.Append16(500);
			binaryBuffer.AppendZeroTerminated(internalPath(ev3path));
			byte[] array = connection.SystemCommand(153, binaryBuffer);
			if (array == null)
			{
				throw new Exception("No response to LIST_FILES");
			}
			if (array.Length < 6)
			{
				throw new Exception("Response too short for LIST_FILES");
			}
			if (array[0] != 0 && array[0] != 8)
			{
				throw new Exception("Unexpected status at LIST_FILES: " + array[0]);
			}
			int i = array[5] & 0xFF;
			memoryStream.Write(array, 6, array.Length - 6);
			while (array[0] != 8)
			{
				binaryBuffer.Clear();
				binaryBuffer.Append8(i);
				binaryBuffer.Append16(500);
				array = connection.SystemCommand(154, binaryBuffer);
				if (array == null)
				{
					throw new Exception("No response to CONTINUE_LIST_FILES");
				}
				if (array.Length < 2)
				{
					throw new Exception("Too short response to CONTINUE_LIST_FILES");
				}
				if (array[0] != 0 && array[0] != 8)
				{
					throw new Exception("Unexpected status at CONTINUE_LIST_FILES: " + array[0]);
				}
				memoryStream.Write(array, 2, array.Length - 2);
			}
			List<DirectoryEntry> list = new List<DirectoryEntry>();
			memoryStream.Position = 0L;
			StreamReader streamReader = new StreamReader(memoryStream, Encoding.GetEncoding("iso-8859-1"));
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				if (text.EndsWith("/"))
				{
					string text2 = text.Substring(0, text.Length - 1);
					if (!text2.Equals(".") && !text2.Equals(".."))
					{
						list.Add(new DirectoryEntry(text2, 0L, directory: true));
					}
					continue;
				}
				int num = text.IndexOf(' ');
				if (num >= 0)
				{
					int num2 = text.IndexOf(' ', num + 1);
					if (num2 >= 0)
					{
						int num3 = int.Parse(text.Substring(num, num2 - num).Trim(), NumberStyles.HexNumber);
						list.Add(new DirectoryEntry(text.Substring(num2 + 1), num3, directory: false));
					}
				}
			}
			list.Sort((DirectoryEntry x, DirectoryEntry y) => x.FileName.CompareTo(y.FileName));
			EV3Directory.Items.Clear();
			foreach (DirectoryEntry item in list)
			{
				EV3Directory.Items.Add(item);
			}
			foreach (GridViewColumn column in EV3DirectoryGridView.Columns)
			{
				_ = column;
				width = grid.DesiredSize.Width;
				GetNewSize();
			}
			if (resetposition && EV3Directory.Items.Count > 0)
			{
				EV3Directory.ScrollIntoView(EV3Directory.Items[0]);
			}
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void ReadEV3DeviceName()
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		try
		{
			ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
			byteCodeBuffer.OP(211);
			byteCodeBuffer.CONST(13);
			byteCodeBuffer.CONST(127);
			byteCodeBuffer.GLOBVAR(0);
			byte[] array = connection.DirectCommand(byteCodeBuffer, 128, 0);
			string text = "?";
			if (array != null && array.Length > 1)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == 0)
					{
						char[] array2 = new char[i];
						for (int j = 0; j < i; j++)
						{
							array2[j] = (char)array[j];
						}
						text = new string(array2);
						break;
					}
				}
			}
			EV3DeviceName.Text = text;
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void SetEV3DeviceName(string name)
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		try
		{
			ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
			byteCodeBuffer.OP(212);
			byteCodeBuffer.CONST(8);
			byteCodeBuffer.STRING(name);
			connection.DirectCommand(byteCodeBuffer, 0, 0);
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void DeleteEV3File(string filename)
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		try
		{
			BinaryBuffer binaryBuffer = new BinaryBuffer();
			binaryBuffer.AppendZeroTerminated(internalPath(ev3path) + filename);
			connection.SystemCommand(156, binaryBuffer);
			EV3RefreshList();
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void DeleteCurrentEV3Directory()
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		try
		{
			BinaryBuffer binaryBuffer = new BinaryBuffer();
			binaryBuffer.AppendZeroTerminated(internalPath(ev3path));
			binaryBuffer.AppendZeroTerminated(ev3path);
			connection.SystemCommand(156, binaryBuffer);
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void CreateEV3Directory(string directoryname)
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		try
		{
			BinaryBuffer binaryBuffer = new BinaryBuffer();
			binaryBuffer.AppendZeroTerminated(internalPath(ev3path) + directoryname);
			connection.SystemCommand(155, binaryBuffer);
			EV3RefreshList();
		}
		catch (Exception ex)
		{
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void RunEV3File(string filename, string path)
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			return;
		}
		try
		{
			string text = internalPath(path) + filename;
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkStartPrg"] + " " + text);
			ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
			byteCodeBuffer.OP(192);
			byteCodeBuffer.CONST(8);
			byteCodeBuffer.CONST(1);
			byteCodeBuffer.STRING(text);
			byteCodeBuffer.GLOBVAR(0);
			byteCodeBuffer.GLOBVAR(4);
			byteCodeBuffer.OP(3);
			byteCodeBuffer.CONST(1);
			byteCodeBuffer.GLOBVAR(0);
			byteCodeBuffer.GLOBVAR(4);
			byteCodeBuffer.CONST(0);
			connection.DirectCommand(byteCodeBuffer, 10, 0);
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private bool checkFileName(string filename)
	{
		return new ValidName().Valid(filename);
	}

	private string internalPath(string absolutePath)
	{
		if (absolutePath.StartsWith("/home/root/lms2012/"))
		{
			return ".." + absolutePath.Substring(18);
		}
		return "/." + absolutePath;
	}

	private void EV3NavigateUp_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
			Reconnect();
			return;
		}
		try
		{
			if (ev3path.Length > 1)
			{
				int num = ev3path.LastIndexOf('/', ev3path.Length - 2);
				if (num >= 0)
				{
					ev3path = ev3path.Substring(0, num + 1);
					EV3Path.Text = ev3path;
					ReadEV3Directory(resetposition: true);
				}
				AdjustDisabledStates();
			}
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void BrickRefresh_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		Reconnect();
	}

	public void EV3RefreshList()
	{
		try
		{
			ReadEV3Directory(resetposition: false);
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Status.Add(MainWindowVM.GetLocalization["brkConnectRepeat"]);
			Reconnect();
		}
		if (menuPopup.IsOpen)
		{
			menuPopup.IsOpen = false;
		}
	}

	private void CompileAndDownload(bool run)
	{
		ProjectFolder = "";
		ProjectPath = "";
		Keys.FolderKey = "";
		Keys.FolderName = "";
		if (Keys.ImageList == null)
		{
			Keys.ImageList = new List<string>();
		}
		else
		{
			Keys.ImageList.Clear();
		}
		if (Keys.SoundList == null)
		{
			Keys.SoundList = new List<string>();
		}
		else
		{
			Keys.SoundList.Clear();
		}
		if (Keys.ImagePath == null)
		{
			Keys.ImagePath = new List<string>();
		}
		else
		{
			Keys.ImagePath.Clear();
		}
		if (Keys.SoundPath == null)
		{
			Keys.SoundPath = new List<string>();
		}
		else
		{
			Keys.SoundPath.Clear();
		}
		if (Keys.ImageFullName == null)
		{
			Keys.ImageFullName = new List<string>();
		}
		else
		{
			Keys.ImageFullName.Clear();
		}
		if (Keys.SoundFullName == null)
		{
			Keys.SoundFullName = new List<string>();
		}
		else
		{
			Keys.SoundFullName.Clear();
		}
		if (Keys.FileList == null)
		{
			Keys.FileList = new List<string>();
		}
		else
		{
			Keys.FileList.Clear();
		}
		if (Keys.FilePath == null)
		{
			Keys.FilePath = new List<string>();
		}
		else
		{
			Keys.FilePath.Clear();
		}
		if (Keys.FileFullName == null)
		{
			Keys.FileFullName = new List<string>();
		}
		else
		{
			Keys.FileFullName.Clear();
		}
		Status.Clear();
		if (MainWindowVM.Project.Count == 0)
		{
			Status.Add(MainWindowVM.GetLocalization["brkFileNotFound"]);
			return;
		}
		ObservableCollection<TabItem> programNameList = MainWindowVM.ProgramNameList;
		List<ProgramData> list = new List<ProgramData>();
		List<string> files = new List<string>();
		ProgramData programData = MainWindowVM.Project.GetProgramData(MainWindowVM.CurrentProgram);
		foreach (TabItem item in programNameList)
		{
			ProgramData programData2 = MainWindowVM.Project.GetProgramData(item);
			string text = "";
			for (int i = programData2.Name.IndexOf('.'); i < programData2.Name.Length; i++)
			{
				text += programData2.Name[i];
			}
			if (text == ".bp")
			{
				list.Add(programData2);
			}
			if (programData2.FullPath.Length == 0)
			{
				programData2.FullPath = new SaveFile().Save(programData2.Editor.TextArea.Text, programData2.Name, text);
				if (programData2.FullPath == "")
				{
					Status.Add(MainWindowVM.GetLocalization["brkFileNotSave"]);
					return;
				}
				programData2.TextChange = false;
			}
			else
			{
				new SaveFile().Save(programData2);
				programData2.TextChange = false;
			}
		}
		if (list.Count == 0)
		{
			Status.Add(MainWindowVM.GetLocalization["bpCompileNotFound"]);
			return;
		}
		if (list.Count > 1)
		{
			if (programData.Name.IndexOf(".bpm") != -1 || programData.Name.IndexOf(".bpi") != -1)
			{
				Status.Add(MainWindowVM.GetLocalization["bpCompileNotSelect"]);
				return;
			}
		}
		else
		{
			programData = list[0];
		}
		FileInfo fileInfo = new FileInfo(programData.FullPath);
		byte[] array = null;
		string text2 = null;
		if (fileInfo.Name.EndsWith(MainWindowVM.ext, StringComparison.InvariantCultureIgnoreCase))
		{
			text2 = fileInfo.Name.Substring(0, fileInfo.Name.LastIndexOf('.')) + ".rbf";
			if (!checkFileName(text2.Replace(".rbf", "")))
			{
				return;
			}
			List<string> list2 = new List<string>();
			try
			{
				Builder builder = new Builder(Configurations.Get.Language);
				Status.Add(MainWindowVM.GetLocalization["brkPreStart"]);
				string[] array2 = new Reader().ReadFile(fileInfo.FullName);
				string appPath = AppPaths.BaseDir + "\\";
				string language = Configurations.Get.Language;
				if (array2 == null || array2.Length == 0)
				{
					return;
				}
				MemoryStream memoryStream = new MemoryStream();
				list2.Clear();
				builder.StartInterpreter(array2, GetPath(fileInfo.FullName), GetName(fileInfo.FullName), appPath, ".bp", ".bpi", ".bpm", "~", language, list2, memoryStream);
				if (list2.Count > 0)
				{
					Status.Add(MainWindowVM.GetLocalization["brkFindErr"] + " " + list2.Count);
					{
						foreach (string item2 in list2)
						{
							Status.Add(item2);
							int num = item2.IndexOf("file:") + 5;
							int num2 = item2.IndexOf("line:") - 1;
							ProjectPath = item2.Substring(num, num2 - num).Trim();
						}
						return;
					}
				}
				if (builder.GetIsFolder())
				{
					Keys.FolderKey = builder.GetFolderName().Trim().Replace("\"", "")
						.ToUpper();
					Keys.FolderName = builder.GetProjectName().Trim().Replace("\"", "");
					ProjectFolder = Keys.FolderName;
					Keys.ImageList = builder.GetImageList();
					Keys.ImagePath = builder.GetImagePath();
					Keys.ImageFullName = builder.GetImageFullName();
					Keys.SoundList = builder.GetSoundList();
					Keys.SoundPath = builder.GetSoundPath();
					Keys.SoundFullName = builder.GetSoundFullName();
					Keys.FileList = builder.GetFileList();
					Keys.FilePath = builder.GetFilePath();
					Keys.FileFullName = builder.GetFileFullName();
					new WriteKeys().Write(GetPath(fileInfo.FullName), GetName(fileInfo.FullName));
				}
				else
				{
					Keys.FolderName = "";
				}
				files = builder.GetPrograms();
				MainWindowVM.FindAndReplaceFile(GetName(fileInfo.FullName), GetPath(fileInfo.FullName));
				Status.Items[Status.Count - 1] = MainWindowVM.GetLocalization["brkPreStart"] + MainWindowVM.GetLocalization["brkDone"];
				Status.Add(MainWindowVM.GetLocalization["brkCompileStart"]);
				MemoryStream memoryStream2 = new MemoryStream();
				list2.Clear();
				builder.StartCompiler(memoryStream, memoryStream2, list2);
				if (list2.Count == 0)
				{
					Status.Items[Status.Count - 1] = MainWindowVM.GetLocalization["brkCompileStart"] + MainWindowVM.GetLocalization["brkDone"];
					Status.Add(MainWindowVM.GetLocalization["brkAssembStart"]);
					MemoryStream memoryStream3 = new MemoryStream();
					list2.Clear();
					builder.StartAssembler(memoryStream2, memoryStream3, list2);
					if (list2.Count == 0)
					{
						array = memoryStream3.ToArray();
						Status.Items[Status.Count - 1] = MainWindowVM.GetLocalization["brkAssembStart"] + MainWindowVM.GetLocalization["brkDone"];
						Status.Update();
					}
					else
					{
						Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + list2.Count);
						foreach (string item3 in list2)
						{
							Status.Add(item3);
						}
					}
				}
				else
				{
					Status.Add(MainWindowVM.GetLocalization["brkFindErr"] + " " + list2.Count);
					foreach (string item4 in list2)
					{
						Status.Add(item4);
					}
				}
			}
			catch (Exception ex)
			{
				Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			}
		}
		if (connection == null || !connection.IsOpen())
		{
			return;
		}
		EV3RefreshList();
		if (array != null)
		{
			try
			{
				string text3 = "";
				string text4 = "";
				if (Keys.FolderName != "")
				{
					if (Keys.FolderKey == "SD")
					{
						if (!IsSDCard())
						{
							Status.Add("SD Card not found");
							return;
						}
						text3 = "/home/root/lms2012/prjs/SD_Card/" + Keys.FolderName;
					}
					else if (Keys.FolderKey == "PRJS")
					{
						text3 = "/home/root/lms2012/prjs/" + Keys.FolderName;
					}
					BinaryBuffer binaryBuffer = new BinaryBuffer();
					binaryBuffer.AppendZeroTerminated(internalPath(text3));
					connection.SystemCommand(155, binaryBuffer);
					connection.CreateEV3File(internalPath(text3 + "/") + text2, array);
					if (Keys.ImageList.Count != 0 || Keys.SoundList.Count != 0)
					{
						BinaryBuffer binaryBuffer2 = new BinaryBuffer();
						binaryBuffer2.AppendZeroTerminated(internalPath(text3 + "/Media/"));
						connection.SystemCommand(155, binaryBuffer2);
						if (Keys.SoundList.Count != 0)
						{
							foreach (string sound in Keys.SoundList)
							{
								DownloadMedia(sound, text3 + "/Media/", "Sounds\\rsf");
							}
						}
						if (Keys.ImageList.Count != 0)
						{
							foreach (string image in Keys.ImageList)
							{
								DownloadMedia(image, text3 + "/Media/", "Images\\rgf");
							}
						}
					}
					if (Keys.FileList.Count != 0)
					{
						BinaryBuffer binaryBuffer3 = new BinaryBuffer();
						binaryBuffer3.AppendZeroTerminated(internalPath(text3 + "/Files/"));
						connection.SystemCommand(155, binaryBuffer3);
					}
					ReadEV3Directory(resetposition: false);
					AdjustDisabledStates();
					text4 = text3 + "/";
				}
				else
				{
					connection.CreateEV3File(internalPath(ev3path) + text2, array);
					ReadEV3Directory(resetposition: false);
					AdjustDisabledStates();
					text4 = ev3path;
				}
				BinaryBuffer binaryBuffer4 = new BinaryBuffer();
				binaryBuffer4.AppendZeroTerminated(internalPath(text4 + "/Source/"));
				connection.SystemCommand(155, binaryBuffer4);
				DownloadSourceFiles(files, text4 + "/Source/");
				if (run)
				{
					RunEV3File(text2, text4);
				}
				return;
			}
			catch (Exception ex2)
			{
				Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex2.Message);
				Reconnect();
				return;
			}
		}
		Status.Add("byte code = 0");
	}

	private void grid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		width = grid.DesiredSize.Width;
		GetNewSize();
	}

	private void GetNewSize()
	{
		w1 = width * 0.6;
		w2 = width * 0.15;
		w3 = width * 0.25;
		if (w1 < 0.0)
		{
			w1 = 0.0;
		}
		if (w2 < 0.0)
		{
			w2 = 0.0;
		}
		if (w3 < 0.0)
		{
			w3 = 0.0;
		}
		c1.Width = w1;
		c2.Width = w2;
		c3.Width = w3;
	}

	private void Preview_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		List<DirectoryEntry> list = new List<DirectoryEntry>();
		foreach (DirectoryEntry selectedItem in EV3Directory.SelectedItems)
		{
			if (selectedItem != null && !selectedItem.IsDirectory)
			{
				list.Add(selectedItem);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		try
		{
			foreach (DirectoryEntry item in list)
			{
				ev3fileB = null;
				ev3fileB = connection.ReadEV3File(internalPath(ev3path) + item.FileName);
				if (item.FileName.IndexOf(".rtf") == -1 && item.FileName.IndexOf(".txt") == -1 && item.FileName.IndexOf(".rcf") == -1 && item.FileName.IndexOf(".bp") == -1 && item.FileName.IndexOf(".bpm") == -1 && item.FileName.IndexOf(".bpi") == -1)
				{
					Status.Clear();
					Status.Add(MainWindowVM.GetLocalization["brkViewFileExt"]);
					break;
				}
				Status.Clear();
				if (ev3fileB != null)
				{
					ev3fileName = item.FileName;
					ev3fileS = "";
					byte[] array = ev3fileB;
					foreach (byte value in array)
					{
						ev3fileS += Convert.ToChar(value);
					}
					BrickUpload2.ev3fileName = ev3fileName;
					BrickUpload2.ev3fileB = ev3fileB;
					View.GetEditFileContents().Text = ev3fileS;
					HelpPanel.GetTabControlHelps().SelectedItem = HelpPanel.GetTabItemView();
				}
			}
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
		}
	}

	public void Download_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (connection == null || !connection.IsOpen())
		{
			ButtonsPanel.GetBrickPopup.IsOpen = false;
			AdjustDisabledStates();
			return;
		}
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			if (downloadPath != "")
			{
				openFileDialog.InitialDirectory = downloadPath;
			}
			if (openFileDialog.ShowDialog() == true)
			{
				FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
				downloadPath = fileInfo.DirectoryName;
				byte[] array = new byte[fileInfo.Length];
				FileStream fileStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read);
				int num;
				for (int i = 0; i < array.Length; i += num)
				{
					num = fileStream.Read(array, i, array.Length - i);
					if (num <= 0)
					{
						throw new Exception("Unexpected end of file");
					}
				}
				fileStream.Close();
				string text = "";
				if (fileInfo.Name.IndexOf('.') != -1)
				{
					for (int j = 0; j < fileInfo.Name.IndexOf('.'); j++)
					{
						text += fileInfo.Name[j];
					}
				}
				if (fileInfo.Name.IndexOf(".rgf") == -1 && fileInfo.Name.IndexOf(".rsf") == -1 && !checkFileName(text))
				{
					return;
				}
				if (fileInfo.Extension == ".rbf")
				{
					string text2 = fileInfo.FullName.Replace(fileInfo.Extension, ".info");
					if (File.Exists(text2))
					{
						new ReadKeys().Read(text2);
						if (Keys.FolderName != "")
						{
							string text3 = "";
							if (Keys.FolderKey == "SD")
							{
								if (!IsSDCard())
								{
									Status.Add("SD Card not found");
									return;
								}
								text3 = "/home/root/lms2012/prjs/SD_Card/" + Keys.FolderName;
							}
							else if (Keys.FolderKey == "PRJS")
							{
								text3 = "/home/root/lms2012/prjs/" + Keys.FolderName;
							}
							BinaryBuffer binaryBuffer = new BinaryBuffer();
							binaryBuffer.AppendZeroTerminated(internalPath(text3));
							connection.SystemCommand(155, binaryBuffer);
							connection.CreateEV3File(internalPath(text3 + "/") + fileInfo.Name, array);
							if (Keys.ImageList.Count != 0 || Keys.SoundList.Count != 0)
							{
								BinaryBuffer binaryBuffer2 = new BinaryBuffer();
								binaryBuffer2.AppendZeroTerminated(internalPath(text3 + "/Media/"));
								connection.SystemCommand(155, binaryBuffer2);
								if (Keys.SoundList.Count != 0)
								{
									foreach (string sound in Keys.SoundList)
									{
										DownloadMedia(sound, text3 + "/Media/", "Sounds\\rsf");
									}
								}
								if (Keys.ImageList.Count != 0)
								{
									foreach (string image in Keys.ImageList)
									{
										DownloadMedia(image, text3 + "/Media/", "Images\\rgf");
									}
								}
							}
							if (Keys.FileList.Count != 0)
							{
								BinaryBuffer binaryBuffer3 = new BinaryBuffer();
								binaryBuffer3.AppendZeroTerminated(internalPath(text3 + "/Files/"));
								connection.SystemCommand(155, binaryBuffer3);
							}
							ReadEV3Directory(resetposition: false);
							AdjustDisabledStates();
						}
						else
						{
							connection.CreateEV3File(internalPath(ev3path) + fileInfo.Name, array);
							ReadEV3Directory(resetposition: false);
							AdjustDisabledStates();
						}
					}
					else
					{
						connection.CreateEV3File(internalPath(ev3path) + fileInfo.Name, array);
						ReadEV3Directory(resetposition: false);
						AdjustDisabledStates();
					}
				}
				else
				{
					connection.CreateEV3File(internalPath(ev3path) + fileInfo.Name, array);
					ReadEV3Directory(resetposition: false);
					EV3RefreshList();
				}
			}
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
		ButtonsPanel.GetBrickPopup.IsOpen = false;
	}

	private void EV3Directory_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		Preview_PreviewMouseLeftButtonDown(sender, e);
	}

	private void EV3Directory_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (connection == null || !connection.IsOpen())
		{
			AdjustDisabledStates();
		}
		else
		{
			menuPopup.IsOpen = true;
		}
	}

	private bool IsSDCard()
	{
		bool result = false;
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryBuffer binaryBuffer = new BinaryBuffer();
			binaryBuffer.Append16(500);
			binaryBuffer.AppendZeroTerminated(internalPath("/home/root/lms2012/prjs/"));
			byte[] array = connection.SystemCommand(153, binaryBuffer);
			if (array == null)
			{
				throw new Exception("No response to LIST_FILES");
			}
			if (array.Length < 6)
			{
				throw new Exception("Response too short for LIST_FILES");
			}
			if (array[0] != 0 && array[0] != 8)
			{
				throw new Exception("Unexpected status at LIST_FILES: " + array[0]);
			}
			int i = array[5] & 0xFF;
			memoryStream.Write(array, 6, array.Length - 6);
			while (array[0] != 8)
			{
				binaryBuffer.Clear();
				binaryBuffer.Append8(i);
				binaryBuffer.Append16(500);
				array = connection.SystemCommand(154, binaryBuffer);
				if (array == null)
				{
					throw new Exception("No response to CONTINUE_LIST_FILES");
				}
				if (array.Length < 2)
				{
					throw new Exception("Too short response to CONTINUE_LIST_FILES");
				}
				if (array[0] != 0 && array[0] != 8)
				{
					throw new Exception("Unexpected status at CONTINUE_LIST_FILES: " + array[0]);
				}
				memoryStream.Write(array, 2, array.Length - 2);
			}
			List<DirectoryEntry> list = new List<DirectoryEntry>();
			memoryStream.Position = 0L;
			StreamReader streamReader = new StreamReader(memoryStream, Encoding.GetEncoding("iso-8859-1"));
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				if (text.EndsWith("/"))
				{
					string text2 = text.Substring(0, text.Length - 1);
					if (!text2.Equals(".") && !text2.Equals(".."))
					{
						list.Add(new DirectoryEntry(text2, 0L, directory: true));
					}
					continue;
				}
				int num = text.IndexOf(' ');
				if (num >= 0)
				{
					int num2 = text.IndexOf(' ', num + 1);
					if (num2 >= 0)
					{
						int num3 = int.Parse(text.Substring(num, num2 - num).Trim(), NumberStyles.HexNumber);
						list.Add(new DirectoryEntry(text.Substring(num2 + 1), num3, directory: false));
					}
				}
			}
			list.Sort((DirectoryEntry x, DirectoryEntry y) => x.FileName.CompareTo(y.FileName));
			foreach (DirectoryEntry item in list)
			{
				if (item.FileName == "SD_Card" && item.IsDirectory)
				{
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
		return result;
	}

	private void DownloadMedia(string file, string path, string mediaType)
	{
		try
		{
			string text = AppPaths.MediaDir + "\\" + mediaType + "\\";
			if (!File.Exists(text + file))
			{
				Status.Add(MainWindowVM.GetLocalization["prepRead1"] + " " + text + file + " " + MainWindowVM.GetLocalization["prepRead2"]);
				return;
			}
			FileInfo fileInfo = new FileInfo(text + file);
			byte[] array = new byte[fileInfo.Length];
			FileStream fileStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read);
			int num;
			for (int i = 0; i < array.Length; i += num)
			{
				num = fileStream.Read(array, i, array.Length - i);
				if (num <= 0)
				{
					throw new Exception("Unexpected end of file");
				}
			}
			fileStream.Close();
			connection.CreateEV3File(internalPath(path) + fileInfo.Name, array);
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private void DownloadSourceFiles(List<string> files, string path)
	{
		try
		{
			foreach (string file in files)
			{
				if (!File.Exists(file))
				{
					Status.Add(MainWindowVM.GetLocalization["prepRead1"] + " " + file + " " + MainWindowVM.GetLocalization["prepRead2"]);
					break;
				}
				FileInfo fileInfo = new FileInfo(file);
				byte[] array = new byte[fileInfo.Length];
				FileStream fileStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read);
				int num;
				for (int i = 0; i < array.Length; i += num)
				{
					num = fileStream.Read(array, i, array.Length - i);
					if (num <= 0)
					{
						throw new Exception("Unexpected end of file");
					}
				}
				fileStream.Close();
				connection.CreateEV3File(internalPath(path) + fileInfo.Name, array);
			}
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(MainWindowVM.GetLocalization["brkExcept"] + " " + ex.Message);
			Reconnect();
		}
	}

	private string GetPath(string str)
	{
		string text = "";
		int num = str.LastIndexOf('\\');
		for (int i = 0; i <= num; i++)
		{
			text += str[i];
		}
		return text;
	}

	private string GetName(string str)
	{
		string text = "";
		for (int i = str.LastIndexOf('\\') + 1; i < str.Length; i++)
		{
			text += str[i];
		}
		return text;
	}

}