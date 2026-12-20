using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Clever.AI;
using Clever.CommonData;
using Clever.View.Controls.Editors;
using Clever.View.Dialogs;
using Clever.ViewModel;

namespace Clever.View.Controls.Buttons;

public partial class SettingsButton : UserControl
{
	private readonly Dictionary<string, RadioButton> _accentRadios = new Dictionary<string, RadioButton>();

	private readonly Dictionary<int, RadioButton> _snowDensityRadios = new Dictionary<int, RadioButton>();

	private bool _syncingTheme;

	private bool _syncingAutoSave;

	private bool _syncingUpdate;

	private bool _syncingFont;

	private bool _syncingWinter;

	public SettingsButton()
	{
		InitializeComponent();
		ApplyLocalization();
		SetupAccents();
		SetupFontCombos();
		SetupSnowDensity();
		SyncWinterChecks();
		UpdateThemeRadios();
		ThemeManager.ThemeChanged += UpdateThemeRadios;
		Loaded += delegate
		{
			UpdateThemeRadios();
		};
	}

	private void ApplyLocalization()
	{
		themeCaption.Text = AiText.SettingsThemeCaption;
		darkThemeRadio.Content = AiText.SettingsThemeDark;
		lightThemeRadio.Content = AiText.SettingsThemeLight;
		modernThemeRadio.Content = AiText.SettingsThemeModern;
		darkThemeRadio.ToolTip = AiText.SettingsThemeDarkTip;
		lightThemeRadio.ToolTip = AiText.SettingsThemeLightTip;
		modernThemeRadio.ToolTip = AiText.SettingsThemeModernTip;
		editorColorsButton.Content = AiText.SettingsEditorColors;
		editorColorsButton.ToolTip = AiText.SettingsEditorColorsTip;
		languageButton.Content = AiText.SettingsLanguage;
		languageButton.ToolTip = AiText.SettingsLanguageTip;
		themeSectionLabel.Text = AiText.SettingsThemeSection;
		themeHint.Text = AiText.SettingsThemeHint;
		popupDarkRadio.Content = AiText.SettingsThemeDark;
		popupLightRadio.Content = AiText.SettingsThemeLight;
		popupModernRadio.Content = AiText.SettingsThemeModern;
		popupDarkRadio.ToolTip = AiText.SettingsThemeDarkTip;
		popupLightRadio.ToolTip = AiText.SettingsThemeLightTip;
		popupModernRadio.ToolTip = AiText.SettingsThemeModernTip;
		modernHint.Text = AiText.SettingsThemeModernHint;
		accentLabel.Text = AiText.SettingsThemeAccentSection;
		accentHint.Text = AiText.SettingsThemeAccentTip;
		autoSaveCheck.Content = AiText.SettingsAutoSave;
		autoSaveCheck.ToolTip = AiText.SettingsAutoSaveTip;
		SyncAutoSaveCheck();
		onlineTasksButton.Content = AiText.SettingsOnlineTasks;
		onlineTasksButton.ToolTip = AiText.SettingsOnlineTasksTip;
		fontSectionLabel.Text = AiText.SettingsFontSection;
		fontLabel.Text = AiText.SettingsFontLabel;
		fontSizeLabel.Text = AiText.SettingsFontSizeLabel;
		fontHint.Text = AiText.SettingsFontHint;
		editorFontCombo.ToolTip = AiText.SettingsFontTip;
		editorFontSizeCombo.ToolTip = AiText.SettingsFontSizeTip;
		winterSectionLabel.Text = AiText.SettingsWinterSection;
		snowCheck.Content = AiText.SettingsSnow;
		snowCheck.ToolTip = AiText.SettingsSnowTip;
		garlandCheck.Content = AiText.SettingsGarland;
		garlandCheck.ToolTip = AiText.SettingsGarlandTip;
		snowDensityLabel.Text = AiText.SettingsSnowDensity;
		snowDensityLabel.ToolTip = AiText.SettingsSnowDensityTip;
		foreach (KeyValuePair<int, RadioButton> snowRadio in _snowDensityRadios)
		{
			snowRadio.Value.Content = AiText.SnowDensityName(snowRadio.Key);
			snowRadio.Value.ToolTip = AiText.SettingsSnowDensityTip;
		}
		SyncFontControls();
		SyncWinterChecks();
		updateSectionLabel.Text = AiText.SettingsUpdatesSection;
		updateCheck.Content = AiText.SettingsUpdateCheck;
		updateCheck.ToolTip = AiText.SettingsUpdateCheckTip;
		checkUpdatesButton.Content = AiText.SettingsCheckUpdates;
		checkUpdatesButton.ToolTip = AiText.SettingsCheckUpdatesTip;
		updateStatusText.Text = "";
		SyncUpdateCheck();
		foreach (KeyValuePair<string, RadioButton> accentRadio in _accentRadios)
		{
			accentRadio.Value.ToolTip = AiText.AccentName(accentRadio.Key);
		}
		zoomLabel.Text = AiText.SettingsZoomLabel;
		zoomOutButton.ToolTip = AiText.SettingsZoomOutTip;
		zoomInButton.ToolTip = AiText.SettingsZoomInTip;
		zoomResetButton.Content = AiText.SettingsZoomReset;
		zoomResetButton.ToolTip = AiText.SettingsZoomResetTip;
		zoomHint.Text = AiText.SettingsZoomHint;
		UpdateZoomValue();
	}

