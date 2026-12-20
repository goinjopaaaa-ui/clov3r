using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;

namespace Clever.CommonData;

internal class Configurations
{
	private static int ConfigCount = 70;

	public static Configurations Get { get; private set; }

	public WindowState Window_State { get; set; }

	public double Window_Top { get; set; }

	public double Window_Left { get; set; }

	public double Window_Height { get; set; }

	public double Window_Width { get; set; }

	public GridLength Grid_Row1 { get; set; }

	public GridLength Grid_Row3 { get; set; }

	public GridLength Grid_Column0 { get; set; }

	public GridLength Grid_Column2 { get; set; }

	public bool Association { get; set; }

	public bool Association_NotShow { get; set; }

	public string Language { get; set; }

	internal bool ThemeDark { get; set; }

	internal string ThemeMode { get; set; }

	// Optional settings stored after the legacy 70-line block (index 71+): old configs remain valid.
	internal string ThemeAccent { get; set; }

	internal bool AutoSave { get; set; }

	internal bool UpdateCheck { get; set; }

	// v1.2.0 settings (indexes 74+): editor font and winter effects. Older configs get the defaults.
	internal string EditorFont { get; set; }

	internal int EditorFontSize { get; set; }

	internal bool Snow { get; set; }

	internal bool Garland { get; set; }

	internal int SnowDensity { get; set; }

	internal static readonly string[] EditorFonts = new string[] { "Consolas", "Cascadia Mono", "Cascadia Code", "Courier New", "Lucida Console", "JetBrains Mono", "Fira Code", "Segoe UI", "Tahoma", "Verdana" };

	internal bool ShowNumber { get; set; }

	internal bool ShowLine { get; set; }

	internal bool ShowSpace { get; set; }

	internal bool Wrap { get; set; }

	internal bool File_New { get; set; }

	internal bool File_Open { get; set; }

	internal bool File_CloseAll { get; set; }

	internal bool File_Save { get; set; }

	internal bool File_SaveAll { get; set; }

	internal bool File_SaveAs { get; set; }

	internal bool Edit_Copy { get; set; }

	internal bool Edit_Paste { get; set; }

	internal bool Edit_Cut { get; set; }

	internal bool Edit_Undo { get; set; }

	internal bool Edit_Redo { get; set; }

	internal bool Edit_SelectAll { get; set; }

	internal bool Edit_Format { get; set; }

	internal bool Edit_ShowLine { get; set; }

	internal bool Edit_ShowNumber { get; set; }

	internal bool Edit_ShowSpace { get; set; }

	internal bool Edit_Wrap { get; set; }

	internal bool Edit_Find { get; set; }

	internal bool Brick_Compile { get; set; }

	internal bool Brick_CompileAndRun { get; set; }

	internal bool Brick_Connect { get; set; }

	internal bool Brick_Download { get; set; }

	internal bool Brick_Stop { get; set; }

	internal int Zoom { get; set; }

	internal Color Foreground_Color { get; set; }

	internal Color Back_Margin_Color { get; set; }

	internal Color Fore_Margin_Color { get; set; }

	internal Color Back_Folding_Color { get; set; }

	internal Color Fore_Folding_Color { get; set; }

	internal Color Select_Color { get; set; }

	internal Color Find_Highlight_Color { get; set; }

	internal Color Back_Calltip_Color { get; set; }

	internal Color Fore_Calltip_Color { get; set; }

	internal Color Carret_Line_Color { get; set; }

	internal Color Back_Color { get; set; }

	internal Color Fore_Color { get; set; }

	internal Color Comment_Color { get; set; }

	internal Color String_Color { get; set; }

	internal Color Operator_Color { get; set; }

	internal Color Keyword_1_Color { get; set; }

	internal Color Keyword_2_Color { get; set; }

	internal Color Keyword_3_Color { get; set; }

	internal Color Keyword_4_Color { get; set; }

	internal Color Object_Color { get; set; }

	internal Color Method_Color { get; set; }

	internal Color Literal_Color { get; set; }

	internal Color Number_Color { get; set; }

