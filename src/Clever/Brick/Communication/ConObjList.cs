using System.Collections.Generic;
using System.Management;
using System.Windows;

namespace Clever.Brick.Communication;

internal static class ConObjList
{
	internal static List<ConnectionObject> ConUSBList { get; private set; }

	internal static List<ConnectionObject> ConCOMList { get; private set; }

	internal static void CreateList()
	{
		ConUSBList = new List<ConnectionObject>();
		ConCOMList = new List<ConnectionObject>();
		SetManagementObjects();
	}

	private static void SetManagementObjects()
	{
		ManagementObjectCollection managementObjectCollection = new ManagementObjectSearcher("Select * from Win32_PnPEntity").Get();
		foreach (ManagementObject item in managementObjectCollection)
		{
			try
			{
				PropertyDataCollection properties = item.Properties;
				if (properties.Count == 0)
				{
					break;
				}
				string text = properties["Name"].Value.ToString().ToLower();
				if (!text.Contains("usb") && !text.Contains("com"))
				{
					continue;
				}
				string text2 = properties["DeviceID"].Value.ToString().ToLower();
				if (text2.Contains("usb") && text2.Contains("0694") && text2.Contains("0005"))
				{
					ConUSBList.Add(new ConnectionObject(item));
				}
				else
				{
					if (!text.Contains("(com"))
					{
						continue;
					}
					int num = text2.LastIndexOf("&");
					string text3 = "";
					if (num <= 0 || num + 13 >= text2.Length)
					{
						continue;
					}
					text3 = text2.Substring(num + 1, 12);
					foreach (ManagementObject item2 in managementObjectCollection)
					{
						string text4 = item2.Properties["DeviceID"].Value.ToString().ToLower();
						if (!text4.Contains("usb") && text4 != text2 && text4.Contains(text3))
						{
							ConCOMList.Add(new ConnectionObject(item, item2));
						}
					}
					continue;
				}
			}
			catch
			{
			}
		}
	}

	private static void ShowLists()
	{
		string text = "";
		if (ConUSBList.Count > 0)
		{
			text += "USB\n";
		}
		foreach (ConnectionObject conUSB in ConUSBList)
		{
			text = text + conUSB.ComPort + " => " + conUSB.MacAdress + "\n";
		}
		if (ConCOMList.Count > 0)
		{
			text += "COM\n";
		}
		foreach (ConnectionObject conCOM in ConCOMList)
		{
			text = text + conCOM.ComPort + " => " + conCOM.Name + " => " + conCOM.MacAdress + "\n";
		}
		MessageBox.Show("LIST PORTS\n\n" + text);
	}
}
