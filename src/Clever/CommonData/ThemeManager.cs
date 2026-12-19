using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using Clever.Model.Bplus;
using Clever.View.Controls;
using Clever.View.Controls.Editors;

namespace Clever.CommonData;

/// <summary>
/// Runtime light/dark theme switcher. All themed colors live in Dictionary/Brushes.xaml keyed by name.
/// Switching mutates the shared SolidColorBrush instances in place, so every DynamicResource / StaticResource
/// consumer (including the brick icons and the AI window) is updated instantly without a restart.
/// </summary>
internal static class ThemeManager
{
	private struct Entry
	{
		public string Key;

		public Color Dark;

		public Color Light;

		public Entry(string key, Color dark, Color light)
		{
			Key = key;
			Dark = dark;
			Light = light;
		}
	}

	private static readonly List<Entry> Entries = new List<Entry>();

	private static readonly List<KeyValuePair<Color, Color>> Fallback = new List<KeyValuePair<Color, Color>>();

	private static readonly string[] Table = new string[]
	{
		"brk_mof|#93A0B8|#999999", "brk_mot|#E4EAF4|#777777", "brk_mot_warning|#E57373|#FF4133", "brk_clc|#5AA9E6|#0A86FF",
		"brk_on|#59C08A|#23B469", "pnl_mof|#93A0B8|#9DA4BD", "pnl_mot|#E4EAF4|#CFD4E3", "pnl_clc|#5AA9E6|#0A86FF",
		"pnl_clc_check|#6BB8F0|#0A9AFF", "hlp_mof|#7E8BA3|#555D73", "hlp_mot|#DCE3EE|#CFD4E3", "hlp_clc|#8EC5FF|#CFD4E3",
		"close|#E57373|#FF0037", "delimeter|#3A4559|#535B6F", "tc_brk_st|#1B202B|#ECEDF1", "tc_brk_sf|#262E3D|#A9ADB9",
		"tc_brk_mot_sf|#313B4F|#BBC0CC", "pnl_but_bgd|#2A3242|#424858", "brk_but_bgd|#202634|#ECEDF1", "pnl_but_bgd_find|#2A3242|#FFFFFF",
		"tpr_bgd|#00FFFFFF|#00FFFFFF", "prg_name_mot|#DCE3EE|#CFD4E3", "prg_name_mof|#93A0B8|#9CA4B8", "prg_name_clc|#5AA9E6|#424859",
		"pnl_data|#262D3B|#7A8193", "buttons_panel_bgd|#232A38|#DADEE9", "buttons_panel_border_yes|#5AA9E6|#0A86FF", "buttons_panel_border_no|#4A5670|#BBC0CC",
		"tce_bgb|#232A38|#424858", "text_current_path|#93A0B8|#B3B3B3", "pnl_bgd_mof|#232A38|#EBEEF2", "pnl_bgd_mot|#323C50|#BCC3D4",
		"border_bgd|#3A4559|#BCC3D4", "cross_bgd|#93A0B8|#8F98AB", "about_bgd|#232A38|#E8EBF2", "dialog_but_mot|#3A4660|#B8BCC7",
		"dialog_but_mof|#2E3749|#D1D6E2", "dialog_but_clc|#263044|#9EA3AF", "dialog_but_border|#4A5670|#B8BCC7", "status_panel_bgd|#161B24|#414659",
		"th_text|#D6DEEA|#000000", "th_text_bright|#E2E8F2|#000000", "th_surface|#1B202B|#FFFFFF", "th_overlay|#CC1B202B|#99FFFFFF",
		"th_editor_bg|#202634|#ECEDF1", "th_tab_inactive|#262E3D|#ABB5CC", "th_text_muted|#AEB9CC|#5C6480", "th_border_soft|#333E52|#BBC0CC",
		"th_hover|#2A3346|#F2F4F8", "th_selected|#2F4A6B|#DCE9F8", "th_glyph|#93A0B8|#424859", "th_glyph_hover|#E4EAF4|#1F2430",
		"th_icon|#56647E|#BCC3D4", "th_tooltip_bg|#2A3346|#FFFFFF", "th_tooltip_text|#DCE3EE|#000000", "th_border|#3A4559|#BCC3D4",
		"th_editor_text|#B8C2D4|#000000", "th_header|#93A0B8|#606985", "th_close|#E57373|#EE3724", "th_green|#8FBF8A|#008000",
		"th_main_bg|#1E2430|#414659", "th_panel_bg|#262D3B|#7A8193", "th_path_text|#AEB9CC|#BBC0CC", "th_textbox_bg|#1E2532|#FFFFFF",
		"th_link|#6FA8E8|#0A86FF", "th_table_header|#232A38|#DADEE9", "th_brick_icon_bg|#2A3242|#F1F1F2", "ai_scroll_thumb|#3E4A62|#C4C9D4", "ai_btn_bg|#2E3749|#D1D6E2",
		"ai_btn_fg|#D6DEEA|#000000", "ai_btn_border|#4A5670|#B8BCC7", "ai_btn_hover|#3A4660|#C9D2E0", "ai_btn_hover_border|#5B6B8A|#8A94A8",
		"ai_btn_pressed|#263044|#9EA3AF", "ai_accent|#2F5D8C|#0A86FF", "ai_accent_fg|#F2F7FF|#FFFFFF", "ai_accent_border|#5AA9E6|#0A86FF",
		"ai_accent_hover|#3A70A8|#2E9BFF", "ai_accent_hover_border|#7FBEF2|#66B2FF", "ai_accent_pressed|#264C74|#006FE0", "ai_link|#7FB8F0|#0A86FF",
		"ai_link_hover|#B8DCFF|#3D9BFF", "ai_chip_bg|#2A3346|#F2F4F8", "ai_chip_fg|#BFD6F2|#1B4F8C", "ai_chip_border|#3E4E6B|#C3CDDF",
		"ai_chip_hover|#31435F|#E8EEF7", "ai_chip_pressed|#263650|#DCE6F5", "ai_field_bg|#232A38|#F7F7F7", "ai_field_fg|#E4EAF4|#000000",
		"ai_selection|#3E5C86|#BBD7F5", "ai_label|#C3CDDF|#5C6480", "ai_radio_bg|#2A3242|#FFFFFF", "ai_radio_hover|#323C50|#EEF2F8",
		"ai_radio_checked|#2F4A6B|#D6E8FB", "ai_radio_checked_fg|#EAF0FA|#0B3B66", "ai_mark|#F0F6FF|#FFFFFF", "ai_logo|#8EC5FF|#0A6FD0",
		"ai_sub|#93A0B8|#6B7488", "ai_saved|#7FD1A0|#1F9D55", "ai_tip|#7E8BA3|#6B7488", "ai_status_bg|#161B24|#414659",
		"ai_status_fg|#8E9BB3|#BBC0CC", "ai_user_bubble|#2B4467|#E3F0FD", "ai_user_bubble_border|#3E5C86|#BBD7F5", "ai_assistant_bubble|#232B3A|#F2F4F8",
		"ai_assistant_bubble_border|#36435A|#D5DAE3", "ai_user_label|#9FB4D0|#2C5F94", "ai_assistant_label|#8EC5FF|#0A6FD0", "ai_main_text|#DCE3EE|#1B202B",
		"ai_user_text|#EEF3FB|#10233A", "ai_note|#E5C07B|#9A6B00", "ai_meta|#8E9BB3|#6B7488", "ai_excerpt_bg|#1B202B|#F7F9FC",
		"ai_excerpt_border|#2F3A4F|#D0D7E2", "ai_excerpt_text|#B8C4D8|#2A3242", "theme_btn_bg|#2A3242|#ECEDF1", "theme_btn_fg|#D6DEEA|#1B202B",
		"theme_btn_border|#4A5670|#BCC3D4", "theme_btn_hover|#3A4660|#DADEE9",
		// Color-typed keys
		"th_text_color|#D6DEEA|#000000", "th_border_color|#3A4559|#BCC3D4", "th_close_color|#E57373|#EE3724",
		"th_header_color|#93A0B8|#606985", "th_table_header_color|#232A38|#DADEE9", "th_surface_color|#1B202B|#FFFFFF",
		"th_arrow_chk_fill|#FF8B98AF|#FF595959", "th_arrow_chk_stroke|#FFC3CDDF|#FF262626",
		"th_arrow_mo_stroke|#FF7FB8F0|#FF27C7F7", "th_arrow_mo_fill|#FF323E55|#FFCCEEFB",
		"th_arrow_mo_chk_stroke|#FF9CCBFF|#FF1CC4F7", "th_arrow_mo_chk_fill|#FF3D5170|#FF82DFFB",
		"th_arrow_fill|#FF5B6880|#FFFFFFFF", "th_arrow_stroke|#FF8B98AF|#FF818181",
		"th_menu_glyph_hover_color|#FFE4EAF4|#FF424859", "th_menu_mark_hover_color|#FF2F4A6B|#FFFFFFFF",
		"th_menu_glyph_color|#FF93A0B8|#FF424859"
	};

