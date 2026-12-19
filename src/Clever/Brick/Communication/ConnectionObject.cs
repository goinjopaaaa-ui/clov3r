using System.Management;
using Clever.Model.Enums;

namespace Clever.Brick.Communication;

internal class ConnectionObject
{
	internal ConnectionObjectType Type { get; private set; }

	internal string Name { get; private set; }

	internal string MacAdress { get; private set; }

	internal string ComPort { get; private set; }

	internal bool IsEmpty { get; private set; }

	internal ConnectionObject(ManagementObject obj)
	{
		IsEmpty = true;
		string prorertyString = GetProrertyString(obj, "DeviceID");
		if (prorertyString.StartsWith("usb"))
		{
			int num = prorertyString.LastIndexOf("\\");
			if (num > 0 && num + 12 < prorertyString.Length)
			{
				string text = prorertyString.Substring(num + 1, 12);
				string text2 = text;
				for (int i = 0; i < text2.Length; i++)
				{
					if (text2[i] != '0')
					{
						Type = ConnectionObjectType.USB;
						Name = "";
						ComPort = "USB1";
						MacAdress = text;
						IsEmpty = false;
						break;
					}
				}
			}
		}
		obj.Dispose();
	}

	internal ConnectionObject(ManagementObject obj1, ManagementObject obj2)
	{
		IsEmpty = true;
		string prorertyString = GetProrertyString(obj1, "Name");
		string prorertyString2 = GetProrertyString(obj2, "DeviceID");
		if (prorertyString.Contains("bluetooth") && prorertyString2.Contains("bluetooth"))
		{
			int num = prorertyString.LastIndexOf("(");
			int num2 = prorertyString.LastIndexOf(")");
			int num3 = prorertyString2.LastIndexOf("_");
			if (num3 > 0 && num3 + 12 < prorertyString2.Length && num > 0 && num2 > 0 && num2 > num && num2 - num >= 5)
			{
				string text = prorertyString.Substring(num + 1, num2 - (num + 1));
				string text2 = prorertyString2.Substring(num3 + 1, 12);
				if (text.Contains("com") && text.Length > 3)
				{
					string text3 = text2;
					for (int i = 0; i < text3.Length; i++)
					{
						if (text3[i] != '0')
						{
							Type = ConnectionObjectType.COM;
							Name = GetProrertyString(obj2, "Name", origin: true);
							ComPort = text.ToUpper();
							MacAdress = text2;
							IsEmpty = false;
							break;
						}
					}
				}
			}
		}
		obj1.Dispose();
		obj2.Dispose();
	}

	private string GetProrertyString(ManagementObject obj, string propName, bool origin = false)
	{
		if (!origin)
		{
			return obj.Properties[propName].Value.ToString().ToLower().Trim();
		}
		return obj.Properties[propName].Value.ToString();
	}
}
