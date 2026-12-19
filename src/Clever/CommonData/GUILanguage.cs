using System.Collections.Generic;
using Clever.Model.Utils;

namespace Clever.CommonData;

internal static class GUILanguage
{
	internal static Dictionary<string, string> Items { get; private set; }

	internal static void Install()
	{
		Items = new Localizator().ReadInterface();
	}

	internal static string GetItem(string key)
	{
		if (Items.ContainsKey(key))
		{
			return Items[key];
		}
		return "";
	}
}
