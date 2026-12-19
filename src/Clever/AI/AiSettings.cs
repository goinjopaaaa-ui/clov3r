using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace Clever.AI;

internal sealed class AiSettings
{
	public string Provider = "offline";

	public string Model = "";

	public string BaseUrl = "";

	public string ApiKey = "";

	public bool IncludeCode = true;

	private static string AppDataFolder => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

	public static string ConfigDir
	{
		get
		{
			string version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
			string dir = Path.Combine(AppDataFolder, "Clov3r", version);
			try
			{
				// Carry over AI settings from the previous Clov3r build or the original Clever folder on first launch.
				string newFile = Path.Combine(dir, "AI.ini");
				if (!File.Exists(newFile))
				{
					string[] legacyFiles =
					{
						Path.Combine(AppDataFolder, "Clov3r", "1.7.0.0", "AI.ini"),
						Path.Combine(AppDataFolder, "Clever", "1.7.0.0", "AI.ini"),
						Path.Combine(AppDataFolder, "Clever", version, "AI.ini")
					};
					foreach (string oldFile in legacyFiles)
					{
						if (File.Exists(oldFile))
						{
							Directory.CreateDirectory(dir);
							File.Copy(oldFile, newFile);
							break;
						}
					}
				}
			}
			catch
			{
			}
			return dir;
		}
	}

	public static string ConfigPath => Path.Combine(ConfigDir, "AI.ini");

	public AiSettings Clone()
	{
		return (AiSettings)MemberwiseClone();
	}

	public static string NormalizeProvider(string p)
	{
		switch ((p ?? "").Trim().ToLowerInvariant())
		{
		case "offline":
			return "offline";
		case "ollama":
			return "ollama";
		case "openai":
			return "openai";
		case "gemini":
			return "gemini";
		case "pollinations":
			return "pollinations";
		default:
			return "offline";
		}
	}

	public static string DefaultModel(string provider)
	{
		switch (provider)
		{
		case "pollinations":
			return "openai-fast";
		case "ollama":
			return "llama3.2";
		case "openai":
			return "gpt-4o-mini";
		case "gemini":
			return "gemini-2.0-flash";
		default:
			return "";
		}
	}

	public static string DefaultBaseUrl(string provider)
	{
		switch (provider)
		{
		case "ollama":
			return "http://localhost:11434/v1";
		case "openai":
			return "https://api.openai.com/v1";
		default:
			return "";
		}
	}

	public static AiSettings Load()
	{
		AiSettings s = new AiSettings();
		try
		{
			if (File.Exists(ConfigPath))
			{
				foreach (string line in File.ReadAllLines(ConfigPath, Encoding.UTF8))
				{
					int i = line.IndexOf('=');
					if (i <= 0)
					{
						continue;
					}
					string k = line.Substring(0, i).Trim().ToLowerInvariant();
					string v = line.Substring(i + 1).Trim();
					switch (k)
					{
					case "provider":
						s.Provider = NormalizeProvider(v);
						break;
					case "model":
						s.Model = v;
						break;
					case "baseurl":
						s.BaseUrl = v;
						break;
					case "apikey":
						s.ApiKey = v;
						break;
					case "include_code":
						s.IncludeCode = v != "false" && v != "0";
						break;
					}
				}
			}
		}
		catch
		{
		}
		return s;
	}

	public void Save()
	{
		try
		{
			Directory.CreateDirectory(ConfigDir);
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("provider=" + NormalizeProvider(Provider));
			sb.AppendLine("model=" + (Model ?? "").Replace("\r", "").Replace("\n", ""));
			sb.AppendLine("baseurl=" + (BaseUrl ?? "").Replace("\r", "").Replace("\n", ""));
			sb.AppendLine("apikey=" + (ApiKey ?? "").Replace("\r", "").Replace("\n", ""));
			sb.AppendLine("include_code=" + (IncludeCode ? "true" : "false"));
			File.WriteAllText(ConfigPath, sb.ToString(), new UTF8Encoding(false));
		}
		catch
		{
		}
	}
}