	internal Color Sub_Color { get; set; }

	internal Color Var_Color { get; set; }

	internal Color Label_Color { get; set; }

	internal Color Module_Color { get; set; }

	internal Color Region_Open_Color { get; set; }

	internal Color Region_Close_Color { get; set; }

	internal string FullPath => Path.Combine(SpecialFolder, AppName, AppVersion);

	internal string ConfigNameWifi => Path.Combine(Get.FullPath, "wifi.ini");

	internal string ConfigNameBluetooth => Path.Combine(Get.FullPath, "bluetooth.ini");

	private string FullName => Path.Combine(SpecialFolder, AppName, AppVersion, FileName);

	private string SpecialFolder => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

	private string AppName => Assembly.GetExecutingAssembly().GetName().Name;

	private string AppVersion => Assembly.GetExecutingAssembly().GetName().Version.ToString();

	private string FileName => "Setting.ini";

	internal static void Install()
	{
		Get = new Configurations();
		string fullName = Get.FullName;
		List<string> list = Get.ReadFile(fullName);
		bool migratedFromClever = false;
		if (list == null)
		{
			// Migration for the v1.0.0 release:
			// 1) previous Clov3r builds kept settings in %APPDATA%\Clov3r\1.7.0.0;
			// 2) original Clever kept them in %APPDATA%\Clever\<old version>.
			string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string[] legacyDirs =
			{
				Path.Combine(appData, "Clov3r", "1.0.0.0"),
				Path.Combine(appData, "Clov3r", "1.7.0.0"),
				Path.Combine(appData, "Clever", "1.7.0.0"),
				Path.Combine(appData, "Clever", Assembly.GetExecutingAssembly().GetName().Version.ToString())
			};
			for (int i = 0; i < legacyDirs.Length && list == null; i++)
			{
				string legacyFile = Path.Combine(legacyDirs[i], "Setting.ini");
				if (System.IO.File.Exists(legacyFile))
				{
					list = Get.ReadFile(legacyFile);
					if (list != null)
					{
						migratedFromClever = i > 0;
						CopyLegacySettings(legacyDirs[i], Get.FullPath);
					}
				}
			}
		}
		if (list == null)
		{
			list = Get.ReadFile(fullName.Replace(Get.AppVersion, "1.6.8.9"));
			if (list != null && list.Count == ConfigCount)
			{
				list[9] = "false";
				list[10] = "false";
				WriteFile(Get.FullPath, Get.FileName, list);
			}
		}
		if (migratedFromClever && list.Count >= 69)
		{
			// .bp/.bpi/.bpm associations registered by the old Clever.exe point to the old executable,
			// so ask once to associate the files with Clov3r.exe.
			list[9] = "false";
			list[10] = "false";
			WriteFile(Get.FullPath, Get.FileName, list);
		}
		if (list == null || list.Count < 69)
		{
			SetDefault();
			return;
		}
		try
		{
			switch (list[0])
			{
			case "0":
				Get.Window_State = WindowState.Normal;
				break;
			case "1":
				Get.Window_State = WindowState.Minimized;
				break;
			case "2":
				Get.Window_State = WindowState.Maximized;
				break;
			default:
				Get.Window_State = WindowState.Normal;
				break;
			}
			Get.Window_Top = Convert.ToDouble(list[1]);
			Get.Window_Left = Convert.ToDouble(list[2]);
			Get.Window_Height = Convert.ToDouble(list[3]);
			Get.Window_Width = Convert.ToDouble(list[4]);
			Get.Grid_Row1 = new GridLength(Convert.ToDouble(list[5]), GridUnitType.Star);
			Get.Grid_Row3 = new GridLength(Convert.ToDouble(list[6]), GridUnitType.Star);
			Get.Grid_Column0 = new GridLength(Convert.ToDouble(list[7]), GridUnitType.Star);
			Get.Grid_Column2 = new GridLength(Convert.ToDouble(list[8]), GridUnitType.Star);
			Get.Association = Convert.ToBoolean(list[9]);
			Get.Association = Convert.ToBoolean(list[10]);
			Get.Language = list[11];
			Get.ShowNumber = Convert.ToBoolean(list[12]);
			Get.ShowLine = Convert.ToBoolean(list[13]);
			Get.ShowSpace = Convert.ToBoolean(list[14]);
			Get.Wrap = Convert.ToBoolean(list[15]);
			Get.File_New = Convert.ToBoolean(list[16]);
			Get.File_Open = Convert.ToBoolean(list[17]);
			Get.File_CloseAll = Convert.ToBoolean(list[18]);
			Get.File_Save = Convert.ToBoolean(list[19]);
			Get.File_SaveAll = Convert.ToBoolean(list[20]);
			Get.File_SaveAs = Convert.ToBoolean(list[21]);
			Get.Edit_Copy = Convert.ToBoolean(list[22]);
			Get.Edit_Paste = Convert.ToBoolean(list[23]);
			Get.Edit_Cut = Convert.ToBoolean(list[24]);
			Get.Edit_Undo = Convert.ToBoolean(list[25]);
			Get.Edit_Redo = Convert.ToBoolean(list[26]);
			Get.Edit_SelectAll = Convert.ToBoolean(list[27]);
			Get.Edit_Format = Convert.ToBoolean(list[28]);
			Get.Edit_ShowLine = Convert.ToBoolean(list[29]);
			Get.Edit_ShowNumber = Convert.ToBoolean(list[30]);
			Get.Edit_ShowSpace = Convert.ToBoolean(list[31]);
			Get.Edit_Wrap = Convert.ToBoolean(list[32]);
			Get.Edit_Find = Convert.ToBoolean(list[33]);
			Get.Brick_Compile = Convert.ToBoolean(list[34]);
			Get.Brick_CompileAndRun = Convert.ToBoolean(list[35]);
			Get.Brick_Connect = Convert.ToBoolean(list[36]);
			Get.Brick_Download = Convert.ToBoolean(list[37]);
			Get.Brick_Stop = Convert.ToBoolean(list[38]);
			Get.Zoom = Convert.ToInt16(list[39]);
			Get.ThemeDark = list.Count < 70 || list[69] != "0";
			Get.ThemeMode = ((list.Count >= 71 && (list[70] == "modern" || list[70] == "light" || list[70] == "dark")) ? list[70] : (Get.ThemeDark ? "dark" : "light"));
			Get.ThemeAccent = ((list.Count >= 72 && !string.IsNullOrWhiteSpace(list[71])) ? list[71].Trim() : "violet");
			Get.AutoSave = (list.Count < 73 || list[72] != "0");
			Get.UpdateCheck = (list.Count < 74 || list[73] != "0");
			Get.EditorFont = ((list.Count >= 75 && !string.IsNullOrWhiteSpace(list[74])) ? list[74].Trim() : "Consolas");
			int fontSize = 12;
			if (list.Count >= 76)
			{
				int.TryParse(list[75], out fontSize);
			}
			Get.EditorFontSize = Math.Max(8, Math.Min(28, fontSize));
			Get.Snow = (list.Count < 77 || list[76] != "0");
			Get.Garland = (list.Count < 78 || list[77] != "0");
			Get.SnowDensity = 2;
			if (list.Count >= 79)
			{
				int density;
				if (int.TryParse(list[78], out density) && density >= 1 && density <= 3)
				{
					Get.SnowDensity = density;
				}
			}
			if (list.Count < 70 && IsLightColor(StringColorToColor(list[50])) && IsDarkColor(StringColorToColor(list[51])))
			{
				// Migration: the stored editor colors are the old bright light theme (white background, black text).
				// Replace them with the soft dark palette and persist immediately.
				Get.ThemeDark = true;
				Get.ThemeMode = "dark";
				SetDefaultColor();
				WriteFile(Get.FullPath, ".dark_theme_v1", new List<string> { "1" });
				Save();
				return;
			}
			Get.Foreground_Color = StringColorToColor(list[40]);
			Get.Back_Margin_Color = StringColorToColor(list[41]);
			Get.Fore_Margin_Color = StringColorToColor(list[42]);
			Get.Back_Folding_Color = StringColorToColor(list[43]);
			Get.Fore_Folding_Color = StringColorToColor(list[44]);
			Get.Select_Color = StringColorToColor(list[45]);
			Get.Find_Highlight_Color = StringColorToColor(list[46]);
			Get.Back_Calltip_Color = StringColorToColor(list[47]);
			Get.Fore_Calltip_Color = StringColorToColor(list[48]);
			Get.Carret_Line_Color = StringColorToColor(list[49]);
			Get.Back_Color = StringColorToColor(list[50]);
			Get.Fore_Color = StringColorToColor(list[51]);
			Get.Comment_Color = StringColorToColor(list[52]);
			Get.String_Color = StringColorToColor(list[53]);
			Get.Operator_Color = StringColorToColor(list[54]);
			Get.Keyword_1_Color = StringColorToColor(list[55]);
			Get.Keyword_2_Color = StringColorToColor(list[56]);
			Get.Keyword_3_Color = StringColorToColor(list[57]);
			Get.Keyword_4_Color = StringColorToColor(list[58]);
			Get.Object_Color = StringColorToColor(list[59]);
			Get.Method_Color = StringColorToColor(list[60]);
			Get.Literal_Color = StringColorToColor(list[61]);
			Get.Number_Color = StringColorToColor(list[62]);
			Get.Sub_Color = StringColorToColor(list[63]);
			Get.Var_Color = StringColorToColor(list[64]);
			Get.Label_Color = StringColorToColor(list[65]);
			Get.Module_Color = StringColorToColor(list[66]);
			Get.Region_Open_Color = StringColorToColor(list[67]);
			Get.Region_Close_Color = StringColorToColor(list[68]);
		}
		catch (Exception)
		{
			SetDefault();
		}
	}

