using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Clever.CommonData;
using Microsoft.Win32;

namespace Clever.View.Controls.Buttons.BrickButtons;

public partial class BrickUpload2 : UserControl, IComponentConnector
{
	public static byte[] ev3fileB = null;

	public static string ev3fileName = "";

	private string ev3filePath = "";


	public BrickUpload2()
	{
		InitializeComponent();
	}

	private void but_Click(object sender, RoutedEventArgs e)
	{
		if (ev3fileB != null)
		{
			WriteEv3File();
		}
	}

	private void WriteEv3File()
	{
		try
		{
			if (ev3filePath == "")
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.FileName = ev3fileName;
				if (saveFileDialog.ShowDialog() == true)
				{
					ev3filePath = saveFileDialog.FileName;
				}
			}
			FileStream fileStream = new FileStream(ev3filePath, FileMode.Create, FileAccess.Write);
			fileStream.Write(ev3fileB, 0, ev3fileB.Length);
			fileStream.Close();
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add("Exception: " + ex.Message);
		}
	}

}