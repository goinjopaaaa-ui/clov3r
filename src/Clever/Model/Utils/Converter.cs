using System.Windows;

namespace Clever.Model.Utils;

internal static class Converter
{
	internal static Visibility BoolToVisibility(bool value)
	{
		if (value)
		{
			return Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	internal static bool VisibilityToBool(Visibility value)
	{
		if (value == Visibility.Visible)
		{
			return true;
		}
		return false;
	}
}
