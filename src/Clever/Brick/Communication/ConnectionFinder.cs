using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Clever.CommonData;

namespace Clever.Brick.Communication;

public class ConnectionFinder
{
	public static EV3Connection CreateConnection(bool isUIThread, bool automaticallyUseSingleUSB)
	{
		EV3Connection eV3Connection = null;
		ConObjList.CreateList();
		while (true)
		{
			if (eV3Connection != null && eV3Connection.IsOpen())
			{
				eV3Connection.Close();
				eV3Connection = null;
			}
			int[] array = EV3ConnectionUSB.FindEV3s();
			if (automaticallyUseSingleUSB && array.Length == 1)
			{
				try
				{
					return TestConnection(new EV3ConnectionUSB(array[0]));
				}
				catch (Exception)
				{
				}
			}
			if (ConObjList.ConCOMList.Count == 1)
			{
				eV3Connection = TestConnection(new EV3ConnectionBluetooth(ConObjList.ConCOMList[0].ComPort.ToUpper()));
				if (eV3Connection != null && eV3Connection.IsOpen())
				{
					return eV3Connection;
				}
			}
			IPAddress[] array2 = LoadPossibleIPAddresses();
			object obj = DoModalConnectionTypeDialog(isUIThread, array, array2);
			if (obj == null)
			{
				break;
			}
			try
			{
				if (obj is string)
				{
					eV3Connection = TestConnection(new EV3ConnectionBluetooth((string)obj));
					return eV3Connection;
				}
				if (obj is int)
				{
					eV3Connection = TestConnection(new EV3ConnectionUSB((int)obj));
					return eV3Connection;
				}
				if (obj is IPAddress)
				{
					IPAddress iPAddress = (IPAddress)obj;
					eV3Connection = TestConnection(new EV3ConnectionWiFi(iPAddress));
					if (!array2.Contains(iPAddress) && eV3Connection.IsOpen())
					{
						AddPossibleIPAddress(iPAddress);
					}
					return eV3Connection;
				}
			}
			catch (Exception)
			{
			}
		}
		throw new Exception("User canceled connection selection");
	}

	private static EV3Connection TestConnection(EV3Connection con)
	{
		try
		{
			ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
			byteCodeBuffer.OP(48);
			byteCodeBuffer.CONST(74);
			byteCodeBuffer.GLOBVAR(0);
			byte[] array = con.DirectCommand(byteCodeBuffer, 1, 0);
			if (array == null || array.Length != 1 || array[0] != 74)
			{
				throw new Exception("Test DirectCommand delivers wrong result");
			}
			return con;
		}
		catch (Exception ex)
		{
			con.Close();
			throw ex;
		}
	}

	private static object DoModalConnectionTypeDialog(bool isUIThread, int[] usbdevices, IPAddress[] addresses)
	{
		Window dialog = null;
		if (isUIThread)
		{
			dialog = new ConnectionTypeDialog(usbdevices, addresses);
			dialog.ShowDialog();
		}
		else
		{
			Thread thread = new Thread((ThreadStart)delegate
			{
				Window window = new ConnectionTypeDialog(usbdevices, addresses);
				window.Closed += delegate
				{
					Dispatcher.CurrentDispatcher.BeginInvokeShutdown(DispatcherPriority.Background);
				};
				window.Show();
				dialog = window;
				Dispatcher.Run();
			});
			thread.SetApartmentState(ApartmentState.STA);
			thread.IsBackground = true;
			thread.Start();
			while (dialog == null || dialog.IsVisible)
			{
				Thread.Sleep(100);
			}
		}
		return ((ConnectionTypeDialog)dialog).GetSelectedPort();
	}

	private static IPAddress[] LoadPossibleIPAddresses()
	{
		List<IPAddress> list = new List<IPAddress>();
		string configNameWifi = Configurations.Get.ConfigNameWifi;
		if (!File.Exists(configNameWifi))
		{
			return list.ToArray();
		}
		try
		{
			StreamReader streamReader = new StreamReader(configNameWifi);
			string ipString;
			while ((ipString = streamReader.ReadLine()) != null)
			{
				try
				{
					list.Add(IPAddress.Parse(ipString));
				}
				catch (Exception)
				{
				}
			}
			streamReader.Close();
		}
		catch (Exception)
		{
			Status.Add(GUILanguage.GetItem("prepRead1") + " " + configNameWifi + " " + GUILanguage.GetItem("prepRead2"));
		}
		return list.ToArray();
	}

	private static void AddPossibleIPAddress(IPAddress a)
	{
		string configNameWifi = Configurations.Get.ConfigNameWifi;
		try
		{
			string fullPath = Configurations.Get.FullPath;
			if (!Directory.Exists(fullPath))
			{
				Directory.CreateDirectory(fullPath);
			}
			StreamWriter streamWriter = new StreamWriter(configNameWifi, append: true);
			streamWriter.WriteLine(a.ToString());
			streamWriter.Close();
		}
		catch (Exception)
		{
			Status.Add(GUILanguage.GetItem("prepRead1") + " " + configNameWifi + " " + GUILanguage.GetItem("prepRead2"));
		}
	}
}
