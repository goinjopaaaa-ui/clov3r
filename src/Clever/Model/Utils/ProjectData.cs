using System;
using System.Collections.Generic;
using System.Windows.Controls;
using Clever.CommonData;
using Clever.ViewModel;

namespace Clever.Model.Utils;

internal class ProjectData
{
	private Dictionary<string, ProgramData> data;

	public string ProjectName { get; set; }

	public int Count => data.Count;

	public ProjectData()
	{
		data = new Dictionary<string, ProgramData>();
		ProjectName = "";
	}

	public bool Add(string key, ProgramData value)
	{
		if (!data.ContainsKey(key))
		{
			try
			{
				data.Add(key, value);
				return true;
			}
			catch (Exception ex)
			{
				Status.Clear();
				Status.Add(MainWindowVM.GetErrors["ePrjDataAdd"] + ex.ToString());
				return false;
			}
		}
		return false;
	}

	public bool Remove(string name)
	{
		if (data.ContainsKey(name))
		{
			try
			{
				return data.Remove(name);
			}
			catch (Exception ex)
			{
				Status.Clear();
				Status.Add(MainWindowVM.GetErrors["ePrjDataRemove"] + ex.ToString());
				return false;
			}
		}
		return false;
	}

	public Dictionary<string, ProgramData> GetDictionary()
	{
		return data;
	}

	public string SelectedItemName()
	{
		string result = "";
		if (data.Count > 0)
		{
			foreach (ProgramData value in data.Values)
			{
				if (value.Item.IsSelected)
				{
					result = value.Name;
					break;
				}
			}
		}
		return result;
	}

	public ProgramData GetProgramData(TabItem item)
	{
		if (item == null)
		{
			return null;
		}
		ProgramData programData = new ProgramData();
		string tabItemHeaderName = new Elements().GetTabItemHeaderName(item);
		if (data.ContainsKey(tabItemHeaderName))
		{
			return data[tabItemHeaderName];
		}
		return null;
	}

	public bool ContainsKey(string key)
	{
		return data.ContainsKey(key);
	}

	public void UpdateColor()
	{
		if (data.Count <= 0)
		{
			return;
		}
		foreach (ProgramData value in data.Values)
		{
			value.SetHeaderColorText();
		}
	}
}
