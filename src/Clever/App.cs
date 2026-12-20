using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using Clever.CommonData;
using Clever.Model.Bplus;
using Clever.Model.Intellisense;
using Clever.Model.Utils;
using Clever.View.Dialogs;
using Clever.ViewModel;

namespace Clever;

public partial class App : Application
{
	public static Dictionary<string, string> Errors = new Dictionary<string, string>();

	public static ObservableCollection<IntellisenseObject> IntellisenseObjects;

	private Localizator localizator = new Localizator();

	public static SplashScreen SplashScreen;

	static App()
	{
		AppPaths.EnsureRuntime();
	}

	public App()
	{
		Startup += Aplication_StartUp;
		EventManager.RegisterClassHandler(typeof(Window), Window.LoadedEvent, new RoutedEventHandler(OnAnyWindowLoaded));
		ThemeManager.EnsureHoverZoom();
	}

	private static void OnAnyWindowLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is Window window)
		{
			ThemeManager.ApplyToWindow(window);
		}
	}

	private void Aplication_StartUp(object sender, StartupEventArgs e)
	{
		if (Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).Length > 1)
		{
			try
			{
				if (e.Args.Length >= 1)
				{
					new CleverClient(e.Args[0]).StartClient();
				}
				Shutdown();
				return;
			}
			catch (Exception ex)
			{
				new MessageWindow(ex.Message).ShowDialog();
				Shutdown();
				return;
			}
		}
		try
		{
			new CleverServer().Start();
			SplashScreen = new SplashScreen("Resources/splashscreen_nover.png");
			SplashScreen.Show(autoClose: false);
			Configurations.Install();
			ThemeManager.ApplyStartup();
			GUILanguage.Install();
			BpColors.Install();
			Errors = localizator.ReadErrors();
			IntellisenseObjects = new ReadXml().Read();
			MainWindow mainWindow = new MainWindow();
			mainWindow.Show();
			mainWindow.UpdateGridSize();
			AutoSaveService.Start();
			UpdateChecker.CheckOnStartup(mainWindow);
			if (e.Args.Length != 0)
			{
				MainWindowVM.FileNew(e.Args[0], start: false);
			}
			try
			{
				List<AutoSaveService.DraftInfo> drafts = AutoSaveService.LoadDrafts();
				if (drafts.Count > 0)
				{
					RecoveryWindow recovery = new RecoveryWindow(drafts)
					{
						Owner = mainWindow
					};
					if (recovery.ShowDialog() == true)
					{
						if (recovery.DeleteAll)
						{
							AutoSaveService.DeleteAllDrafts();
						}
						else
						{
							foreach (AutoSaveService.DraftInfo draft in recovery.SelectedDrafts)
							{
								MainWindowVM.RestoreDraft(draft);
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				try
				{
					System.IO.File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "recovery_error.log"), ex3.ToString());
				}
				catch
				{
				}
			}
			if (!Configurations.Get.Association && !Configurations.Get.Association_NotShow && new FirstAssociationWindow().ShowDialog() == true)
			{
				KeyRegistry keyRegistry = new KeyRegistry("r");
				Configurations.Get.Association = keyRegistry.IsRegistry;
			}
		}
		catch (Exception ex2)
		{
			try
			{
				System.IO.File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "startup_error.log"), ex2.ToString());
			}
			catch
			{
			}
			new MessageWindow(ex2.Message).ShowDialog();
			Shutdown();
		}
	}

}