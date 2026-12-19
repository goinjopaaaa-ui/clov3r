namespace Clever.Brick.Communication;

public class ByteCodeBuffer : BinaryBuffer
{
	public void OP(byte opcode)
	{
		Append8(opcode);
	}

	public void CONST(int par)
	{
		if (par >= -32 && par <= 31)
		{
			Append8(par & 0x3F);
		}
		else if (par >= -128 && par <= 127)
		{
			Append8(129);
			Append8(par);
		}
		else if (par >= -32768 && par <= 32767)
		{
			Append8(130);
			Append16(par);
		}
		else
		{
			Append8(131);
			Append32(par);
		}
	}

	public void GLOBVAR(int var)
	{
		if (var <= 31)
		{
			Append8((var & 0x1F) | 0x60);
		}
		else if (var <= 255)
		{
			Append8(225);
			Append8(var);
		}
		else if (var <= 65535)
		{
			Append8(226);
			Append16(var);
		}
		else
		{
			Append8(227);
			Append32(var);
		}
	}

	public void LOCVAR(int var)
	{
		if (var <= 31)
		{
			Append8((var & 0x1F) | 0x40);
		}
		else if (var <= 255)
		{
			Append8(193);
			Append8(var);
		}
		else if (var <= 65535)
		{
			Append8(194);
			Append16(var);
		}
		else
		{
			Append8(195);
			Append32(var);
		}
	}

	public void STRING(string text)
	{
		Append8(132);
		AppendZeroTerminated(text);
	}
}
