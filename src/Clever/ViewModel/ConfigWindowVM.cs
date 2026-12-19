using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;
using Clever.CommonData;
using Clever.Model.Colorizer;
using Clever.Model.Enums;
using Clever.ViewModel.BaseVM;

namespace Clever.ViewModel;

internal class ConfigWindowVM : BaseViewModel
{
	private SolidColorBrush _marginBackground_Brush;

	private SolidColorBrush _marginForeground_Brush;

	private SolidColorBrush _editorBackground_Brush;

	private SolidColorBrush _carretLine_Brush;

	private SolidColorBrush _selection_Brush;

	private SolidColorBrush _calltipBackground_Brush;

	private SolidColorBrush _calltipForeground_Brush;

	private SolidColorBrush _foldingForeground_Brush;

	private SolidColorBrush _editorForeground_Brush;

	private SolidColorBrush _comment_Brush;

	private SolidColorBrush _string_Brush;

	private SolidColorBrush _operator_Brush;

	private SolidColorBrush _keywords1_Brush;

	private SolidColorBrush _keywords2_Brush;

	private SolidColorBrush _object_Brush;

	private SolidColorBrush _module_Brush;

	private SolidColorBrush _method_Brush;

	private SolidColorBrush _number_Brush;

	private SolidColorBrush _sub_Brush;

	private SolidColorBrush _label_Brush;

	private SolidColorBrush _region_Brush;

	public ICommand SaveCommand { get; set; }

	public ICommand DefaultColorCommand { get; set; }

	public ObservableCollection<ColorItem> ColorItems { get; private set; }

	public SolidColorBrush MarginBackground_Brush
	{
		get
		{
			return _marginBackground_Brush;
		}
		set
		{
			_marginBackground_Brush = value;
			OnPropertyChanged("MarginBackground_Brush");
		}
	}

	public SolidColorBrush MarginForeground_Brush
	{
		get
		{
			return _marginForeground_Brush;
		}
		set
		{
			_marginForeground_Brush = value;
			OnPropertyChanged("MarginForeground_Brush");
		}
	}

	public SolidColorBrush EditorBackground_Brush
	{
		get
		{
			return _editorBackground_Brush;
		}
		set
		{
			_editorBackground_Brush = value;
			OnPropertyChanged("EditorBackground_Brush");
		}
	}

	public SolidColorBrush CarretLine_Brush
	{
		get
		{
			return _carretLine_Brush;
		}
		set
		{
			_carretLine_Brush = value;
			OnPropertyChanged("CarretLine_Brush");
		}
	}

	public SolidColorBrush Selection_Brush
	{
		get
		{
			return _selection_Brush;
		}
		set
		{
			_selection_Brush = value;
			OnPropertyChanged("Selection_Brush");
		}
	}

	public SolidColorBrush CalltipBackground_Brush
	{
		get
		{
			return _calltipBackground_Brush;
		}
		set
		{
			_calltipBackground_Brush = value;
			OnPropertyChanged("CalltipBackground_Brush");
		}
	}

	public SolidColorBrush CalltipForeground_Brush
	{
		get
		{
			return _calltipForeground_Brush;
		}
		set
		{
			_calltipForeground_Brush = value;
			OnPropertyChanged("CalltipForeground_Brush");
		}
	}

	public SolidColorBrush FoldingForeground_Brush
	{
		get
		{
			return _foldingForeground_Brush;
		}
		set
		{
			_foldingForeground_Brush = value;
			OnPropertyChanged("FoldingForeground_Brush");
		}
	}

	public SolidColorBrush EditorForeground_Brush
	{
		get
		{
			return _editorForeground_Brush;
		}
		set
		{
			_editorForeground_Brush = value;
			OnPropertyChanged("EditorForeground_Brush");
		}
	}

	public SolidColorBrush Comment_Brush
	{
		get
		{
			return _comment_Brush;
		}
		set
		{
			_comment_Brush = value;
			OnPropertyChanged("Comment_Brush");
		}
	}

	public SolidColorBrush String_Brush
	{
		get
		{
			return _string_Brush;
		}
		set
		{
			_string_Brush = value;
			OnPropertyChanged("String_Brush");
		}
	}

