using System;
using System.Threading;
using Clever.Properties;

namespace Clever.Brick.Communication;

public class EV3RemoteControler
{
	private static object sync = new object();

	private static EV3Connection con = null;

	private static long starttime = 0L;

	private static ByteCodeBuffer queue = new ByteCodeBuffer();

	private static int queue_locals = 0;

	private static bool queue_active = false;

	public static byte[] DirectCommand(ByteCodeBuffer bytecodes, int globalbytes, int localbytes)
	{
		try
		{
			lock (sync)
			{
				MemorizeStartTime();
				EstablishConnection();
				if (queue_active && globalbytes == 0 && queue.Length + bytecodes.Length < 900)
				{
					bytecodes.CopyTo(queue);
					queue_locals = Math.Max(queue_locals, localbytes);
					queue_active = false;
					return new byte[0];
				}
				queue_active = false;
				if (queue.Length > 0)
				{
					if (queue.Length + bytecodes.Length < 900)
					{
						bytecodes.CopyTo(queue);
						byte[] result = con.DirectCommand(queue, globalbytes, Math.Max(localbytes, queue_locals));
						queue.Clear();
						queue_locals = 0;
						return result;
					}
					con.DirectCommand(queue, 0, queue_locals);
					queue.Clear();
					queue_locals = 0;
				}
				return con.DirectCommand(bytecodes, globalbytes, localbytes);
			}
		}
		catch (Exception)
		{
			Environment.Exit(1);
		}
		return null;
	}

	public static void QueueNextCommand()
	{
		lock (sync)
		{
			queue_active = true;
		}
	}

	public static void CreateEV3File(string fullname, byte[] content)
	{
		try
		{
			lock (sync)
			{
				MemorizeStartTime();
				EstablishConnection();
				con.CreateEV3File(fullname, content);
			}
		}
		catch (Exception)
		{
			Environment.Exit(1);
		}
	}

	public static byte[] ReadEV3File(string fullname)
	{
		try
		{
			lock (sync)
			{
				MemorizeStartTime();
				EstablishConnection();
				ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
				byteCodeBuffer.OP(58);
				byteCodeBuffer.CONST(42);
				byteCodeBuffer.GLOBVAR(0);
				byteCodeBuffer.OP(126);
				byteCodeBuffer.CONST(1);
				byteCodeBuffer.CONST(0);
				byteCodeBuffer.CONST(0);
				byteCodeBuffer.CONST(4);
				byteCodeBuffer.GLOBVAR(0);
				return con.ReadEV3File(fullname, byteCodeBuffer);
			}
		}
		catch (Exception)
		{
			Environment.Exit(1);
		}
		return null;
	}

	public static void InstallNativeCode()
	{
		string nativeCode = Resources.NativeCode;
		CreateEV3File("/tmp/nativecode", HexDumpToBytes(nativeCode));
	}

	public static long TicksSinceStart()
	{
		lock (sync)
		{
			MemorizeStartTime();
			return DateTime.Now.Ticks - starttime;
		}
	}

	private static void MemorizeStartTime()
	{
		if (starttime == 0L)
		{
			starttime = DateTime.Now.Ticks;
		}
	}

	private static void EstablishConnection()
	{
		if (con == null)
		{
			con = ConnectionFinder.CreateConnection(isUIThread: false, automaticallyUseSingleUSB: true);
			string text = "/tmp/EV3-Basic Session.rbf";
			con.CreateEV3File(text, HexDumpToBytes(Resources.WatchDog));
			ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
			byteCodeBuffer.OP(12);
			byteCodeBuffer.CONST(22);
			byteCodeBuffer.CONST(1);
			byteCodeBuffer.GLOBVAR(8);
			byteCodeBuffer.OP(192);
			byteCodeBuffer.CONST(8);
			byteCodeBuffer.CONST(1);
			byteCodeBuffer.STRING(text);
			byteCodeBuffer.GLOBVAR(0);
			byteCodeBuffer.GLOBVAR(4);
			byteCodeBuffer.OP(3);
			byteCodeBuffer.CONST(1);
			byteCodeBuffer.GLOBVAR(0);
			byteCodeBuffer.GLOBVAR(4);
			byteCodeBuffer.CONST(0);
			byteCodeBuffer.OP(12);
			byteCodeBuffer.CONST(22);
			byteCodeBuffer.CONST(1);
			byteCodeBuffer.GLOBVAR(9);
			byteCodeBuffer.OP(153);
			byteCodeBuffer.CONST(10);
			byteCodeBuffer.CONST(-1);
			byte[] array = con.DirectCommand(byteCodeBuffer, 10, 0);
			if (array == null || array[8] != 64 || array[9] == 64)
			{
				throw new Exception("Could not start EV3 remote client on device");
			}
			new Thread(runpings).Start();
		}
	}

	private static byte[] HexDumpToBytes(string hexcontent)
	{
		byte[] array = new byte[hexcontent.Length / 2];
		for (int i = 0; i < hexcontent.Length; i += 2)
		{
			array[i / 2] = Convert.ToByte(hexcontent.Substring(i, 2), 16);
		}
		return array;
	}

	private static void runpings()
	{
		ByteCodeBuffer byteCodeBuffer = new ByteCodeBuffer();
		byteCodeBuffer.OP(58);
		byteCodeBuffer.CONST(42);
		byteCodeBuffer.GLOBVAR(0);
		byteCodeBuffer.OP(126);
		byteCodeBuffer.CONST(1);
		byteCodeBuffer.CONST(0);
		byteCodeBuffer.CONST(0);
		byteCodeBuffer.CONST(4);
		byteCodeBuffer.GLOBVAR(0);
		byteCodeBuffer.OP(12);
		byteCodeBuffer.CONST(22);
		byteCodeBuffer.CONST(1);
		byteCodeBuffer.GLOBVAR(0);
		while (true)
		{
			lock (sync)
			{
				byte[] array = null;
				try
				{
					array = con.DirectCommand(byteCodeBuffer, 4, 0);
				}
				catch (Exception ex)
				{
					throw ex;
				}
				if (array == null || array.Length == 0 || array[0] == 64)
				{
					Environment.Exit(1);
				}
			}
			Thread.Sleep(500);
		}
	}
}
