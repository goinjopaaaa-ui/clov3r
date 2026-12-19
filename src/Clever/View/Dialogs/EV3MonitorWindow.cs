using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Clever.AI;
using Clever.Brick.Communication;

namespace Clever.View.Dialogs;

public partial class EV3MonitorWindow : Window
{
	private sealed class PortCard
	{
		public Border Root;

		public Border Badge;

		public TextBlock BadgeText;

		public TextBlock Name;

		public TextBlock Value;

		public TextBlock State;

		public bool Active;
	}

	private readonly EV3MonitorService _service = new EV3MonitorService();

	private readonly PortCard[] _motorCards = new PortCard[4];

	private readonly PortCard[] _sensorCards = new PortCard[4];

	private bool _ready;

	private string _mode = "auto";

	public EV3MonitorWindow()
	{
		InitializeComponent();
		_service.StatusChanged += OnStatusChanged;
		_service.SnapshotUpdated += OnSnapshotUpdated;
		BuildCards();
		ApplyLocalization();
		Loaded += delegate
		{
			_ready = true;
			StartMonitoring();
		};
		Closed += delegate
		{
			_service.StatusChanged -= OnStatusChanged;
			_service.SnapshotUpdated -= OnSnapshotUpdated;
			_service.Dispose();
		};
	}

	private void ApplyLocalization()
	{
		base.Title = AiText.MonitorTitle;
		titleText.Text = AiText.MonitorTitle;
		subtitleText.Text = AiText.MonitorSubtitle;
		modeLabel.Text = AiText.MonitorModeLabel;
		autoRadio.Content = AiText.MonitorModeAuto;
		usbRadio.Content = AiText.MonitorModeUsb;
		btRadio.Content = AiText.MonitorModeBluetooth;
		demoRadio.Content = AiText.MonitorModeDemo;
		demoRadio.ToolTip = AiText.MonitorModeDemoTip;
		refreshButton.Content = AiText.MonitorRefresh;
		disconnectButton.Content = AiText.MonitorDisconnect;
		batteryTitle.Text = AiText.MonitorBatteryLabel;
		motorsHeader.Text = AiText.MonitorMotorsHeader;
		sensorsHeader.Text = AiText.MonitorSensorsHeader;
		footerHintText.Text = AiText.MonitorFooterHint;
		autoRadio.IsChecked = true;
		disconnectButton.IsEnabled = false;
		statusDot.SetResourceReference(Shape.FillProperty, "ai_sub");
		statusText.Text = AiText.MonitorStatusIdle;
		ClearView();
	}

	private void BuildCards()
	{
		for (int i = 0; i < 4; i++)
		{
			_motorCards[i] = BuildCard("ABCD"[i].ToString());
			_motorCards[i].Root.Margin = new Thickness((i == 0) ? 0 : 4, 0, (i == 3) ? 0 : 4, 0);
			motorsGrid.Children.Add(_motorCards[i].Root);
			_sensorCards[i] = BuildCard((i + 1).ToString());
			_sensorCards[i].Root.Margin = new Thickness((i == 0) ? 0 : 4, 0, (i == 3) ? 0 : 4, 0);
			sensorsGrid.Children.Add(_sensorCards[i].Root);
			SetCard(_motorCards[i], false, AiText.MonitorNoDevice, "—", AiText.MonitorPortFree);
			SetCard(_sensorCards[i], false, AiText.MonitorNoDevice, "—", AiText.MonitorPortFree);
		}
	}