	internal static void Save()
	{
		List<string> list = new List<string>();
		switch (Get.Window_State)
		{
		case WindowState.Normal:
			list.Add("0");
			break;
		case WindowState.Minimized:
			list.Add("1");
			break;
		case WindowState.Maximized:
			list.Add("2");
			break;
		}
		list.Add(Get.Window_Top.ToString());
		list.Add(Get.Window_Left.ToString());
		list.Add(Get.Window_Height.ToString());
		list.Add(Get.Window_Width.ToString());
		list.Add(Get.Grid_Row1.Value.ToString());
		list.Add(Get.Grid_Row3.Value.ToString());
		list.Add(Get.Grid_Column0.Value.ToString());
		list.Add(Get.Grid_Column2.Value.ToString());
		list.Add(Get.Association.ToString());
		list.Add(Get.Association.ToString());
		list.Add(Get.Language);
		list.Add(Get.ShowNumber.ToString());
		list.Add(Get.ShowLine.ToString());
		list.Add(Get.ShowSpace.ToString());
		list.Add(Get.Wrap.ToString());
		list.Add(Get.File_New.ToString());
		list.Add(Get.File_Open.ToString());
		list.Add(Get.File_CloseAll.ToString());
		list.Add(Get.File_Save.ToString());
		list.Add(Get.File_SaveAll.ToString());
		list.Add(Get.File_SaveAs.ToString());
		list.Add(Get.Edit_Copy.ToString());
		list.Add(Get.Edit_Paste.ToString());
		list.Add(Get.Edit_Cut.ToString());
		list.Add(Get.Edit_Undo.ToString());
		list.Add(Get.Edit_Redo.ToString());
		list.Add(Get.Edit_SelectAll.ToString());
		list.Add(Get.Edit_Format.ToString());
		list.Add(Get.Edit_ShowLine.ToString());
		list.Add(Get.Edit_ShowNumber.ToString());
		list.Add(Get.Edit_ShowSpace.ToString());
		list.Add(Get.Edit_Wrap.ToString());
		list.Add(Get.Edit_Find.ToString());
		list.Add(Get.Brick_Compile.ToString());
		list.Add(Get.Brick_CompileAndRun.ToString());
		list.Add(Get.Brick_Connect.ToString());
		list.Add(Get.Brick_Download.ToString());
		list.Add(Get.Brick_Stop.ToString());
		list.Add(Get.Zoom.ToString());
		list.Add(Get.Foreground_Color.ToArgb().ToString());
		list.Add(Get.Back_Margin_Color.ToArgb().ToString());
		list.Add(Get.Fore_Margin_Color.ToArgb().ToString());
		list.Add(Get.Back_Folding_Color.ToArgb().ToString());
		list.Add(Get.Fore_Folding_Color.ToArgb().ToString());
		list.Add(Get.Select_Color.ToArgb().ToString());
		list.Add(Get.Find_Highlight_Color.ToArgb().ToString());
		list.Add(Get.Back_Calltip_Color.ToArgb().ToString());
		list.Add(Get.Fore_Calltip_Color.ToArgb().ToString());
		list.Add(Get.Carret_Line_Color.ToArgb().ToString());
		list.Add(Get.Back_Color.ToArgb().ToString());
		list.Add(Get.Fore_Color.ToArgb().ToString());
		list.Add(Get.Comment_Color.ToArgb().ToString());
		list.Add(Get.String_Color.ToArgb().ToString());
		list.Add(Get.Operator_Color.ToArgb().ToString());
		list.Add(Get.Keyword_1_Color.ToArgb().ToString());
		list.Add(Get.Keyword_2_Color.ToArgb().ToString());
		list.Add(Get.Keyword_3_Color.ToArgb().ToString());
		list.Add(Get.Keyword_4_Color.ToArgb().ToString());
		list.Add(Get.Object_Color.ToArgb().ToString());
		list.Add(Get.Method_Color.ToArgb().ToString());
		list.Add(Get.Literal_Color.ToArgb().ToString());
		list.Add(Get.Number_Color.ToArgb().ToString());
		list.Add(Get.Sub_Color.ToArgb().ToString());
		list.Add(Get.Var_Color.ToArgb().ToString());
		list.Add(Get.Label_Color.ToArgb().ToString());
		list.Add(Get.Module_Color.ToArgb().ToString());
		list.Add(Get.Region_Open_Color.ToArgb().ToString());
		list.Add(Get.Region_Close_Color.ToArgb().ToString());
		list.Add(Get.ThemeDark ? "1" : "0");
		list.Add(string.IsNullOrEmpty(Get.ThemeMode) ? (Get.ThemeDark ? "dark" : "light") : Get.ThemeMode);
		list.Add(string.IsNullOrEmpty(Get.ThemeAccent) ? "violet" : Get.ThemeAccent);
		list.Add(Get.AutoSave ? "1" : "0");
		list.Add(Get.UpdateCheck ? "1" : "0");
		list.Add(string.IsNullOrWhiteSpace(Get.EditorFont) ? "Consolas" : Get.EditorFont.Trim());
		list.Add(Math.Max(8, Math.Min(28, Get.EditorFontSize)).ToString());
		list.Add(Get.Snow ? "1" : "0");
		list.Add(Get.Garland ? "1" : "0");
		list.Add(Math.Max(1, Math.Min(3, Get.SnowDensity)).ToString());
		WriteFile(Get.FullPath, Get.FileName, list);
	}