	private void UpdateThemeRadios()
	{
		_syncingTheme = true;
		try
		{
			string mode = ThemeManager.Mode;
			darkThemeRadio.IsChecked = mode == "dark";
			lightThemeRadio.IsChecked = mode == "light";
			modernThemeRadio.IsChecked = mode == "modern";
			popupDarkRadio.IsChecked = mode == "dark";
			popupLightRadio.IsChecked = mode == "light";
			popupModernRadio.IsChecked = mode == "modern";
			string accent = ThemeManager.Accent;
			foreach (KeyValuePair<string, RadioButton> accentRadio in _accentRadios)
			{
				accentRadio.Value.IsChecked = accentRadio.Key == accent;
			}
		}
		finally
		{
			_syncingTheme = false;
		}
	}

	private void SetupAccents()
	{
		accentPanel.Children.Clear();
		_accentRadios.Clear();
		Style style = (Style)FindResource("SwatchRadio");
		foreach (string id in ThemeManager.AccentIds)
		{
			RadioButton rb = new RadioButton
			{
				Style = style,
				GroupName = "settingsAccent",
				Tag = id,
				Background = new SolidColorBrush(ThemeManager.AccentColor(id)),
				ToolTip = AiText.AccentName(id),
				IsChecked = id == ThemeManager.Accent
			};
			rb.Checked += AccentRadio_Checked;
			System.Windows.Automation.AutomationProperties.SetAutomationId(rb, "accent_" + id);
			System.Windows.Automation.AutomationProperties.SetName(rb, AiText.AccentName(id));
			_accentRadios[id] = rb;
			accentPanel.Children.Add(rb);
		}
	}

	// ===== v1.2.0: editor font (#56) =====

	private void SetupFontCombos()
	{
		_syncingFont = true;
		try
		{
			editorFontCombo.Items.Clear();
			foreach (string font in Configurations.EditorFonts)
			{
				editorFontCombo.Items.Add(font);
			}
			editorFontSizeCombo.Items.Clear();
			for (int size = 8; size <= 28; size++)
			{
				editorFontSizeCombo.Items.Add(size);
			}
		}
		finally
		{
			_syncingFont = false;
		}
		SyncFontControls();
	}

	private void SyncFontControls()
	{
		if (editorFontCombo == null || editorFontSizeCombo == null)
		{
			return;
		}
		_syncingFont = true;
		try
		{
			string font = Configurations.SafeEditorFont();
			if (!editorFontCombo.Items.Contains(font))
			{
				editorFontCombo.Items.Add(font);
			}
			editorFontCombo.SelectedItem = font;
			editorFontSizeCombo.SelectedItem = Configurations.SafeEditorFontSize();
		}
		finally
		{
			_syncingFont = false;
		}
	}

	private void EditorFont_Changed(object sender, SelectionChangedEventArgs e)
	{
		if (_syncingFont || Configurations.Get == null)
		{
			return;
		}
		string font = editorFontCombo.SelectedItem as string;
		if (string.IsNullOrWhiteSpace(font))
		{
			font = "Consolas";
		}
		int size = 12;
		if (editorFontSizeCombo.SelectedItem is int)
		{
			size = (int)editorFontSizeCombo.SelectedItem;
		}
		size = Math.Max(8, Math.Min(28, size));
		if (font == Configurations.Get.EditorFont && size == Configurations.Get.EditorFontSize)
		{
			return;
		}
		Configurations.Get.EditorFont = font;
		Configurations.Get.EditorFontSize = size;
		Configurations.Save();
		ApplyFontToEditors();
	}

	private void ApplyFontToEditors()
	{
		try
		{
			TabControl tc = EditorPanel.GetTabControl;
			if (tc == null)
			{
				return;
			}
			foreach (object item in tc.Items)
			{
				if (item is TabItem ti && ti.Content is Editor ed)
				{
					ed.GetTextEditor?.ApplyFontSettings();
				}
			}
		}
		catch
		{
		}
	}

