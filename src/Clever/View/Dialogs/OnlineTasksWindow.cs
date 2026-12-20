using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using Clever.AI;
using Clever.CommonData;
using Clever.View.Controls;
using Clever.View.Controls.Editors;
using Clever.ViewModel;

namespace Clever.View.Dialogs;

/// <summary>
/// v1.2.0: online task catalog. Shows bundled official tasks plus community tasks published by Clov3r users
/// (textdb.online storage), opens a task as a new editor tab and publishes the current program.
/// Registration is optional: a local account only signs published tasks with a nickname; guests publish as "Гость".
/// </summary>
public partial class OnlineTasksWindow : Window
{
	private CatalogResult _catalog = new CatalogResult();

	private OnlineTask _selected;

	private bool _busy;

	private bool _authRegister = true;

	private bool _loadedOnce;

	private int _officialCount;

	public OnlineTasksWindow()
	{
		InitializeComponent();
		base.Title = AiText.OnlineTitle;
		AutomationProperties.SetAutomationId(this, "onlineTasksWindow");
		ApplyLocalization();
		ApplyAccount();
		tasksList.ItemsSource = _catalog.Tasks;
		base.Loaded += async delegate
		{
			if (!_loadedOnce)
			{
				_loadedOnce = true;
				await LoadCatalogAsync(false);
			}
		};
	}

	private void ApplyLocalization()
	{
		headerText.Text = AiText.OnlineTitle;
		subText.Text = AiText.OnlineSubtitle;
		listHeader.Text = AiText.OnlineListHeader;
		refreshButton.Content = AiText.OnlineRefresh;
		refreshButton.ToolTip = AiText.OnlineRefreshTip;
		publishButton.Content = AiText.OnlinePublish;
		publishButton.ToolTip = AiText.OnlinePublishTip;
		openButton.Content = AiText.OnlineOpenInEditor;
		openButton.ToolTip = AiText.OnlineOpenTip;
		ShowDetails(null);
		// Publish overlay
		pubHeader.Text = AiText.PubHeader;
		pubHintText.Text = AiText.PubHint;
		pubTitleLabel.Text = AiText.PubTitle;
		pubTitleBox.ToolTip = AiText.PubTitleTip;
		pubDescLabel.Text = AiText.PubDesc;
		pubDescBox.ToolTip = AiText.PubDescTip;
		pubCodeLabel.Text = AiText.PubCode;
		pubCodeBox.ToolTip = AiText.PubCodeTip;
		pubSubmitButton.Content = AiText.PubSubmit;
		pubCancelButton.Content = AiText.PubCancel;
		// Auth overlay
		authHint.Text = AiText.AccHint;
		authNickLabel.Text = AiText.AccNick;
		authPassLabel.Text = AiText.AccPassword;
		authPass2Label.Text = AiText.AccPassword2;
		authCancelButton.Content = AiText.AccCancel;
		ApplyAuthMode();
	}

	private void ApplyAccount()
	{
		bool signed = AccountStore.IsSignedIn;
		LocalAccount acc = AccountStore.Current;
		accountText.Text = signed ? AiText.OnlineAccountUser(acc.Nick) : AiText.OnlineAccountGuest;
		accountButton.Content = signed ? AiText.OnlineLogout : AiText.OnlineLogin;
		if (pubAuthorText != null)
		{
			pubAuthorText.Text = signed ? AiText.PubAuthorUser(acc.Nick) : AiText.PubAuthorGuest;
		}
	}

	private void SetStatus(string text)
	{
		statusText.Text = text ?? "";
	}

	private void SetBusy(bool busy)
	{
		_busy = busy;
		refreshButton.IsEnabled = !busy && overlay.Visibility != Visibility.Visible;
		publishButton.IsEnabled = !busy && overlay.Visibility != Visibility.Visible;
		openButton.IsEnabled = !busy && _selected != null;
	}

