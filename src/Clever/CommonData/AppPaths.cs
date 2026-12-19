using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading;

namespace Clever.CommonData;

/// <summary>
/// Resolves the resource folders (Localization, Help, Lib, Media, Icons) and the helper runtimes.
/// When Clov3r.exe is used as a single standalone file (no folders next to it), the required files
/// are embedded into the executable and extracted once to %LOCALAPPDATA%\Clov3r\runtime-&lt;version&gt;.
/// When the classic folder layout is present next to the exe, that folder is used directly.
/// </summary>
internal static class AppPaths
{
	private const string RuntimeVersion = "1.0.0.0";

	private const string ArchiveResource = "Clov3r.runtime.zip";

	private static readonly object Sync = new object();

	private static string _baseDir;

	private static bool _resolverHooked;

	public static string BaseDir
	{
		get
		{
			EnsureRuntime();
			return _baseDir;
		}
	}

	public static string LocalizationDir => Path.Combine(BaseDir, "Localization");

	public static string HelpDir => Path.Combine(BaseDir, "Help");

	public static string LibDir => Path.Combine(BaseDir, "Lib");

	public static string MediaDir => Path.Combine(BaseDir, "Media");

	public static string IconsDir => Path.Combine(BaseDir, "Icons");

	public static string RegistryExePath => Path.Combine(BaseDir, "Clov3r Registry.exe");

	public static string ExtractDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Clov3r", "runtime-" + RuntimeVersion);

	public static void EnsureRuntime()
	{
		if (_baseDir != null)
		{
			return;
		}
		lock (Sync)
		{
			if (_baseDir != null)
			{
				return;
			}
			string exeDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "";
			bool fullLayout = Directory.Exists(Path.Combine(exeDir, "Localization"))
				&& Directory.Exists(Path.Combine(exeDir, "Help"))
				&& Directory.Exists(Path.Combine(exeDir, "Lib"))
				&& Directory.Exists(Path.Combine(exeDir, "Icons"))
				&& File.Exists(Path.Combine(exeDir, "Clov3r Registry.exe"));
			if (fullLayout)
			{
				_baseDir = exeDir;
				HookResolver(exeDir, ExtractDir);
				return;
			}
			string dir = ExtractDir;
			string marker = Path.Combine(dir, ".runtime");
			string expected = MarkerValue();
			using (Mutex mutex = new Mutex(false, "Local\\Clov3rRuntimeExtract"))
			{
				bool locked = false;
				try
				{
					try
					{
						locked = mutex.WaitOne(30000);
					}
					catch (AbandonedMutexException)
					{
						locked = true;
					}
					if (!IsUpToDate(marker, expected))
					{
						try
						{
							if (Directory.Exists(dir))
							{
								Directory.Delete(dir, true);
							}
						}
						catch
						{
						}
						Directory.CreateDirectory(dir);
						ExtractRuntime(dir);
						File.WriteAllText(marker, expected);
					}
					_baseDir = dir;
				}
				catch
				{
					if (IsComplete(dir))
					{
						_baseDir = dir;
					}
					else
					{
						_baseDir = exeDir;
					}
				}
				finally
				{
					if (locked)
					{
						try
						{
							mutex.ReleaseMutex();
						}
						catch
						{
						}
					}
				}
			}
			HookResolver(_baseDir, ExtractDir);
		}
	}

	private static bool IsComplete(string dir)
	{
		return File.Exists(Path.Combine(dir, "Interpreter.dll"))
			&& File.Exists(Path.Combine(dir, "ScintillaNET.dll"))
			&& File.Exists(Path.Combine(dir, "Clov3r Registry.exe"))
			&& File.Exists(Path.Combine(dir, "Localization", "setting.txt"))
			&& Directory.Exists(Path.Combine(dir, "Help"));
	}

	private static bool IsUpToDate(string marker, string expected)
	{
		try
		{
			return File.Exists(marker) && File.ReadAllText(marker).Trim() == expected && IsComplete(Path.GetDirectoryName(marker));
		}
		catch
		{
			return false;
		}
	}

	private static string MarkerValue()
	{
		using (Stream stream = typeof(AppPaths).Assembly.GetManifestResourceStream(ArchiveResource))
		{
			return RuntimeVersion + ":" + (stream != null ? stream.Length : 0);
		}
	}

	private static void ExtractRuntime(string dir)
	{
		using (Stream stream = typeof(AppPaths).Assembly.GetManifestResourceStream(ArchiveResource))
		{
			if (stream == null)
			{
				throw new InvalidOperationException("Embedded runtime archive not found: " + ArchiveResource);
			}
			using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read))
			{
				string root = Path.GetFullPath(dir);
				string rootPrefix = root.EndsWith(Path.DirectorySeparatorChar.ToString()) ? root : root + Path.DirectorySeparatorChar;
				foreach (ZipArchiveEntry entry in archive.Entries)
				{
					string relative = entry.FullName.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
					if (relative.Length == 0 || relative.EndsWith(Path.DirectorySeparatorChar.ToString()))
					{
						continue;
					}
					string destination = Path.GetFullPath(Path.Combine(root, relative));
					if (!destination.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					Directory.CreateDirectory(Path.GetDirectoryName(destination));
					entry.ExtractToFile(destination, true);
				}
			}
		}
		ExtractResource("Clov3r.Interpreter.dll", Path.Combine(dir, "Interpreter.dll"));
		ExtractResource("Clov3r.ScintillaNET.dll", Path.Combine(dir, "ScintillaNET.dll"));
	}

	private static void ExtractResource(string resourceName, string destination)
	{
		using (Stream stream = typeof(AppPaths).Assembly.GetManifestResourceStream(resourceName))
		{
			if (stream == null)
			{
				throw new InvalidOperationException("Embedded resource not found: " + resourceName);
			}
			using (FileStream file = new FileStream(destination, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				stream.CopyTo(file);
			}
		}
	}

	private static void HookResolver(string primaryDir, string fallbackDir)
	{
		if (_resolverHooked)
		{
			return;
		}
		_resolverHooked = true;
		AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs args)
		{
			try
			{
				string simple = new AssemblyName(args.Name).Name;
				if (simple != "Interpreter" && simple != "ScintillaNET")
				{
					return null;
				}
				string[] dirs = { primaryDir, fallbackDir };
				foreach (string dir in dirs)
				{
					if (string.IsNullOrEmpty(dir))
					{
						continue;
					}
					string path = Path.Combine(dir, simple + ".dll");
					if (File.Exists(path))
					{
						return Assembly.LoadFrom(path);
					}
				}
			}
			catch
			{
			}
			return null;
		};
	}
}