	// ===== v1.2.0: winter effects (snow, garland, snow density) =====

	private void SetupSnowDensity()
	{
		snowDensityPanel.Children.Clear();
		_snowDensityRadios.Clear();
		Style style = TryFindResource("ChipRadio") as Style;
		for (int density = 1; density <= 3; density++)
		{
			int captured = density;
			RadioButton rb = new RadioButton
			{
				Style = style,
				GroupName = "snowDensity",
				Tag = density,
				Margin = new Thickness(0, 0, 6, 0),
				Content = AiText.SnowDensityName(density),
				ToolTip = AiText.SettingsSnowDensityTip
			};
			rb.Checked += delegate
			{
				SnowDensityRadio_Checked(captured);
			};
			System.Windows.Automation.AutomationProperties.SetAutomationId(rb, "snowDensity_" + density);
			System.Windows.Automation.AutomationProperties.SetName(rb, AiText.SnowDensityName(density));
			_snowDensityRadios[density] = rb;
			snowDensityPanel.Children.Add(rb);
		}
		SyncWinterChecks();
	}

	private int SelectedSnowDensity()
	{
		if (Configurations.Get == null)
		{
			return 2;
		}
		return Math.Max(1, Math.Min(3, Configurations.Get.SnowDensity));
	}

	private void SyncWinterChecks()
	{
		if (snowCheck == null || garlandCheck == null)
		{
			return;
		}
		_syncingWinter = true;
		try
		{
			bool snow = (Configurations.Get == null || Configurations.Get.Snow);
			bool garland = (Configurations.Get == null || Configurations.Get.Garland);
			snowCheck.IsChecked = snow;
			garlandCheck.IsChecked = garland;
			int density = SelectedSnowDensity();
			foreach (KeyValuePair<int, RadioButton> snowRadio in _snowDensityRadios)
			{
				snowRadio.Value.IsChecked = (snowRadio.Key == density);
			}
			snowDensityPanel.IsEnabled = snow;
		}
		finally
		{
			_syncingWinter = false;
		}
	}

	private void ApplyWinterLive()
	{
		MainWindow main = MainWindow.GetContext;
		if (main != null)
		{
			main.ApplyWinterSettings();
		}
	}

	private void WinterCheck_Click(object sender, RoutedEventArgs e)
	{
		if (_syncingWinter || Configurations.Get == null)
		{
			return;
		}
		Configurations.Get.Snow = (snowCheck.IsChecked == true);
		Configurations.Get.Garland = (garlandCheck.IsChecked == true);
		Configurations.Save();
		snowDensityPanel.IsEnabled = Configurations.Get.Snow;
		ApplyWinterLive();
	}

	private void SnowDensityRadio_Checked(int density)
	{
		if (_syncingWinter || Configurations.Get == null)
		{
			return;
		}
		if (Configurations.Get.SnowDensity != density)
		{
			Configurations.Get.SnowDensity = density;
			Configurations.Save();
			ApplyWinterLive();
		}
	}

	private void SyncAutoSaveCheck()
	{
		if (autoSaveCheck == null)
		{
			return;
		}
		_syncingAutoSave = true;
		try
		{
			autoSaveCheck.IsChecked = (Configurations.Get == null || Configurations.Get.AutoSave);
		}
		finally
		{
			_syncingAutoSave = false;
		}
	}

	private void AutoSaveCheck_Click(object sender, RoutedEventArgs e)
	{
		if (_syncingAutoSave || Configurations.Get == null)
		{
			return;
		}
		Configurations.Get.AutoSave = (autoSaveCheck.IsChecked == true);
		Configurations.Save();
	}

	private void SyncUpdateCheck()
	{
		if (updateCheck == null)
		{
			return;
		}
		_syncingUpdate = true;
		try
		{
			updateCheck.IsChecked = (Configurations.Get == null || Configurations.Get.UpdateCheck);
		}
		finally
		{
			_syncingUpdate = false;
		}
	}

	private void UpdateCheck_Click(object sender, RoutedEventArgs e)
	{
		if (_syncingUpdate || Configurations.Get == null)
		{
			return;
		}
		Configurations.Get.UpdateCheck = (updateCheck.IsChecked == true);
		Configurations.Save();
	}