	private static void SetDefault()
	{
		Get.Window_State = WindowState.Normal;
		Get.Window_Top = 40.0;
		Get.Window_Left = 40.0;
		Get.Window_Height = 600.0;
		Get.Window_Width = 1000.0;
		Get.Grid_Row1 = new GridLength(450.0, GridUnitType.Star);
		Get.Grid_Row3 = new GridLength(80.0, GridUnitType.Star);
		Get.Grid_Column0 = new GridLength(700.0, GridUnitType.Star);
		Get.Grid_Column2 = new GridLength(300.0, GridUnitType.Star);
		Get.Association = false;
		Get.Association_NotShow = false;
		Get.Language = "en";
		Get.ShowNumber = true;
		Get.ShowLine = true;
		Get.ShowSpace = false;
		Get.Wrap = true;
		Get.File_New = true;
		Get.File_Open = true;
		Get.File_CloseAll = true;
		Get.File_Save = true;
		Get.File_SaveAll = false;
		Get.File_SaveAs = false;
		Get.Edit_Copy = true;
		Get.Edit_Paste = true;
		Get.Edit_Cut = false;
		Get.Edit_Undo = false;
		Get.Edit_Redo = false;
		Get.Edit_SelectAll = false;
		Get.Edit_Format = false;
		Get.Edit_ShowLine = false;
		Get.Edit_ShowNumber = false;
		Get.Edit_ShowSpace = false;
		Get.Edit_Wrap = false;
		Get.Edit_Find = true;
		Get.Brick_Compile = true;
		Get.Brick_CompileAndRun = false;
		Get.Brick_Connect = true;
		Get.Brick_Download = false;
		Get.Brick_Stop = true;
		Get.Zoom = 0;
		Get.ThemeDark = true;
		Get.ThemeMode = "dark";
		Get.ThemeAccent = "violet";
		Get.AutoSave = true;
		Get.UpdateCheck = true;
		Get.EditorFont = "Consolas";
		Get.EditorFontSize = 12;
		Get.Snow = true;
		Get.Garland = true;
		Get.SnowDensity = 2;
		SetDefaultColor();
	}

