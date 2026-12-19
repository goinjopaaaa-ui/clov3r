using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Clever.View.Controls.Helps;

namespace Clever.Brick.Communication;

public enum EV3MonitorState
{
	Idle,
	Searching,
	Connected,
	Demo,
	NotFound,
	Error
}

public sealed class EV3PortState
{
	public string Port { get; set; } = "";

	/// <summary>"none", "motor" or "sensor".</summary>
	public string Kind { get; set; } = "none";

	public string Name { get; set; } = "";

	public string Value { get; set; } = "—";

	public bool Busy { get; set; }

	public int RawValue { get; set; }
}

public sealed class EV3MonitorSnapshot
{
	public string DeviceName { get; set; } = "";

	/// <summary>"usb", "bluetooth:COMx", "panel" or "demo".</summary>
	public string Transport { get; set; } = "";

	public double Voltage { get; set; }

	public double Current { get; set; }

	public int BatteryPercent { get; set; }

	public string OsVersion { get; set; } = "";

	public EV3PortState[] Ports { get; set; } = new EV3PortState[0];

	public DateTime UpdatedAt { get; set; } = DateTime.Now;

	public bool Demo { get; set; }
}

/// <summary>
/// Background, read-only EV3 monitor: detects a brick over USB HID or Bluetooth serial,
/// polls battery and ports, and supports a demo mode for machines without a robot.
/// All protocol calls are serialized through <see cref="EV3Connection.SyncRoot"/>.
/// </summary>
public sealed class EV3MonitorService : IDisposable
{
	private const int PollIntervalMs = 500;

	// Port addresses for the EV3 firmware: inputs 1-4 are 0-3, outputs A-D are 16-19.
	private static readonly int[] PortAddresses = new int[8] { 0, 1, 2, 3, 16, 17, 18, 19 };

	private static readonly string[] PortLabels = new string[8] { "1", "2", "3", "4", "A", "B", "C", "D" };

	private static readonly object ActiveLock = new object();

	private static EV3MonitorService _active;

	private readonly SynchronizationContext _ui;

	private readonly object _lifecycle = new object();

	private CancellationTokenSource _cts;

	private EV3Connection _ownedConnection;

	private EV3Connection _sharedConnection;

	private int _generation;

	private bool _disposed;

	public event Action<EV3MonitorState, string> StatusChanged;

	public event Action<EV3MonitorSnapshot> SnapshotUpdated;

	public EV3MonitorService()
	{
		_ui = SynchronizationContext.Current;
	}

	/// <summary>Starts monitoring in the given mode: "auto", "usb", "bluetooth" or "demo". Call from the UI thread.</summary>
	public void Connect(string mode)
	{
		if (_disposed)
		{
			return;
		}
		mode = (mode ?? "auto").ToLowerInvariant();
		EV3Connection shared = null;
		if (mode != "demo")
		{
			try
			{
				// EV3Brick keeps its connection private; if it is already connected we reuse it
				// instead of opening a second handle to the same brick.
				shared = EV3Brick.GetSharedConnection();
			}
			catch
			{
				shared = null;
			}
		}
		StopWorker(closeOwned: true);
		if (_disposed)
		{
			return;
		}
		CancellationTokenSource cts = new CancellationTokenSource();
		CancellationToken token = cts.Token;
		int gen;
		lock (_lifecycle)
		{
			gen = ++_generation;
			_cts = cts;
		}
		lock (ActiveLock)
		{
			_active = this;
		}
		string connectMode = mode;
		Task.Run(delegate
		{
			Worker(connectMode, shared, token, gen);
		});
	}

	/// <summary>Cancels polling and closes the connection opened by the monitor (not the brick panel's one).</summary>
	public void Disconnect()
	{
		StopWorker(closeOwned: true);
	}