	private static readonly string[] FallbackTable = new string[]
	{
		"#D6DEEA|#000000", "#E4EAF4|#424859", "#93A0B8|#424859", "#2F4A6B|#FFFFFF", "#56647E|#BCC3D4",
		"#E57373|#EE3724", "#232A38|#DADEE9", "#3A4559|#BCC3D4", "#1B202B|#FFFFFF"
	};

	// Accent presets for the modern theme. Every accent-tinted surface, link and glow is derived from the base color.
	public static readonly string[] AccentIds = new string[] { "violet", "blue", "emerald", "orange", "pink" };

	private static readonly Dictionary<string, Color> AccentBase = new Dictionary<string, Color>
	{
		{ "violet", Color.FromRgb(108, 92, 231) },
		{ "blue", Color.FromRgb(59, 130, 246) },
		{ "emerald", Color.FromRgb(16, 185, 129) },
		{ "orange", Color.FromRgb(245, 158, 11) },
		{ "pink", Color.FromRgb(236, 72, 153) }
	};

	public static bool IsDark { get; private set; } = true;

	/// <summary>"dark", "light" or "modern". The modern mode uses the dark palette with violet accents and hover zoom.</summary>
	public static string Mode { get; private set; } = "dark";

	/// <summary>Accent preset id ("violet", "blue", "emerald", "orange", "pink") used by the modern theme.</summary>
	public static string Accent { get; private set; } = "violet";