	/// <summary>Editor font family from settings, falling back to Consolas when empty or unknown.</summary>
	internal static string SafeEditorFont()
	{
		string f = (Get != null && !string.IsNullOrWhiteSpace(Get.EditorFont)) ? Get.EditorFont.Trim() : "Consolas";
		return (f.Length > 64) ? "Consolas" : f;
	}

	internal static int SafeEditorFontSize()
	{
		int s = (Get != null) ? Get.EditorFontSize : 12;
		return Math.Max(8, Math.Min(28, s));
	}

	internal static void SetThemeColors(bool dark)
	{
		if (dark)
		{
			SetDefaultColor();
		}
		else
		{
			SetLightColor();
		}
	}

	/// <summary>Original bright editor palette used by the light theme.</summary>
	internal static void SetLightColor()
	{
		Get.Foreground_Color = Color.FromArgb(255, 0, 0, 0);
		Get.Back_Margin_Color = Color.FromArgb(255, 248, 248, 248);
		Get.Fore_Margin_Color = Color.FromArgb(255, 178, 178, 178);
		Get.Back_Folding_Color = Color.FromArgb(255, 255, 255, 255);
		Get.Fore_Folding_Color = Color.FromArgb(255, 92, 92, 92);
		Get.Select_Color = Color.FromArgb(255, 204, 221, 255);
		Get.Find_Highlight_Color = Color.FromArgb(255, 255, 0, 0);
		Get.Back_Calltip_Color = Color.FromArgb(255, 255, 255, 235);
		Get.Fore_Calltip_Color = Color.FromArgb(255, 0, 0, 0);
		Get.Carret_Line_Color = Color.FromArgb(255, 248, 248, 248);
		Get.Back_Color = Color.FromArgb(255, 255, 255, 255);
		Get.Fore_Color = Color.FromArgb(255, 0, 0, 0);
		Get.Comment_Color = Color.FromArgb(255, 0, 128, 32);
		Get.String_Color = Color.FromArgb(255, 204, 102, 51);
		Get.Operator_Color = Color.FromArgb(255, 128, 0, 0);
		Get.Keyword_1_Color = Color.FromArgb(255, 119, 119, 255);
		Get.Keyword_2_Color = Color.FromArgb(255, 150, 150, 255);
		Get.Keyword_3_Color = Color.FromArgb(255, 119, 119, 255);
		Get.Keyword_4_Color = Color.FromArgb(255, 119, 119, 255);
		Get.Object_Color = Color.FromArgb(255, 0, 96, 96);
		Get.Method_Color = Color.FromArgb(255, 128, 32, 32);
		Get.Literal_Color = Color.FromArgb(255, 221, 102, 51);
		Get.Number_Color = Color.FromArgb(255, 221, 102, 51);
		Get.Sub_Color = Color.FromArgb(255, 128, 0, 128);
		Get.Var_Color = Color.FromArgb(255, 0, 0, 0);
		Get.Label_Color = Color.FromArgb(255, 175, 128, 206);
		Get.Module_Color = Color.FromArgb(255, 125, 125, 0);
		Get.Region_Open_Color = Color.FromArgb(255, 127, 127, 127);
		Get.Region_Close_Color = Color.FromArgb(255, 127, 127, 127);
	}

