using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows;
using Microsoft.Win32;
using Clever.CommonData;

namespace Clever.Model.Utils;

internal class KeyRegistry
{
	private string regMode;

	public bool IsRegistry { get; set; }

	public KeyRegistry(string mode)
	{
		if (mode == "r")
		{
			IsRegistry = true;
		}
		else
		{
			IsRegistry = false;
		}
		regMode = mode;
		SetKey();
	}

	[SecurityCritical]
	private void SetKey()
	{
		string name = Application.ResourceAssembly.GetName().Name;
		string location = Application.ResourceAssembly.Location;
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.Arguments = regMode + " \"" + location + "\" \"" + AppPaths.IconsDir + "\"";
		processStartInfo.FileName = AppPaths.RegistryExePath;
		processStartInfo.Verb = "runas";
		Process process = new Process();
		process.StartInfo = processStartInfo;
		process.Start();
		process.WaitForExit();
		int exitCode = process.ExitCode;
		if (regMode == "r" && exitCode == 0)
		{
			RegistryValidation(name);
		}
		if (exitCode == 1)
		{
			IsRegistry = false;
		}
	}

	private void RegistryValidation(string appName)
	{
		if (Registry.ClassesRoot.OpenSubKey(".bp", writable: false) == null)
		{
			IsRegistry = false;
		}
		if (Registry.ClassesRoot.OpenSubKey(".bpi", writable: false) == null)
		{
			IsRegistry = false;
		}
		if (Registry.ClassesRoot.OpenSubKey(".bpm", writable: false) == null)
		{
			IsRegistry = false;
		}
		if (Registry.ClassesRoot.OpenSubKey("bp_file", writable: false) == null)
		{
			IsRegistry = false;
		}
		if (Registry.ClassesRoot.OpenSubKey("bpi_file", writable: false) == null)
		{
			IsRegistry = false;
		}
		if (Registry.ClassesRoot.OpenSubKey("bpm_file", writable: false) == null)
		{
			IsRegistry = false;
		}
	}
}