	/// <summary>Called by the brick panel on the UI thread before it opens its own connection.</summary>
	public static void ReleaseForBrick()
	{
		EV3MonitorService svc;
		lock (ActiveLock)
		{
			svc = _active;
		}
		if (svc != null)
		{
			try
			{
				svc.StopWorker(closeOwned: true);
			}
			catch
			{
			}
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		StopWorker(closeOwned: true);
		lock (ActiveLock)
		{
			if (ReferenceEquals(_active, this))
			{
				_active = null;
			}
		}
	}

	private void StopWorker(bool closeOwned)
	{
		CancellationTokenSource cts;
		lock (_lifecycle)
		{
			_generation++;
			cts = _cts;
			_cts = null;
		}
		if (cts != null)
		{
			try
			{
				cts.Cancel();
			}
			catch
			{
			}
		}
		lock (EV3Connection.SyncRoot)
		{
			if (closeOwned && _ownedConnection != null)
			{
				try
				{
					_ownedConnection.Close();
				}
				catch
				{
				}
				_ownedConnection = null;
			}
			_sharedConnection = null;
		}
	}

	private void Post(int gen, Action action)
	{
		SendOrPostCallback callback = delegate
		{
			lock (_lifecycle)
			{
				if (gen != _generation || _disposed)
				{
					return;
				}
			}
			action();
		};
		if (_ui != null)
		{
			_ui.Post(callback, null);
		}
		else
		{
			callback(null);
		}
	}

	private sealed class FoundConnection
	{
		public EV3Connection Connection;

		public string Info;
	}

	private void Worker(string mode, EV3Connection shared, CancellationToken token, int gen)
	{
		bool owned = false;
		bool registered = false;
		EV3Connection conn = null;
		try
		{
			if (mode == "demo")
			{
				Post(gen, delegate
				{
					StatusChanged?.Invoke(EV3MonitorState.Demo, "demo");
				});
				RunDemo(token, gen);
				return;
			}
			string info;
			if (shared != null && shared.IsOpen())
			{
				conn = shared;
				info = "panel";
				owned = false;
			}
			else
			{
				FoundConnection found = FindConnection(mode, token);
				if (found == null)
				{
					if (!token.IsCancellationRequested)
					{
						Post(gen, delegate
						{
							StatusChanged?.Invoke(EV3MonitorState.NotFound, mode);
						});
					}
					return;
				}
				conn = found.Connection;
				info = found.Info;
				owned = true;
			}
			if (token.IsCancellationRequested)
			{
				return;
			}
			lock (EV3Connection.SyncRoot)
			{
				lock (_lifecycle)
				{
					registered = (gen == _generation);
				}
				if (registered)
				{
					if (owned)
					{
						_ownedConnection = conn;
					}
					else
					{
						_sharedConnection = conn;
					}
				}
			}
			if (!registered)
			{
				return;
			}
			string deviceName = "?";
			try
			{
				lock (EV3Connection.SyncRoot)
				{
					string n = conn.GetEV3DeviceName();
					if (!string.IsNullOrWhiteSpace(n) && n != "?")
					{
						deviceName = n;
					}
				}
			}
			catch
			{
			}
			Post(gen, delegate
			{
				StatusChanged?.Invoke(EV3MonitorState.Connected, (info ?? "") + "|" + deviceName);
			});
			Dictionary<int, string> nameCache = new Dictionary<int, string>();
			while (!token.IsCancellationRequested)
			{
				EV3MonitorSnapshot snapshot;
				lock (EV3Connection.SyncRoot)
				{
					snapshot = ReadSnapshot(conn, deviceName, info ?? "", nameCache);
				}
				EV3MonitorSnapshot captured = snapshot;
				Post(gen, delegate
				{
					SnapshotUpdated?.Invoke(captured);
				});
				if (token.WaitHandle.WaitOne(PollIntervalMs))
				{
					break;
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex)
		{
			if (!token.IsCancellationRequested)
			{
				Post(gen, delegate
				{
					StatusChanged?.Invoke(EV3MonitorState.Error, ex.Message);
				});
			}
		}
		finally
		{
			bool close = false;
			lock (EV3Connection.SyncRoot)
			{
				if (owned && conn != null)
				{
					if (!registered || ReferenceEquals(_ownedConnection, conn))
					{
						if (ReferenceEquals(_ownedConnection, conn))
						{
							_ownedConnection = null;
						}
						close = true;
					}
				}
				else if (conn != null && ReferenceEquals(_sharedConnection, conn))
				{
					_sharedConnection = null;
				}
			}
			if (close)
			{
				try
				{
					conn.Close();
				}
				catch
				{
				}
			}
		}
	}

	private static FoundConnection FindConnection(string mode, CancellationToken token)
	{
		bool tryUsb = (mode == "auto" || mode == "usb");
		bool tryBluetooth = (mode == "auto" || mode == "bluetooth");
		if (tryUsb)
		{
			int[] indexes = null;
			try
			{
				indexes = EV3ConnectionUSB.FindEV3s();
			}
			catch
			{
				indexes = null;
			}
			if (indexes != null)
			{
				foreach (int index in indexes)
				{
					token.ThrowIfCancellationRequested();
					EV3Connection con = null;
					try
					{
						con = new EV3ConnectionUSB(index);
						lock (EV3Connection.SyncRoot)
						{
							Ping(con);
						}
						return new FoundConnection
						{
							Connection = con,
							Info = "usb"
						};
					}
					catch (OperationCanceledException)
					{
						CloseQuietly(con);
						throw;
					}
					catch
					{
						CloseQuietly(con);
					}
				}
			}
		}
		if (tryBluetooth)
		{
			List<string> ports = new List<string>();
			try
			{
				ConObjList.CreateList();
				if (ConObjList.ConCOMList != null)
				{
					foreach (ConnectionObject obj in ConObjList.ConCOMList)
					{
						if (obj != null && !string.IsNullOrEmpty(obj.ComPort))
						{
							string port = obj.ComPort.ToUpperInvariant();
							if (!ports.Contains(port))
							{
								ports.Add(port);
							}
						}
					}
				}
			}
			catch
			{
			}
			foreach (string port in ports)
			{
				token.ThrowIfCancellationRequested();
				EV3Connection con = null;
				try
				{
					con = new EV3ConnectionBluetooth(port);
					lock (EV3Connection.SyncRoot)
					{
						Ping(con);
					}
					return new FoundConnection
					{
						Connection = con,
						Info = "bluetooth:" + port
					};
				}
				catch (OperationCanceledException)
				{
					CloseQuietly(con);
					throw;
				}
				catch
				{
					CloseQuietly(con);
				}
			}
		}
		return null;
	}

	private static void CloseQuietly(EV3Connection con)
	{
		if (con != null)
		{
			try
			{
				con.Close();
			}
			catch
			{
			}
		}
	}

	private static void Ping(EV3Connection con)
	{
		// Same harmless test command the connection dialog uses (opInfo / CONST 74).
		ByteCodeBuffer buffer = new ByteCodeBuffer();
		buffer.OP(48);
		buffer.CONST(74);
		buffer.GLOBVAR(0);
		byte[] reply = con.DirectCommand(buffer, 1, 0);
		if (reply == null || reply.Length != 1 || reply[0] != 74)
		{
			throw new Exception("EV3 did not answer the test command");
		}
	}

	private static EV3MonitorSnapshot ReadSnapshot(EV3Connection conn, string deviceName, string info, Dictionary<int, string> nameCache)
	{
		EV3MonitorSnapshot snapshot = new EV3MonitorSnapshot
		{
			DeviceName = deviceName,
			Transport = info,
			Ports = new EV3PortState[8]
		};
		// Battery: GET_VBATT (float @0), GET_IBATT (float @4), GET_LBATT (byte @8).
		ByteCodeBuffer battery = new ByteCodeBuffer();
		battery.OP(129);
		battery.CONST(1);
		battery.GLOBVAR(0);
		battery.OP(129);
		battery.CONST(2);
		battery.GLOBVAR(4);
		battery.OP(129);
		battery.CONST(18);
		battery.GLOBVAR(8);
		byte[] br = conn.DirectCommand(battery, 9, 0);
		if (br == null || br.Length < 9)
		{
			throw new Exception("EV3: no battery reply");
		}
		float voltage = BitConverter.ToSingle(br, 0);
		float current = BitConverter.ToSingle(br, 4);
		snapshot.Voltage = (float.IsNaN(voltage) || float.IsInfinity(voltage)) ? 0f : (double)voltage;
		snapshot.Current = (float.IsNaN(current) || float.IsInfinity(current)) ? 0f : (double)current;
		snapshot.BatteryPercent = Math.Max(0, Math.Min(100, (int)br[8]));
		// OS version is optional: ignore failures.
		try
		{
			ByteCodeBuffer os = new ByteCodeBuffer();
			os.OP(129);
			os.CONST(3);
			os.CONST(16);
			os.GLOBVAR(0);
			byte[] or = conn.DirectCommand(os, 16, 0);
			snapshot.OsVersion = DecodeString(or, 0, 16);
		}
		catch
		{
			snapshot.OsVersion = "";
		}
		// Device types and default modes for all eight ports in one command.
		ByteCodeBuffer types = new ByteCodeBuffer();
		for (int i = 0; i < 8; i++)
		{
			types.OP(0x99);
			types.CONST(5);
			types.CONST(0);
			types.CONST(PortAddresses[i]);
			types.GLOBVAR(2 * i);
			types.GLOBVAR(2 * i + 1);
		}
		byte[] tr = conn.DirectCommand(types, 16, 0);
		if (tr == null || tr.Length < 16)
		{
			throw new Exception("EV3: no ports reply");
		}
		for (int i = 0; i < 8; i++)
		{
			int type = tr[2 * i];
			int mode = tr[2 * i + 1];
			EV3PortState port = new EV3PortState
			{
				Port = PortLabels[i],
				Kind = "none",
				Name = "",
				Value = "—"
			};
			snapshot.Ports[i] = port;
			if (type == 0 || type >= 125)
			{
				continue;
			}
			bool outputPort = i >= 4;
			bool motor = outputPort && (type == 7 || type == 8 || type == 5 || type == 6);
			port.Kind = motor ? "motor" : "sensor";
			int cacheKey = (i << 8) | type;
			string name;
			if (!nameCache.TryGetValue(cacheKey, out name) || string.IsNullOrEmpty(name))
			{
				name = ReadDeviceName(conn, PortAddresses[i]);
				if (!string.IsNullOrEmpty(name))
				{
					nameCache[cacheKey] = name;
				}
			}
			port.Name = name ?? "";
			try
			{
				// READY_SI (29): LAYER, NO, TYPE, MODE, VALUES(1), VALUE1(float out).
				ByteCodeBuffer si = new ByteCodeBuffer();
				si.OP(0x99);
				si.CONST(29);
				si.CONST(0);
				si.CONST(PortAddresses[i]);
				si.CONST(type);
				si.CONST(mode);
				si.CONST(1);
				si.GLOBVAR(0);
				byte[] sr = conn.DirectCommand(si, 4, 0);
				if (sr != null && sr.Length >= 4)
				{
					float value = BitConverter.ToSingle(sr, 0);
					if (!float.IsNaN(value) && !float.IsInfinity(value))
					{
						if (motor)
						{
							port.RawValue = (int)Math.Round(value);
							port.Value = port.RawValue.ToString(CultureInfo.InvariantCulture) + "°";
						}
						else
						{
							port.RawValue = (int)Math.Round(value);
							port.Value = value.ToString("0.##", CultureInfo.InvariantCulture);
						}
					}
				}
			}
			catch
			{
			}
			if (motor)
			{
				try
				{
					// opOUTPUT_TEST (0xA9): LAYER, NOS(bitfield), BUSY(out DATA8).
					ByteCodeBuffer busy = new ByteCodeBuffer();
					busy.OP(0xA9);
					busy.CONST(0);
					busy.CONST(1 << (i - 4));
					busy.GLOBVAR(0);
					byte[] rr = conn.DirectCommand(busy, 1, 0);
					port.Busy = rr != null && rr.Length >= 1 && rr[0] != 0;
				}
				catch
				{
				}
			}
		}
		return snapshot;
	}

	private static string ReadDeviceName(EV3Connection conn, int portAddress)
	{
		const int length = 24;
		try
		{
			// opINPUT_DEVICE GET_NAME (21): LAYER, NO, LENGTH, NAME(out).
			ByteCodeBuffer buffer = new ByteCodeBuffer();
			buffer.OP(0x99);
			buffer.CONST(21);
			buffer.CONST(0);
			buffer.CONST(portAddress);
			buffer.CONST(length);
			buffer.GLOBVAR(0);
			byte[] reply = conn.DirectCommand(buffer, length, 0);
			return DecodeString(reply, 0, length);
		}
		catch
		{
			return "";
		}
	}

	private static string DecodeString(byte[] data, int offset, int max)
	{
		if (data == null || data.Length <= offset)
		{
			return "";
		}
		int end = Math.Min(data.Length, offset + max);
		int len = 0;
		while (offset + len < end && data[offset + len] != 0)
		{
			len++;
		}
		if (len == 0)
		{
			return "";
		}
		return Encoding.UTF8.GetString(data, offset, len).Trim();
	}

	private void RunDemo(CancellationToken token, int gen)
	{
		DateTime started = DateTime.Now;
		while (!token.IsCancellationRequested)
		{
			double t = (DateTime.Now - started).TotalSeconds;
			EV3MonitorSnapshot snapshot = new EV3MonitorSnapshot
			{
				DeviceName = "EV3-DEMO",
				Transport = "demo",
				OsVersion = "EV3Dev 1.09H (demo)",
				Voltage = 8.05 - 0.0025 * t + 0.02 * Math.Sin(t * 1.7),
				Current = 0.18 + 0.09 * Math.Sin(t * 0.9),
				BatteryPercent = Math.Max(0, Math.Min(100, 92 - (int)(t / 9.0))),
				UpdatedAt = DateTime.Now,
				Demo = true,
				Ports = new EV3PortState[8]
			};
			bool motorA = ((int)(t / 3.0) % 2) == 0;
			bool motorC = !motorA;
			snapshot.Ports[0] = new EV3PortState { Port = "1", Kind = "sensor", Name = "EV3 Color Sensor (demo)", Value = (((int)(t / 2.0)) % 8).ToString(CultureInfo.InvariantCulture), RawValue = ((int)(t / 2.0)) % 8 };
			snapshot.Ports[1] = new EV3PortState { Port = "2", Kind = "sensor", Name = "EV3 Touch Sensor (demo)", Value = ((((int)t) % 5) == 0) ? "1" : "0", RawValue = ((((int)t) % 5) == 0) ? 1 : 0 };
			int distance = 25 + (int)Math.Round(20.0 * Math.Sin(t * 0.6));
			snapshot.Ports[2] = new EV3PortState { Port = "3", Kind = "sensor", Name = "EV3 Ultrasonic Sensor (demo)", Value = distance.ToString(CultureInfo.InvariantCulture), RawValue = distance };
			snapshot.Ports[3] = new EV3PortState { Port = "4", Kind = "none", Name = "", Value = "—" };
			int angleA = ((int)(t * 90.0)) % 360;
			int angleC = ((int)(t * 60.0)) % 720 - 360;
			snapshot.Ports[4] = new EV3PortState { Port = "A", Kind = "motor", Name = "EV3 Large Motor (demo)", Value = (motorA ? angleA : 0).ToString(CultureInfo.InvariantCulture) + "°", Busy = motorA, RawValue = motorA ? angleA : 0 };
			snapshot.Ports[5] = new EV3PortState { Port = "B", Kind = "none", Name = "", Value = "—" };
			snapshot.Ports[6] = new EV3PortState { Port = "C", Kind = "motor", Name = "EV3 Medium Motor (demo)", Value = (motorC ? angleC : 0).ToString(CultureInfo.InvariantCulture) + "°", Busy = motorC, RawValue = motorC ? angleC : 0 };
			snapshot.Ports[7] = new EV3PortState { Port = "D", Kind = "none", Name = "", Value = "—" };
			EV3MonitorSnapshot captured = snapshot;
			Post(gen, delegate
			{
				SnapshotUpdated?.Invoke(captured);
			});
			if (token.WaitHandle.WaitOne(PollIntervalMs))
			{
				break;
			}
		}
	}
}
