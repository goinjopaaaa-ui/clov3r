using System;
using System.Collections.ObjectModel;
using System.IO;

namespace Clever.CommonData;

internal static class Status
{
	internal static ObservableCollection<string> Items { get; set; }

	internal static int Count => Items.Count;

	internal static string Text
	{
		set
		{
			Items.Clear();
			StringReader stringReader = new StringReader(value);
			for (string text = stringReader.ReadLine(); text != null; text = stringReader.ReadLine())
			{
				Items.Add(text);
			}
			Status.StatusChanged(Items, new EventArgs());
		}
	}

	public static event EventHandler StatusChanged;

	internal static void Clear()
	{
		Items.Clear();
		Status.StatusChanged(Items, new EventArgs());
	}

	internal static void Add(string text)
	{
		Items.Add(text);
		Status.StatusChanged(Items, new EventArgs());
	}

	internal static void Update()
	{
		Items = Items;
		Status.StatusChanged(Items, new EventArgs());
	}
}