	internal static void SetDefaultColor()
	{
		// Soft dark (eye-friendly) editor palette
		Get.Foreground_Color = Color.FromArgb(255, 122, 134, 158);
		Get.Back_Margin_Color = Color.FromArgb(255, 26, 31, 41);
		Get.Fore_Margin_Color = Color.FromArgb(255, 91, 104, 128);
		Get.Back_Folding_Color = Color.FromArgb(255, 30, 36, 48);
		Get.Fore_Folding_Color = Color.FromArgb(255, 126, 139, 163);
		Get.Select_Color = Color.FromArgb(255, 52, 73, 107);
		Get.Find_Highlight_Color = Color.FromArgb(255, 226, 110, 84);
		Get.Back_Calltip_Color = Color.FromArgb(255, 42, 51, 70);
		Get.Fore_Calltip_Color = Color.FromArgb(255, 220, 227, 238);
		Get.Carret_Line_Color = Color.FromArgb(255, 34, 41, 55);
		Get.Back_Color = Color.FromArgb(255, 27, 32, 43);
		Get.Fore_Color = Color.FromArgb(255, 216, 222, 233);
		Get.Comment_Color = Color.FromArgb(255, 122, 139, 166);
		Get.String_Color = Color.FromArgb(255, 206, 145, 120);
		Get.Operator_Color = Color.FromArgb(255, 212, 169, 106);
		Get.Keyword_1_Color = Color.FromArgb(255, 197, 134, 192);
		Get.Keyword_2_Color = Color.FromArgb(255, 130, 170, 255);
		Get.Keyword_3_Color = Color.FromArgb(255, 197, 134, 192);
		Get.Keyword_4_Color = Color.FromArgb(255, 197, 134, 192);
		Get.Object_Color = Color.FromArgb(255, 78, 201, 176);
		Get.Method_Color = Color.FromArgb(255, 220, 220, 170);
		Get.Literal_Color = Color.FromArgb(255, 206, 145, 120);
		Get.Number_Color = Color.FromArgb(255, 181, 206, 168);
		Get.Sub_Color = Color.FromArgb(255, 210, 168, 255);
		Get.Var_Color = Color.FromArgb(255, 216, 222, 233);
		Get.Label_Color = Color.FromArgb(255, 190, 155, 230);
		Get.Module_Color = Color.FromArgb(255, 229, 192, 123);
		Get.Region_Open_Color = Color.FromArgb(255, 126, 139, 163);
		Get.Region_Close_Color = Color.FromArgb(255, 126, 139, 163);
	}

