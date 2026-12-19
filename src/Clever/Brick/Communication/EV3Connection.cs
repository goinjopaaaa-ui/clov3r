using System;

namespace Clever.Brick.Communication;

public abstract class EV3Connection
{
	public const byte BEGIN_DOWNLOAD = 146;

	public const byte CONTINUE_DOWNLOAD = 147;

	public const byte BEGIN_UPLOAD = 148;

	public const byte CONTINUE_UPLOAD = 149;

	public const byte BEGIN_GETFILE = 150;

	public const byte CONTINUE_GETFILE = 151;

	public const byte CLOSE_FILEHANDLE = 152;

	public const byte LIST_FILES = 153;

	public const byte CONTINUE_LIST_FILES = 154;

	public const byte CREATE_DIR = 155;

	public const byte DELETE_FILE = 156;

	public const byte LIST_OPEN_HANDLES = 157;

	public const byte WRITEMAILBOX = 158;

	public const byte BLUETOOTHPIN = 159;

	public const byte ENTERFWUPDATE = 160;

	public const byte SUCCESS = 0;

	public const byte UNKNOWN_HANDLE = 1;

	public const byte HANDLE_NOT_READY = 2;

	public const byte CORRUPT_FILE = 3;

	public const byte NO_HANDLES_AVAILABLE = 4;

	public const byte NO_PERMISSION = 5;

	public const byte ILLEGAL_PATH = 6;

	public const byte FILE_EXITS = 7;

	public const byte END_OF_FILE = 8;

	public const byte SIZE_ERROR = 9;

	public const byte UNKNOWN_ERROR = 10;

	public const byte ILLEGAL_FILENAME = 11;

	public const byte ILLEGAL_CONNECTION = 12;

	private static ushort messagecounter;

	/// <summary>Serializes protocol exchanges on the shared message counter and transports (e.g. EV3 monitor vs brick panel).</summary>
	public static readonly object SyncRoot = new object();

	public abstract void SendPacket(byte[] data);

	public abstract byte[] ReceivePacket();

	public abstract bool IsOpen();

	public abstract void Close();

	public byte[] SystemCommand(byte command, BinaryBuffer arguments)
	{
		lock (SyncRoot)
		{
			return SystemCommandCore(command, arguments);
		}
	}

	private byte[] SystemCommandCore(byte command, BinaryBuffer arguments)
	{
		int num = arguments?.Length ?? 0;
		messagecounter++;
		byte[] array = new byte[4 + num];
		array[0] = (byte)(messagecounter & 0xFF);
		array[1] = (byte)((messagecounter >> 8) & 0xFF);
		array[2] = 1;
		array[3] = command;
		if (num > 0)
		{
			arguments.CopyTo(array, 4);
		}
		SendPacket(array);
		do
		{
			array = ReceivePacket();
			if (array.Length < 3)
			{
				throw new Exception("Reply is has no message counter");
			}
		}
		while ((ushort)(array[0] + (array[1] << 8)) != messagecounter);
		if (array[2] != 3 && array[2] != 5)
		{
			throw new Exception("Reply is not of correct type");
		}
		if (array.Length < 5)
		{
			throw new Exception("Unexpected end of reply");
		}
		byte[] array2 = new byte[array.Length - 4];
		Array.Copy(array, 4, array2, 0, array.Length - 4);
		return array2;
	}

	public byte[] DirectCommand(ByteCodeBuffer bytecodes, int globalbytes, int localbytes)
	{
		lock (SyncRoot)
		{
			return DirectCommandCore(bytecodes, globalbytes, localbytes);
		}
	}

	private byte[] DirectCommandCore(ByteCodeBuffer bytecodes, int globalbytes, int localbytes)
	{
		messagecounter++;
		byte[] array = new byte[5 + bytecodes.Length];
		array[0] = (byte)(messagecounter & 0xFF);
		array[1] = (byte)((messagecounter >> 8) & 0xFF);
		array[2] = 0;
		array[3] = (byte)(globalbytes & 0xFF);
		array[4] = (byte)(((globalbytes >> 8) & 3) + (localbytes << 2));
		bytecodes.CopyTo(array, 5);
		SendPacket(array);
		byte[] array2;
		do
		{
			array2 = ReceivePacket();
			if (array2.Length < 3)
			{
				throw new Exception("Reply has no message counter");
			}
		}
		while ((ushort)(array2[0] + (array2[1] << 8)) != messagecounter);
		if (array2[2] == 4)
		{
			return null;
		}
		if (array2[2] != 2)
		{
			throw new Exception("Reply is not of correct type");
		}
		if (array2.Length != globalbytes + 3)
		{
			throw new Exception("Reply size unexpected: " + array2.Length + " instead of " + (globalbytes + 3));
		}
		byte[] array3 = new byte[array2.Length - 3];
		Array.Copy(array2, 3, array3, 0, array2.Length - 3);
		return array3;
	}

