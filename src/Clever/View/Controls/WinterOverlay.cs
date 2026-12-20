using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Clever.CommonData;

namespace Clever.View.Controls;

/// <summary>
/// v1.2.0 New Year decoration: falling snow and a glowing garland over the main window.
/// The overlay never takes mouse input (IsHitTestVisible=false), so the IDE stays fully usable.
/// Both effects and the snow density are configured in the settings popup (Setting.ini lines 77-79).
/// </summary>
public sealed class WinterOverlay : Grid
{
	private sealed class Flake
	{
		public Ellipse Shape;

		public double X;

		public double Y;

		public double Size;

		public double Speed;

		public double Drift;

		public double Phase;

		public double Wobble;

		public double Opacity;
	}

	private sealed class Bulb
	{
		public Ellipse Core;

		public Ellipse Glow;

		public Ellipse Shine;

		public double Phase;
	}

	private static readonly Color[] BulbColors = new Color[]
	{
		Color.FromRgb(255, 77, 77),
		Color.FromRgb(255, 212, 71),
		Color.FromRgb(92, 224, 122),
		Color.FromRgb(87, 184, 255),
		Color.FromRgb(199, 139, 255)
	};

	private const double GarlandSpan = 74.0;

	// The garland is a thin scalloped strip along the very top edge of the window so that it never hides the
	// ribbon tab labels and toolbar icons underneath.
	private const double GarlandSag = 7.0;

	private const double GarlandBaseY = 0.5;

	private const double BulbStep = 24.0;

	private readonly Canvas _garlandCanvas = new Canvas
	{
		IsHitTestVisible = false
	};

	private readonly Canvas _snowCanvas = new Canvas
	{
		IsHitTestVisible = false
	};

	private readonly List<Flake> _flakes = new List<Flake>();

	private readonly List<Bulb> _bulbs = new List<Bulb>();

	private readonly Random _rng = new Random(20261220);

	private readonly Stopwatch _clock = new Stopwatch();

	private DispatcherTimer _timer;

	private double _w;

	private double _h;

	private double _time;

	private double _lastTick;

	private bool _snowOn;

	private bool _garlandOn;

	private int _density = 2;

	private double _builtSnowWidth = -1.0;

	private double _builtSnowHeight = -1.0;

	private int _builtSnowCount = -1;

	private double _builtGarlandWidth = -1.0;

	public WinterOverlay()
	{
		base.IsHitTestVisible = false;
		base.ClipToBounds = true;
		base.SnapsToDevicePixels = false;
		AutomationProperties.SetAutomationId(this, "winterOverlay");
		AutomationProperties.SetName(this, "Winter effects");
		base.Children.Add(_garlandCanvas);
		base.Children.Add(_snowCanvas);
		_timer = new DispatcherTimer(DispatcherPriority.Render)
		{
			Interval = TimeSpan.FromMilliseconds(33)
		};
		_timer.Tick += OnTick;
		base.SizeChanged += OnSizeChanged;
		ThemeManager.ThemeChanged += OnThemeChanged;
		base.Loaded += delegate
		{
			UpdateSize();
			Apply();
		};
		base.Unloaded += delegate
		{
			_timer.Stop();
		};
	}

	/// <summary>Reads the winter effect settings from Setting.ini and rebuilds the overlay.</summary>
	public void ApplyFromConfig()
	{
		Configurations conf = Configurations.Get;
		_snowOn = conf == null || conf.Snow;
		_garlandOn = conf == null || conf.Garland;
		_density = (conf != null) ? Math.Max(1, Math.Min(3, conf.SnowDensity)) : 2;
		Apply();
	}

	public bool SnowEnabled => _snowOn;

	public bool GarlandEnabled => _garlandOn;

	private void Apply()
	{
		if (!_snowOn && !_garlandOn)
		{
			base.Visibility = Visibility.Collapsed;
			_timer.Stop();
			return;
		}
		base.Visibility = Visibility.Visible;
		if (!_clock.IsRunning)
		{
			_clock.Start();
		}
		_lastTick = _time;
		if (!_timer.IsEnabled)
		{
			_timer.Start();
		}
		UpdateSize();
		if (_w < 2.0 || _h < 2.0)
		{
			return;
		}
		_snowCanvas.Visibility = _snowOn ? Visibility.Visible : Visibility.Collapsed;
		_garlandCanvas.Visibility = _garlandOn ? Visibility.Visible : Visibility.Collapsed;
		if (_garlandOn)
		{
			BuildGarland();
		}
		else
		{
			_garlandCanvas.Children.Clear();
			_bulbs.Clear();
			_builtGarlandWidth = -1.0;
		}
		if (_snowOn)
		{
			BuildSnow();
		}
		else
		{
			_snowCanvas.Children.Clear();
			_flakes.Clear();
			_builtSnowWidth = -1.0;
			_builtSnowCount = -1;
		}
		UpdateSnowPalette();
	}