	private static PortCard BuildCard(string label)
	{
		PortCard card = new PortCard();
		Border root = new Border
		{
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(7),
			Padding = new Thickness(10),
			MinHeight = 90
		};
		root.SetResourceReference(Border.BackgroundProperty, "th_surface");
		root.SetResourceReference(Border.BorderBrushProperty, "th_border");
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		Border badge = new Border
		{
			Width = 32.0,
			Height = 32.0,
			CornerRadius = new CornerRadius(16.0),
			VerticalAlignment = VerticalAlignment.Top
		};
		TextBlock badgeText = new TextBlock
		{
			Text = label,
			FontFamily = new FontFamily("Segoe UI"),
			FontSize = 14.0,
			FontWeight = FontWeights.Bold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		System.Windows.Automation.AutomationProperties.SetAutomationId(badgeText, "portBadge_" + label);
		badge.Child = badgeText;
		Grid.SetColumn(badge, 0);
		grid.Children.Add(badge);
		StackPanel info = new StackPanel
		{
			Margin = new Thickness(10.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock name = new TextBlock
		{
			FontFamily = new FontFamily("Segoe UI"),
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		name.SetResourceReference(TextBlock.ForegroundProperty, "th_text");
		TextBlock value = new TextBlock
		{
			FontFamily = new FontFamily("Segoe UI"),
			FontSize = 20.0,
			FontWeight = FontWeights.Bold,
			Margin = new Thickness(0.0, 2.0, 0.0, 1.0)
		};
		value.SetResourceReference(TextBlock.ForegroundProperty, "th_text");
		TextBlock state = new TextBlock
		{
			FontFamily = new FontFamily("Segoe UI"),
			FontSize = 11.5,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		state.SetResourceReference(TextBlock.ForegroundProperty, "ai_sub");
		System.Windows.Automation.AutomationProperties.SetAutomationId(name, "portName_" + label);
		System.Windows.Automation.AutomationProperties.SetAutomationId(value, "portValue_" + label);
		System.Windows.Automation.AutomationProperties.SetAutomationId(state, "portState_" + label);
		info.Children.Add(name);
		info.Children.Add(value);
		info.Children.Add(state);
		Grid.SetColumn(info, 1);
		grid.Children.Add(info);
		root.Child = grid;
		card.Root = root;
		card.Badge = badge;
		card.BadgeText = badgeText;
		card.Name = name;
		card.Value = value;
		card.State = state;
		return card;
	}

	private static void SetCard(PortCard card, bool active, string name, string value, string state)
	{
		if (card.Active != active)
		{
			card.Active = active;
			if (active)
			{
				card.Badge.SetResourceReference(Border.BackgroundProperty, "ai_accent");
				card.BadgeText.SetResourceReference(TextBlock.ForegroundProperty, "ai_accent_fg");
			}
			else
			{
				card.Badge.SetResourceReference(Border.BackgroundProperty, "ai_field_bg");
				card.BadgeText.SetResourceReference(TextBlock.ForegroundProperty, "ai_sub");
			}
		}
		card.Name.Text = name;
		card.Value.Text = value;
		card.State.Text = state;
	}

	private void SetStatusDot(string resourceKey)
	{
		statusDot.SetResourceReference(Shape.FillProperty, resourceKey);
	}

	private void ClearView()
	{
		deviceNameText.Text = "—";
		transportText.Text = "";
		osText.Text = "";
		osText.Visibility = Visibility.Collapsed;
		batteryPercentText.Text = "—";
		batteryDetailText.Text = "";
		batteryFill.Width = 0.0;
		updatedText.Text = "";
		for (int i = 0; i < 4; i++)
		{
			SetCard(_motorCards[i], false, AiText.MonitorNoDevice, "—", AiText.MonitorPortFree);
			SetCard(_sensorCards[i], false, AiText.MonitorNoDevice, "—", AiText.MonitorPortFree);
		}
	}

	private string SelectedMode()
	{
		if (usbRadio.IsChecked == true)
		{
			return "usb";
		}
		if (btRadio.IsChecked == true)
		{
			return "bluetooth";
		}
		if (demoRadio.IsChecked == true)
		{
			return "demo";
		}
		return "auto";
	}

	private void ModeRadio_Checked(object sender, RoutedEventArgs e)
	{
		if (!_ready)
		{
			return;
		}
		string mode = SelectedMode();
		if (mode == _mode)
		{
			return;
		}
		_mode = mode;
		StartMonitoring();
	}

	private void StartMonitoring()
	{
		_mode = SelectedMode();
		ClearView();
		SetStatusDot("ai_accent");
		statusText.Text = AiText.MonitorStatusSearching;
		disconnectButton.IsEnabled = true;
		_service.Connect(_mode);
	}

	private void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		if (_ready)
		{
			StartMonitoring();
		}
	}

	private void DisconnectButton_Click(object sender, RoutedEventArgs e)
	{
		_service.Disconnect();
		ClearView();
		SetStatusDot("ai_sub");
		statusText.Text = AiText.MonitorStatusDisconnected;
		disconnectButton.IsEnabled = false;
	}

	private void OnStatusChanged(EV3MonitorState state, string detail)
	{
		if (!base.Dispatcher.CheckAccess())
		{
			base.Dispatcher.BeginInvoke(new Action<EV3MonitorState, string>(OnStatusChanged), state, detail);
			return;
		}
		switch (state)
		{
		case EV3MonitorState.Searching:
			SetStatusDot("ai_accent");
			statusText.Text = AiText.MonitorStatusSearching;
			disconnectButton.IsEnabled = true;
			break;
		case EV3MonitorState.Demo:
			SetStatusDot("ai_accent");
			statusText.Text = AiText.MonitorStatusDemo;
			disconnectButton.IsEnabled = true;
			break;
		case EV3MonitorState.Connected:
		{
			string info = detail ?? "";
			string deviceName = "";
			int sep = info.IndexOf('|');
			if (sep >= 0)
			{
				deviceName = info.Substring(sep + 1);
				info = info.Substring(0, sep);
			}
			SetStatusDot("ai_saved");
			statusText.Text = AiText.MonitorStatusConnected(AiText.MonitorTransport(info), deviceName);
			disconnectButton.IsEnabled = true;
			break;
		}
		case EV3MonitorState.NotFound:
			SetStatusDot("th_close");
			statusText.Text = AiText.MonitorStatusNotFound(detail ?? "");
			ClearView();
			disconnectButton.IsEnabled = false;
			break;
		case EV3MonitorState.Error:
			SetStatusDot("th_close");
			statusText.Text = AiText.MonitorStatusError(detail ?? "");
			disconnectButton.IsEnabled = false;
			break;
		default:
			SetStatusDot("ai_sub");
			statusText.Text = AiText.MonitorStatusIdle;
			disconnectButton.IsEnabled = false;
			break;
		}
	}

	private void OnSnapshotUpdated(EV3MonitorSnapshot snapshot)
	{
		if (snapshot == null)
		{
			return;
		}
		if (!base.Dispatcher.CheckAccess())
		{
			base.Dispatcher.BeginInvoke(new Action<EV3MonitorSnapshot>(OnSnapshotUpdated), snapshot);
			return;
		}
		deviceNameText.Text = string.IsNullOrWhiteSpace(snapshot.DeviceName) ? "EV3" : snapshot.DeviceName;
		transportText.Text = AiText.MonitorTransport(snapshot.Transport);
		osText.Text = string.IsNullOrWhiteSpace(snapshot.OsVersion) ? "" : AiText.MonitorFirmware(snapshot.OsVersion);
		osText.Visibility = string.IsNullOrWhiteSpace(snapshot.OsVersion) ? Visibility.Collapsed : Visibility.Visible;
		int percent = Math.Max(0, Math.Min(100, snapshot.BatteryPercent));
		batteryPercentText.Text = percent.ToString(CultureInfo.InvariantCulture) + "%";
		batteryDetailText.Text = AiText.MonitorVoltage(snapshot.Voltage) + " · " + AiText.MonitorCurrent(snapshot.Current);
		batteryFill.Width = percent * 2.28;
		updatedText.Text = AiText.MonitorUpdated(snapshot.UpdatedAt.ToString("HH:mm:ss"));
		for (int i = 0; i < 4; i++)
		{
			EV3PortState motor = (snapshot.Ports != null && snapshot.Ports.Length > 4 + i) ? snapshot.Ports[4 + i] : null;
			UpdatePortCard(_motorCards[i], motor);
			EV3PortState sensor = (snapshot.Ports != null && snapshot.Ports.Length > i) ? snapshot.Ports[i] : null;
			UpdatePortCard(_sensorCards[i], sensor);
		}
	}

	private static void UpdatePortCard(PortCard card, EV3PortState port)
	{
		if (port == null || port.Kind == "none")
		{
			SetCard(card, false, AiText.MonitorNoDevice, "—", AiText.MonitorPortFree);
			return;
		}
		bool isMotor = port.Kind == "motor";
		string name = string.IsNullOrWhiteSpace(port.Name) ? (isMotor ? AiText.MonitorMotorFallback : AiText.MonitorSensorFallback) : port.Name;
		string state = isMotor ? (port.Busy ? AiText.MonitorMotorRunning : AiText.MonitorMotorStopped) : AiText.MonitorSensorReady;
		string value = string.IsNullOrEmpty(port.Value) ? "—" : port.Value;
		SetCard(card, true, name, value, state);
	}
}
