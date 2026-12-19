using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Xml;
using Clever.CommonData;

namespace Clever.Model.Intellisense;

internal class ReadXml
{
	private ObservableCollection<IntellisenseObject> intellisenseObjects;

	public ReadXml()
	{
		intellisenseObjects = new ObservableCollection<IntellisenseObject>();
	}

	public ObservableCollection<IntellisenseObject> Read()
	{
		string path = Path.Combine(AppPaths.HelpDir, Configurations.Get.Language) + "\\";
		IntellisenseOperators.Text = "";
		if (Directory.Exists(path))
		{
			string[] files = Directory.GetFiles(path);
			string text = "";
			string[] array = files;
			foreach (string text2 in array)
			{
				if (text2.IndexOf("Keywords") != -1)
				{
					text = text2;
					break;
				}
			}
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Extension == ".xml")
			{
				Parse(File.ReadAllText(text));
			}
			array = files;
			foreach (string text3 in array)
			{
				fileInfo = new FileInfo(text3);
				if (fileInfo.Extension == ".xml" && text3.IndexOf("Keywords") == -1)
				{
					Parse(File.ReadAllText(text3));
				}
				else if (fileInfo.Extension == ".txt" && text3.IndexOf("Operators") != -1)
				{
					IntellisenseOperators.Text = File.ReadAllText(text3);
				}
			}
		}
		return intellisenseObjects;
	}

	private void Parse(string res)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(res);
		IntellisenseObject intellisenseObject = new IntellisenseObject();
		foreach (XmlNode item8 in xmlDocument.SelectNodes("/doc/members/member"))
		{
			string text = item8.Attributes.Item(0).InnerText.Trim();
			if (text[0] == 'T' || text[0] == 'W')
			{
				IntellisenseClass intellisenseClass = new IntellisenseClass();
				if (text[0] == 'T')
				{
					intellisenseClass.Name = text.Replace("T:", "");
					intellisenseObject.Name = text.Replace("T:", "");
					intellisenseClass.Type = IntellisenseType.Class;
				}
				else if (text[0] == 'W')
				{
					intellisenseClass.Name = text.Replace("W:", "");
					intellisenseObject.Name = text.Replace("W:", "");
					intellisenseClass.Type = IntellisenseType.Keyword;
				}
				foreach (XmlNode childNode in item8.ChildNodes)
				{
					if (!(childNode.Name == "summary"))
					{
						continue;
					}
					string[] array = childNode.InnerText.Trim().Split(new string[9] { "\n", "\r", "\r\n", "\n\r", "\v", "\t", "\0", "\b", "    " }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string text2 in array)
					{
						if (text2 != "")
						{
							intellisenseClass.Summary.Add(text2);
						}
					}
				}
				intellisenseObject.Class = intellisenseClass;
			}
			else if (text[0] == 'M')
			{
				IntellisenseMethod intellisenseMethod = new IntellisenseMethod();
				intellisenseMethod.Name = text.Replace("M:", "");
				intellisenseMethod.Type = IntellisenseType.Method;
				foreach (XmlNode childNode2 in item8.ChildNodes)
				{
					switch (childNode2.Name)
					{
					case "summary":
					{
						string[] array = childNode2.InnerText.Trim().Split(new string[9] { "\n", "\r", "\r\n", "\n\r", "\v", "\t", "\0", "\b", "    " }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string text3 in array)
						{
							if (text3 != "")
							{
								intellisenseMethod.Summary.Add(text3);
							}
						}
						break;
					}
					case "param":
					{
						string item2 = childNode2.Attributes.Item(0).InnerText.Trim();
						intellisenseMethod.ParamName.Add(item2);
						intellisenseMethod.ParamSummary.Add(childNode2.InnerText.Trim());
						break;
					}
					case "returns":
						intellisenseMethod.Return = childNode2.InnerText.Trim();
						break;
					case "example":
						foreach (XmlNode item9 in childNode2)
						{
							string name = item9.Name;
							if (!(name == "code"))
							{
								if (name == "text")
								{
									intellisenseMethod.Example = item9.InnerText.Trim();
								}
								continue;
							}
							string[] array = item9.InnerText.Trim().Split(new string[9] { "\n", "\r", "\r\n", "\n\r", "\v", "\t", "\0", "\b", "    " }, StringSplitOptions.RemoveEmptyEntries);
							foreach (string item in array)
							{
								intellisenseMethod.Code.Add(item);
							}
						}
						break;
					}
				}
				intellisenseObject.Methods.Add(intellisenseMethod);
			}
			else if (text[0] == 'E')
			{
				IntellisenseEvents intellisenseEvents = new IntellisenseEvents();
				intellisenseEvents.Name = text.Replace("E:", "");
				intellisenseEvents.Type = IntellisenseType.Event;
				foreach (XmlNode childNode3 in item8.ChildNodes)
				{
					switch (childNode3.Name)
					{
					case "summary":
					{
						string[] array = childNode3.InnerText.Trim().Split(new string[9] { "\n", "\r", "\r\n", "\n\r", "\v", "\t", "\0", "\b", "    " }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string text4 in array)
						{
							if (text4 != "")
							{
								intellisenseEvents.Summary.Add(text4);
							}
						}
						break;
					}
					case "param":
					{
						string item4 = childNode3.Attributes.Item(0).InnerText.Trim();
						intellisenseEvents.ParamName.Add(item4);
						intellisenseEvents.ParamSummary.Add(childNode3.InnerText.Trim());
						break;
					}
					case "returns":
						intellisenseEvents.Return = childNode3.InnerText.Trim();
						break;
					case "example":
						foreach (XmlNode item10 in childNode3)
						{
							string name = item10.Name;
							if (!(name == "code"))
							{
								if (name == "text")
								{
									intellisenseEvents.Example = item10.InnerText.Trim();
								}
								continue;
							}
							string[] array = item10.InnerText.Trim().Split(new string[9] { "\n", "\r", "\r\n", "\n\r", "\v", "\t", "\0", "\b", "    " }, StringSplitOptions.RemoveEmptyEntries);
							foreach (string item3 in array)
							{
								intellisenseEvents.Code.Add(item3);
							}
						}
						break;
					}
				}
				intellisenseObject.Event.Add(intellisenseEvents);
			}
			else if (text[0] == 'P')
			{
				IntellisenseProperty intellisenseProperty = new IntellisenseProperty();
				intellisenseProperty.Name = text.Replace("P:", "");
				intellisenseProperty.Type = IntellisenseType.Property;
				foreach (XmlNode childNode4 in item8.ChildNodes)
				{
					switch (childNode4.Name)
					{
					case "summary":
					{
						string[] array = childNode4.InnerText.Trim().Split(new string[9] { "\n", "\r", "\r\n", "\n\r", "\v", "\t", "\0", "\b", "    " }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string text5 in array)
						{
							if (text5 != "")
							{
								intellisenseProperty.Summary.Add(text5);
							}
						}
						break;
					}
					case "param":
					{
						string item6 = childNode4.Attributes.Item(0).InnerText.Trim();
						intellisenseProperty.ParamName.Add(item6);
						intellisenseProperty.ParamSummary.Add(childNode4.InnerText.Trim());
						break;
					}
					case "returns":
						intellisenseProperty.Return = childNode4.InnerText.Trim();
						break;
					case "example":
						foreach (XmlNode item11 in childNode4)
						{
							string name = item11.Name;
							if (!(name == "code"))
							{
								if (name == "text")
								{
									intellisenseProperty.Example = item11.InnerText.Trim();
								}
								continue;
							}
							string[] array = item11.InnerText.Trim().Split(new string[9] { "\n", "\r", "\r\n", "\n\r", "\v", "\t", "\0", "\b", "    " }, StringSplitOptions.RemoveEmptyEntries);
							foreach (string item5 in array)
							{
								intellisenseProperty.Code.Add(item5);
							}
						}
						break;
					}
				}
				intellisenseObject.Property.Add(intellisenseProperty);
			}
			else
			{
				if (text[0] != 'K')
				{
					continue;
				}
				IntellisenseKeywords intellisenseKeywords = new IntellisenseKeywords();
				intellisenseKeywords.Name = text.Replace("K:", "");
				intellisenseKeywords.Type = IntellisenseType.Keyword;
				foreach (XmlNode childNode5 in item8.ChildNodes)
				{
					switch (childNode5.Name)
					{
					case "summary":
					{
						string[] array = childNode5.InnerText.Trim().Split(new string[9] { "\n", "\r", "\r\n", "\n\r", "\v", "\t", "\0", "\b", "    " }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string text7 in array)
						{
							if (text7 != "")
							{
								intellisenseKeywords.Summary.Add(text7);
							}
						}
						break;
					}
					case "param":
					{
						string item7 = childNode5.Attributes.Item(0).InnerText.Trim();
						intellisenseKeywords.ParamName.Add(item7);
						intellisenseKeywords.ParamSummary.Add(childNode5.InnerText.Trim());
						break;
					}
					case "returns":
						intellisenseKeywords.Return = childNode5.InnerText.Trim();
						break;
					case "example":
						foreach (XmlNode item12 in childNode5)
						{
							string name = item12.Name;
							if (!(name == "code"))
							{
								if (name == "text")
								{
									intellisenseKeywords.Example = item12.InnerText.Trim();
								}
								continue;
							}
							string[] array = item12.InnerText.Trim().Split(new string[9] { "\n", "\r", "\r\n", "\n\r", "\v", "\t", "\0", "\b", "    " }, StringSplitOptions.RemoveEmptyEntries);
							foreach (string text6 in array)
							{
								text6.Trim();
								if (text6 != "")
								{
									intellisenseKeywords.Code.Add(text6.Trim());
								}
							}
						}
						break;
					}
				}
				intellisenseObject.Keywords.Add(intellisenseKeywords);
			}
		}
		intellisenseObjects.Add(intellisenseObject);
	}
}
