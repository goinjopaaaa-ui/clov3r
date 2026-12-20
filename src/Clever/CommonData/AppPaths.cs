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
/// Since v1.2.0 the embedded runtime is split into two archives (#55, faster startup):
///   Clov3r.runtime.zip - Localization, Help, Lib, Icons, Registry exe (~360 KB) extracted at startup;
///   Clov3r.media.zip   - Media/Images and Media/Sounds (~4.3 MB, 512 files) extracted lazily on first use of the brick help.
/// </summary>
internal static class AppPaths
{
	private const string RuntimeVersion = "1.2.0.0";

	private const string ArchiveResource = "Clov3r.runtime.zip";

	private const string MediaArchiveResource = "Clov3r.media.zip";

	private static readonly object Sync = new object();

	private static readonly object MediaSync = new object();

	private static string _baseDir;

	private static string _mediaDir;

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

	/// <summary>Heavy brick-help media; extracted from Clov3r.media.zip only when first requested.</summary>
	public static string MediaDir
	{
		get
		{
			EnsureMedia();
			return _mediaDir;
		}
	}

	public static string IconsDir => Path.Combine(BaseDir, "Icons");

	public static string RegistryExePath => Path.Combine(BaseDir, "Clov3r Registry.exe");

	public static string ExtractDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Clov3r", "runtime-" + RuntimeVersion);

	/// <summary>True when the runtime was extracted from embedded archives (standalone exe) rather than taken from the folder layout.</summary>
	public static bool IsStandalone { get; private set; }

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
				IsStandalone = false;
				HookResolver(exeDir, ExtractDir);
				return;
			}
			IsStandalone = true;
			string dir = ExtractDir;
			string marker = Path.Combine(dir, ".runtime");
			string expected = MarkerValue(ArchiveResource);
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
					if (!IsUpToDate(marker, expected, IsComplete))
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
						ExtractArchive(ArchiveResource, dir);
						ExtractResource("Clov3r.Interpreter.dll", Path.Combine(dir, "Interpreter.dll"));
						ExtractResource("Clov3r.ScintillaNET.dll", Path.Combine(dir, "ScintillaNET.dll"));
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

	private static void EnsureMedia()
	{
		if (_mediaDir != null)
		{
			return;
		}
		EnsureRuntime();
		lock (MediaSync)
		{
			if (_mediaDir != null)
			{
				return;
			}
			string baseDir = _baseDir;
			string dir = Path.Combine(baseDir, "Media");
			// Folder layout next to the exe: Media is already there, nothing to unpack.
			if (!IsStandalone || IsMediaComplete(dir))
			{
				_mediaDir = dir;
				return;
			}
			string marker = Path.Combine(dir, ".media");
			string expected = MarkerValue(MediaArchiveResource);
			try
			{
				using (Mutex mutex = new Mutex(false, "Local\\Clov3rMediaExtract"))
				{
					bool locked = false;
					try
					{
						try
						{
							locked = mutex.WaitOne(60000);
						}
						catch (AbandonedMutexException)
						{
							locked = true;
						}
						if (!IsUpToDate(marker, expected, IsMediaComplete))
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
							// Entries of Clov3r.media.zip are stored as "Media/Images/..." and "Media/Sounds/...",
							// so the archive is unpacked into the runtime root and lands in <root>\Media.
							Directory.CreateDirectory(baseDir);
							ExtractArchive(MediaArchiveResource, baseDir);
							File.WriteAllText(marker, expected);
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
				_mediaDir = dir;
			}
			catch
			{
				_mediaDir = dir;
			}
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

	private static bool IsMediaComplete(string dir)
	{
		try
		{
			if (!Directory.Exists(dir))
			{
				return false;
			}
			string images = Path.Combine(dir, "Images");
			string sounds = Path.Combine(dir, "Sounds");
			return Directory.Exists(images) && Directory.Exists(sounds)
				&& Directory.GetFiles(images, "*", SearchOption.AllDirectories).Length > 0
				&& Directory.GetFiles(sounds, "*", SearchOption.AllDirectories).Length > 0;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsUpToDate(string marker, string expected, Func<string, bool> complete)
	{
		try
		{
			string dir = Path.GetDirectoryName(marker);
			return File.Exists(marker) && File.ReadAllText(marker).Trim() == expected && complete(dir);
		}
		catch
		{
			return false;
		}
	}

	private static string MarkerValue(string resourceName)
	{
		using (Stream stream = typeof(AppPaths).Assembly.GetManifestResourceStream(resourceName))
		{
			return RuntimeVersion + ":" + resourceName + ":" + (stream != null ? stream.Length : 0);
		}
	}

	private static void ExtractArchive(string resourceName, string dir)
	{
		using (Stream stream = typeof(AppPaths).Assembly.GetManifestResourceStream(resourceName))
		{
			if (stream == null)
			{
				throw new InvalidOperationException("Embedded runtime archive not found: " + resourceName);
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
