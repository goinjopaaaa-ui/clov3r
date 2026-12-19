using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using Clever.CommonData;
using Clever.Model.Utils;
using Clever.View.Dialogs;
using Clever.ViewModel;

namespace Clever.View.Controls.Menu;

public partial class HomeMenu : UserControl, IComponentConnector
{




	public HomeMenu()
	{
		InitializeComponent();
	}

	private void Language_Click(object sender, RoutedEventArgs e)
	{
		new LanguageWindow().ShowDialog();
		ButtonsPanel.GetHomePopup.IsOpen = false;
	}

	private void Registry_Click(object sender, RoutedEventArgs e)
	{
		if (!Configurations.Get.Association)
		{
			if (new AssociationWindow().ShowDialog() == true)
			{
				KeyRegistry keyRegistry = new KeyRegistry("r");
				Configurations.Get.Association = keyRegistry.IsRegistry;
			}
		}
		else if (new UnAssociationWindow().ShowDialog() == true)
		{
			KeyRegistry keyRegistry2 = new KeyRegistry("u");
			Configurations.Get.Association = keyRegistry2.IsRegistry;
		}
		ButtonsPanel.GetHomePopup.IsOpen = false;
	}

	private void Config_Click(object sender, RoutedEventArgs e)
	{
		ConfigWindowVM configWindowVM = new ConfigWindowVM();
		ConfigWindow obj = new ConfigWindow
		{
			DataContext = configWindowVM
		};
		ButtonsPanel.GetHomePopup.IsOpen = false;
		if (obj.ShowDialog() == true)
		{
			configWindowVM.RemoveEvents();
			configWindowVM.ColorItems.Clear();
		}
	}

}