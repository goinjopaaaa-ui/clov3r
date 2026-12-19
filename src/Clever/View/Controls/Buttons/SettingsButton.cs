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
	private static readonly string[] ProviderIds = new string[5] { "offline", "pollinations", "ollama", "openai", "gemini" };

	private readonly Dictionary<string, RadioButton> _providerRadios = new Dictionary<string, RadioButton>();

	private readonly Dictionary<string, RadioButton> _accentRadios = new Dictionary<string, RadioButton>();

	private AiSettings _settings;

	private string _selectedProvider = "offline";

	private bool _syncingTheme;

	private bool _syncingAutoSave;

	private bool _reloading;

	public SettingsButton()
	{
		InitializeComponent();
		LoadAiSettings();
		ApplyLocalization();
		SetupProviders();
		SetupAccents();
		ApplyProviderFields();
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
		aiSettingsButton.Content = AiText.SettingsAiButton;
		aiSettingsButton.ToolTip = AiText.SettingsAiTip;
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
		aiSectionLabel.Text = AiText.SettingsAiSection;
		modelLabel.Text = AiText.ModelLabel;
		baseUrlLabel.Text = AiText.BaseUrlLabel;
		keyLabel.Text = AiText.ApiKeyLabel;
		saveButton.Content = AiText.SaveButton;
		savedText.Text = AiText.SavedText;
		openChatButton.Content = AiText.SettingsOpenChat;
		openChatButton.ToolTip = AiText.SettingsChatTip;
		includeCodeCheck.Content = AiText.IncludeCode;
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
		LoadAiSettings();
		ApplyLocalization();
		SetupProviders();
		ApplyProviderFields();
		UpdateThemeRadios();
		UpdateZoomValue();
	}

	private void LoadAiSettings()
	{
		_settings = AiSettings.Load();
		_selectedProvider = AiSettings.NormalizeProvider(_settings.Provider);
	}

	private void SetupProviders()
	{
		providerPanel.Children.Clear();
		_providerRadios.Clear();
		Style style = (Style)FindResource("ChipRadio");
		foreach (string id in ProviderIds)
		{
			RadioButton rb = new RadioButton
			{
				Content = AiText.ProviderName(id),
				Style = style,
				GroupName = "settingsAiProvider",
				Tag = id,
				Margin = new Thickness(0.0, 0.0, 8.0, 6.0),
				IsChecked = string.Equals(id, _selectedProvider, StringComparison.OrdinalIgnoreCase)
			};
			rb.Checked += ProviderRadio_Checked;
			_providerRadios[id] = rb;
			providerPanel.Children.Add(rb);
		}
	}

	private void ProviderRadio_Checked(object sender, RoutedEventArgs e)
	{
		if (_reloading)
		{
			return;
		}
		if (sender is RadioButton rb && rb.Tag is string id)
		{
			_selectedProvider = AiSettings.NormalizeProvider(id);
			ApplyProviderFields();
		}
	}

	private void ApplyProviderFields()
	{
		string id = _selectedProvider;
		bool savedThis = string.Equals(AiSettings.NormalizeProvider(_settings.Provider), id, StringComparison.OrdinalIgnoreCase);
		providerHint.Text = AiText.ProviderHint(id);
		modelRow.Visibility = ((id == "offline") ? Visibility.Collapsed : Visibility.Visible);
		urlRow.Visibility = ((id == "ollama" || id == "openai") ? Visibility.Visible : Visibility.Collapsed);
		keyRow.Visibility = ((id == "openai" || id == "gemini") ? Visibility.Visible : Visibility.Collapsed);
		modelBox.Text = ((savedThis && !string.IsNullOrWhiteSpace(_settings.Model)) ? _settings.Model : AiSettings.DefaultModel(id));
		baseUrlBox.Text = ((savedThis && !string.IsNullOrWhiteSpace(_settings.BaseUrl)) ? _settings.BaseUrl : AiSettings.DefaultBaseUrl(id));
		keyBox.Password = (savedThis ? _settings.ApiKey : "");
		includeCodeCheck.IsChecked = _settings.IncludeCode;
		savedText.Visibility = Visibility.Collapsed;
	}

	private void AiSettingsButton_Click(object sender, RoutedEventArgs e)
	{
		if (settingsPopup.IsOpen)
		{
			settingsPopup.IsOpen = false;
		}
		else
		{
			OpenPanel();
		}
	}

	private void Popup_Closed(object sender, EventArgs e)
	{
	}

	private void SaveButton_Click(object sender, RoutedEventArgs e)
	{
		string id = _selectedProvider;
		_settings.Provider = id;
		_settings.Model = ((modelRow.Visibility == Visibility.Visible) ? modelBox.Text.Trim() : "");
		_settings.BaseUrl = ((urlRow.Visibility == Visibility.Visible) ? baseUrlBox.Text.Trim() : "");
		_settings.ApiKey = ((keyRow.Visibility == Visibility.Visible) ? keyBox.Password.Trim() : "");
		_settings.IncludeCode = includeCodeCheck.IsChecked == true;
		_settings.Save();
		savedText.Visibility = Visibility.Visible;
		AiChatWindow.RefreshSettingsFromDisk();
	}

	private void OpenChatButton_Click(object sender, RoutedEventArgs e)
	{
		settingsPopup.IsOpen = false;
		AiChatWindow.ShowWindow();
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