	public void CreateEV3File(string fullname, byte[] content)
	{
		int num = 900;
		int num2 = 0;
		int num3 = Math.Min(content.Length - num2, num - fullname.Length);
		BinaryBuffer binaryBuffer = new BinaryBuffer();
		binaryBuffer.Append32(content.Length);
		binaryBuffer.AppendZeroTerminated(fullname);
		binaryBuffer.AppendBytes(content, num2, num3);
		byte[] array = SystemCommand(146, binaryBuffer);
		if (array == null)
		{
			throw new Exception("No response to BEGIN_DOWNLOAD");
		}
		if (array.Length < 2)
		{
			throw new Exception("Response too short for BEGIN_DOWNLOAD");
		}
		if (array[0] != 0 && array[0] != 8)
		{
			throw new Exception("Unexpected status at BEGIN_DOWNLOAD: " + array[0]);
		}
		num2 += num3;
		int i = array[1] & 0xFF;
		for (; num2 < content.Length; num2 += num3)
		{
			num3 = Math.Min(content.Length - num2, num);
			binaryBuffer.Clear();
			binaryBuffer.Append8(i);
			binaryBuffer.AppendBytes(content, num2, num3);
			array = SystemCommand(147, binaryBuffer);
			if (array == null)
			{
				throw new Exception("No response to CONTINUE_DOWNLOAD");
			}
			if (array.Length < 2)
			{
				throw new Exception("Response too short for CONTINUE_DOWNLOAD");
			}
			if (array[0] != 0 && array[0] != 8)
			{
				throw new Exception("Unexpected status at CONTINUE_DOWNLOAD: " + array[0]);
			}
		}
	}

	public byte[] ReadEV3File(string fullname, ByteCodeBuffer pingercommand = null)
	{
		long num = DateTime.Now.Ticks + 500;
		int val = 900;
		BinaryBuffer binaryBuffer = new BinaryBuffer();
		binaryBuffer.Append16(0);
		binaryBuffer.AppendZeroTerminated(fullname);
		byte[] array = SystemCommand(148, binaryBuffer);
		if (array == null)
		{
			throw new Exception("No response to BEGIN_UPLOAD");
		}
		if (array.Length < 6)
		{
			throw new Exception("Response too short for BEGIN_UPLOAD");
		}
		if (array[0] != 0 && array[0] != 8)
		{
			throw new Exception("Unexpected status at BEGIN_UPLOAD: " + array[0]);
		}
		int num2 = array[1] + (array[2] << 8) + (array[3] << 16) + (array[4] << 24);
		int i = array[5] & 0xFF;
		byte[] array2 = new byte[num2];
		int num3 = 0;
		while (num3 < num2)
		{
			int num4 = Math.Min(num2 - num3, val);
			binaryBuffer.Clear();
			binaryBuffer.Append8(i);
			binaryBuffer.Append16(num4);
			array = SystemCommand(149, binaryBuffer);
			if (array == null)
			{
				throw new Exception("No response to CONTINUE_UPLOAD");
			}
			if (array.Length < 2 + num4)
			{
				throw new Exception("Response too short for CONTINUE_UPLOAD");
			}
			if (array[0] != 0 && array[0] != 8)
			{
				throw new Exception("Unexpected status at CONTINUE_UPLOAD: " + array[0]);
			}
			for (int j = 0; j < num4; j++)
			{
				array2[num3 + j] = array[2 + j];
			}
			num3 += num4;
			if (pingercommand != null && DateTime.Now.Ticks > num)
			{
				DirectCommand(pingercommand, 4, 0);
				num = DateTime.Now.Ticks + 500;
			}
		}
		return array2;
	}

	internal string GetEV3DeviceName()
	{
		string result = "?";
		try
		{
			ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
			byteCodeBuffer.OP(211);
			byteCodeBuffer.CONST(13);
			byteCodeBuffer.CONST(127);
			byteCodeBuffer.GLOBVAR(0);
			byte[] array = DirectCommand(byteCodeBuffer, 128, 0);
			if (array != null && array.Length > 1)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == 0)
					{
						char[] array2 = new char[i];
						for (int j = 0; j < i; j++)
						{
							array2[j] = (char)array[j];
						}
						result = new string(array2);
						break;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	internal string GetEV3BluetoothAdress()
	{
		string result = "?";
		try
		{
			ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
			byteCodeBuffer.OP(211);
			byteCodeBuffer.CONST(12);
			byteCodeBuffer.CONST(2);
			byteCodeBuffer.CONST(127);
			byteCodeBuffer.GLOBVAR(0);
			byte[] array = DirectCommand(byteCodeBuffer, 128, 0);
			if (array != null && array.Length > 1)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == 0)
					{
						char[] array2 = new char[i];
						for (int j = 0; j < i; j++)
						{
							array2[j] = (char)array[j];
						}
						result = new string(array2);
						break;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}
}