	public static bool IsModern => Mode == "modern";

	public static string NormalizeAccent(string accent)
	{
		if (!string.IsNullOrEmpty(accent))
		{
			string id = accent.Trim().ToLowerInvariant();
			if (AccentBase.ContainsKey(id))
			{
				return id;
			}
		}
		return "violet";
	}

	public static Color AccentColor(string accent = null)
	{
		string id = (accent == null) ? Accent : NormalizeAccent(accent);
		if (id != null && AccentBase.TryGetValue(id, out Color c))
		{
			return c;
		}
		return Color.FromRgb(108, 92, 231);
	}

	public static Color Mix(Color a, Color b, double t)
	{
		t = Math.Max(0.0, Math.Min(1.0, t));
		return Color.FromArgb((byte)Math.Round(a.A + (b.A - a.A) * t), (byte)Math.Round(a.R + (b.R - a.R) * t), (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));
	}

	public static Color Lighten(Color c, double t)
	{
		return Mix(c, Colors.White, t);
	}

	public static Color Darken(Color c, double t)
	{
		return Mix(c, Colors.Black, t);
	}

	/// <summary>Hue in degrees [0..360) of an RGB color.</summary>
	public static double HueOf(Color c)
	{
		double r = c.R / 255.0;
		double g = c.G / 255.0;
		double b = c.B / 255.0;
		double max = Math.Max(r, Math.Max(g, b));
		double min = Math.Min(r, Math.Min(g, b));
		double d = max - min;
		if (d <= 1E-09)
		{
			return 0.0;
		}
		double h;
		if (max == r)
		{
			h = (g - b) / d + ((g < b) ? 6.0 : 0.0);
		}
		else if (max == g)
		{
			h = (b - r) / d + 2.0;
		}
		else
		{
			h = (r - g) / d + 4.0;
		}
		return (h * 60.0) % 360.0;
	}

