using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Clever.AI;

namespace Clever.CommonData;

/// <summary>
/// v1.2.0 (#48): one-click update installation.
/// Downloads the Clov3r.exe asset of the latest release, verifies its SHA-256 digest from the GitHub API
/// and then hands over to a tiny cmd helper that waits for this process to exit, replaces the running exe
/// and starts it again (so Clov3r restarts itself as the new version).
/// </summary>
internal static class UpdateInstaller
{
	private static readonly HttpClient Http = CreateClient();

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
			Timeout = TimeSpan.FromMinutes(10)
		};
		c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Clov3r/" + UpdateChecker.CurrentVersion);
		return c;
	}

	/// <summary>Returns the expected SHA-256 hex string (lower case) from a digest like "sha256:AB12...".</summary>
	public static string ExpectedSha256(UpdateInfo info)
	{
		string digest = (info != null) ? (info.AssetDigest ?? "").Trim() : "";
		if (!digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
		{
			return "";
		}
		return digest.Substring("sha256:".Length).Trim().ToLowerInvariant();
	}

	/// <summary>Directory for downloaded update files: %TEMP%\Clov3rUpdate.</summary>
	public static string UpdateTempDir => Path.Combine(Path.GetTempPath(), "Clov3rUpdate");

	private static bool IsLocalSource(string source)
	{
		if (string.IsNullOrWhiteSpace(source))
		{
			return false;
		}
		if (source.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return source.IndexOf("://", StringComparison.Ordinal) < 0;
	}

	/// <summary>
	/// Downloads the release asset into the update temp folder, reports progress (0-100, -1 when the total size is unknown)
	/// and verifies SHA-256. Throws InvalidOperationException with a localized message on any failure; a mismatching
	/// file is deleted before the exception is thrown.
	/// </summary>
	public static async Task<string> DownloadAsync(UpdateInfo info, IProgress<int> progress, CancellationToken ct)
	{
		string expected = ExpectedSha256(info);
		if (expected.Length != 64)
		{
			throw new InvalidOperationException(AiText.UpdateNoDigest);
		}
		string url = (info.AssetUrl ?? "").Trim();
		if (url.Length == 0)
		{
			throw new InvalidOperationException(AiText.UpdateNoAsset);
		}
		string dir = UpdateTempDir;
		Directory.CreateDirectory(dir);
		string safeName = string.IsNullOrWhiteSpace(info.AssetName) ? "Clov3r.exe" : Path.GetFileName(info.AssetName);
		string target = Path.Combine(dir, "Clov3r-" + info.LatestVersion + ".exe");
		string partial = target + ".part";
		try
		{
			if (File.Exists(partial))
			{
				File.Delete(partial);
			}
		}
		catch
		{
		}
		try
		{
			if (info.AllowLocalAsset && IsLocalSource(url))
			{
				string local = url.StartsWith("file:", StringComparison.OrdinalIgnoreCase) ? new Uri(url).LocalPath : url;
				if (!File.Exists(local))
				{
					throw new InvalidOperationException("Local update file not found: " + local);
				}
				using (FileStream src = new FileStream(local, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				using (FileStream dst = new FileStream(partial, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					byte[] buffer = new byte[81920];
					long total = src.Length;
					long done = 0;
					int read;
					while ((read = await src.ReadAsync(buffer, 0, buffer.Length, ct).ConfigureAwait(false)) > 0)
					{
						await dst.WriteAsync(buffer, 0, read, ct).ConfigureAwait(false);
						done += read;
						progress?.Report(total > 0 ? (int)Math.Min(100, done * 100 / total) : -1);
					}
				}
			}
			else
			{
				using (HttpResponseMessage resp = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
				{
					if (!resp.IsSuccessStatusCode)
					{
						throw new InvalidOperationException("HTTP " + (int)resp.StatusCode + " " + resp.ReasonPhrase);
					}
					long total = resp.Content.Headers.ContentLength ?? ((info.AssetSize > 0) ? info.AssetSize : -1);
					using (Stream src = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false))
					using (FileStream dst = new FileStream(partial, FileMode.Create, FileAccess.Write, FileShare.None))
					{
						byte[] buffer = new byte[81920];
						long done = 0;
						int read;
						while ((read = await src.ReadAsync(buffer, 0, buffer.Length, ct).ConfigureAwait(false)) > 0)
						{
							await dst.WriteAsync(buffer, 0, read, ct).ConfigureAwait(false);
							done += read;
							if (total > 0)
							{
								progress?.Report((int)Math.Min(100, done * 100 / total));
							}
							else
							{
								progress?.Report(-1);
							}
						}
					}
				}
			}
			string actual;
			using (SHA256 sha = SHA256.Create())
			using (FileStream fs = new FileStream(partial, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				actual = BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant();
			}
			if (!string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
			{
				TryDelete(partial);
				throw new InvalidOperationException(AiText.UpdateHashMismatch(expected, actual));
			}
			TryDelete(target);
			File.Move(partial, target);
			return target;
		}
		catch (OperationCanceledException)
		{
			TryDelete(partial);
			throw;
		}
		catch (InvalidOperationException)
		{
			TryDelete(partial);
			throw;
		}
		catch (Exception ex)
		{
			TryDelete(partial);
			throw new InvalidOperationException(ex.Message, ex);
		}
	}

	/// <summary>
	/// Starts the cmd helper that waits for this process to exit, copies the downloaded exe over the current exe
	/// and starts the new version. Returns the helper process. The helper receives no paths in its body (they are
	/// passed as arguments), so non-ASCII user names and temp folders work.
	/// </summary>
	public static Process LaunchSwap(string downloadedExe, string targetExe, int currentPid, string helperArgs = null)
	{
		string dir = UpdateTempDir;
		Directory.CreateDirectory(dir);
		string script = Path.Combine(dir, "clov3r-swap.cmd");
		string body =
			"@echo off\r\n" +
			"setlocal enableextensions\r\n" +
			"set \"WPID=%~1\"\r\n" +
			"set \"SRC=%~2\"\r\n" +
			"set \"DST=%~3\"\r\n" +
			"set \"DSTDIR=%~dp3\"\r\n" +
			"set \"TRIES=0\"\r\n" +
			":wait\r\n" +
			"tasklist /FI \"PID eq %WPID%\" 2>nul | findstr /C:\"%WPID%\" >nul\r\n" +
			"if not errorlevel 1 (\r\n" +
			"  ping -n 2 127.0.0.1 >nul\r\n" +
			"  goto wait\r\n" +
			")\r\n" +
			":copy\r\n" +
			"copy /Y \"%SRC%\" \"%DST%\" >nul 2>&1\r\n" +
			"if not errorlevel 1 goto run\r\n" +
			"set /a TRIES+=1\r\n" +
			"if %TRIES% GEQ 25 goto run\r\n" +
			"ping -n 2 127.0.0.1 >nul\r\n" +
			"goto copy\r\n" +
			":run\r\n" +
			"if exist \"%DST%\" start \"\" /D \"%DSTDIR%\" \"%DST%\"\r\n" +
			"(goto) 2>nul & del /F /Q \"%~f0\"\r\n";
		// The helper is pure ASCII, so ASCII is always a safe encoding for it.
		File.WriteAllText(script, body, Encoding.ASCII);
		string args = "\"" + currentPid.ToString() + "\" \"" + downloadedExe + "\" \"" + targetExe + "\"";
		ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c \"\"" + script + "\" " + args + "\"")
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			WindowStyle = ProcessWindowStyle.Hidden,
			WorkingDirectory = dir
		};
		return Process.Start(psi);
	}

	/// <summary>Path of the currently running Clov3r.exe.</summary>
	public static string CurrentExePath
	{
		get
		{
			try
			{
				string path = Process.GetCurrentProcess().MainModule.FileName;
				if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
				{
					return path;
				}
			}
			catch
			{
			}
			return System.Reflection.Assembly.GetExecutingAssembly().Location;
		}
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}
}