	public SolidColorBrush Operator_Brush
	{
		get
		{
			return _operator_Brush;
		}
		set
		{
			_operator_Brush = value;
			OnPropertyChanged("Operator_Brush");
		}
	}

	public SolidColorBrush Keywords1_Brush
	{
		get
		{
			return _keywords1_Brush;
		}
		set
		{
			_keywords1_Brush = value;
			OnPropertyChanged("Keywords1_Brush");
		}
	}

	public SolidColorBrush Keywords2_Brush
	{
		get
		{
			return _keywords2_Brush;
		}
		set
		{
			_keywords2_Brush = value;
			OnPropertyChanged("Keywords2_Brush");
		}
	}

	public SolidColorBrush Object_Brush
	{
		get
		{
			return _object_Brush;
		}
		set
		{
			_object_Brush = value;
			OnPropertyChanged("Object_Brush");
		}
	}

	public SolidColorBrush Module_Brush
	{
		get
		{
			return _module_Brush;
		}
		set
		{
			_module_Brush = value;
			OnPropertyChanged("Module_Brush");
		}
	}

	public SolidColorBrush Method_Brush
	{
		get
		{
			return _method_Brush;
		}
		set
		{
			_method_Brush = value;
			OnPropertyChanged("Method_Brush");
		}
	}

	public SolidColorBrush Number_Brush
	{
		get
		{
			return _number_Brush;
		}
		set
		{
			_number_Brush = value;
			OnPropertyChanged("Number_Brush");
		}
	}

	public SolidColorBrush Sub_Brush
	{
		get
		{
			return _sub_Brush;
		}
		set
		{
			_sub_Brush = value;
			OnPropertyChanged("Sub_Brush");
		}
	}

	public SolidColorBrush Label_Brush
	{
		get
		{
			return _label_Brush;
		}
		set
		{
			_label_Brush = value;
			OnPropertyChanged("Label_Brush");
		}
	}

	public SolidColorBrush Region_Brush
	{
		get
		{
			return _region_Brush;
		}
		set
		{
			_region_Brush = value;
			OnPropertyChanged("Region_Brush");
		}
	}

	internal ConfigWindowVM()
	{
		Install();
		SaveCommand = new RelayCommand(delegate
		{
			SaveClick();
		}, canExecute: true);
		DefaultColorCommand = new RelayCommand(delegate
		{
			DefaultColoreClick();
		}, canExecute: true);
	}

	private void SaveClick()
	{
		Configurations.Save();
	}

	private void DefaultColoreClick()
	{
		Configurations.SetDefaultColor();
		foreach (ColorItem colorItem in ColorItems)
		{
			colorItem.SetDefaultColor();
		}
	}

	private void Item_ColorChanged(object sender, EventArgs e)
	{
		ColorItem color = sender as ColorItem;
		SetColor(color);
	}