	public static Color FromHsl(double h, double s, double l)
	{
		h = ((h % 360.0) + 360.0) % 360.0;
		s = Math.Max(0.0, Math.Min(1.0, s));
		l = Math.Max(0.0, Math.Min(1.0, l));
		double c = (1.0 - Math.Abs(2.0 * l - 1.0)) * s;
		double hp = h / 60.0;
		double x = c * (1.0 - Math.Abs(hp % 2.0 - 1.0));
		double r1 = 0.0, g1 = 0.0, b1 = 0.0;
		if (hp < 1.0) { r1 = c; g1 = x; }
		else if (hp < 2.0) { r1 = x; g1 = c; }
		else if (hp < 3.0) { g1 = c; b1 = x; }
		else if (hp < 4.0) { g1 = x; b1 = c; }
		else if (hp < 5.0) { r1 = x; b1 = c; }
		else { r1 = c; b1 = x; }
		double m = l - c / 2.0;
		return Color.FromRgb((byte)Math.Round((r1 + m) * 255.0), (byte)Math.Round((g1 + m) * 255.0), (byte)Math.Round((b1 + m) * 255.0));
	}

	private static string Hex(Color c)
	{
		if (c.A < 255)
		{
			return $"#{c.A:X2}{c.R:X2}{c.G:X2}{c.B:X2}";
		}
		return $"#{c.R:X2}{c.G:X2}{c.B:X2}";
	}

