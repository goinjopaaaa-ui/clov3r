using System.Drawing;
using Clever.CommonData;

namespace Clever.Model.Bplus;

internal class BpColors
{
	internal static int HELP_OBJECT_NAME = unchecked((int)0xFF7EC8C0);

	internal static int HELP_METHOD_NAME = unchecked((int)0xFFDCDCAA);

	internal static int HELP_TEXT = unchecked((int)0xFFD8DEE9);

	internal static int HELP_COMMENT_COLOR = unchecked((int)0xFF7A8BA6);

	internal static int HELP_STRING_COLOR = unchecked((int)0xFFCE9178);

	internal static int HELP_KEYWORD_COLOR = unchecked((int)0xFFC586C0);

	internal static int HELP_OBJECT_COLOR = unchecked((int)0xFF4EC9B0);

	internal static int HELP_METHOD_COLOR = unchecked((int)0xFFDCDCAA);

	internal static Color Foreground_Color { get; set; }

	internal static Color Back_Margin_Color { get; set; }

	internal static Color Fore_Margin_Color { get; set; }

	internal static Color Back_Folding_Color { get; set; }

	internal static Color Fore_Folding_Color { get; set; }

	internal static Color Select_Color { get; set; }

	internal static Color Find_Highlight_Color { get; set; }

	internal static Color Back_Calltip_Color { get; set; }

	internal static Color Fore_Calltip_Color { get; set; }

	internal static Color Carret_Line_Color { get; set; }

	internal static Color Back_Color { get; set; }

	internal static Color Fore_Color { get; set; }

	internal static Color Comment_Color { get; set; }

	internal static Color String_Color { get; set; }

	internal static Color Operator_Color { get; set; }

	internal static Color Keyword_1_Color { get; set; }

	internal static Color Keyword_2_Color { get; set; }

	internal static Color Keyword_3_Color { get; set; }

	internal static Color Keyword_4_Color { get; set; }

	internal static Color Object_Color { get; set; }

	internal static Color Method_Color { get; set; }

	internal static Color Literal_Color { get; set; }

	internal static Color Number_Color { get; set; }

	internal static Color Sub_Color { get; set; }

	internal static Color Var_Color { get; set; }

	internal static Color Label_Color { get; set; }

	internal static Color Module_Color { get; set; }

	internal static Color Region_Open_Color { get; set; }

	internal static Color Region_Close_Color { get; set; }

	internal static void Install()
	{
		Foreground_Color = Configurations.Get.Foreground_Color;
		Back_Margin_Color = Configurations.Get.Back_Margin_Color;
		Fore_Margin_Color = Configurations.Get.Fore_Margin_Color;
		Back_Folding_Color = Configurations.Get.Back_Folding_Color;
		Fore_Folding_Color = Configurations.Get.Fore_Folding_Color;
		Select_Color = Configurations.Get.Select_Color;
		Find_Highlight_Color = Configurations.Get.Find_Highlight_Color;
		Back_Calltip_Color = Configurations.Get.Back_Calltip_Color;
		Fore_Calltip_Color = Configurations.Get.Fore_Calltip_Color;
		Carret_Line_Color = Configurations.Get.Carret_Line_Color;
		Back_Color = Configurations.Get.Back_Color;
		Fore_Color = Configurations.Get.Fore_Color;
		Comment_Color = Configurations.Get.Comment_Color;
		String_Color = Configurations.Get.String_Color;
		Operator_Color = Configurations.Get.Operator_Color;
		Keyword_1_Color = Configurations.Get.Keyword_1_Color;
		Keyword_2_Color = Configurations.Get.Keyword_2_Color;
		Keyword_3_Color = Configurations.Get.Keyword_3_Color;
		Keyword_4_Color = Configurations.Get.Keyword_4_Color;
		Object_Color = Configurations.Get.Object_Color;
		Method_Color = Configurations.Get.Method_Color;
		Literal_Color = Configurations.Get.Literal_Color;
		Number_Color = Configurations.Get.Number_Color;
		Sub_Color = Configurations.Get.Sub_Color;
		Var_Color = Configurations.Get.Var_Color;
		Label_Color = Configurations.Get.Label_Color;
		Module_Color = Configurations.Get.Module_Color;
		Region_Open_Color = Configurations.Get.Region_Open_Color;
		Region_Close_Color = Configurations.Get.Region_Close_Color;
		InstallHelpColors(ThemeManager.IsDark);
	}

	internal static void InstallHelpColors(bool dark)
	{
		if (dark)
		{
			HELP_OBJECT_NAME = unchecked((int)0xFF7EC8C0);
			HELP_METHOD_NAME = unchecked((int)0xFFDCDCAA);
			HELP_TEXT = unchecked((int)0xFFD8DEE9);
			HELP_COMMENT_COLOR = unchecked((int)0xFF7A8BA6);
			HELP_STRING_COLOR = unchecked((int)0xFFCE9178);
			HELP_KEYWORD_COLOR = unchecked((int)0xFFC586C0);
			HELP_OBJECT_COLOR = unchecked((int)0xFF4EC9B0);
			HELP_METHOD_COLOR = unchecked((int)0xFFDCDCAA);
		}
		else
		{
			HELP_OBJECT_NAME = 9868950;
			HELP_METHOD_NAME = 800717;
			HELP_TEXT = 0;
			HELP_COMMENT_COLOR = 32800;
			HELP_STRING_COLOR = 13395507;
			HELP_KEYWORD_COLOR = 7829503;
			HELP_OBJECT_COLOR = 24672;
			HELP_METHOD_COLOR = 8396832;
		}
	}
}
