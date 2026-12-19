using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Clever.Brick.Communication;

internal class HidImports
{
	[Flags]
	public enum EFileAttributes : uint
	{
		Readonly = 1u,
		Hidden = 2u,
		System = 4u,
		Directory = 0x10u,
		Archive = 0x20u,
		Device = 0x40u,
		Normal = 0x80u,
		Temporary = 0x100u,
		SparseFile = 0x200u,
		ReparsePoint2F = 0x400u,
		Compressed = 0x800u,
		Offline = 0x1000u,
		NotContentIndexed = 0x2000u,
		Encrypted = 0x4000u,
		Write_Through = 0x80000000u,
		Overlapped = 0x40000000u,
		NoBuffering = 0x20000000u,
		RandomAccess = 0x10000000u,
		SequentialScan = 0x8000000u,
		DeleteOnClose = 0x4000000u,
		BackupSemantics = 0x2000000u,
		PosixSemantics = 0x1000000u,
		OpenReparsePoint2F = 0x200000u,
		OpenNoRecall = 0x100000u,
		FirstPipeInstance = 0x80000u
	}

	public struct SP_DEVINFO_DATA
	{
		public uint cbSize;

		public Guid ClassGuid;

		public uint DevInst;

		public IntPtr Reserved;
	}

	public struct SP_DEVICE_INTERFACE_DATA
	{
		public int cbSize;

		public Guid InterfaceClassGuid;

		public int Flags;

		public IntPtr RESERVED;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct SP_DEVICE_INTERFACE_DETAIL_DATA
	{
		public uint cbSize;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string DevicePath;
	}

	public struct HIDD_ATTRIBUTES
	{
		public int Size;

		public short VendorID;

		public short ProductID;

		public short VersionNumber;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct HIDP_CAPS
	{
		public short Usage;

		public short UsagePage;

		public short InputReportByteLength;

		public short OutputReportByteLength;

		public short FeatureReportByteLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
		public short[] Reserved;

		public short NumberLinkCollectionNodes;

		public short NumberInputButtonCaps;

		public short NumberInputValueCaps;

		public short NumberInputDataIndices;

		public short NumberOutputButtonCaps;

		public short NumberOutputValueCaps;

		public short NumberOutputDataIndices;

		public short NumberFeatureButtonCaps;

		public short NumberFeatureValueCaps;

		public short NumberFeatureDataIndices;
	}

	public const int DIGCF_DEFAULT = 1;

	public const int DIGCF_PRESENT = 2;

	public const int DIGCF_ALLCLASSES = 4;

	public const int DIGCF_PROFILE = 8;

	public const int DIGCF_DEVICEINTERFACE = 16;

	public const int HIDP_STATUS_SUCCESS = 1114112;

	[DllImport("hid.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern void HidD_GetHidGuid(out Guid gHid);

	[DllImport("hid.dll", SetLastError = true)]
	public static extern bool HidD_GetAttributes(IntPtr HidDeviceObject, ref HIDD_ATTRIBUTES Attributes);

	[DllImport("hid.dll", SetLastError = true)]
	public static extern bool HidD_GetPreparsedData(IntPtr hFile, out IntPtr lpData);

	[DllImport("hid.dll", SetLastError = true)]
	public static extern int HidP_GetCaps(IntPtr lpData, out HIDP_CAPS oCaps);

	[DllImport("hid.dll", SetLastError = true)]
	public static extern bool HidD_FreePreparsedData(ref IntPtr pData);

	[DllImport("hid.dll", SetLastError = true)]
	internal static extern bool HidD_SetOutputReport(IntPtr HidDeviceObject, byte[] lpReportBuffer, uint ReportBufferLength);

	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr SetupDiGetClassDevs(ref Guid ClassGuid, [MarshalAs(UnmanagedType.LPTStr)] string Enumerator, IntPtr hwndParent, uint Flags);

	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool SetupDiEnumDeviceInterfaces(IntPtr hDevInfo, IntPtr devInvo, ref Guid interfaceClassGuid, int memberIndex, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr hDevInfo, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData, IntPtr deviceInterfaceDetailData, uint deviceInterfaceDetailDataSize, out uint requiredSize, IntPtr deviceInfoData);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr hDevInfo, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData, ref SP_DEVICE_INTERFACE_DETAIL_DATA deviceInterfaceDetailData, uint deviceInterfaceDetailDataSize, out uint requiredSize, IntPtr deviceInfoData);

	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern ushort SetupDiDestroyDeviceInfoList(IntPtr hDevInfo);

	[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern SafeFileHandle CreateFile(string fileName, [MarshalAs(UnmanagedType.U4)] FileAccess fileAccess, [MarshalAs(UnmanagedType.U4)] FileShare fileShare, IntPtr securityAttributes, [MarshalAs(UnmanagedType.U4)] FileMode creationDisposition, [MarshalAs(UnmanagedType.U4)] EFileAttributes flags, IntPtr template);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool CloseHandle(IntPtr hObject);
}
