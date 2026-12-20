using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using Clever.AI;
using Clever.View.Dialogs;

namespace Clever.CommonData;

public sealed class UpdateInfo
{
	public bool Ok;

	public bool HasUpdate;

	public string CurrentVersion = "";

	public string LatestVersion = "";

	public string ReleaseName = "";

	public string ReleaseUrl = "";

	public string ReleaseNotes = "";

	public string Error = "";

	// v1.2.0 (#48): Clov3r.exe asset of the latest release for one-click installation
	public string AssetName = "";

	public string AssetUrl = "";

	/// <summary>SHA-256 digest reported by the GitHub API, e.g. "sha256:0c9c4f...". Empty when the release has none.</summary>
	public string AssetDigest = "";

	public long AssetSize;

	/// <summary>True only when the feed itself was taken from a local file / file: URI (test override CLOV3R_UPDATE_FEED): allows local asset URLs.</summary>
	public bool AllowLocalAsset;

	/// <summary>True when the release has an exe asset with a SHA-256 digest attached.</summary>
	public bool CanAutoInstall => !string.IsNullOrWhiteSpace(AssetUrl) && !string.IsNullOrWhiteSpace(AssetDigest) && AssetDigest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Checks the latest Clov3r release on GitHub (api.github.com/repos/goinjopaaaa-ui/clov3r/releases/latest).
/// Network problems are reported through UpdateInfo.Error and never crash the IDE.
/// The CLOV3R_UPDATE_FEED environment variable may point to an alternative URL or a local JSON file (used by tests).
/// </summary>
internal static class UpdateChecker
{
	public const string DefaultFeedUrl = "https://api.github.com/repos/goinjopaaaa-ui/clov3r/releases/latest";

	private static readonly HttpClient Http = CreateClient();

	private static readonly Regex VersionRegex = new Regex("(\\d+)(?:\\.(\\d+))?(?:\\.(\\d+))?", RegexOptions.Compiled);

	public static string CurrentVersion
	{
		get
		{
			Version v = Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 2, 0, 0);
			return Normalize(v);
		}
	}

	private static string FeedSource
	{
		get
		{
			try
			{
				string env = Environment.GetEnvironmentVariable("CLOV3R_UPDATE_FEED");
				if (!string.IsNullOrWhiteSpace(env))
				{
					return env.Trim();
				}
			}
			catch
			{
			}
			return DefaultFeedUrl;
		}
	}

