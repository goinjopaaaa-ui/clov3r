using System;
using System.IO;
using System.IO.Ports;

namespace Clever.Brick.Communication;

internal class EV3ConnectionBluetooth : EV3Connection
{
	private SerialPort _serialPort;

	private BinaryReader _reader;

	private BinaryWriter _writer;

	public EV3ConnectionBluetooth(string port)
	{
		try
		{
			_serialPort = new SerialPort(port, 115200);
			_serialPort.Close();
			_serialPort.Open();
		}
		catch (Exception ex)
		{
			if (!port.StartsWith("COM") || port.Length <= 4)
			{
				throw ex;
			}
			_serialPort = new SerialPort(port.Substring(0, port.Length - 1), 115200);
			_serialPort.Open();
		}
		_serialPort.WriteTimeout = 5000;
		_serialPort.ReadTimeout = 5000;
		_reader = new BinaryReader(_serialPort.BaseStream);
		_writer = new BinaryWriter(_serialPort.BaseStream);
	}

	public override void SendPacket(byte[] data)
	{
		try
		{
			_writer.Write((short)data.Length);
			_writer.Write(data);
			_writer.Flush();
		}
		catch (Exception ex)
		{
			Close();
			throw ex;
		}
	}

	public override byte[] ReceivePacket()
	{
		try
		{
			int count = _reader.ReadInt16();
			return _reader.ReadBytes(count);
		}
		catch (Exception ex)
		{
			Close();
			throw ex;
		}
	}

	public override void Close()
	{
		if (_serialPort != null)
		{
			_serialPort.Close();
			_serialPort = null;
		}
	}

	public override bool IsOpen()
	{
		return _serialPort != null;
	}
}
