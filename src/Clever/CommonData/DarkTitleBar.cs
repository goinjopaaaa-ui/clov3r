using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Clever.CommonData;

/// <summary>
/// Enables the dark window title bar (Windows 10 1809+ / Windows 11) so that native captions
/// match the soft dark theme of the application.
/// </summary>
internal static class DarkTitleBar
{
	private const int DWMWA_USE_IMMERSIVE_DARK_MODE_OLD = 19;

	private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

	private const int DWMWA_CAPTION_COLOR = 35;

	private const int DWMWA_TEXT_COLOR = 36;

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

	[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
	private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

	/// <summary>Themes a child HWND (WinForms / Scintilla) so its native scrollbars follow the theme.</summary>
	public static void ApplyControlTheme(IntPtr h, bool dark)
	{
		if (h == IntPtr.Zero)
		{
			return;
		}
		try
		{
			SetWindowTheme(h, dark ? "DarkMode_Explorer" : "Explorer", null);
		}
		catch
		{
		}
	}

	public static void Apply(Window w)
	{
		if (w == null)
		{
			return;
		}
		try
		{
			IntPtr h = new WindowInteropHelper(w).Handle;
			if (h == IntPtr.Zero)
			{
				return;
			}
			int on = 1;
			if (DwmSetWindowAttribute(h, DWMWA_USE_IMMERSIVE_DARK_MODE, ref on, 4) != 0)
			{
				DwmSetWindowAttribute(h, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, ref on, 4);
			}
			// Windows 11 only: explicit caption / text colors (COLORREF = 0x00BBGGRR).
			int caption = 0x00342620;
			DwmSetWindowAttribute(h, DWMWA_CAPTION_COLOR, ref caption, 4);
			int text = 0x00F4EAE4;
			DwmSetWindowAttribute(h, DWMWA_TEXT_COLOR, ref text, 4);
		}
		catch
		{
		}
	}

	/// <summary>Restores the standard light window title bar.</summary>
	public static void Clear(Window w)
	{
		if (w == null)
		{
			return;
		}
		try
		{
			IntPtr h = new WindowInteropHelper(w).Handle;
			if (h == IntPtr.Zero)
			{
				return;
			}
			int off = 0;
			if (DwmSetWindowAttribute(h, DWMWA_USE_IMMERSIVE_DARK_MODE, ref off, 4) != 0)
			{
				DwmSetWindowAttribute(h, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, ref off, 4);
			}
			int reset = -1;
			DwmSetWindowAttribute(h, DWMWA_CAPTION_COLOR, ref reset, 4);
			DwmSetWindowAttribute(h, DWMWA_TEXT_COLOR, ref reset, 4);
		}
		catch
		{
		}
	}
}