	private void UpdateSize()
	{
		double w = base.ActualWidth;
		double h = base.ActualHeight;
		if (w < 2.0 && base.Parent is FrameworkElement parent)
		{
			w = parent.ActualWidth;
			h = parent.ActualHeight;
		}
		_w = Math.Max(0.0, w);
		_h = Math.Max(0.0, h);
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateSize();
		if (base.Visibility != Visibility.Visible || _w < 2.0)
		{
			return;
		}
		if (_garlandOn && (_bulbs.Count == 0 || Math.Abs(_builtGarlandWidth - _w) > 1.0))
		{
			BuildGarland();
		}
		if (_snowOn && (Math.Abs(_builtSnowWidth - _w) > 1.0 || Math.Abs(_builtSnowHeight - _h) > 1.0))
		{
			BuildSnow();
		}
		if (!_timer.IsEnabled)
		{
			if (!_clock.IsRunning)
			{
				_clock.Start();
			}
			_lastTick = _clock.Elapsed.TotalSeconds;
			_timer.Start();
		}
	}

	private void OnThemeChanged()
	{
		UpdateSnowPalette();
	}

	private void OnTick(object sender, EventArgs e)
	{
		double now = _clock.Elapsed.TotalSeconds;
		double dt = now - _lastTick;
		_lastTick = now;
		if (dt <= 0.0)
		{
			return;
		}
		if (dt > 0.1)
		{
			dt = 0.1;
		}
		_time += dt;
		if (_snowOn && _flakes.Count > 0)
		{
			TickSnow(dt);
		}
		if (_garlandOn && _bulbs.Count > 0)
		{
			TickGarland();
		}
	}

	private void TickSnow(double dt)
	{
		double w = _w;
		double h = _h;
		for (int i = 0; i < _flakes.Count; i++)
		{
			Flake f = _flakes[i];
			f.Y += f.Speed * dt;
			f.X += (f.Drift + Math.Sin(_time * f.Wobble + f.Phase) * 26.0) * dt;
			if (f.Y > h + 8.0)
			{
				f.Y = -8.0 - _rng.NextDouble() * 24.0;
				f.X = _rng.NextDouble() * Math.Max(1.0, w);
			}
			if (f.X < -10.0)
			{
				f.X = w + 8.0;
			}
			else if (f.X > w + 10.0)
			{
				f.X = -8.0;
			}
			Canvas.SetLeft(f.Shape, f.X);
			Canvas.SetTop(f.Shape, f.Y);
		}
	}

	private void TickGarland()
	{
		for (int i = 0; i < _bulbs.Count; i++)
		{
			Bulb b = _bulbs[i];
			double wave = 0.5 + 0.5 * Math.Sin(_time * 3.1 + b.Phase);
			double a = 0.42 + 0.58 * wave * wave;
			b.Core.Opacity = a;
			b.Glow.Opacity = 0.10 + 0.34 * a;
			b.Shine.Opacity = 0.55 + 0.45 * a;
		}
	}

	private void BuildSnow()
	{
		int count = (_density <= 1) ? 34 : ((_density == 2) ? 70 : 120);
		if (_builtSnowCount == count && Math.Abs(_builtSnowWidth - _w) <= 1.0 && Math.Abs(_builtSnowHeight - _h) <= 1.0 && Math.Abs(_builtSnowHeight - _h) <= 1.0)
		{
			return;
		}
		// Changing only the density: keep the snowflakes that are already falling.
		if (_flakes.Count > 0 && _builtSnowCount != count && Math.Abs(_builtSnowWidth - _w) <= 1.0 && Math.Abs(_builtSnowHeight - _h) <= 1.0)
		{
			if (_flakes.Count > count)
			{
				for (int j = _flakes.Count - 1; j >= count; j--)
				{
					_snowCanvas.Children.Remove(_flakes[j].Shape);
					_flakes.RemoveAt(j);
				}
			}
			else
			{
				for (int k = _flakes.Count; k < count; k++)
				{
					AddFlake();
				}
			}
			_builtSnowCount = count;
			UpdateSnowPalette();
			return;
		}
		_snowCanvas.Children.Clear();
		_flakes.Clear();
		for (int i = 0; i < count; i++)
		{
			AddFlake();
		}
		_builtSnowWidth = _w;
		_builtSnowHeight = _h;
		_builtSnowCount = count;
		UpdateSnowPalette();
	}

