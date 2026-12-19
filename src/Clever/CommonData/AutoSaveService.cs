using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows.Threading;
using Clever.AI;
using Clever.Model.Utils;
using Clever.ViewModel;

namespace Clever.CommonData;

/// <summary>
/// Periodic autosave: dirty programs with a real file on disk are written automatically,
/// and every dirty buffer gets a recovery draft in %APPDATA%\Clov3r\&lt;version&gt;\Recovery.
/// </summary>
public static class AutoSaveService
{
	public sealed class DraftInfo
	{
		public string DraftPath { get; set; }

		public string Name { get; set; }

		public string OriginalPath { get; set; }

		public DateTime SavedAt { get; set; }

		public string Text { get; set; }
	}

	public const int IntervalSeconds = 20;

	private static DispatcherTimer _timer;

	private static bool _running;

	public static string RecoveryDir
	{
		get
		{
			string root = ((Configurations.Get != null) ? Configurations.Get.FullPath : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Clov3r"));
			return Path.Combine(root, "Recovery");
		}
	}

	public static bool IsEnabled => Configurations.Get != null && Configurations.Get.AutoSave;

	public static void Start()
	{
		if (_timer != null)
		{
			_timer.Stop();
		}
		_timer = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromSeconds(IntervalSeconds)
		};
		_timer.Tick += delegate
		{
			RunNow();
		};
		_timer.Start();
	}

	public static void Stop()
	{
		if (_timer != null)
		{
			_timer.Stop();
		}
	}

	/// <summary>Runs one autosave pass on the UI thread. Returns the number of saved buffers.</summary>
	public static int RunNow()
	{
		if (_running || !IsEnabled || MainWindowVM.Project == null || MainWindowVM.ProgramNameList == null)
		{
			return 0;
		}
		int count = 0;
		int savedFiles = 0;
		_running = true;
		try
		{
			Directory.CreateDirectory(RecoveryDir);
			List<TabItem> tabs = new List<TabItem>(MainWindowVM.ProgramNameList);
			foreach (TabItem tab in tabs)
			{
				ProgramData data = MainWindowVM.Project.GetProgramData(tab);
				if (data == null || data.Editor == null)
				{
					continue;
				}
				bool dirty = data.TextChange || data.GetHeaderChangeText != "";
				if (!dirty)
				{
					DeleteDraft(data);
					continue;
				}
				string text = data.Editor.TextArea.Text ?? "";
				if (!WriteDraft(data, text))
				{
					continue;
				}
				bool hasDiskFile = !string.IsNullOrEmpty(data.FullPath) && File.Exists(data.FullPath);
				if (hasDiskFile)
				{
					try
					{
						File.WriteAllText(data.FullPath, text);
						DeleteDraft(data);
						data.TextChange = false;
						savedFiles++;
						count++;
					}
					catch
					{
						// Keep the recovery draft; the next pass will try again.
						count++;
					}
				}
				else
				{
					// Buffer without a file on disk: the draft is the only autosave.
					count++;
				}
			}
		}
		catch
		{
		}
		finally
		{
			_running = false;
		}
		if (savedFiles > 0)
		{
			Status.Clear();
			Status.Add(AiText.AutoSavedStatus(savedFiles));
		}
		return count;
	}

	private static string DraftPathFor(ProgramData data)
	{
		return DraftPathForName(data.Name);
	}

	private static string DraftPathForName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			name = "program";
		}
		char[] invalid = Path.GetInvalidFileNameChars();
		StringBuilder sb = new StringBuilder(name.Length);
		foreach (char c in name)
		{
			sb.Append((Array.IndexOf(invalid, c) >= 0) ? '_' : c);
		}
		return Path.Combine(RecoveryDir, sb.ToString() + ".draft");
	}

	private static bool WriteDraft(ProgramData data, string text)
	{
		try
		{
			Directory.CreateDirectory(RecoveryDir);
			string path = DraftPathFor(data);
			string tmp = path + ".tmp";
			string payload = data.Name + "\n" + Convert.ToBase64String(Encoding.UTF8.GetBytes(data.FullPath ?? "")) + "\n" + DateTime.Now.ToString("o") + "\n" + text;
			File.WriteAllText(tmp, payload, new UTF8Encoding(false));
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			File.Move(tmp, path);
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static void DeleteDraft(ProgramData data)
	{
		if (data == null)
		{
			return;
		}
		TryDelete(DraftPathFor(data));
	}

	public static void DeleteDraft(DraftInfo draft)
	{
		if (draft != null)
		{
			TryDelete(draft.DraftPath);
		}
	}

	public static void DeleteDraftByName(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			TryDelete(DraftPathForName(name));
		}
	}

	public static void DeleteAllDrafts()
	{
		try
		{
			if (!Directory.Exists(RecoveryDir))
			{
				return;
			}
			foreach (string file in Directory.GetFiles(RecoveryDir, "*.draft"))
			{
				TryDelete(file);
			}
		}
		catch
		{
		}
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (!string.IsNullOrEmpty(path) && File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}

	/// <summary>Reads recovery drafts that still differ from the files on disk.</summary>
	public static List<DraftInfo> LoadDrafts()
	{
		List<DraftInfo> result = new List<DraftInfo>();
		try
		{
			if (!Directory.Exists(RecoveryDir))
			{
				return result;
			}
			foreach (string file in Directory.GetFiles(RecoveryDir, "*.draft"))
			{
				DraftInfo info = ReadDraft(file);
				if (info == null)
				{
					TryDelete(file);
					continue;
				}
				try
				{
					if (!string.IsNullOrEmpty(info.OriginalPath) && File.Exists(info.OriginalPath))
					{
						string disk = File.ReadAllText(info.OriginalPath);
						if (disk == info.Text)
						{
							// Draft is identical to the file on disk (it was saved after the draft was made).
							TryDelete(file);
							continue;
						}
					}
				}
				catch
				{
				}
				result.Add(info);
			}
		}
		catch
		{
		}
		return result.OrderByDescending((DraftInfo d) => d.SavedAt).ToList();
	}

	private static DraftInfo ReadDraft(string path)
	{
		try
		{
			string raw = File.ReadAllText(path, Encoding.UTF8);
			int n1 = raw.IndexOf('\n');
			if (n1 < 0)
			{
				return null;
			}
			int n2 = raw.IndexOf('\n', n1 + 1);
			if (n2 < 0)
			{
				return null;
			}
			int n3 = raw.IndexOf('\n', n2 + 1);
			if (n3 < 0)
			{
				return null;
			}
			string name = raw.Substring(0, n1).TrimEnd('\r');
			string path64 = raw.Substring(n1 + 1, n2 - n1 - 1).TrimEnd('\r');
			string timeText = raw.Substring(n2 + 1, n3 - n2 - 1).TrimEnd('\r');
			string text = raw.Substring(n3 + 1);
			string originalPath = "";
			try
			{
				originalPath = Encoding.UTF8.GetString(Convert.FromBase64String(path64));
			}
			catch
			{
			}
			DateTime savedAt;
			if (!DateTime.TryParse(timeText, null, System.Globalization.DateTimeStyles.RoundtripKind, out savedAt))
			{
				savedAt = File.GetLastWriteTime(path);
			}
			if (string.IsNullOrWhiteSpace(name))
			{
				name = Path.GetFileNameWithoutExtension(path) + MainWindowVM.ext;
			}
			return new DraftInfo
			{
				DraftPath = path,
				Name = name,
				OriginalPath = originalPath,
				SavedAt = savedAt,
				Text = text
			};
		}
		catch
		{
			return null;
		}
	}
}