	/// <summary>Builds the modern-theme resource overrides (surfaces from accent hue + accent-tinted details).</summary>
	private static string[] BuildModernTable(string accentId)
	{
		Color a = AccentColor(accentId);
		double h = HueOf(a);
		Color mainBg = FromHsl(h, 0.225, 0.157);
		Color surface = FromHsl(h, 0.23, 0.135);
		Color editorBg = FromHsl(h, 0.22, 0.163);
		Color panelBg = FromHsl(h, 0.24, 0.202);
		Color panel2 = FromHsl(h, 0.19, 0.184);
		Color status = FromHsl(h, 0.23, 0.122);
		Color border = FromHsl(h, 0.235, 0.28);
		Color borderSoft = FromHsl(h, 0.225, 0.253);
		Color borderNo = FromHsl(h, 0.21, 0.37);
		Color dialogBorder = FromHsl(h, 0.245, 0.353);
		Color hover = FromHsl(h, 0.225, 0.235);
		Color glyph = FromHsl(h, 0.24, 0.67);
		Color glyphHover = FromHsl(h, 0.45, 0.965);
		Color text = FromHsl(h, 0.42, 0.898);
		Color textBright = FromHsl(h, 0.5, 0.947);
		Color textMuted = FromHsl(h, 0.29, 0.757);
		Color editorText = FromHsl(h, 0.29, 0.814);
		Color header = FromHsl(h, 0.29, 0.72);
		Color label = FromHsl(h, 0.33, 0.83);
		Color selected = Mix(mainBg, a, 0.3);
		Color overlay = Color.FromArgb(204, mainBg.R, mainBg.G, mainBg.B);
		Color bubble = Mix(mainBg, a, 0.34);
		Dictionary<string, Color> map = new Dictionary<string, Color>
		{
			{ "buttons_panel_bgd", panel2 }, { "tce_bgb", panel2 }, { "th_main_bg", mainBg }, { "th_surface", surface },
			{ "th_editor_bg", editorBg }, { "th_panel_bg", panelBg }, { "th_textbox_bg", editorBg }, { "ai_field_bg", panel2 },
			{ "status_panel_bgd", status }, { "ai_status_bg", status }, { "th_border", border }, { "th_border_soft", borderSoft },
			{ "border_bgd", border }, { "delimeter", border }, { "buttons_panel_border_no", borderNo }, { "buttons_panel_border_yes", Lighten(a, 0.35) },
			{ "th_selected", selected }, { "th_hover", hover }, { "th_text", text }, { "th_text_bright", textBright },
			{ "th_text_muted", textMuted }, { "th_glyph", glyph }, { "th_glyph_hover", glyphHover }, { "th_link", Lighten(a, 0.42) },
			{ "th_editor_text", editorText }, { "th_brick_icon_bg", hover }, { "theme_btn_bg", panelBg }, { "theme_btn_border", borderNo },
			{ "theme_btn_hover", hover }, { "theme_btn_fg", text }, { "dialog_but_mof", panelBg }, { "dialog_but_mot", hover },
			{ "dialog_but_clc", editorBg }, { "dialog_but_border", dialogBorder },
			{ "ai_accent", a }, { "ai_accent_border", Lighten(a, 0.35) }, { "ai_accent_hover", Lighten(a, 0.12) }, { "ai_accent_pressed", Darken(a, 0.16) },
			{ "ai_accent_hover_border", Lighten(a, 0.48) }, { "ai_accent_fg", Colors.White }, { "ai_link", Lighten(a, 0.3) }, { "ai_link_hover", Lighten(a, 0.52) },
			{ "ai_logo", Lighten(a, 0.3) }, { "ai_chip_bg", Mix(panelBg, a, 0.08) }, { "ai_chip_fg", Lighten(a, 0.62) }, { "ai_chip_border", Mix(panelBg, a, 0.32) },
			{ "ai_chip_hover", Mix(panelBg, a, 0.16) }, { "ai_chip_pressed", Mix(panelBg, a, 0.04) }, { "ai_user_bubble", bubble }, { "ai_user_bubble_border", a },
			{ "ai_user_label", Lighten(a, 0.55) }, { "ai_assistant_label", Lighten(a, 0.3) }, { "ai_radio_checked", bubble }, { "ai_radio_checked_fg", Lighten(a, 0.86) },
			{ "ai_selection", Mix(mainBg, a, 0.62) }, { "ai_label", label }, { "ai_sub", glyph }, { "ai_main_text", text },
			{ "ai_saved", Color.FromRgb(126, 224, 184) }, { "ai_btn_bg", panelBg }, { "ai_btn_border", dialogBorder }, { "ai_btn_hover", hover },
			{ "ai_btn_hover_border", a }, { "ai_btn_pressed", editorBg }, { "ai_btn_fg", text },
			{ "about_bgd", editorBg }, { "th_table_header", panel2 }, { "pnl_bgd_mof", panel2 }, { "pnl_bgd_mot", hover },
			{ "tc_brk_mot_sf", hover }, { "th_tooltip_bg", hover }, { "th_tooltip_text", textBright }, { "ai_radio_bg", panel2 },
			{ "ai_assistant_bubble", editorBg }, { "ai_assistant_bubble_border", border }, { "ai_excerpt_bg", surface },
			{ "ai_excerpt_border", border }, { "th_overlay", overlay }, { "th_header", header }, { "th_path_text", textMuted }
		};
		string[] rows = new string[map.Count];
		int i = 0;
		foreach (KeyValuePair<string, Color> kv in map)
		{
			rows[i++] = kv.Key + "|" + Hex(kv.Value);
		}
		return rows;
	}

	public static event Action ThemeChanged;

	private static bool _hoverHooked;