	private void Install()
	{
		ObservableCollection<ColorItem> observableCollection = new ObservableCollection<ColorItem>();
		observableCollection.Add(new ColorItem(Configurations.Get.Back_Margin_Color, ColorType.BACK_MARGIN_COLOR, "Line number background:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Fore_Margin_Color, ColorType.FORE_MARGIN_COLOR, "Line number foreground:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Back_Color, ColorType.BACK_COLOR, "Editor background:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Fore_Color, ColorType.FORE_COLOR, "Editor foreground:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Carret_Line_Color, ColorType.CARRET_LINE_COLOR, "Carret line background:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Select_Color, ColorType.SELECT_COLOR, "Selection background:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Fore_Folding_Color, ColorType.FORE_FOLDING_COLOR, "Folding foreground:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Comment_Color, ColorType.COMMENT_COLOR, "Comment:"));
		observableCollection.Add(new ColorItem(Configurations.Get.String_Color, ColorType.STRING_COLOR, "String:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Operator_Color, ColorType.OPERATOR_COLOR, "Operator:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Keyword_1_Color, ColorType.KEYWORD_1_COLOR, "Keywords 1:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Keyword_2_Color, ColorType.KEYWORD_2_COLOR, "Keywords 2:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Object_Color, ColorType.OBJECT_COLOR, "Basic object name:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Module_Color, ColorType.MODULE_COLOR, "Module name:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Method_Color, ColorType.METHOD_COLOR, "Method name:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Literal_Color, ColorType.LITERAL_COLOR, "Numbers:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Sub_Color, ColorType.SUB_COLOR, "Function and Sub names:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Label_Color, ColorType.LABEL_COLOR, "Labels name:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Region_Open_Color, ColorType.REGION_OPEN_COLOR, "#region:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Back_Calltip_Color, ColorType.BACK_CALLTIP_COLOR, "Calltip background:"));
		observableCollection.Add(new ColorItem(Configurations.Get.Fore_Calltip_Color, ColorType.FORE_CALLTIP_COLOR, "Calltip foreground:"));
		foreach (ColorItem item in observableCollection)
		{
			SetColor(item);
			item.ColorChanged += Item_ColorChanged;
		}
		ColorItems = observableCollection;
	}

	internal void RemoveEvents()
	{
		foreach (ColorItem colorItem in ColorItems)
		{
			colorItem.ColorChanged -= Item_ColorChanged;
		}
	}

	private void SetColor(ColorItem item)
	{
		switch (item.ColorType)
		{
		case ColorType.BACK_MARGIN_COLOR:
			MarginBackground_Brush = item.ItemBrush;
			break;
		case ColorType.FORE_MARGIN_COLOR:
			MarginForeground_Brush = item.ItemBrush;
			break;
		case ColorType.FORE_FOLDING_COLOR:
			FoldingForeground_Brush = item.ItemBrush;
			break;
		case ColorType.SELECT_COLOR:
			Selection_Brush = item.ItemBrush;
			break;
		case ColorType.BACK_CALLTIP_COLOR:
			CalltipBackground_Brush = item.ItemBrush;
			break;
		case ColorType.FORE_CALLTIP_COLOR:
			CalltipForeground_Brush = item.ItemBrush;
			break;
		case ColorType.CARRET_LINE_COLOR:
			CarretLine_Brush = item.ItemBrush;
			break;
		case ColorType.FORE_COLOR:
			EditorForeground_Brush = item.ItemBrush;
			break;
		case ColorType.BACK_COLOR:
			EditorBackground_Brush = item.ItemBrush;
			break;
		case ColorType.COMMENT_COLOR:
			Comment_Brush = item.ItemBrush;
			break;
		case ColorType.STRING_COLOR:
			String_Brush = item.ItemBrush;
			break;
		case ColorType.OPERATOR_COLOR:
			Operator_Brush = item.ItemBrush;
			break;
		case ColorType.KEYWORD_1_COLOR:
			Keywords1_Brush = item.ItemBrush;
			break;
		case ColorType.KEYWORD_2_COLOR:
			Keywords2_Brush = item.ItemBrush;
			break;
		case ColorType.OBJECT_COLOR:
			Object_Brush = item.ItemBrush;
			break;
		case ColorType.METHOD_COLOR:
			Method_Brush = item.ItemBrush;
			break;
		case ColorType.LITERAL_COLOR:
			Number_Brush = item.ItemBrush;
			break;
		case ColorType.SUB_COLOR:
			Sub_Brush = item.ItemBrush;
			break;
		case ColorType.LABEL_COLOR:
			Label_Brush = item.ItemBrush;
			break;
		case ColorType.MODULE_COLOR:
			Module_Brush = item.ItemBrush;
			break;
		case ColorType.REGION_OPEN_COLOR:
			Region_Brush = item.ItemBrush;
			break;
		case ColorType.FOREGROUND_COLOR:
		case ColorType.BACK_FOLDING_COLOR:
		case ColorType.FIND_HIGHLIGHT_COLOR:
		case ColorType.KEYWORD_3_COLOR:
		case ColorType.KEYWORD_4_COLOR:
		case ColorType.NUMBER_COLOR:
		case ColorType.VAR_COLOR:
		case ColorType.REGION_CLOSE_COLOR:
			break;
		}
	}
}
