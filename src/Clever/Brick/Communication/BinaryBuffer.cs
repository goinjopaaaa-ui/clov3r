using System;

namespace Clever.Brick.Communication;

public class BinaryBuffer
{
	private byte[] buffer;

	private int len;

	public int Length => len;

	public BinaryBuffer()
	{
		buffer = new byte[20];
		len = 0;
	}

	public void Clear()
	{
		len = 0;
	}

	public void CopyTo(byte[] target, int position)
	{
		Array.Copy(buffer, 0, target, position, len);
	}

	public void CopyTo(BinaryBuffer target)
	{
		target.AppendBytes(buffer, 0, len);
	}

	public void Append8(int i)
	{
		if (len >= buffer.Length)
		{
			byte[] array = new byte[buffer.Length * 2];
			buffer.CopyTo(array, 0);
			buffer = array;
		}
		buffer[len] = (byte)i;
		len++;
	}

	public void Append16(int i)
	{
		Append8(i & 0xFF);
		Append8((i >> 8) & 0xFF);
	}

	public void Append32(int i)
	{
		Append8(i & 0xFF);
		Append8((i >> 8) & 0xFF);
		Append8((i >> 16) & 0xFF);
		Append8((i >> 24) & 0xFF);
	}

	public void AppendBytes(byte[] b)
	{
		AppendBytes(b, 0, b.Length);
	}

	public void AppendBytes(byte[] b, int start, int length)
	{
		for (int i = 0; i < length; i++)
		{
			Append8(b[start + i]);
		}
	}

	public void AppendZeroTerminated(string s)
	{
		AppendNonZeroTerminated(s);
		Append8(0);
	}

	public void AppendNonZeroTerminated(string s)
	{
		foreach (int num in s)
		{
			if (num <= 0 || num > 255)
			{
				Append8(1);
			}
			else
			{
				Append8(num);
			}
		}
	}

	public static int Extract16(byte[] buffer, int position)
	{
		int num = buffer[position] & 0xFF;
		int num2 = buffer[position + 1] & 0xFF;
		return num + (num2 << 8);
	}

	public static int Extract32(byte[] buffer, int position)
	{
		int num = buffer[position] & 0xFF;
		int num2 = buffer[position + 1] & 0xFF;
		int num3 = buffer[position + 2] & 0xFF;
		_ = buffer[position + 3];
		return num + (num2 << 8) + (num2 << 16) + (num3 << 24);
	}
}