	/// <summary>Registers global handlers that zoom buttons and tabs slightly on hover while the modern theme is active.</summary>
	public static void EnsureHoverZoom()
	{
		if (_hoverHooked)
		{
			return;
		}
		_hoverHooked = true;
		EventManager.RegisterClassHandler(typeof(ButtonBase), UIElement.MouseEnterEvent, new MouseEventHandler(HoverEnter));
		EventManager.RegisterClassHandler(typeof(ButtonBase), UIElement.MouseLeaveEvent, new MouseEventHandler(HoverLeave));
		EventManager.RegisterClassHandler(typeof(TabItem), UIElement.MouseEnterEvent, new MouseEventHandler(HoverEnter));
		EventManager.RegisterClassHandler(typeof(TabItem), UIElement.MouseLeaveEvent, new MouseEventHandler(HoverLeave));
	}

	private static void HoverEnter(object sender, MouseEventArgs e)
	{
		if (IsModern && sender is FrameworkElement fe)
		{
			AnimateHoverScale(fe, 1.06);
			ApplyHoverGlow(fe);
		}
	}

	private static void HoverLeave(object sender, MouseEventArgs e)
	{
		if (sender is FrameworkElement fe)
		{
			AnimateHoverScale(fe, 1.0);
			try
			{
				if (fe.Effect is DropShadowEffect)
				{
					fe.Effect = null;
				}
			}
			catch
			{
			}
		}
	}

	private static void ApplyHoverGlow(FrameworkElement fe)
	{
		try
		{
			if (fe.Effect != null)
			{
				return;
			}
			fe.Effect = new DropShadowEffect
			{
				Color = AccentColor(),
				BlurRadius = 18.0,
				ShadowDepth = 0.0,
				Opacity = 0.55
			};
		}
		catch
		{
		}
	}

	private static void AnimateHoverScale(FrameworkElement fe, double target)
	{
		if (fe == null)
		{
			return;
		}
		Transform transform = fe.RenderTransform;
		ScaleTransform scale = transform as ScaleTransform;
		if (scale == null)
		{
			if (transform != null && transform != Transform.Identity)
			{
				return;
			}
			if (transform == null && target == 1.0)
			{
				return;
			}
			scale = new ScaleTransform(1.0, 1.0);
			fe.RenderTransform = scale;
			fe.RenderTransformOrigin = new Point(0.5, 0.5);
		}
		if (scale.IsFrozen)
		{
			return;
		}
		Duration duration = new Duration(TimeSpan.FromMilliseconds(140));
		QuadraticEase ease = new QuadraticEase
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation animX = new DoubleAnimation(target, duration)
		{
			EasingFunction = ease
		};
		DoubleAnimation animY = new DoubleAnimation(target, duration)
		{
			EasingFunction = ease
		};
		scale.BeginAnimation(ScaleTransform.ScaleXProperty, animX);
		scale.BeginAnimation(ScaleTransform.ScaleYProperty, animY);
	}

	static ThemeManager()
	{
		foreach (string row in Table)
		{
			string[] parts = row.Split('|');
			if (parts.Length == 3)
			{
				Entries.Add(new Entry(parts[0], Parse(parts[1]), Parse(parts[2])));
			}
		}
		foreach (string row in FallbackTable)
		{
			string[] parts = row.Split('|');
			if (parts.Length == 2)
			{
				Fallback.Add(new KeyValuePair<Color, Color>(Parse(parts[0]), Parse(parts[1])));
			}
		}
	}

	private static Color Parse(string hex)
	{
		return (Color)ColorConverter.ConvertFromString(hex);
	}

	public static Brush Brush(string key)
	{
		Application app = Application.Current;
		if (app != null && app.TryFindResource(key) is Brush b)
		{
			return b;
		}
		return Brushes.Transparent;
	}

	/// <summary>Applies the theme that was loaded from settings. Must run before the first window is created.</summary>
	public static void ApplyStartup()
	{
		Mode = NormalizeMode(Configurations.Get.ThemeMode);
		Accent = NormalizeAccent(Configurations.Get.ThemeAccent);
		Configurations.Get.ThemeAccent = Accent;
		IsDark = Mode != "light";
		ApplyResources(IsDark);
		if (Mode == "modern")
		{
			ApplyModernAccents();
			Configurations.SetModernColor();
		}
	}

