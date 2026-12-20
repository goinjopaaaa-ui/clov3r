using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using Clever.AI;
using Clever.CommonData;

namespace Clever.View.Dialogs;

public partial class UpdateWindow : Window
{
	private static UpdateWindow _current;

	private readonly UpdateInfo _info;

	private readonly bool _hasUpdate;

	private bool _busy;

	private string _downloadedPath;

	private bool _readyToRestart;

	public UpdateWindow(UpdateInfo info)
	{
		InitializeComponent();
		_info = info ?? new UpdateInfo();
		_hasUpdate = _info.Ok && _info.HasUpdate;
		base.Title = AiText.UpdateWindowTitle;
		AutomationProperties.SetAutomationId(this, "updateWindow");
		notesHeader.Text = AiText.UpdateNotesHeader;
		notesPanel.Visibility = Visibility.Collapsed;
		errorText.Visibility = Visibility.Collapsed;
		progressPanel.Visibility = Visibility.Collapsed;
		laterButton.Content = AiText.UpdateLaterButton;
		if (!_info.Ok)
		{
			headerText.Text = AiText.UpdateErrorHeader;
			subText.Text = AiText.UpdateErrorSub(_info.Error);
			primaryButton.Content = AiText.UpdateCloseButton;
			laterButton.Visibility = Visibility.Collapsed;
		}
		else if (_hasUpdate)
		{
			headerText.Text = AiText.UpdateNewHeader(_info.LatestVersion);
			subText.Text = AiText.UpdateNewSub(_info.CurrentVersion, _info.LatestVersion);
			// v1.2.0 (#48): one-click install when the release has an exe asset with a SHA-256 digest.
			primaryButton.Content = _info.CanAutoInstall ? AiText.UpdateDownloadButton : AiText.UpdateOpenReleaseButton;
			string notes = (_info.ReleaseNotes ?? "").Trim();
			if (notes.Length > 0)
			{
				if (notes.Length > 2500)
				{
					notes = notes.Substring(0, 2500).TrimEnd() + "…";
				}
				notesText.Text = notes;
				notesPanel.Visibility = Visibility.Visible;
			}
			if (!string.IsNullOrWhiteSpace(_info.ReleaseUrl))
			{
				errorText.Text = _info.ReleaseUrl;
				errorText.Visibility = Visibility.Visible;
			}
		}
		else
		{
			headerText.Text = AiText.UpdateLatestHeader;
			subText.Text = AiText.UpdateLatestSub(_info.CurrentVersion);
			primaryButton.Content = AiText.UpdateCloseButton;
			laterButton.Visibility = Visibility.Collapsed;
		}
	}

	public static void ShowFor(UpdateInfo info, Window owner, bool interactive)
	{
		if (info == null || (!info.Ok && !interactive))
		{
			return;
		}
		Application app = Application.Current;
		if (app == null)
		{
			return;
		}
		app.Dispatcher.BeginInvoke(new Action(delegate
		{
			try
			{
				if (_current != null)
				{
					try
					{
						_current.Close();
					}
					catch
					{
					}
					_current = null;
				}
				UpdateWindow win = new UpdateWindow(info);
				MainWindow main = (owner as MainWindow) ?? MainWindow.GetContext;
				if (main != null && main.IsVisible && !ReferenceEquals(main, win))
				{
					win.Owner = main;
					win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
				}
				else
				{
					win.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				}
				_current = win;
				win.Closed += delegate
				{
					if (ReferenceEquals(_current, win))
					{
						_current = null;
					}
				};
				if (interactive)
				{
					win.ShowDialog();
				}
				else
				{
					win.Show();
				}
			}
			catch
			{
			}
		}));
	}

	private void SetStatus(string text, bool visible)
	{
		statusText.Text = text ?? "";
		progressPanel.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
	}

	private async void PrimaryButton_Click(object sender, RoutedEventArgs e)
	{
		if (_busy)
		{
			return;
		}
		if (!_hasUpdate)
		{
			Close();
			return;
		}
		if (_readyToRestart)
		{
			StartRestart();
			return;
		}
		if (!_info.CanAutoInstall)
		{
			OpenReleasePage();
			return;
		}
		await StartDownloadAsync();
	}

	private async Task StartDownloadAsync()
	{
		_busy = true;
		primaryButton.IsEnabled = false;
		laterButton.IsEnabled = false;
		progressBar.Value = 0;
		SetStatus(AiText.UpdateDownloadingUnknown, true);
		IProgress<int> progress = new Progress<int>(delegate(int percent)
		{
			if (percent < 0)
			{
				progressBar.IsIndeterminate = true;
				statusText.Text = AiText.UpdateDownloadingUnknown;
			}
			else
			{
				progressBar.IsIndeterminate = false;
				progressBar.Value = percent;
				statusText.Text = AiText.UpdateDownloading(percent);
			}
		});
		try
		{
			string path = await UpdateInstaller.DownloadAsync(_info, progress, CancellationToken.None);
			progressBar.IsIndeterminate = false;
			progressBar.Value = 100;
			_downloadedPath = path;
			_readyToRestart = true;
			string sha = UpdateInstaller.ExpectedSha256(_info);
			SetStatus(AiText.UpdateVerified(sha) + "\n" + AiText.UpdateReady, true);
			primaryButton.Content = AiText.UpdateRestartButton;
			primaryButton.IsEnabled = true;
			laterButton.IsEnabled = true;
		}
		catch (Exception ex)
		{
			progressBar.IsIndeterminate = false;
			SetStatus(AiText.UpdateDownloadFailed(ex.Message), true);
			errorText.Text = _info.ReleaseUrl;
			errorText.Visibility = Visibility.Visible;
			primaryButton.Content = AiText.UpdateOpenReleaseButton;
			primaryButton.IsEnabled = true;
			laterButton.IsEnabled = true;
		}
		finally
		{
			_busy = false;
		}
	}

	private void StartRestart()
	{
		if (string.IsNullOrEmpty(_downloadedPath))
		{
			return;
		}
		try
		{
			string target = UpdateInstaller.CurrentExePath;
			Process helper = UpdateInstaller.LaunchSwap(_downloadedPath, target, Process.GetCurrentProcess().Id);
			if (helper == null)
			{
				SetStatus(AiText.UpdateRestartFailed("cmd.exe"), true);
				return;
			}
			// The helper waits for this process to exit, replaces the exe and starts the new version.
			Application.Current.Shutdown();
		}
		catch (Exception ex)
		{
			SetStatus(AiText.UpdateRestartFailed(ex.Message), true);
		}
	}

	private void OpenReleasePage()
	{
		string url = string.IsNullOrWhiteSpace(_info.ReleaseUrl) ? AiText.UpdateReleaseUrlFallback : _info.ReleaseUrl;
		try
		{
			Process.Start(new ProcessStartInfo(url)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			errorText.Text = AiText.UpdateOpenFailed + ex.Message;
			errorText.Visibility = Visibility.Visible;
			return;
		}
		Close();
	}

	private void LaterButton_Click(object sender, RoutedEventArgs e)
	{
		if (_busy)
		{
			return;
		}
		Close();
	}
}
