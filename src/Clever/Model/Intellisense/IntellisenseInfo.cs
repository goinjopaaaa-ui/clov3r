using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Clever.CommonData;
using Clever.Model.Bplus;
using Clever.Model.Utils;
using Clever.View.Controls.Helps;
using Clever.View.Controls.Intellisense;
using Clever.ViewModel;

namespace Clever.Model.Intellisense;

internal class IntellisenseInfo
{
	internal void GetInfo()
	{
		TreeView getHelpTree = Help.GetHelpTree;
		getHelpTree.FontFamily = new FontFamily("Calibri");
		CreateOperators(getHelpTree);
		foreach (IntellisenseObject intellisenseObject in App.IntellisenseObjects)
		{
			TreeViewItem treeViewItem = new TreeViewItem
			{
				Name = intellisenseObject.Name,
				Style = (Style)Application.Current.Resources["TreeViewItemHelpOne"]
			};
			getHelpTree.Items.Add(treeViewItem);
			if (intellisenseObject.Class.Type == IntellisenseType.Keyword)
			{
				treeViewItem.Header = new HeaderKeyword
				{
					Text = intellisenseObject.Name
				};
			}
			else
			{
				treeViewItem.Header = new HeaderObject
				{
					Text = intellisenseObject.Name
				};
			}
			StackPanel stackPanel = new StackPanel
			{
				Margin = new Thickness(0.0, 2.0, 0.0, 4.0)
			};
			stackPanel.SetBinding(FrameworkElement.WidthProperty, new Binding
			{
				Path = new PropertyPath("SpWidthCl")
			});
			foreach (string item in intellisenseObject.Class.Summary)
			{
				TextBlock textBlock = new TextBlock
				{
					Margin = new Thickness(2.0)
				};
				textBlock.TextWrapping = TextWrapping.Wrap;
				textBlock.HorizontalAlignment = HorizontalAlignment.Left;
				textBlock.Text = item;
				stackPanel.Children.Add(textBlock);
			}
			treeViewItem.Items.Add(stackPanel);
			if (intellisenseObject.Methods.Count > 0)
			{
				foreach (IntellisenseMethod method in intellisenseObject.Methods)
				{
					TreeViewItem treeViewItem2 = new TreeViewItem
					{
						Name = method.Name.Replace("_", "robomaks"),
						Style = (Style)Application.Current.Resources["TreeViewItemHelpTwo"]
					};
					treeViewItem2.Header = new HeaderMethod
					{
						Text = method.Name
					};
					treeViewItem.Items.Add(treeViewItem2);
					StackPanel stackPanel2 = new StackPanel
					{
						Margin = new Thickness(0.0, 2.0, 0.0, 4.0)
					};
					stackPanel2.SetBinding(FrameworkElement.WidthProperty, new Binding
					{
						Path = new PropertyPath("SpWidth")
					});
					stackPanel2.Orientation = Orientation.Vertical;
					stackPanel2.Children.Add(new Separator
					{
						Margin = new Thickness(2.0),
						Height = 6.0
					});
					treeViewItem2.Items.Add(stackPanel2);
					if (method.Summary.Count > 0)
					{
						foreach (string item2 in method.Summary)
						{
							TextBlock textBlock2 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock2.TextWrapping = TextWrapping.Wrap;
							textBlock2.Text = item2;
							textBlock2.FontSize = 14.0;
							stackPanel2.Children.Add(textBlock2);
						}
						TextBlock textBlock3 = new TextBlock
						{
							Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
						};
						textBlock3.TextWrapping = TextWrapping.Wrap;
						textBlock3.HorizontalAlignment = HorizontalAlignment.Left;
						textBlock3.FontSize = 14.0;
						stackPanel2.Children.Add(textBlock3);
						Run run = new Run();
						run.Text = intellisenseObject.Class.Name + ".";
						run.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_OBJECT_NAME));
						run.FontStyle = FontStyles.Normal;
						Run run2 = new Run();
						run2.Text = method.Name;
						run2.FontWeight = FontWeights.Bold;
						run2.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_METHOD_NAME));
						Run run3 = new Run();
						run3.Text = " (";
						run3.FontStyle = FontStyles.Normal;
						run3.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_METHOD_NAME));
						Run run4 = new Run();
						run4.FontStyle = FontStyles.Italic;
						run4.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_METHOD_NAME));
						if (method.ParamName.Count > 0)
						{
							for (int i = 0; i < method.ParamName.Count; i++)
							{
								run4.Text += method.ParamName[i];
								if (i < method.ParamName.Count - 1)
								{
									run4.Text += ", ";
								}
							}
						}
						Run run5 = new Run();
						run5.Text = ")";
						run5.FontStyle = FontStyles.Normal;
						run5.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_METHOD_NAME));
						textBlock3.Inlines.Add(run);
						textBlock3.Inlines.Add(run2);
						textBlock3.Inlines.Add(run3);
						textBlock3.Inlines.Add(run4);
						textBlock3.Inlines.Add(run5);
						if (method.ParamName.Count > 0)
						{
							for (int j = 0; j < method.ParamName.Count; j++)
							{
								TextBlock textBlock4 = new TextBlock
								{
									Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
								};
								textBlock4.TextWrapping = TextWrapping.Wrap;
								textBlock4.HorizontalAlignment = HorizontalAlignment.Left;
								Run run6 = new Run();
								run6.Text = method.ParamName[j];
								run6.FontStyle = FontStyles.Italic;
								run6.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_METHOD_NAME));
								Run run7 = new Run();
								run7.Text = " - " + method.ParamSummary[j];
								run7.FontStyle = FontStyles.Normal;
								run7.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
								textBlock4.Inlines.Add(run6);
								textBlock4.Inlines.Add(run7);
								stackPanel2.Children.Add(textBlock4);
							}
						}
						if (method.Return != "")
						{
							TextBlock textBlock5 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock5.TextWrapping = TextWrapping.Wrap;
							textBlock5.HorizontalAlignment = HorizontalAlignment.Left;
							Run run8 = new Run();
							run8.Text = MainWindowVM.GetLocalization["hpReturn"] + ": ";
							run8.FontWeight = FontWeights.Bold;
							run8.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
							Run run9 = new Run();
							run9.Text = method.Return;
							run9.FontStyle = FontStyles.Normal;
							run9.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
							textBlock5.Inlines.Add(run8);
							textBlock5.Inlines.Add(run9);
							stackPanel2.Children.Add(textBlock5);
						}
						if (method.Example != "")
						{
							TextBlock textBlock6 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock6.TextWrapping = TextWrapping.Wrap;
							textBlock6.HorizontalAlignment = HorizontalAlignment.Left;
							textBlock6.Text = MainWindowVM.GetLocalization["hpExample"] + ":";
							textBlock6.FontWeight = FontWeights.Bold;
							textBlock6.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
							stackPanel2.Children.Add(textBlock6);
							TextBlock textBlock7 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock7.TextWrapping = TextWrapping.Wrap;
							textBlock7.HorizontalAlignment = HorizontalAlignment.Left;
							textBlock7.Text = "' " + method.Example;
							textBlock7.FontStyle = FontStyles.Italic;
							textBlock7.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_COMMENT_COLOR));
							stackPanel2.Children.Add(textBlock7);
							if (method.Code.Count > 0)
							{
								RichTextBox colorCode = GetColorCode(FormatCode(method.Code));
								stackPanel2.Children.Add(colorCode);
							}
						}
					}
					stackPanel2.Children.Add(new Separator
					{
						Margin = new Thickness(2.0),
						Height = 6.0
					});
				}
			}
			if (intellisenseObject.Event.Count > 0)
			{
				foreach (IntellisenseEvents item3 in intellisenseObject.Event)
				{
					TreeViewItem treeViewItem3 = new TreeViewItem
					{
						Name = item3.Name.Replace("_", "robomaks"),
						Style = (Style)Application.Current.Resources["TreeViewItemHelpTwo"]
					};
					treeViewItem3.Header = new HeaderEvent
					{
						Text = item3.Name
					};
					treeViewItem.Items.Add(treeViewItem3);
					StackPanel stackPanel3 = new StackPanel
					{
						Margin = new Thickness(0.0, 2.0, 0.0, 4.0)
					};
					stackPanel3.SetBinding(FrameworkElement.WidthProperty, new Binding
					{
						Path = new PropertyPath("SpWidth")
					});
					stackPanel3.Orientation = Orientation.Vertical;
					stackPanel3.Children.Add(new Separator
					{
						Margin = new Thickness(2.0),
						Height = 6.0
					});
					treeViewItem3.Items.Add(stackPanel3);
					if (item3.Summary.Count > 0)
					{
						foreach (string item4 in item3.Summary)
						{
							TextBlock textBlock8 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock8.TextWrapping = TextWrapping.Wrap;
							textBlock8.Text = item4;
							textBlock8.FontSize = 14.0;
							stackPanel3.Children.Add(textBlock8);
						}
						TextBlock textBlock9 = new TextBlock
						{
							Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
						};
						textBlock9.TextWrapping = TextWrapping.Wrap;
						textBlock9.HorizontalAlignment = HorizontalAlignment.Left;
						textBlock9.FontSize = 14.0;
						stackPanel3.Children.Add(textBlock9);
						Run run10 = new Run();
						run10.Text = intellisenseObject.Class.Name + ".";
						run10.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_OBJECT_NAME));
						run10.FontStyle = FontStyles.Normal;
						Run run11 = new Run();
						run11.Text = item3.Name;
						run11.FontWeight = FontWeights.Bold;
						run11.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_METHOD_NAME));
						textBlock9.Inlines.Add(run10);
						textBlock9.Inlines.Add(run11);
						if (item3.Return != "")
						{
							TextBlock textBlock10 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock10.TextWrapping = TextWrapping.Wrap;
							textBlock10.HorizontalAlignment = HorizontalAlignment.Left;
							Run run12 = new Run();
							run12.Text = MainWindowVM.GetLocalization["hpReturn"] + ": ";
							run12.FontWeight = FontWeights.Bold;
							run12.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
							Run run13 = new Run();
							run13.Text = item3.Return;
							run13.FontStyle = FontStyles.Normal;
							run13.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
							textBlock10.Inlines.Add(run12);
							textBlock10.Inlines.Add(run13);
							stackPanel3.Children.Add(textBlock10);
						}
						if (item3.Example != "")
						{
							TextBlock textBlock11 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock11.TextWrapping = TextWrapping.Wrap;
							textBlock11.HorizontalAlignment = HorizontalAlignment.Left;
							textBlock11.Text = MainWindowVM.GetLocalization["hpExample"] + ":";
							textBlock11.FontWeight = FontWeights.Bold;
							textBlock11.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
							stackPanel3.Children.Add(textBlock11);
							TextBlock textBlock12 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock12.TextWrapping = TextWrapping.Wrap;
							textBlock12.HorizontalAlignment = HorizontalAlignment.Left;
							textBlock12.Text = "' " + item3.Example;
							textBlock12.FontStyle = FontStyles.Italic;
							textBlock12.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_COMMENT_COLOR));
							stackPanel3.Children.Add(textBlock12);
							if (item3.Code.Count > 0)
							{
								RichTextBox colorCode2 = GetColorCode(FormatCode(item3.Code));
								stackPanel3.Children.Add(colorCode2);
							}
						}
					}
					stackPanel3.Children.Add(new Separator
					{
						Margin = new Thickness(2.0),
						Height = 6.0
					});
				}
			}
			if (intellisenseObject.Property.Count > 0)
			{
				foreach (IntellisenseProperty item5 in intellisenseObject.Property)
				{
					TreeViewItem treeViewItem4 = new TreeViewItem
					{
						Name = item5.Name.Replace("_", "robomaks"),
						Style = (Style)Application.Current.Resources["TreeViewItemHelpTwo"]
					};
					treeViewItem4.Header = new HeaderProperty
					{
						Text = item5.Name
					};
					treeViewItem.Items.Add(treeViewItem4);
					StackPanel stackPanel4 = new StackPanel
					{
						Margin = new Thickness(0.0, 2.0, 0.0, 4.0)
					};
					stackPanel4.SetBinding(FrameworkElement.WidthProperty, new Binding
					{
						Path = new PropertyPath("SpWidth")
					});
					stackPanel4.Orientation = Orientation.Vertical;
					stackPanel4.Children.Add(new Separator
					{
						Margin = new Thickness(2.0),
						Height = 6.0
					});
					treeViewItem4.Items.Add(stackPanel4);
					if (item5.Summary.Count > 0)
					{
						foreach (string item6 in item5.Summary)
						{
							TextBlock textBlock13 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock13.TextWrapping = TextWrapping.Wrap;
							textBlock13.Text = item6;
							textBlock13.FontSize = 14.0;
							stackPanel4.Children.Add(textBlock13);
						}
						TextBlock textBlock14 = new TextBlock
						{
							Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
						};
						textBlock14.TextWrapping = TextWrapping.Wrap;
						textBlock14.HorizontalAlignment = HorizontalAlignment.Left;
						textBlock14.FontSize = 14.0;
						stackPanel4.Children.Add(textBlock14);
						Run run14 = new Run();
						run14.Text = intellisenseObject.Class.Name + ".";
						run14.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_OBJECT_NAME));
						run14.FontStyle = FontStyles.Normal;
						Run run15 = new Run();
						run15.Text = item5.Name;
						run15.FontWeight = FontWeights.Bold;
						run15.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_METHOD_NAME));
						textBlock14.Inlines.Add(run14);
						textBlock14.Inlines.Add(run15);
						if (item5.Return != "")
						{
							TextBlock textBlock15 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock15.TextWrapping = TextWrapping.Wrap;
							textBlock15.HorizontalAlignment = HorizontalAlignment.Left;
							Run run16 = new Run();
							run16.Text = MainWindowVM.GetLocalization["hpReturn"] + ": ";
							run16.FontWeight = FontWeights.Bold;
							run16.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
							Run run17 = new Run();
							run17.Text = item5.Return;
							run17.FontStyle = FontStyles.Normal;
							run17.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
							textBlock15.Inlines.Add(run16);
							textBlock15.Inlines.Add(run17);
							stackPanel4.Children.Add(textBlock15);
						}
						if (item5.Example != "")
						{
							TextBlock textBlock16 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock16.TextWrapping = TextWrapping.Wrap;
							textBlock16.HorizontalAlignment = HorizontalAlignment.Left;
							textBlock16.Text = MainWindowVM.GetLocalization["hpExample"] + ":";
							textBlock16.FontWeight = FontWeights.Bold;
							textBlock16.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
							stackPanel4.Children.Add(textBlock16);
							TextBlock textBlock17 = new TextBlock
							{
								Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
							};
							textBlock17.TextWrapping = TextWrapping.Wrap;
							textBlock17.HorizontalAlignment = HorizontalAlignment.Left;
							textBlock17.Text = "' " + item5.Example;
							textBlock17.FontStyle = FontStyles.Italic;
							textBlock17.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_COMMENT_COLOR));
							stackPanel4.Children.Add(textBlock17);
							if (item5.Code.Count > 0)
							{
								RichTextBox colorCode3 = GetColorCode(FormatCode(item5.Code));
								stackPanel4.Children.Add(colorCode3);
							}
						}
					}
					stackPanel4.Children.Add(new Separator
					{
						Margin = new Thickness(2.0),
						Height = 6.0
					});
				}
			}
			if (intellisenseObject.Keywords.Count <= 0)
			{
				continue;
			}
			foreach (IntellisenseKeywords keyword in intellisenseObject.Keywords)
			{
				TreeViewItem treeViewItem5 = new TreeViewItem
				{
					Name = keyword.Name.Replace("_", "robomaks"),
					Style = (Style)Application.Current.Resources["TreeViewItemHelpTwo"]
				};
				treeViewItem5.Header = new HeaderKeyword
				{
					Text = keyword.Name
				};
				treeViewItem.Items.Add(treeViewItem5);
				StackPanel stackPanel5 = new StackPanel
				{
					Margin = new Thickness(0.0, 2.0, 0.0, 4.0)
				};
				stackPanel5.SetBinding(FrameworkElement.WidthProperty, new Binding
				{
					Path = new PropertyPath("SpWidth")
				});
				stackPanel5.Orientation = Orientation.Vertical;
				stackPanel5.Children.Add(new Separator
				{
					Margin = new Thickness(2.0),
					Height = 6.0
				});
				treeViewItem5.Items.Add(stackPanel5);
				if (keyword.Summary.Count > 0)
				{
					TextBlock textBlock18 = new TextBlock
					{
						Margin = new Thickness(2.0)
					};
					textBlock18.TextWrapping = TextWrapping.Wrap;
					textBlock18.HorizontalAlignment = HorizontalAlignment.Left;
					textBlock18.FontWeight = FontWeights.Bold;
					textBlock18.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_METHOD_NAME));
					textBlock18.Text = keyword.Name;
					stackPanel5.Children.Add(textBlock18);
					TextBlock textBlock19 = new TextBlock
					{
						Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
					};
					textBlock19.TextWrapping = TextWrapping.Wrap;
					textBlock19.HorizontalAlignment = HorizontalAlignment.Left;
					foreach (string item7 in keyword.Summary)
					{
						Run run18 = new Run();
						run18.FontWeight = FontWeights.Normal;
						run18.FontStyle = FontStyles.Normal;
						run18.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
						run18.Text += item7;
						textBlock19.Inlines.Add(run18);
					}
					stackPanel5.Children.Add(textBlock19);
					if (keyword.Example != "")
					{
						TextBlock textBlock20 = new TextBlock
						{
							Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
						};
						textBlock20.TextWrapping = TextWrapping.Wrap;
						textBlock20.HorizontalAlignment = HorizontalAlignment.Left;
						textBlock20.Text = MainWindowVM.GetLocalization["hpExample"] + ":";
						textBlock20.FontWeight = FontWeights.Bold;
						textBlock20.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_TEXT));
						stackPanel5.Children.Add(textBlock20);
						TextBlock textBlock21 = new TextBlock
						{
							Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
						};
						textBlock21.TextWrapping = TextWrapping.Wrap;
						textBlock21.HorizontalAlignment = HorizontalAlignment.Left;
						textBlock21.Text = "' " + keyword.Example;
						textBlock21.FontStyle = FontStyles.Italic;
						textBlock21.Foreground = new SolidColorBrush(IntToColor(BpColors.HELP_COMMENT_COLOR));
						stackPanel5.Children.Add(textBlock21);
						if (keyword.Code.Count > 0)
						{
							RichTextBox colorCode4 = GetColorCode(FormatCode(keyword.Code));
							stackPanel5.Children.Add(colorCode4);
						}
					}
				}
				stackPanel5.Children.Add(new Separator
				{
					Margin = new Thickness(2.0),
					Height = 6.0
				});
			}
		}
	}

	private Color IntToColor(int rgb)
	{
		return Color.FromArgb(byte.MaxValue, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
	}

	private Color IntToColor(string word)
	{
		if (word == "" || word == " ")
		{
			return Color.FromArgb(byte.MaxValue, 0, 0, 0);
		}
		MatchCollection matchCollection = new Regex("[a-zA-Z]").Matches(word);
		if (matchCollection.Count == word.Length || matchCollection.Count + 1 == word.Length)
		{
			foreach (IntellisenseObject intellisenseObject in App.IntellisenseObjects)
			{
				if (intellisenseObject.Name == word)
				{
					return IntToColor(BpColors.HELP_OBJECT_COLOR);
				}
				foreach (IntellisenseKeywords keyword in intellisenseObject.Keywords)
				{
					if (keyword.Name == word)
					{
						return IntToColor(BpColors.HELP_KEYWORD_COLOR);
					}
				}
				foreach (IntellisenseMethod method in intellisenseObject.Methods)
				{
					if (method.Name == word)
					{
						return IntToColor(BpColors.HELP_METHOD_COLOR);
					}
				}
				foreach (IntellisenseProperty item in intellisenseObject.Property)
				{
					if (item.Name == word)
					{
						return IntToColor(BpColors.HELP_METHOD_COLOR);
					}
				}
				foreach (IntellisenseEvents item2 in intellisenseObject.Event)
				{
					if (item2.Name == word)
					{
						return IntToColor(BpColors.HELP_METHOD_COLOR);
					}
				}
			}
		}
		matchCollection = new Regex("[0-9]").Matches(word);
		if (matchCollection.Count == word.Length)
		{
			return IntToColor(BpColors.HELP_OBJECT_COLOR);
		}
		if (matchCollection.Count == word.Length + 1 && word.IndexOf('.') != -1)
		{
			return IntToColor(BpColors.HELP_OBJECT_COLOR);
		}
		if (word.IndexOf('"') != -1)
		{
			return IntToColor(BpColors.HELP_STRING_COLOR);
		}
		return Color.FromArgb(byte.MaxValue, 0, 0, 0);
	}

	private List<string> FormatCode(List<string> code)
	{
		List<string> list = new List<string>();
		int num = 0;
		foreach (string item in code)
		{
			string text = "";
			if (item.ToUpper().IndexOf("IF") != -1 && item.ToUpper().IndexOf("ELSE") == -1 && item.ToUpper().IndexOf("ENDIF") == -1)
			{
				for (int i = 0; i < num; i++)
				{
					text += "  ";
				}
				text += item;
				num++;
			}
			else if (item.ToUpper().IndexOf("ELSE") != -1)
			{
				num--;
				for (int j = 0; j < num; j++)
				{
					text += "  ";
				}
				text += item;
				num++;
			}
			else if (item.ToUpper().IndexOf("FOR") != -1 && item.ToUpper().IndexOf("ENDFOR") == -1)
			{
				for (int k = 0; k < num; k++)
				{
					text += "  ";
				}
				text += item;
				num++;
			}
			else if (item.ToUpper().IndexOf("WHILE") != -1 && item.ToUpper().IndexOf("ENDWHILE") == -1)
			{
				for (int l = 0; l < num; l++)
				{
					text += "  ";
				}
				text += item;
				num++;
			}
			else if (item.ToUpper().IndexOf("SUB") != -1 && item.ToUpper().IndexOf("ENDSUB") == -1)
			{
				for (int m = 0; m < num; m++)
				{
					text += "  ";
				}
				text += item;
				num++;
			}
			else if (item.ToUpper().IndexOf("ENDIF") != -1 || item.ToUpper().IndexOf("ENDSUB") != -1 || item.ToUpper().IndexOf("ENDFOR") != -1 || item.ToUpper().IndexOf("ENDWHILE") != -1)
			{
				num--;
				for (int n = 0; n < num; n++)
				{
					text += "  ";
				}
				text += item;
			}
			else
			{
				for (int num2 = 0; num2 < num; num2++)
				{
					text += "  ";
				}
				text += item;
			}
			list.Add(text);
		}
		return list;
	}

	private RichTextBox GetColorCode(List<string> code)
	{
		RichTextBox richTextBox = new RichTextBox();
		richTextBox.PreviewMouseDoubleClick += Rtb_PreviewMouseDoubleClick;
		richTextBox.IsReadOnly = true;
		richTextBox.ContextMenu = null;
		FlowDocument flowDocument2 = (richTextBox.Document = new FlowDocument());
		richTextBox.Margin = new Thickness(2.0, 4.0, 2.0, 4.0);
		richTextBox.BorderThickness = new Thickness(0.0);
		richTextBox.BorderBrush = new SolidColorBrush(IntToColor(16777215));
		richTextBox.HorizontalAlignment = HorizontalAlignment.Left;
		richTextBox.FontStyle = FontStyles.Normal;
		richTextBox.FontSize = 14.0;
		Paragraph paragraph = new Paragraph();
		paragraph.LineHeight = 10.0;
		flowDocument2.Blocks.Add(paragraph);
		int num = 0;
		foreach (string item in code)
		{
			string text = "";
			for (int i = 0; i < item.Length; i++)
			{
				if (item[i] == '+' || item[i] == '-' || item[i] == '*' || item[i] == '/' || item[i] == '(' || item[i] == ')' || item[i] == '[' || item[i] == ']' || item[i] == '=' || item[i] == ' ' || item[i] == '<' || item[i] == '>')
				{
					Run run = new Run();
					run.Text = text;
					run.Foreground = new SolidColorBrush(IntToColor(text));
					paragraph.Inlines.Add(run);
					text = item[i].ToString();
					Run run2 = new Run();
					run2.Text = text;
					run2.Foreground = new SolidColorBrush(IntToColor(text));
					paragraph.Inlines.Add(run2);
					text = "";
				}
				else if (item[i] == '.')
				{
					if (text.Length > 0)
					{
						char c = text[text.Length - 1];
						if ((c == '0' || c == '1' || c == '2' || c == '3' || c == '4' || c == '5' || c == '6' || c == '7' || c == '8' || c == '9') && text.IndexOf("EV3") == -1 && text.IndexOf("Sensor") == -1)
						{
							text += item[i];
							continue;
						}
						Run run3 = new Run();
						run3.Text = text;
						run3.Foreground = new SolidColorBrush(IntToColor(text));
						paragraph.Inlines.Add(run3);
						text = item[i].ToString();
						Run run4 = new Run();
						run4.Text = text;
						run4.Foreground = new SolidColorBrush(IntToColor(text));
						paragraph.Inlines.Add(run4);
						text = "";
					}
				}
				else
				{
					text += item[i];
				}
			}
			Run run5 = new Run();
			run5.Text = text;
			run5.Foreground = new SolidColorBrush(IntToColor(text));
			if (num < code.Count - 1)
			{
				run5.Text += "\n";
			}
			num++;
			paragraph.Inlines.Add(run5);
		}
		return richTextBox;
	}

	private void Rtb_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (MainWindowVM.CurrentProgram != null)
		{
			RichTextBox obj = (RichTextBox)sender;
			obj.SelectAll();
			string text = obj.Selection.Text;
			Clipboard.SetData(DataFormats.Text, text);
			new Elements().GetTextEditor(MainWindowVM.CurrentProgram).Paste();
		}
	}

	private void CreateOperators(TreeView tree)
	{
		TreeViewItem treeViewItem = new TreeViewItem
		{
			Style = (Style)Application.Current.Resources["TreeViewItemHelpOne"]
		};
		tree.Items.Add(treeViewItem);
		string text = "";
		treeViewItem.Name = "operators";
		if (Configurations.Get.Language == "ru")
		{
			text = "Операторы";
		}
		else if (Configurations.Get.Language == "en")
		{
			text = "Operators";
		}
		else if (Configurations.Get.Language == "ua")
		{
			text = "Оператори";
		}
		treeViewItem.Header = new HeaderOperators
		{
			Text = text
		};
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 2.0, 0.0, 4.0)
		};
		stackPanel.SetBinding(FrameworkElement.WidthProperty, new Binding
		{
			Path = new PropertyPath("SpWidthCl")
		});
		TextBlock textBlock = new TextBlock
		{
			Margin = new Thickness(2.0)
		};
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.HorizontalAlignment = HorizontalAlignment.Left;
		textBlock.Text = IntellisenseOperators.Text;
		stackPanel.Children.Add(textBlock);
		treeViewItem.Items.Add(stackPanel);
	}
}
