using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Clever.ViewModel;

namespace Clever.Brick.Communication;

public partial class IPAddressDialog : Window, IComponentConnector
{
	private IPAddress ipaddress;







	public IPAddressDialog()
	{
		ipaddress = null;
		InitializeComponent();
		address.Focus();
		butCancel.Text = MainWindowVM.GetLocalization["dButCancel"];
		butConnect.Text = MainWindowVM.GetLocalization["dButIpConnect"];
		headerText.Text = MainWindowVM.GetLocalization["dHeaderIp"];
	}

	public IPAddress GetAddress()
	{
		return ipaddress;
	}

	private void CancelButton_clicked(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void RetryButton_clicked(object sender, RoutedEventArgs e)
	{
		try
		{
			ipaddress = IPAddress.Parse(address.Text);
			Close();
		}
		catch (Exception)
		{
		}
	}

	private void address_keydown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			try
			{
				ipaddress = IPAddress.Parse(address.Text);
				Close();
			}
			catch (Exception)
			{
			}
		}
	}

}