	private static string NormalizeMode(string mode)
	{
		if (mode == "light" || mode == "modern")
		{
			return mode;
		}
		return "dark";
	}

	/// <summary>Switches the theme live ("dark", "light" or "modern") and persists the choice.</summary>
	public static void SetMode(string mode)
	{
		mode = NormalizeMode(mode);
		bool dark = mode != "light";
		Mode = mode;
		Accent = NormalizeAccent(Configurations.Get.ThemeAccent);
		Configurations.Get.ThemeAccent = Accent;
		IsDark = dark;
		Configurations.Get.ThemeDark = dark;
		Configurations.Get.ThemeMode = mode;
		Configurations.SetThemeColors(dark);
		if (mode == "modern")
		{
			Configurations.SetModernColor();
		}
		Configurations.Save();
		ApplyResources(dark);
		if (mode == "modern")
		{
			ApplyModernAccents();
		}
		BpColors.Install();
		RefreshEditors();
		Application app = Application.Current;
		if (app != null)
		{
			foreach (Window w in app.Windows)
			{
				ApplyToWindow(w);
			}
		}
		ThemeChanged?.Invoke();
	}

	/// <summary>Switches the modern-theme accent preset live and persists the choice.</summary>
	public static void SetAccent(string accent)
	{
		accent = NormalizeAccent(accent);
		Accent = accent;
		if (Configurations.Get != null)
		{
			Configurations.Get.ThemeAccent = accent;
		}
		Configurations.Save();
		ApplyResources(IsDark);
		if (IsModern)
		{
			ApplyModernAccents();
			Configurations.SetModernColor();
		}
		BpColors.Install();
		RefreshEditors();
		Application app = Application.Current;
		if (app != null)
		{
			foreach (Window w in app.Windows)
			{
				ApplyToWindow(w);
			}
		}
		ThemeChanged?.Invoke();
	}

	/// <summary>Compatibility helper: dark/light switch (modern counts as dark).</summary>
	public static void SetTheme(bool dark)
	{
		SetMode(dark ? "dark" : "light");
	}

	private static void ApplyModernAccents()
	{
		Application app = Application.Current;
		if (app == null || app.Resources == null)
		{
			return;
		}
		string[] rows = BuildModernTable(Accent);
		foreach (ResourceDictionary d in Flatten(app.Resources))
		{
			foreach (string row in rows)
			{
				string[] parts = row.Split('|');
				if (parts.Length != 2 || !d.Contains(parts[0]))
				{
					continue;
				}
				Color target = Parse(parts[1]);
				object v = d[parts[0]];
				if (v is SolidColorBrush b)
				{
					if (!TrySetColor(b, target))
					{
						d[parts[0]] = new SolidColorBrush(target);
					}
				}
				else if (v is Color)
				{
					d[parts[0]] = target;
				}
			}
		}
	}

	private static IEnumerable<ResourceDictionary> Flatten(ResourceDictionary root)
	{
		if (root == null)
		{
			yield break;
		}
		yield return root;
		foreach (ResourceDictionary md in root.MergedDictionaries)
		{
			foreach (ResourceDictionary d in Flatten(md))
			{
				yield return d;
			}
		}
	}

