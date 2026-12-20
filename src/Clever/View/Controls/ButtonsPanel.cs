using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;

namespace Clever.View.Controls;

public partial class ButtonsPanel : UserControl, IComponentConnector
{
	private static Popup _filePopup;

	private static Popup _editPopup;

	private static Popup _homePopup;

	private static Popup _compilePopup;










	public static Popup GetFilePopup => _filePopup;

	public static Popup GetEditPopup => _editPopup;

	public static Popup GetHomePopup => _homePopup;

	public static Popup GetBrickPopup => _compilePopup;

	public ButtonsPanel()
	{
		InitializeComponent();
		_filePopup = filePopup;
		_editPopup = editPopup;
		_homePopup = homePopup;
		_compilePopup = compilePopup;
		settingsHeaderText.Text = Clever.AI.AiText.TabSettings;
		ev3MonitorToggle.Content = Clever.AI.AiText.MonitorTitle;
		ev3MonitorToggle.ToolTip = Clever.AI.AiText.MonitorButtonTooltip;
		UpdateThemeToggle();
		Clever.CommonData.ThemeManager.ThemeChanged += UpdateThemeToggle;
	}

	private bool _syncingTheme;

	private void UpdateThemeToggle()
	{
		bool dark = Clever.CommonData.ThemeManager.IsDark;
		_syncingTheme = true;
		try
		{
			themeToggle.IsChecked = dark;
			themeToggle.Content = dark ? Clever.AI.AiText.ThemeToLight : Clever.AI.AiText.ThemeToDark;
			themeToggle.ToolTip = dark ? Clever.AI.AiText.ThemeToLightTip : Clever.AI.AiText.ThemeToDarkTip;
		}
		finally
		{
			_syncingTheme = false;
		}
	}

	private static Clever.View.Dialogs.EV3MonitorWindow _monitorWindow;

	private void Ev3Monitor_Click(object sender, RoutedEventArgs e)
	{
		ev3MonitorToggle.IsChecked = false;
		if (_monitorWindow != null)
		{
			try
			{
				if (_monitorWindow.WindowState == WindowState.Minimized)
				{
					_monitorWindow.WindowState = WindowState.Normal;
				}
				_monitorWindow.Activate();
				return;
			}
			catch
			{
				_monitorWindow = null;
			}
		}
		Window owner = Window.GetWindow(this);
		Clever.View.Dialogs.EV3MonitorWindow win = new Clever.View.Dialogs.EV3MonitorWindow();
		if (owner != null)
		{
			win.Owner = owner;
		}
		_monitorWindow = win;
		win.Closed += delegate
		{
			if (object.ReferenceEquals(_monitorWindow, win))
			{
				_monitorWindow = null;
			}
		};
		win.Show();
	}

	private void ThemeToggle_Changed(object sender, RoutedEventArgs e)
	{
		if (_syncingTheme)
		{
			return;
		}
		bool wantDark = themeToggle.IsChecked == true;
		if (wantDark != Clever.CommonData.ThemeManager.IsDark)
		{
			Clever.CommonData.ThemeManager.SetTheme(wantDark);
		}
	}

	private DispatcherTimer _settingsOpenTimer;

	// Opens the settings panel shortly after the click on the tab has fully finished (mouse up).
	// Opening it synchronously inside SelectionChanged (mouse down) made the StaysOpen=False popup
	// close immediately on the following mouse up, so a real mouse click never showed the panel.
	private void ScheduleSettingsPanel()
	{
		if (settingsButton == null)
		{
			return;
		}
		if (_settingsOpenTimer == null)
		{
			_settingsOpenTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(140)
			};
			_settingsOpenTimer.Tick += delegate
			{
				_settingsOpenTimer.Stop();
				if (tabs.SelectedItem == settings && settingsButton != null)
				{
					settingsButton.OpenPanel();
				}
			};
		}
		_settingsOpenTimer.Stop();
		_settingsOpenTimer.Start();
	}

	private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.OriginalSource != tabs || settingsButton == null)
		{
			return;
		}
		if (tabs.SelectedItem == settings)
		{
			ScheduleSettingsPanel();
		}
		else
		{
			if (_settingsOpenTimer != null)
			{
				_settingsOpenTimer.Stop();
			}
			settingsButton.ClosePanel();
		}
	}

	private void Tabs_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (settingsButton == null || tabs.SelectedItem != settings)
		{
			return;
		}
		if (!settings.IsMouseOver)
		{
			return;
		}
		// Click on the already selected "Settings" tab: reopen the panel, unless this very click
		// has just closed it (then it works as a toggle).
		if (settingsButton.WasPanelJustClosed(500))
		{
			return;
		}
		ScheduleSettingsPanel();
	}

	private void File_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		filePopup.IsOpen = true;
	}

	private void Edit_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		editPopup.IsOpen = true;
	}

	private void Home_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		homePopup.IsOpen = true;
	}

	private void Brick_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		compilePopup.IsOpen = true;
	}

}