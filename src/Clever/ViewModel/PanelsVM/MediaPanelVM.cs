using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Clever.CommonData;
using Clever.Model.Utils;
using Clever.View.Panels;
using Clever.ViewModel.BaseVM;

namespace Clever.ViewModel.PanelsVM;

internal class MediaPanelVM : BaseViewModel
{
	private ImageSource folderOpen;

	private ImageSource folderClose;

	private ImageSource soundImage;

	private ImageSource imageImage;

	private object _content;

	public ObservableCollection<TreeViewItem> Images { get; private set; }

	public ObservableCollection<TreeViewItem> Sounds { get; private set; }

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

	private Dictionary<string, List<string>> GetImagesName
	{
		get
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			List<string> list5 = new List<string>();
			List<string> list6 = new List<string>();
			List<string> list7 = new List<string>();
			dictionary.Add("Expressions", list);
			dictionary.Add("Eyes", list2);
			dictionary.Add("Information", list3);
			dictionary.Add("LEGO", list4);
			dictionary.Add("Objects", list5);
			dictionary.Add("Progress", list6);
			dictionary.Add("System", list7);
			list.Add("Big smile");
			list.Add("Heart large");
			list.Add("Heart small");
			list.Add("Mouth 1 open");
			list.Add("Mouth 1 shut");
			list.Add("Mouth 2 open");
			list.Add("Mouth 2 shut");
			list.Add("Sad");
			list.Add("Sick");
			list.Add("Smile");
			list.Add("Swearing");
			list.Add("Talking");
			list.Add("Wink");
			list.Add("ZZZ");
			list2.Add("Angry");
			list2.Add("Awake");
			list2.Add("Black eye");
			list2.Add("Bottom left");
			list2.Add("Bottom right");
			list2.Add("Crazy 1");
			list2.Add("Crazy 2");
			list2.Add("Disappointed");
			list2.Add("Dizzy");
			list2.Add("Down");
			list2.Add("Evil");
			list2.Add("Hurt");
			list2.Add("Knocked out");
			list2.Add("Love");
			list2.Add("Middle left");
			list2.Add("Middle right");
			list2.Add("Neutral");
			list2.Add("Nuclear");
			list2.Add("Pinch left");
			list2.Add("Pinch middle");
			list2.Add("Pinch right");
			list2.Add("Sleeping");
			list2.Add("Tear");
			list2.Add("Tired left");
			list2.Add("Tired middle");
			list2.Add("Tired right");
			list2.Add("Toxic");
			list2.Add("Up");
			list2.Add("Winking");
			list3.Add("Accept");
			list3.Add("Backward");
			list3.Add("Decline");
			list3.Add("Forward");
			list3.Add("Left");
			list3.Add("No go");
			list3.Add("Question mark");
			list3.Add("Right");
			list3.Add("Stop 1");
			list3.Add("Stop 2");
			list3.Add("Thumbs down");
			list3.Add("Thumbs up");
			list3.Add("Warning");
			list4.Add("Color sensor");
			list4.Add("EV3 icon");
			list4.Add("EV3");
			list4.Add("Gyro sensor");
			list4.Add("IR beacon");
			list4.Add("IR sensor");
			list4.Add("Large motor");
			list4.Add("LEGO");
			list4.Add("Medium motor");
			list4.Add("MINDSTORMS");
			list4.Add("Sound sensor");
			list4.Add("Temp sensor");
			list4.Add("Touch sensor");
			list4.Add("US sensor");
			list5.Add("Bomb");
			list5.Add("Boom");
			list5.Add("Fire");
			list5.Add("Flowers");
			list5.Add("Forest");
			list5.Add("Light off");
			list5.Add("Light on");
			list5.Add("Lightning");
			list5.Add("Night");
			list5.Add("Pirate");
			list5.Add("Snow");
			list5.Add("Target");
			list6.Add("Bar 0");
			list6.Add("Bar 1");
			list6.Add("Bar 2");
			list6.Add("Bar 3");
			list6.Add("Bar 4");
			list6.Add("Dial 0");
			list6.Add("Dial 1");
			list6.Add("Dial 2");
			list6.Add("Dial 3");
			list6.Add("Dial 4");
			list6.Add("Dots 0");
			list6.Add("Dots 1");
			list6.Add("Dots 2");
			list6.Add("Dots 3");
			list6.Add("Hourglass 0");
			list6.Add("Hourglass 1");
			list6.Add("Hourglass 2");
			list6.Add("Timer 0");
			list6.Add("Timer 1");
			list6.Add("Timer 2");
			list6.Add("Timer 3");
			list6.Add("Timer 4");
			list6.Add("Water level 0");
			list6.Add("Water level 1");
			list6.Add("Water level 2");
			list6.Add("Water level 3");
			list7.Add("Accept 1");
			list7.Add("Accept 2");
			list7.Add("Alert");
			list7.Add("Box");
			list7.Add("Busy 0");
			list7.Add("Busy 1");
			list7.Add("Decline 1");
			list7.Add("Decline 2");
			list7.Add("Dot empty");
			list7.Add("Dot full");
			list7.Add("EV3 small");
			list7.Add("Play");
			list7.Add("Slider 0");
			list7.Add("Slider 1");
			list7.Add("Slider 2");
			list7.Add("Slider 3");
			list7.Add("Slider 4");
			list7.Add("Slider 5");
			list7.Add("Slider 6");
			list7.Add("Slider 7");
			list7.Add("Slider 8");
			return dictionary;
		}
	}

	private Dictionary<string, List<string>> GetSoundsName
	{
		get
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			List<string> list5 = new List<string>();
			List<string> list6 = new List<string>();
			List<string> list7 = new List<string>();
			List<string> list8 = new List<string>();
			List<string> list9 = new List<string>();
			dictionary.Add("Animals", list);
			dictionary.Add("Colors", list2);
			dictionary.Add("Communication", list3);
			dictionary.Add("Expressions", list4);
			dictionary.Add("Information", list5);
			dictionary.Add("Mechanical", list6);
			dictionary.Add("Movements", list7);
			dictionary.Add("Numbers", list8);
			dictionary.Add("System", list9);
			list.Add("Cat purr");
			list.Add("Dog bark 1");
			list.Add("Dog bark 2");
			list.Add("Dog growl");
			list.Add("Dog sniff");
			list.Add("Dog whine");
			list.Add("Elephant call");
			list.Add("Insect buzz 1");
			list.Add("Insect buzz 2");
			list.Add("Insect chirp");
			list.Add("Snake hiss");
			list.Add("Snake rattle");
			list.Add("T-rex roar");
			list2.Add("Black");
			list2.Add("Blue");
			list2.Add("Brown");
			list2.Add("Green");
			list2.Add("Red");
			list2.Add("White");
			list2.Add("Yellow");
			list3.Add("Bravo");
			list3.Add("EV3");
			list3.Add("Fantastic");
			list3.Add("Game over");
			list3.Add("Go");
			list3.Add("Good job");
			list3.Add("Good");
			list3.Add("Goodbye");
			list3.Add("Hello");
			list3.Add("Hi");
			list3.Add("LEGO");
			list3.Add("MINDSTORMS");
			list3.Add("Morning");
			list3.Add("No");
			list3.Add("OKay");
			list3.Add("OKey-dokey");
			list3.Add("Sorry");
			list3.Add("Thank you");
			list3.Add("Yes");
			list4.Add("Boing");
			list4.Add("Boo");
			list4.Add("Cheering");
			list4.Add("Crying");
			list4.Add("Fanfare");
			list4.Add("Kung fu");
			list4.Add("Laughing 1");
			list4.Add("Laughing 2");
			list4.Add("Magic wand");
			list4.Add("Ouch");
			list4.Add("Shouting");
			list4.Add("Smack");
			list4.Add("Sneezing");
			list4.Add("Snoring");
			list4.Add("Uh-oh");
			list5.Add("Activate");
			list5.Add("Analyze");
			list5.Add("Backwards");
			list5.Add("Color");
			list5.Add("Detected");
			list5.Add("Down");
			list5.Add("Error alarm");
			list5.Add("Error");
			list5.Add("Flashing");
			list5.Add("Forward");
			list5.Add("Left");
			list5.Add("Object");
			list5.Add("Right");
			list5.Add("Searching");
			list5.Add("Start");
			list5.Add("Stop");
			list5.Add("Touch");
			list5.Add("Turn");
			list5.Add("Up");
			list6.Add("Air release");
			list6.Add("Airbrake");
			list6.Add("Backing alert");
			list6.Add("Blip 1");
			list6.Add("Blip 2");
			list6.Add("Blip 3");
			list6.Add("Blip 4");
			list6.Add("Horn 1");
			list6.Add("Horn 2");
			list6.Add("Laser");
			list6.Add("Motor idle");
			list6.Add("Motor start");
			list6.Add("Motor stop");
			list6.Add("Ratchet");
			list6.Add("Sonar");
			list6.Add("Tick tack");
			list6.Add("Walk");
			list7.Add("Arm 1");
			list7.Add("Arm 2");
			list7.Add("Arm 3");
			list7.Add("Arm 4");
			list7.Add("Drop load");
			list7.Add("Lift load");
			list7.Add("Servo 1");
			list7.Add("Servo 2");
			list7.Add("Servo 3");
			list7.Add("Servo 4");
			list7.Add("Slide load");
			list7.Add("Snap");
			list7.Add("Speed down");
			list7.Add("Speed idle");
			list7.Add("Speed up");
			list7.Add("Speeding");
			list8.Add("Zero");
			list8.Add("One");
			list8.Add("Two");
			list8.Add("Three");
			list8.Add("Four");
			list8.Add("Five");
			list8.Add("Six");
			list8.Add("Seven");
			list8.Add("Eight");
			list8.Add("Nine");
			list8.Add("Ten");
			list9.Add("Click");
			list9.Add("Confirm");
			list9.Add("Connect");
			list9.Add("Download");
			list9.Add("General alert");
			list9.Add("Overpower");
			list9.Add("Power down");
			list9.Add("Ready");
			list9.Add("Start up");
			return dictionary;
		}
	}

	internal MediaPanelVM()
	{
		SetSetting();
	}

	private void SetSetting()
	{
		Images = new ObservableCollection<TreeViewItem>();
		Sounds = new ObservableCollection<TreeViewItem>();
		folderOpen = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/folder_open.png"));
		folderClose = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/folder_close.png"));
		soundImage = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/sound.png"));
		imageImage = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/image.png"));
		AddDictionary();
	}

	private TreeViewItem GetFolderItem(string text)
	{
		MediaPanelItemHeader mediaPanelItemHeader = new MediaPanelItemHeader();
		mediaPanelItemHeader.Text = text;
		mediaPanelItemHeader.Image = folderClose;
		return new TreeViewItem
		{
			Style = (Style)Application.Current.Resources["TreeViewItemMediaTwo"],
			Header = mediaPanelItemHeader
		};
	}

	private TreeViewItem GetFileItem(string text, bool image)
	{
		MediaPanelItemHeader mediaPanelItemHeader = new MediaPanelItemHeader();
		mediaPanelItemHeader.Text = text;
		TreeViewItem treeViewItem = new TreeViewItem();
		treeViewItem.Style = (Style)Application.Current.Resources["TreeViewItemMediaThree"];
		treeViewItem.IsVisibleChanged += Item_IsVisibleChanged;
		if (image)
		{
			treeViewItem.MouseDoubleClick += Image_MouseDoubleClick;
			mediaPanelItemHeader.Image = imageImage;
		}
		else
		{
			treeViewItem.MouseDoubleClick += Sound_MouseDoubleClick;
			mediaPanelItemHeader.Image = soundImage;
		}
		treeViewItem.Header = mediaPanelItemHeader;
		return treeViewItem;
	}

	private void Image_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		MediaPanelItemHeader mediaPanelItemHeader = (sender as TreeViewItem).Header as MediaPanelItemHeader;
		Image image = new Image();
		image.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/Media/png/" + mediaPanelItemHeader.Text + ".png"));
		image.ClipToBounds = false;
		image.Stretch = Stretch.None;
		image.VerticalAlignment = VerticalAlignment.Center;
		image.HorizontalAlignment = HorizontalAlignment.Center;
		Border border = new Border();
		border.BorderThickness = new Thickness(1.0, 1.0, 1.0, 1.0);
		border.BorderBrush = ThemeManager.IsDark ? ThemeManager.Brush("th_border") : new SolidColorBrush(Color.FromRgb(0, 0, 0));
		border.Width = 178.0;
		border.Height = 128.0;
		border.VerticalAlignment = VerticalAlignment.Center;
		border.HorizontalAlignment = HorizontalAlignment.Center;
		border.Child = image;
		Content = border;
	}

	private void Sound_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		MediaPanelItemHeader mediaPanelItemHeader = (sender as TreeViewItem).Header as MediaPanelItemHeader;
		Content = null;
		new WaveSoundPayer().Play(mediaPanelItemHeader.Text);
	}

	private void Item_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		foreach (TreeViewItem image in Images)
		{
			MediaPanelItemHeader mediaPanelItemHeader = image.Header as MediaPanelItemHeader;
			if (image.IsExpanded)
			{
				mediaPanelItemHeader.Image = folderOpen;
			}
			else
			{
				mediaPanelItemHeader.Image = folderClose;
			}
		}
		foreach (TreeViewItem sound in Sounds)
		{
			MediaPanelItemHeader mediaPanelItemHeader2 = sound.Header as MediaPanelItemHeader;
			if (sound.IsExpanded)
			{
				mediaPanelItemHeader2.Image = folderOpen;
			}
			else
			{
				mediaPanelItemHeader2.Image = folderClose;
			}
		}
	}

	private void AddDictionary()
	{
		foreach (KeyValuePair<string, List<string>> item in GetImagesName)
		{
			string key = item.Key;
			List<string> value = item.Value;
			TreeViewItem folderItem = GetFolderItem(key);
			foreach (string item2 in value)
			{
				folderItem.Items.Add(GetFileItem(item2, image: true));
			}
			Images.Add(folderItem);
		}
		foreach (KeyValuePair<string, List<string>> item3 in GetSoundsName)
		{
			string key2 = item3.Key;
			List<string> value2 = item3.Value;
			TreeViewItem folderItem2 = GetFolderItem(key2);
			foreach (string item4 in value2)
			{
				folderItem2.Items.Add(GetFileItem(item4, image: false));
			}
			Sounds.Add(folderItem2);
		}
	}
}