	private async Task LoadCatalogAsync(bool fromUser)
	{
		if (_busy)
		{
			return;
		}
		string keepId = _selected != null ? _selected.Id : "";
		SetBusy(true);
		if (fromUser)
		{
			SetStatus(AiText.OnlineLoading);
		}
		try
		{
			CatalogResult res = await OnlineTasksService.LoadCatalogAsync(CancellationToken.None);
			_catalog = res;
			_officialCount = 0;
			foreach (OnlineTask t in res.Tasks)
			{
				if (t.IsOfficial)
				{
					_officialCount++;
				}
			}
			tasksList.ItemsSource = null;
			tasksList.ItemsSource = _catalog.Tasks;
			OnlineTask restore = null;
			if (keepId.Length > 0)
			{
				foreach (OnlineTask t in _catalog.Tasks)
				{
					if (t.Id == keepId)
					{
						restore = t;
						break;
					}
				}
			}
			if (restore == null && _catalog.Tasks.Count > 0)
			{
				restore = _catalog.Tasks[0];
			}
			tasksList.SelectedItem = restore;
			ShowDetails(restore);
			if (res.Online)
			{
				SetStatus(AiText.OnlineLoaded(res.Tasks.Count));
			}
			else
			{
				SetStatus(AiText.OnlineOffline(res.Error));
			}
		}
		catch (Exception ex)
		{
			SetStatus(AiText.OnlineOffline(OnlineTasksService.ShortError(ex)));
		}
		finally
		{
			SetBusy(false);
			openButton.IsEnabled = _selected != null;
			refreshButton.IsEnabled = true;
			publishButton.IsEnabled = true;
		}
	}