	private static bool TrySetColor(SolidColorBrush b, Color c)
	{
		if (b == null || b.IsFrozen || b.IsSealed)
		{
			return false;
		}
		try
		{
			b.Color = c;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void ApplyResources(bool dark)
	{
		IsDark = dark;
		Application app = Application.Current;
		if (app == null || app.Resources == null)
		{
			return;
		}
		HashSet<SolidColorBrush> handled = new HashSet<SolidColorBrush>();
		List<ResourceDictionary> dicts = new List<ResourceDictionary>(Flatten(app.Resources));
		foreach (ResourceDictionary d in dicts)
		{
			foreach (Entry e in Entries)
			{
				if (!d.Contains(e.Key))
				{
					continue;
				}
				object v = d[e.Key];
				Color target = dark ? e.Dark : e.Light;
				if (v is SolidColorBrush b)
				{
					handled.Add(b);
					if (!TrySetColor(b, target))
					{
						d[e.Key] = new SolidColorBrush(target);
					}
				}
				else if (v is Color)
				{
					d[e.Key] = target;
				}
			}
		}
		foreach (ResourceDictionary d in dicts)
		{
			ApplyFallback(d, dark, handled);
		}
	}

	private static void ApplyFallback(ResourceDictionary d, bool dark, HashSet<SolidColorBrush> handled)
	{
		List<object> keys = new List<object>();
		foreach (object k in d.Keys)
		{
			keys.Add(k);
		}
		foreach (object k in keys)
		{
			object v;
			try
			{
				v = d[k];
			}
			catch
			{
				continue;
			}
			if (v is SolidColorBrush b)
			{
				if (handled.Contains(b))
				{
					continue;
				}
				if (RemapBrush(b, dark))
				{
					handled.Add(b);
				}
			}
			else if (v is Color c && !(k is string s && s.StartsWith("th_", StringComparison.Ordinal)))
			{
				foreach (KeyValuePair<Color, Color> p in Fallback)
				{
					if (dark && c == p.Value)
					{
						d[k] = p.Key;
						break;
					}
					if (!dark && c == p.Key)
					{
						d[k] = p.Value;
						break;
					}
				}
			}
		}
	}

	private static bool RemapBrush(SolidColorBrush b, bool dark)
	{
		if (b.IsFrozen || b.IsSealed)
		{
			return false;
		}
		Color cur = b.Color;
		foreach (KeyValuePair<Color, Color> p in Fallback)
		{
			if (dark && cur == p.Value)
			{
				return TrySetColor(b, p.Key);
			}
			if (!dark && cur == p.Key)
			{
				return TrySetColor(b, p.Value);
			}
		}
		return false;
	}

	/// <summary>Applies theme details to a window (title bar, EV3 illustration and local resources).</summary>
	public static void ApplyToWindow(Window w)
	{
		if (w == null)
		{
			return;
		}
		if (IsDark)
		{
			DarkTitleBar.Apply(w);
		}
		else
		{
			DarkTitleBar.Clear(w);
		}
		try
		{
			HashSet<SolidColorBrush> handled = new HashSet<SolidColorBrush>();
			foreach (ResourceDictionary d in Flatten(w.Resources))
			{
				ApplyFallback(d, IsDark, handled);
			}
		}
		catch
		{
		}
		try
		{
			TuneIllustrations(w, IsDark);
		}
		catch
		{
		}
	}

	private static void TuneIllustrations(DependencyObject root, bool dark)
	{
		if (root == null)
		{
			return;
		}
		if (root is FrameworkElement fe)
		{
			string typeName = fe.GetType().Name;
			if (typeName == "EV3")
			{
				fe.Opacity = dark ? 0.0 : 1.0;
				fe.IsHitTestVisible = !dark;
			}
			else if (typeName == "EV3Help" || typeName == "EV3Preview")
			{
				if (fe.FindName("illustration") is UIElement ill)
				{
					ill.Opacity = dark ? 0.22 : 1.0;
				}
			}
			foreach (object child in LogicalTreeHelper.GetChildren(fe))
			{
				if (child is DependencyObject dobj)
				{
					TuneIllustrations(dobj, dark);
				}
			}
		}
	}

	private static void RefreshEditors()
	{
		try
		{
			TabControl tc = EditorPanel.GetTabControl;
			if (tc == null)
			{
				return;
			}
			foreach (object item in tc.Items)
			{
				if (item is TabItem ti && ti.Content is Editor ed)
				{
					TextEditor te = ed.GetTextEditor;
					ed.ApplyThemeColors();
					if (te != null)
					{
						te.ReapplyColors();
					}
				}
			}
		}
		catch
		{
		}
	}
}
