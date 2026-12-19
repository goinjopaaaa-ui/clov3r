using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Clever.Brick.Communication;

public class EV3ConnectionUSB : EV3Connection
{
	private const ushort VID = 1684;

	private const ushort PID = 5;

	private SafeFileHandle _handle;

	private FileStream _stream;

	private byte[] _inputReport;

	private byte[] _outputReport;

	public EV3ConnectionUSB(int index)
	{
		HidImports.HidD_GetHidGuid(out var gHid);
		IntPtr hDevInfo = HidImports.SetupDiGetClassDevs(ref gHid, null, IntPtr.Zero, 18u);
		HidImports.SP_DEVICE_INTERFACE_DATA deviceInterfaceData = default(HidImports.SP_DEVICE_INTERFACE_DATA);
		deviceInterfaceData.cbSize = Marshal.SizeOf(deviceInterfaceData);
		if (HidImports.SetupDiEnumDeviceInterfaces(hDevInfo, IntPtr.Zero, ref gHid, index, ref deviceInterfaceData))
		{
			HidImports.SetupDiGetDeviceInterfaceDetail(hDevInfo, ref deviceInterfaceData, IntPtr.Zero, 0u, out var requiredSize, IntPtr.Zero);
			HidImports.SP_DEVICE_INTERFACE_DETAIL_DATA deviceInterfaceDetailData = new HidImports.SP_DEVICE_INTERFACE_DETAIL_DATA
			{
				cbSize = ((IntPtr.Size == 8) ? 8u : 5u)
			};
			if (!HidImports.SetupDiGetDeviceInterfaceDetail(hDevInfo, ref deviceInterfaceData, ref deviceInterfaceDetailData, requiredSize, out requiredSize, IntPtr.Zero))
			{
				throw new Exception("SetupDiGetDeviceInterfaceDetail failed on index " + index);
			}
			_handle = HidImports.CreateFile(deviceInterfaceDetailData.DevicePath, FileAccess.ReadWrite, FileShare.ReadWrite, IntPtr.Zero, FileMode.Open, (HidImports.EFileAttributes)0u, IntPtr.Zero);
			HidImports.HIDD_ATTRIBUTES Attributes = default(HidImports.HIDD_ATTRIBUTES);
			Attributes.Size = Marshal.SizeOf(Attributes);
			if (HidImports.HidD_GetAttributes(_handle.DangerousGetHandle(), ref Attributes) && Attributes.VendorID == 1684 && Attributes.ProductID == 5)
			{
				if (!HidImports.HidD_GetPreparsedData(_handle.DangerousGetHandle(), out var lpData))
				{
					throw new Exception("Could not get preparsed data for HID device");
				}
				if (HidImports.HidP_GetCaps(lpData, out var oCaps) != 1114112)
				{
					throw new Exception("Could not get CAPS for HID device");
				}
				HidImports.HidD_FreePreparsedData(ref lpData);
				_inputReport = new byte[oCaps.InputReportByteLength];
				_outputReport = new byte[oCaps.OutputReportByteLength];
				_stream = new FileStream(_handle, FileAccess.ReadWrite, _inputReport.Length);
				HidImports.SetupDiDestroyDeviceInfoList(hDevInfo);
				return;
			}
			_handle.Close();
		}
		HidImports.SetupDiDestroyDeviceInfoList(hDevInfo);
		throw new Exception("No LEGO EV3s found in HID device list.");
	}

	public override void SendPacket(byte[] data)
	{
		if (_stream != null)
		{
			_outputReport[1] = (byte)(data.Length & 0xFF);
			_outputReport[2] = (byte)((data.Length >> 8) & 0xFF);
			data.CopyTo(_outputReport, 3);
			_stream.Write(_outputReport, 0, _outputReport.Length);
		}
	}

	public override byte[] ReceivePacket()
	{
		if (_stream != null)
		{
			_stream.Read(_inputReport, 0, _inputReport.Length);
			short num = (short)(_inputReport[1] | (_inputReport[2] << 8));
			if (num > 0 && num <= _inputReport.Length - 3)
			{
				byte[] array = new byte[num];
				Array.Copy(_inputReport, 3, array, 0, num);
				return array;
			}
		}
		return new byte[0];
	}

	public override void Close()
	{
		if (_handle != null)
		{
			_handle.Close();
			_handle = null;
			_stream = null;
		}
	}

	public override bool IsOpen()
	{
		return _stream != null;
	}

	public static int[] FindEV3s()
	{
		int i = 0;
		List<int> list = new List<int>();
		HidImports.HidD_GetHidGuid(out var gHid);
		IntPtr hDevInfo = HidImports.SetupDiGetClassDevs(ref gHid, null, IntPtr.Zero, 18u);
		HidImports.SP_DEVICE_INTERFACE_DATA deviceInterfaceData = default(HidImports.SP_DEVICE_INTERFACE_DATA);
		deviceInterfaceData.cbSize = Marshal.SizeOf(deviceInterfaceData);
		for (; HidImports.SetupDiEnumDeviceInterfaces(hDevInfo, IntPtr.Zero, ref gHid, i, ref deviceInterfaceData); i++)
		{
			HidImports.SetupDiGetDeviceInterfaceDetail(hDevInfo, ref deviceInterfaceData, IntPtr.Zero, 0u, out var requiredSize, IntPtr.Zero);
			HidImports.SP_DEVICE_INTERFACE_DETAIL_DATA deviceInterfaceDetailData = default(HidImports.SP_DEVICE_INTERFACE_DETAIL_DATA);
			deviceInterfaceDetailData.cbSize = ((IntPtr.Size == 8) ? 8u : 5u);
			if (HidImports.SetupDiGetDeviceInterfaceDetail(hDevInfo, ref deviceInterfaceData, ref deviceInterfaceDetailData, requiredSize, out requiredSize, IntPtr.Zero))
			{
				HidImports.HIDD_ATTRIBUTES Attributes = default(HidImports.HIDD_ATTRIBUTES);
				Attributes.Size = Marshal.SizeOf(Attributes);
				SafeFileHandle safeFileHandle = HidImports.CreateFile(deviceInterfaceDetailData.DevicePath, FileAccess.ReadWrite, FileShare.ReadWrite, IntPtr.Zero, FileMode.Open, (HidImports.EFileAttributes)0u, IntPtr.Zero);
				if (HidImports.HidD_GetAttributes(safeFileHandle.DangerousGetHandle(), ref Attributes) && Attributes.VendorID == 1684 && Attributes.ProductID == 5)
				{
					list.Add(i);
				}
				safeFileHandle.Close();
				continue;
			}
			throw new Exception("SetupDiGetDeviceInterfaceDetail failed on index " + i);
		}
		HidImports.SetupDiDestroyDeviceInfoList(hDevInfo);
		return list.ToArray();
	}
}