	private static HttpClient CreateClient()
	{
		try
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		}
		catch
		{
		}
		HttpClient c = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(8)
		};
		c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Clov3r/" + CurrentVersion);
		c.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/vnd.github+json");
		return c;
	}

	public static async Task<UpdateInfo> CheckAsync(CancellationToken outer = default(CancellationToken))
	{
		UpdateInfo info = new UpdateInfo
		{
			CurrentVersion = CurrentVersion
		};
		try
		{
			using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(outer);
			cts.CancelAfter(TimeSpan.FromSeconds(8));
			string feed = FeedSource;
			info.AllowLocalAsset = feed.StartsWith("file:", StringComparison.OrdinalIgnoreCase) || (feed.IndexOf("://", StringComparison.Ordinal) < 0 && File.Exists(feed));
			string json = await FetchAsync(feed, cts.Token).ConfigureAwait(false);
			Parse(json, info);
			info.Ok = true;
		}
		catch (OperationCanceledException)
		{
			info.Ok = false;
			info.Error = AiText.Pick("Превышено время ожидания ответа GitHub (8 с).", "Перевищено час очікування відповіді GitHub (8 с).", "GitHub response timed out (8 s).");
		}
		catch (Exception ex)
		{
			info.Ok = false;
			info.Error = DescribeError(ex);
		}
		return info;
	}

	private static async Task<string> FetchAsync(string source, CancellationToken ct)
	{
		if (source.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
		{
			source = new Uri(source).LocalPath;
		}
		if (File.Exists(source))
		{
			return await Task.Run(() => File.ReadAllText(source, Encoding.UTF8), ct).ConfigureAwait(false);
		}
		using HttpResponseMessage resp = await Http.GetAsync(source, ct).ConfigureAwait(false);
		string text = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
		if (!resp.IsSuccessStatusCode)
		{
			throw new InvalidOperationException("HTTP " + (int)resp.StatusCode + (string.IsNullOrWhiteSpace(text) ? "" : " " + Short(text, 140)));
		}
		return text;
	}

	private static void Parse(string json, UpdateInfo info)
	{
		JavaScriptSerializer serializer = new JavaScriptSerializer
		{
			MaxJsonLength = 4194304
		};
		Dictionary<string, object> root = serializer.DeserializeObject(json ?? "") as Dictionary<string, object>;
		if (root == null)
		{
			throw new InvalidOperationException("Invalid release feed");
		}
		string tag = GetString(root, "tag_name");
		if (tag.Length == 0)
		{
			tag = GetString(root, "name");
		}
		Version latest = ParseVersion(tag);
		if (latest == null)
		{
			throw new InvalidOperationException("Release version not found in feed");
		}
		Version current = ParseVersion(CurrentVersion) ?? new Version(1, 2, 0);
		info.LatestVersion = Normalize(latest);
		info.ReleaseName = GetString(root, "name");
		info.ReleaseUrl = GetString(root, "html_url");
		info.ReleaseNotes = GetString(root, "body");
		if (info.ReleaseUrl.Length == 0)
		{
			info.ReleaseUrl = AiText.UpdateReleaseUrlFallback;
		}
		ParseAssets(root, info);
		info.HasUpdate = latest > current;
	}

	/// <summary>Picks the Clov3r.exe release asset (name, download URL, SHA-256 digest and size) for the one-click installer.</summary>
	private static void ParseAssets(Dictionary<string, object> root, UpdateInfo info)
	{
		if (!root.TryGetValue("assets", out object raw) || !(raw is object[] assets))
		{
			return;
		}
		Dictionary<string, object> best = null;
		foreach (object item in assets)
		{
			Dictionary<string, object> asset = item as Dictionary<string, object>;
			if (asset == null)
			{
				continue;
			}
			string name = GetString(asset, "name");
			string url = GetString(asset, "browser_download_url");
			if (url.Length == 0 || !name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (string.Equals(name, "Clov3r.exe", StringComparison.OrdinalIgnoreCase))
			{
				best = asset;
				break;
			}
			if (best == null)
			{
				best = asset;
			}
		}
		if (best == null)
		{
			return;
		}
		info.AssetName = GetString(best, "name");
		info.AssetUrl = GetString(best, "browser_download_url");
		info.AssetDigest = GetString(best, "digest");
		if (best.TryGetValue("size", out object sizeObj) && sizeObj != null)
		{
			long size;
			if (long.TryParse(Convert.ToString(sizeObj, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out size) && size > 0)
			{
				info.AssetSize = size;
			}
		}
	}

	private static string GetString(Dictionary<string, object> root, string key)
	{
		if (root.TryGetValue(key, out object value) && value != null && !(value is Dictionary<string, object>) && !(value is object[]))
		{
			return Convert.ToString(value, CultureInfo.InvariantCulture).Trim();
		}
		return "";
	}

	internal static Version ParseVersion(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		Match m = VersionRegex.Match(text.Trim());
		if (!m.Success)
		{
			return null;
		}
		int major = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
		int minor = m.Groups[2].Success ? int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : 0;
		int build = m.Groups[3].Success ? int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture) : 0;
		return new Version(major, minor, build);
	}

	internal static string Normalize(Version v)
	{
		return v.Major + "." + v.Minor + "." + Math.Max(0, v.Build);
	}

	private static string DescribeError(Exception ex)
	{
		Exception inner = ex;
		while (inner is AggregateException agg && agg.InnerException != null)
		{
			inner = agg.InnerException;
		}
		if (inner is HttpRequestException || inner is WebException || inner is System.Net.Sockets.SocketException)
		{
			return AiText.Pick("Нет связи с GitHub. ", "Немає зв'язку з GitHub. ", "Cannot reach GitHub. ") + Short(inner.Message, 160);
		}
		return AiText.Pick("Ошибка проверки обновлений: ", "Помилка перевірки оновлень: ", "Update check error: ") + Short(inner.Message, 200);
	}

	private static string Short(string text, int max)
	{
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		string t = text.Trim().Replace("\r", " ").Replace("\n", " ");
		if (t.Length <= max)
		{
			return t;
		}
		return t.Substring(0, max) + "...";
	}

	/// <summary>Silent background check on application startup. Shows a non-modal window only when a newer release exists.</summary>
	public static async void CheckOnStartup(Window owner)
	{
		try
		{
			if (Configurations.Get == null || !Configurations.Get.UpdateCheck)
			{
				return;
			}
			await Task.Delay(1200).ConfigureAwait(false);
			UpdateInfo info = await CheckAsync().ConfigureAwait(false);
			if (info.Ok && info.HasUpdate)
			{
				UpdateWindow.ShowFor(info, owner, interactive: false);
			}
		}
		catch
		{
		}
	}

	public static async void CheckInteractive(Window owner)
	{
		try
		{
			UpdateInfo info = await CheckAsync().ConfigureAwait(false);
			ShowResult(info, owner);
		}
		catch
		{
		}
	}

	/// <summary>Shows the update dialog with the given check result (used by the "Check for updates" button).</summary>
	public static void ShowResult(UpdateInfo info, Window owner)
	{
		UpdateWindow.ShowFor(info, owner, interactive: true);
	}

	public static string CurrentVersionText => CurrentVersion;
}