	private static Color FromMediaColor(System.Windows.Media.Color c)
	{
		return Color.FromArgb(c.A, c.R, c.G, c.B);
	}

	private static Color HslColor(double h, double s, double l)
	{
		return FromMediaColor(ThemeManager.FromHsl(h, s, l));
	}

	private static Color LightenColor(Color c, double t)
	{
		return FromMediaColor(ThemeManager.Lighten(System.Windows.Media.Color.FromArgb(c.A, c.R, c.G, c.B), t));
	}

	/// <summary>Accent-tinted editor palette used by the modern theme.</summary>
	internal static void SetModernColor()
	{
		SetDefaultColor();
		System.Windows.Media.Color accentW = ThemeManager.AccentColor();
		Color accent = FromMediaColor(accentW);
		double h = ThemeManager.HueOf(accentW);
		Get.Foreground_Color = HslColor(h, 0.2, 0.59);
		Get.Back_Margin_Color = HslColor(h, 0.24, 0.118);
		Get.Fore_Margin_Color = HslColor(h, 0.22, 0.54);
		Get.Back_Folding_Color = HslColor(h, 0.25, 0.129);
		Get.Fore_Folding_Color = HslColor(h, 0.24, 0.62);
		Get.Select_Color = HslColor(h, 0.36, 0.386);
		Get.Find_Highlight_Color = Color.FromArgb(255, 255, 138, 101);
		Get.Back_Calltip_Color = HslColor(h, 0.28, 0.2);
		Get.Fore_Calltip_Color = LightenColor(HslColor(h, 0.42, 0.898), 0.35);
		Get.Carret_Line_Color = HslColor(h, 0.29, 0.16);
		Get.Back_Color = HslColor(h, 0.246, 0.135);
		Get.Fore_Color = HslColor(h, 0.42, 0.898);
		Get.Comment_Color = HslColor(h, 0.2, 0.59);
		Get.String_Color = Color.FromArgb(255, 244, 178, 142);
		Get.Operator_Color = Color.FromArgb(255, 240, 198, 116);
		Color keyword = LightenColor(accent, 0.4);
		Get.Keyword_1_Color = keyword;
		Get.Keyword_2_Color = Color.FromArgb(255, 126, 184, 255);
		Get.Keyword_3_Color = keyword;
		Get.Keyword_4_Color = keyword;
		Get.Object_Color = Color.FromArgb(255, 102, 217, 197);
		Get.Method_Color = Color.FromArgb(255, 240, 224, 160);
		Get.Literal_Color = Color.FromArgb(255, 244, 178, 142);
		Get.Number_Color = Color.FromArgb(255, 180, 214, 170);
		Get.Sub_Color = LightenColor(accent, 0.52);
		Get.Var_Color = HslColor(h, 0.42, 0.898);
		Get.Label_Color = LightenColor(accent, 0.48);
		Get.Module_Color = Color.FromArgb(255, 242, 202, 132);
		Get.Region_Open_Color = HslColor(h, 0.22, 0.63);
		Get.Region_Close_Color = HslColor(h, 0.22, 0.63);
	}

