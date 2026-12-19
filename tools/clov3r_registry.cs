using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("Clov3r Registry")]
[assembly: System.Reflection.AssemblyProduct("Clov3r Registry")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

namespace Clov3r_Registry
{
    internal class Program
    {
        private const string FILE_EXTENSION_1 = ".bp";
        private const string FILE_EXTENSION_2 = ".bpi";
        private const string FILE_EXTENSION_3 = ".bpm";
        private const string EXTENSION_1_OPEN_KEY = "bp_file";
        private const string EXTENSION_2_OPEN_KEY = "bpi_file";
        private const string EXTENSION_3_OPEN_KEY = "bpm_file";
        private const int SHCNE_ASSOCCHANGED = 134217728;
        private const uint SHCNF_IDLIST = 0u;

        private static string appName = "Clov3r";
        private static string appPath = "";
        private static string appMode = "";
        private static string bpIcon = "";
        private static string bpiIcon = "";
        private static string bpmIcon = "";

        private static string ReplaceIgnoreCase(string text, string oldValue, string newValue)
        {
            int index = text.IndexOf(oldValue, StringComparison.OrdinalIgnoreCase);
            if (index < 0)
            {
                return text;
            }
            return text.Substring(0, index) + newValue + text.Substring(index + oldValue.Length);
        }

        private static void Fail(string message)
        {
            try
            {
                Console.WriteLine(message);
            }
            catch
            {
            }
            try
            {
                string logDir = Path.GetDirectoryName(typeof(Program).Assembly.Location);
                File.AppendAllText(Path.Combine(logDir, "Clov3r_registry_error.log"), DateTime.Now.ToString("s") + " " + message + Environment.NewLine);
            }
            catch
            {
            }
        }

        private static int Main(string[] args)
        {
            if (args.Length < 3)
            {
                Fail("Invalid arguments: expected <appPath> <appGuid> <mode>");
                return 1;
            }
            string iconDir = "";
            if ((args[0] == "r" || args[0] == "u" || args[0] == "a") && args.Length >= 3 && args.Length <= 4)
            {
                // New format: <mode> <appPath> [iconDir]
                appMode = args[0];
                appPath = args[1];
                iconDir = args.Length >= 3 ? args[2] : "";
            }
            else
            {
                // Legacy format kept for compatibility: <appPath> <appGuid> <mode>
                StringBuilder pathBuilder = new StringBuilder();
                int limit = args.Length - 2;
                for (int i = 0; i < limit; i++)
                {
                    pathBuilder.Append(args[i]);
                    if (i < limit - 1)
                    {
                        pathBuilder.Append(" ");
                    }
                }
                appPath = pathBuilder.ToString();
                appMode = args[args.Length - 1];
            }

            if (iconDir.Length > 0)
            {
                bpIcon = Path.Combine(iconDir, "bp.ico");
                bpiIcon = Path.Combine(iconDir, "bpi.ico");
                bpmIcon = Path.Combine(iconDir, "bpm.ico");
            }
            else
            {
                bpIcon = ReplaceIgnoreCase(appPath, "Clov3r.exe", "Icons\\bp.ico");
                bpiIcon = ReplaceIgnoreCase(appPath, "Clov3r.exe", "Icons\\bpi.ico");
                bpmIcon = ReplaceIgnoreCase(appPath, "Clov3r.exe", "Icons\\bpm.ico");
            }

            if (appPath.Length == 0 || appMode.Length == 0)
            {
                Fail("Invalid arguments");
                return 1;
            }
            if (!File.Exists(appPath))
            {
                Fail("Application file not found: " + appPath);
                return 1;
            }
            if (!File.Exists(bpIcon) || !File.Exists(bpiIcon) || !File.Exists(bpmIcon))
            {
                Fail("Icon files not found near: " + appPath);
                return 1;
            }
            try
            {
                if (appMode == "r")
                {
                    return Reg();
                }
                if (appMode == "u")
                {
                    return UnReg();
                }
                if (appMode == "a")
                {
                    int num = UnReg();
                    if (num == 0)
                    {
                        return Reg();
                    }
                    return num;
                }
                Fail("Unknown mode: " + appMode);
                return 1;
            }
            catch (Exception ex)
            {
                Fail("Registry operation failed: " + ex.Message);
                return 1;
            }
        }

        private static int Reg()
        {
            using (RegistryKey root = Registry.ClassesRoot.OpenSubKey("", true))
            {
                if (root == null)
                {
                    Fail("Cannot open HKEY_CLASSES_ROOT for writing");
                    return 1;
                }
                root.CreateSubKey(FILE_EXTENSION_1).SetValue("", EXTENSION_1_OPEN_KEY);
                root.CreateSubKey(EXTENSION_1_OPEN_KEY).SetValue("", appName + " \"BP\"");
                root.CreateSubKey(EXTENSION_1_OPEN_KEY + "\\DefaultIcon").SetValue("", ToShortPathName(bpIcon));
                root.CreateSubKey(EXTENSION_1_OPEN_KEY + "\\Shell\\Open\\Command").SetValue("", ToShortPathName(appPath) + " \"%1\"");

                root.CreateSubKey(FILE_EXTENSION_2).SetValue("", EXTENSION_2_OPEN_KEY);
                root.CreateSubKey(EXTENSION_2_OPEN_KEY).SetValue("", appName + " \"BPI\"");
                root.CreateSubKey(EXTENSION_2_OPEN_KEY + "\\DefaultIcon").SetValue("", ToShortPathName(bpiIcon));
                root.CreateSubKey(EXTENSION_2_OPEN_KEY + "\\Shell\\Open\\Command").SetValue("", ToShortPathName(appPath) + " \"%1\"");

                root.CreateSubKey(FILE_EXTENSION_3).SetValue("", EXTENSION_3_OPEN_KEY);
                root.CreateSubKey(EXTENSION_3_OPEN_KEY).SetValue("", appName + " \"BPM\"");
                root.CreateSubKey(EXTENSION_3_OPEN_KEY + "\\DefaultIcon").SetValue("", ToShortPathName(bpmIcon));
                root.CreateSubKey(EXTENSION_3_OPEN_KEY + "\\Shell\\Open\\Command").SetValue("", ToShortPathName(appPath) + " \"%1\"");
            }
            SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
            return 0;
        }

        private static int UnReg()
        {
            string[] keys = new string[] { FILE_EXTENSION_1, FILE_EXTENSION_2, FILE_EXTENSION_3, EXTENSION_1_OPEN_KEY, EXTENSION_2_OPEN_KEY, EXTENSION_3_OPEN_KEY };
            foreach (string key in keys)
            {
                if (Registry.ClassesRoot.OpenSubKey(key, false) != null)
                {
                    Registry.ClassesRoot.DeleteSubKeyTree(key);
                }
            }
            SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
            return 0;
        }

        [DllImport("shell32.dll", SetLastError = true)]
        private static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

        [DllImport("Kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern uint GetShortPathName(string lpszLongPath, [Out] StringBuilder lpszShortPath, uint cchBuffer);

        private static string ToShortPathName(string longName)
        {
            StringBuilder stringBuilder = new StringBuilder(1000);
            uint capacity = (uint)stringBuilder.Capacity;
            GetShortPathName(longName, stringBuilder, capacity);
            return stringBuilder.ToString();
        }
    }
}
