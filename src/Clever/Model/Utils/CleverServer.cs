using System;
using System.ComponentModel;
using System.IO;
using System.IO.Pipes;
using Clever.View.Dialogs;
using Clever.ViewModel;

namespace Clever.Model.Utils;

internal class CleverServer
{
	private BackgroundWorker worker;

	private string path;

	private NamedPipeServerStream pipeServer;

	public CleverServer()
	{
		path = "";
		worker = new BackgroundWorker();
		worker.DoWork += Worker_DoWork;
		worker.RunWorkerCompleted += Worker_RunWorkerCompleted;
		pipeServer = new NamedPipeServerStream("clever_pipe");
	}

	public void Start()
	{
		try
		{
			worker.RunWorkerAsync();
		}
		catch (Exception ex)
		{
			ShowException(ex);
		}
	}

	private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			using (StreamReader streamReader = new StreamReader(pipeServer))
			{
				path = streamReader.ReadLine().Trim();
			}
			if (pipeServer.IsConnected)
			{
				pipeServer.Disconnect();
			}
			if (path != "")
			{
				MainWindowVM.FileNew(path, start: true);
			}
		}
		catch (Exception ex)
		{
			ShowException(ex);
		}
	}

	private void Worker_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			pipeServer.WaitForConnection();
		}
		catch (Exception ex)
		{
			ShowException(ex);
		}
	}

	private void ShowException(Exception ex)
	{
		new MessageWindow(ex.Message).ShowDialog();
	}
}
