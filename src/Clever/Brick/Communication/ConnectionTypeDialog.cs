using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Clever.ViewModel;

namespace Clever.Brick.Communication;

public partial class ConnectionTypeDialog : Window, IComponentConnector, IStyleConnector
{
	private int[] usbdevices;

	private IPAddress[] addresses;

	private object selected;

	private Dictionary<int, int> ports;








	public ConnectionTypeDialog(int[] usbdevices, IPAddress[] addresses)
	{
		this.usbdevices = usbdevices;
		this.addresses = addresses;
		selected = null;
		ports = new Dictionary<int, int>();
		InitializeComponent();
		headerText.Text = MainWindowVM.GetLocalization["dHeaderConnection"];
		butCancel.Text = MainWindowVM.GetLocalization["dButCancel"];
		butRetry.Text = MainWindowVM.GetLocalization["dButRetry"];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (ConnectionObject conCOM in ConObjList.ConCOMList)
		{
			PortList.Items.Add(conCOM.Name);
			ports.Add(num, num2);
			num++;
			num2++;
		}
		foreach (int num5 in usbdevices)
		{
			string newItem = "USB " + num5;
			PortList.Items.Add(newItem);
			ports.Add(num, num3);
			num++;
			num3++;
		}
		for (int i = 0; i < addresses.Length; i++)
		{
			string newItem2 = addresses[i].ToString();
			PortList.Items.Add(newItem2);
			ports.Add(num, num4);
			num++;
			num4++;
		}
		if (PortList.Items.Count > 0)
		{
			PortList.Focus();
			PortList.SelectedIndex = 0;
		}
	}

	public object GetSelectedPort()
	{
		return selected;
	}

	private void CancelButton_clicked(object sender, RoutedEventArgs e)
	{
		selected = null;
		Close();
	}

	private void RetryButton_clicked(object sender, RoutedEventArgs e)
	{
		SetSelected();
	}

	private void WiFiButton_clicked(object sender, RoutedEventArgs e)
	{
		IPAddressDialog iPAddressDialog = new IPAddressDialog();
		iPAddressDialog.ShowDialog();
		IPAddress address = iPAddressDialog.GetAddress();
		if (address != null)
		{
			selected = address;
			Close();
		}
	}

	private void PortList_selected(object sender, EventArgs e)
	{
		SetSelected();
	}

	private void PortList_keydown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			SetSelected();
		}
	}

	private void SetSelected()
	{
		int selectedIndex = PortList.SelectedIndex;
		selected = null;
		if (selectedIndex <= ports.Count)
		{
			if (selectedIndex >= 0 && selectedIndex < ConObjList.ConCOMList.Count)
			{
				selected = ConObjList.ConCOMList[ports[selectedIndex]].ComPort;
			}
			else if (selectedIndex >= ConObjList.ConCOMList.Count && selectedIndex < usbdevices.Length + ConObjList.ConCOMList.Count)
			{
				selected = usbdevices[ports[selectedIndex]];
			}
			else if (selectedIndex >= usbdevices.Length + ConObjList.ConCOMList.Count && selectedIndex < usbdevices.Length + ConObjList.ConCOMList.Count + addresses.Length)
			{
				selected = addresses[ports[selectedIndex]];
			}
		}
		Close();
	}

}