	private static bool IsLightColor(Color c)
	{
		return c.A > 0 && c.R > 220 && c.G > 220 && c.B > 220;
	}

	private static bool IsDarkColor(Color c)
	{
		return c.A > 0 && c.R < 60 && c.G < 60 && c.B < 60;
	}

	private static Color StringColorToColor(string color)
	{
		return Color.FromArgb(Convert.ToInt32(color));
	}

	private static void CopyLegacySettings(string oldDir, string newDir)
	{
		try
		{
			Directory.CreateDirectory(newDir);
			foreach (string src in Directory.GetFiles(oldDir))
			{
				// The AI assistant was removed in v1.1.0: never carry its old AI.ini over.
				if (string.Equals(Path.GetFileName(src), "AI.ini", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string dst = Path.Combine(newDir, Path.GetFileName(src));
				if (!System.IO.File.Exists(dst))
				{
					System.IO.File.Copy(src, dst);
				}
			}
			string oldRecovery = Path.Combine(oldDir, "Recovery");
			if (Directory.Exists(oldRecovery))
			{
				string newRecovery = Path.Combine(newDir, "Recovery");
				Directory.CreateDirectory(newRecovery);
				foreach (string src in Directory.GetFiles(oldRecovery, "*.draft"))
				{
					string dst = Path.Combine(newRecovery, Path.GetFileName(src));
					if (!System.IO.File.Exists(dst))
					{
						System.IO.File.Copy(src, dst);
					}
				}
			}
		}
		catch
		{
		}
	}

	private static void WriteFile(string path, string name, List<string> list)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		string text = "";
		for (int i = 0; i < list.Count; i++)
		{
			text += list[i];
			if (i < list.Count - 1)
			{
				text += "\n";
			}
		}
		File.WriteAllText(directoryInfo.FullName + "\\" + name, text);
	}

	private List<string> ReadFile(string fuulPath)
	{
		if (!File.Exists(fuulPath))
		{
			return null;
		}
		return File.ReadAllLines(fuulPath).ToList();
	}
}
