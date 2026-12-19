using System.Collections.Generic;
using System.Management;

namespace Clever.Model.Utils;

internal class ValidData
{
	private ManagementObjectSearcher searcher;

	private Dictionary<string, string> ids;

	public ValidData()
	{
		ids = new Dictionary<string, string>();
	}

	public void GetData()
	{
		searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_Processor");
		foreach (ManagementObject item in searcher.Get())
		{
			ids.Add("ProcessorId", item["ProcessorId"].ToString());
		}
		searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM CIM_Card");
		foreach (ManagementObject item2 in searcher.Get())
		{
			ids.Add("CardID", item2["SerialNumber"].ToString());
		}
		string text = "";
		foreach (KeyValuePair<string, string> id in ids)
		{
			text = text + id.Key + ": " + id.Value + "\r\n";
		}
	}
}
