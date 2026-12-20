using System;
using System.Diagnostics;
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
			primaryButton.Content = AiText.UpdateDownloadButton;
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

	private void PrimaryButton_Click(object sender, RoutedEventArgs e)
	{
		if (_hasUpdate)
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
			return;
		}
		Close();
	}

	private void LaterButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
