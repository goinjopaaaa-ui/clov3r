using Clever.Model.Utils;
using Clever.View.Content;
using Clever.View.Controls.Helps;
using Clever.ViewModel.BaseVM;

namespace Clever.ViewModel.PanelsVM;

internal class HelperPanelVM : BaseViewModel
{
	private Help HelpContent;

	private HelpToolTip HelpToolTip;

	private double _spWidth;

	private double _spWidthCl;

	private double _widthHelpPanel;

	private double _heightHelpPanel;

	private string _name;

	private string _summary;

	private object _content;

	internal static HelperPanelVM Get { get; set; }

	public double SpWidth
	{
		get
		{
			return _spWidth;
		}
		set
		{
			_spWidth = value;
			OnPropertyChanged("SpWidth");
		}
	}

	public double SpWidthCl
	{
		get
		{
			return _spWidthCl;
		}
		set
		{
			_spWidthCl = value;
			OnPropertyChanged("SpWidthCl");
		}
	}

	public double WidthHelpPanel
	{
		get
		{
			return _widthHelpPanel;
		}
		set
		{
			_widthHelpPanel = value;
			OnPropertyChanged("WidthHelpPanel");
		}
	}

	public double HeightHelpPanel
	{
		get
		{
			return _heightHelpPanel;
		}
		set
		{
			_heightHelpPanel = value;
			OnPropertyChanged("HeightHelpPanel");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	public string Summary
	{
		get
		{
			return _summary;
		}
		set
		{
			_summary = value;
			OnPropertyChanged("Summary");
		}
	}

	public object Content
	{
		get
		{
			return _content;
		}
		set
		{
			_content = value;
			OnPropertyChanged("Content");
		}
	}

	internal HelperPanelVM()
	{
		Install();
	}

	private void Install()
	{
		HelpContent = new Help();
		HelpToolTip = new HelpToolTip();
		HelpToolTipModel.Name = "";
		HelpToolTipModel.Summary = "";
		OpenHelp();
	}

	internal void OpenHelp()
	{
		Content = HelpContent;
	}

	internal void OpenToolTip()
	{
		Name = HelpToolTipModel.Name;
		Summary = HelpToolTipModel.Summary;
		Content = HelpToolTip;
	}
}