	private void TasksList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ShowDetails(tasksList.SelectedItem as OnlineTask);
	}

	private void ShowDetails(OnlineTask task)
	{
		_selected = task;
		if (task == null)
		{
			detailTitle.Text = AiText.OnlineListHeader;
			detailMeta.Text = "";
			detailDesc.Text = AiText.OnlineSelectHint;
			codePreview.Text = "";
			openButton.IsEnabled = false;
			return;
		}
		detailTitle.Text = task.Title;
		string meta = task.Badge + "  ·  " + task.Subtitle;
		if (!task.IsOfficial && _catalog.Online)
		{
			meta += "\n" + (task.IsOfficial ? "" : AiText.OnlineBadgeCommunity);
		}
		detailMeta.Text = meta.Trim();
		detailDesc.Text = string.IsNullOrWhiteSpace(task.Description) ? AiText.OnlineSelectHint : task.Description;
		codePreview.Text = string.IsNullOrEmpty(task.Code) ? AiText.Pick("Код задачи загрузится при нажатии «Открыть в редакторе».", "Код задачі завантажиться при натисканні «Відкрити в редакторі».", "The task code will be downloaded when you click \"Open in editor\".") : task.Code;
		openButton.IsEnabled = !_busy;
	}

	private async void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		await LoadCatalogAsync(true);
	}

	private void PublishButton_Click(object sender, RoutedEventArgs e)
	{
		if (_busy)
		{
			return;
		}
		string code = CurrentEditorCode();
		pubTitleBox.Text = "";
		pubDescBox.Text = "";
		pubCodeBox.Text = code ?? "";
		pubErrorText.Text = code == null ? AiText.PubNoCode : "";
		UpdateCounters();
		ApplyAccount();
		ShowOverlay(publishPanel);
		pubTitleBox.Focus();
	}

	/// <summary>Code of the active editor tab, or null when no program is open.</summary>
	private static string CurrentEditorCode()
	{
		try
		{
			TabControl tc = EditorPanel.GetTabControl;
			if (tc == null)
			{
				return null;
			}
			TabItem ti = tc.SelectedItem as TabItem;
			if (ti != null && ti.Content is Editor ed)
			{
				var te = ed.GetTextEditor;
				if (te != null && te.TextArea != null)
				{
					return te.TextArea.Text ?? "";
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private void PubDescBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		UpdateCounters();
		if (pubErrorText != null && pubErrorText.Text.Length > 0)
		{
			pubErrorText.Text = "";
		}
	}

	private void PubCodeBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		UpdateCounters();
		if (pubErrorText != null && pubErrorText.Text.Length > 0)
		{
			pubErrorText.Text = "";
		}
	}

	private void UpdateCounters()
	{
		if (pubDescCounter == null || pubCodeCounter == null)
		{
			return;
		}
		pubDescCounter.Text = AiText.OnlineCounter((pubDescBox.Text ?? "").Length, OnlineTasksService.MaxDesc);
		pubCodeCounter.Text = AiText.OnlineCounter((pubCodeBox.Text ?? "").Length, OnlineTasksService.MaxCode);
	}

	private async void PubSubmit_Click(object sender, RoutedEventArgs e)
	{
		if (_busy)
		{
			return;
		}
		string title = (pubTitleBox.Text ?? "").Trim();
		string desc = (pubDescBox.Text ?? "").Trim();
		string code = pubCodeBox.Text ?? "";
		string error = OnlineTasksService.ValidatePublish(title, desc, code);
		if (error != null)
		{
			pubErrorText.Text = error;
			return;
		}
		pubErrorText.Text = "";
		pubSubmitButton.IsEnabled = false;
		pubCancelButton.IsEnabled = false;
		pubSubmitButton.Content = AiText.PubPublishing;
		SetStatus(AiText.PubPublishing);
		try
		{
			OnlineTask created = await OnlineTasksService.PublishAsync(title, desc, code, AccountStore.AuthorName, "ru", CancellationToken.None);
			CloseOverlay();
			// Insert the new community task right after the official ones and select it.
			int insertAt = Math.Min(_officialCount, _catalog.Tasks.Count);
			_catalog.Tasks.Insert(insertAt, created);
			tasksList.ItemsSource = null;
			tasksList.ItemsSource = _catalog.Tasks;
			tasksList.SelectedItem = created;
			tasksList.ScrollIntoView(created);
			ShowDetails(created);
			SetStatus(AiText.PubDone(created.Title));
		}
		catch (Exception ex)
		{
			string msg = ex.Message ?? "";
			pubErrorText.Text = msg.StartsWith(AiText.PubFailed("").Trim(), StringComparison.Ordinal) || msg.Length < 40 ? AiText.PubFailed(OnlineTasksService.ShortError(ex)) : msg;
			SetStatus("");
		}
		finally
		{
			pubSubmitButton.IsEnabled = true;
			pubCancelButton.IsEnabled = true;
			pubSubmitButton.Content = AiText.PubSubmit;
		}
	}

	private void PubCancel_Click(object sender, RoutedEventArgs e)
	{
		CloseOverlay();
	}

	private async void OpenButton_Click(object sender, RoutedEventArgs e)
	{
		OnlineTask task = _selected;
		if (_busy || task == null)
		{
			return;
		}
		SetBusy(true);
		openButton.IsEnabled = false;
		SetStatus(AiText.OnlineDownloading);
		try
		{
			string code = await OnlineTasksService.GetCodeAsync(task, CancellationToken.None);
			string path = SaveTaskToDisk(task, code);
			codePreview.Text = code;
			SetStatus("");
			MainWindowVM.FileNew(path, false);
			Close();
		}
		catch (Exception ex)
		{
			SetStatus(AiText.OnlineOpenFailed(OnlineTasksService.ShortError(ex)));
			SetBusy(false);
			openButton.IsEnabled = true;
		}
	}

	/// <summary>Writes the downloaded code to %APPDATA%\Clov3r\Online\&lt;name&gt;.bp and returns the unique path.</summary>
	private static string SaveTaskToDisk(OnlineTask task, string code)
	{
		string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Clov3r", "Online");
		Directory.CreateDirectory(dir);
		StringBuilder sb = new StringBuilder();
		foreach (char c in (task.Title ?? "task"))
		{
			if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
			{
				sb.Append(c);
			}
			else if (char.IsWhiteSpace(c))
			{
				sb.Append('_');
			}
			if (sb.Length >= 40)
			{
				break;
			}
		}
		string baseName = sb.Length > 0 ? sb.ToString().Trim('_') : "task";
		if (baseName.Length == 0)
		{
			baseName = "task";
		}
		string id = (task.Id ?? "").Length > 8 ? task.Id.Substring(0, 8) : (task.Id ?? "official");
		string name = baseName + "_" + id;
		// The id in the name keeps downloads of different tasks apart; re-downloading the same task refreshes the copy.
		string path = Path.Combine(dir, name + ".bp");
		File.WriteAllText(path, code, new UTF8Encoding(false));
		return path;
	}

	// ===== overlays =====

	private void ShowOverlay(FrameworkElement panel)
	{
		overlay.Visibility = Visibility.Visible;
		publishPanel.Visibility = (panel == publishPanel) ? Visibility.Visible : Visibility.Collapsed;
		authPanel.Visibility = (panel == authPanel) ? Visibility.Visible : Visibility.Collapsed;
		refreshButton.IsEnabled = false;
		publishButton.IsEnabled = false;
		openButton.IsEnabled = false;
	}

	private void CloseOverlay()
	{
		overlay.Visibility = Visibility.Collapsed;
		publishPanel.Visibility = Visibility.Collapsed;
		authPanel.Visibility = Visibility.Collapsed;
		if (!_busy)
		{
			refreshButton.IsEnabled = true;
			publishButton.IsEnabled = true;
			openButton.IsEnabled = _selected != null;
		}
	}

	// ===== account =====

	private void AccountButton_Click(object sender, RoutedEventArgs e)
	{
		if (AccountStore.IsSignedIn)
		{
			AccountStore.Logout();
			ApplyAccount();
			SetStatus(AiText.AccLoggedOut);
			return;
		}
		authErrorText.Text = "";
		authNickBox.Text = AccountStore.HasStoredAccount ? AccountStore.Current.Nick : "";
		authPassBox.Password = "";
		authPass2Box.Password = "";
		_authRegister = !AccountStore.HasStoredAccount;
		ApplyAuthMode();
		ShowOverlay(authPanel);
		if (_authRegister)
		{
			authNickBox.Focus();
		}
		else
		{
			authPassBox.Focus();
		}
	}

	private void ApplyAuthMode()
	{
		if (authHeader == null)
		{
			return;
		}
		authHeader.Text = _authRegister ? AiText.AccHeaderRegister : AiText.AccHeaderLogin;
		authSubmitButton.Content = _authRegister ? AiText.AccRegister : AiText.AccLogin;
		authPass2Label.Visibility = _authRegister ? Visibility.Visible : Visibility.Collapsed;
		authPass2Box.Visibility = _authRegister ? Visibility.Visible : Visibility.Collapsed;
		authNickBox.IsEnabled = _authRegister;
		// Login is only possible when a signed-out account exists; switching from register is only possible then.
		if (!_authRegister)
		{
			authSwitchText.Text = AccountStore.Current.Nick ?? "";
			authSwitchButton.Content = AiText.AccHeaderRegister;
			authSwitchButton.Visibility = Visibility.Visible;
		}
		else if (AccountStore.HasStoredAccount)
		{
			authSwitchText.Text = "";
			authSwitchButton.Content = AiText.AccHeaderLogin;
			authSwitchButton.Visibility = Visibility.Visible;
		}
		else
		{
			authSwitchText.Text = "";
			authSwitchButton.Visibility = Visibility.Collapsed;
		}
	}

	private void AuthSwitch_Click(object sender, RoutedEventArgs e)
	{
		_authRegister = !_authRegister;
		authErrorText.Text = "";
		if (AccountStore.HasStoredAccount)
		{
			authNickBox.Text = _authRegister ? "" : AccountStore.Current.Nick;
		}
		authPassBox.Password = "";
		authPass2Box.Password = "";
		ApplyAuthMode();
		authNickBox.Focus();
	}

	private void AuthSubmit_Click(object sender, RoutedEventArgs e)
	{
		authErrorText.Text = "";
		try
		{
			LocalAccount acc;
			if (_authRegister)
			{
				acc = AccountStore.Register(authNickBox.Text, authPassBox.Password, authPass2Box.Password);
				ApplyAccount();
				CloseOverlay();
				SetStatus(AiText.AccWelcomeRegister(acc.Nick));
			}
			else
			{
				acc = AccountStore.Login(authNickBox.Text, authPassBox.Password);
				ApplyAccount();
				CloseOverlay();
				SetStatus(AiText.AccWelcomeLogin(acc.Nick));
			}
		}
		catch (Exception ex)
		{
			authErrorText.Text = ex.Message;
		}
	}

	private void AuthCancel_Click(object sender, RoutedEventArgs e)
	{
		CloseOverlay();
	}
}