	private void AddFlake()
	{
		double size = 2.2 + _rng.NextDouble() * 4.2;
		Flake f = new Flake
		{
			Size = size,
			X = _rng.NextDouble() * Math.Max(1.0, _w),
			Y = _rng.NextDouble() * Math.Max(1.0, _h),
			Speed = 26.0 + size * 7.0 + _rng.NextDouble() * 34.0,
			Drift = -16.0 + _rng.NextDouble() * 32.0,
			Phase = _rng.NextDouble() * Math.PI * 2.0,
			Wobble = 0.6 + _rng.NextDouble() * 1.4,
			Opacity = 0.45 + _rng.NextDouble() * 0.45
		};
		Ellipse shape = new Ellipse
		{
			Width = size,
			Height = size,
			IsHitTestVisible = false,
			Opacity = f.Opacity
		};
		f.Shape = shape;
		Canvas.SetLeft(shape, f.X);
		Canvas.SetTop(shape, f.Y);
		_snowCanvas.Children.Add(shape);
		_flakes.Add(f);
	}

	private void UpdateSnowPalette()
	{
		Color color = ThemeManager.IsDark ? Colors.White : Color.FromRgb(255, 255, 255);
		Color stroke = ThemeManager.IsDark ? Color.FromRgb(190, 220, 255) : Color.FromRgb(120, 170, 225);
		bool light = !ThemeManager.IsDark;
		foreach (Flake f in _flakes)
		{
			SolidColorBrush fill = new SolidColorBrush(light ? Color.FromRgb(140, 185, 235) : color);
			fill.Freeze();
			SolidColorBrush pen = new SolidColorBrush(light ? Color.FromRgb(235, 245, 255) : stroke);
			pen.Freeze();
			f.Shape.Fill = fill;
			f.Shape.Stroke = pen;
			f.Shape.StrokeThickness = light ? 0.8 : 0.5;
		}
	}

	private static double GarlandY(double x)
	{
		double local = x % GarlandSpan;
		if (local < 0.0)
		{
			local += GarlandSpan;
		}
		return GarlandBaseY + GarlandSag * Math.Sin(Math.PI * (local / GarlandSpan));
	}

	private void BuildGarland()
	{
		if (_bulbs.Count > 0 && Math.Abs(_builtGarlandWidth - _w) <= 1.0)
		{
			return;
		}
		_garlandCanvas.Children.Clear();
		_bulbs.Clear();
		double w = _w;
		if (w < 10.0)
		{
			return;
		}
		// The wire: a soft scalloped line across the top edge of the window.
		PointCollection points = new PointCollection();
		for (double x = 0.0; x <= w + 4.0; x += 6.0)
		{
			points.Add(new Point(x, GarlandY(x)));
		}
		SolidColorBrush wireBrush = new SolidColorBrush(Color.FromArgb(150, 150, 180, 210));
		wireBrush.Freeze();
		Polyline wire = new Polyline
		{
			Points = points,
			Stroke = wireBrush,
			StrokeThickness = 1.3,
			IsHitTestVisible = false
		};
		_garlandCanvas.Children.Add(wire);
		int index = 0;
		for (double x = 20.0; x < w - 8.0; x += BulbStep)
		{
			Color color = BulbColors[index % BulbColors.Length];
			double y = GarlandY(x) + 4.0;
			SolidColorBrush glowBrush = new SolidColorBrush(color);
			glowBrush.Freeze();
			SolidColorBrush coreBrush = new SolidColorBrush(color);
			coreBrush.Freeze();
			SolidColorBrush shineBrush = new SolidColorBrush(Color.FromArgb(210, 255, 255, 255));
			shineBrush.Freeze();
			Ellipse glow = new Ellipse
			{
				Width = 15.0,
				Height = 15.0,
				Fill = glowBrush,
				Opacity = 0.22,
				IsHitTestVisible = false
			};
			Ellipse core = new Ellipse
			{
				Width = 7.5,
				Height = 9.0,
				Fill = coreBrush,
				IsHitTestVisible = false
			};
			Ellipse shine = new Ellipse
			{
				Width = 2.4,
				Height = 2.4,
				Fill = shineBrush,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(glow, x - 7.5);
			Canvas.SetTop(glow, y - 7.5);
			Canvas.SetLeft(core, x - 3.75);
			Canvas.SetTop(core, y - 4.5);
			Canvas.SetLeft(shine, x - 2.2);
			Canvas.SetTop(shine, y - 3.2);
			_garlandCanvas.Children.Add(glow);
			_garlandCanvas.Children.Add(core);
			_garlandCanvas.Children.Add(shine);
			_bulbs.Add(new Bulb
			{
				Core = core,
				Glow = glow,
				Shine = shine,
				Phase = index * 0.78
			});
			index++;
		}
		_builtGarlandWidth = w;
	}
}