	private async void CheckUpdatesButton_Click(object sender, RoutedEventArgs e)
	{
		if (updateCheck == null)
		{
			return;
		}
		checkUpdatesButton.IsEnabled = false;
		updateStatusText.Text = AiText.UpdateCheckingText;
		try
		{
			UpdateInfo info = await UpdateChecker.CheckAsync();
			if (settingsPopup != null)
			{
				settingsPopup.IsOpen = false;
			}
			UpdateChecker.ShowResult(info, MainWindow.GetContext ?? Window.GetWindow(this));
		}
		catch (Exception ex)
		{
			updateStatusText.Text = AiText.UpdateErrorHeader + ": " + ex.Message;
		}
		finally
		{
			checkUpdatesButton.IsEnabled = true;
			if (updateStatusText != null)
			{
				updateStatusText.Text = "";
			}
		}
	}

	private void AccentRadio_Checked(object sender, RoutedEventArgs e)
	{
		if (_syncingTheme)
		{
			return;
		}
		if (sender is RadioButton rb && rb.Tag is string id && id != ThemeManager.Accent)
		{
			ThemeManager.SetAccent(id);
		}
		UpdateThemeRadios();
	}

	private void ThemeRadio_Checked(object sender, RoutedEventArgs e)
	{
		if (_syncingTheme)
		{
			return;
		}
		string mode = "dark";
		if (sender == lightThemeRadio || sender == popupLightRadio)
		{
			mode = "light";
		}
		else if (sender == modernThemeRadio || sender == popupModernRadio)
		{
			mode = "modern";
		}
		if (mode != ThemeManager.Mode)
		{
			ThemeManager.SetMode(mode);
		}
		UpdateThemeRadios();
	}

	private void UpdateZoomValue()
	{
		int zoom = Configurations.Get.Zoom;
		zoomValueText.Text = (100 + zoom * 10) + "%";
	}

	private void ChangeZoom(int targetZoom)
	{
		int z = Math.Max(-10, Math.Min(20, targetZoom));
		Configurations.Get.Zoom = z;
		try
		{
			TabControl tc = EditorPanel.GetTabControl;
			if (tc != null)
			{
				foreach (object item in tc.Items)
				{
					if (item is TabItem ti && ti.Content is Editor ed)
					{
						ed.GetTextEditor.Zoom = z;
					}
				}
			}
		}
		catch
		{
		}
		Configurations.Save();
		UpdateZoomValue();
	}

	private void ZoomOutButton_Click(object sender, RoutedEventArgs e)
	{
		ChangeZoom(Configurations.Get.Zoom - 1);
	}

	private void ZoomInButton_Click(object sender, RoutedEventArgs e)
	{
		ChangeZoom(Configurations.Get.Zoom + 1);
	}

	private void ZoomResetButton_Click(object sender, RoutedEventArgs e)
	{
		ChangeZoom(0);
	}

	public void OpenPanel()
	{
		ReloadPanel();
		settingsPopup.IsOpen = true;
	}

	public void ClosePanel()
	{
		settingsPopup.IsOpen = false;
	}

	private void ReloadPanel()
	{
		ApplyLocalization();
		UpdateThemeRadios();
		UpdateZoomValue();
		SyncUpdateCheck();
		SyncFontControls();
		SyncWinterChecks();
		if (updateStatusText != null)
		{
			updateStatusText.Text = "";
		}
	}

	private void OnlineTasksButton_Click(object sender, RoutedEventArgs e)
	{
		settingsPopup.IsOpen = false;
		OnlineTasksWindow window = new OnlineTasksWindow();
		Window owner = MainWindow.GetContext ?? Window.GetWindow(this);
		if (owner != null && owner.IsVisible)
		{
			window.Owner = owner;
			window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		}
		window.ShowDialog();
	}

	private int _panelClosedTick;

	public bool WasPanelJustClosed(int milliseconds)
	{
		return _panelClosedTick != 0 && unchecked(Environment.TickCount - _panelClosedTick) < milliseconds;
	}

	private void Popup_Closed(object sender, EventArgs e)
	{
		_panelClosedTick = Environment.TickCount;
	}

	private void EditorColorsButton_Click(object sender, RoutedEventArgs e)
	{
		settingsPopup.IsOpen = false;
		ConfigWindowVM configWindowVM = new ConfigWindowVM();
		ConfigWindow configWindow = new ConfigWindow
		{
			DataContext = configWindowVM
		};
		if (configWindow.ShowDialog() == true)
		{
			configWindowVM.RemoveEvents();
			configWindowVM.ColorItems.Clear();
		}
	}

	private void LanguageButton_Click(object sender, RoutedEventArgs e)
	{
		settingsPopup.IsOpen = false;
		new LanguageWindow().ShowDialog();
		ReloadPanel();
	}
}
