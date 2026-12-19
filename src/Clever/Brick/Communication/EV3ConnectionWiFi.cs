using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Clever.Brick.Communication;

internal class EV3ConnectionWiFi : EV3Connection
{
	private static string handshakerequest = "GET /target?sn=\r\nProtocol:EV3\r\n\r\n";

	private static string handshakeresponse = "Accept:EV340\r\n\r\n";

	private TcpClient tcpClient;

	private NetworkStream stream;

	private BinaryReader reader;

	private BinaryWriter writer;

	public EV3ConnectionWiFi(IPAddress ipaddress)
	{
		tcpClient = null;
		stream = null;
		try
		{
			tcpClient = new TcpClient(ipaddress.ToString(), 5555);
			stream = tcpClient.GetStream();
			byte[] bytes = Encoding.UTF8.GetBytes(handshakerequest);
			stream.Write(bytes, 0, bytes.Length);
			byte[] bytes2 = Encoding.UTF8.GetBytes(handshakeresponse);
			for (int i = 0; i < bytes2.Length; i++)
			{
				if (stream.ReadByte() != bytes2[i])
				{
					throw new IOException("Invalid handshake response");
				}
			}
			reader = new BinaryReader(stream);
			writer = new BinaryWriter(stream);
		}
		catch (Exception ex)
		{
			if (stream != null)
			{
				stream.Close();
				stream = null;
			}
			if (tcpClient != null)
			{
				tcpClient.Close();
				tcpClient = null;
			}
			throw ex;
		}
	}

	public override void SendPacket(byte[] data)
	{
		try
		{
			writer.Write((short)data.Length);
			writer.Write(data);
			writer.Flush();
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
			int count = reader.ReadInt16();
			return reader.ReadBytes(count);
		}
		catch (Exception ex)
		{
			Close();
			throw ex;
		}
	}

	public override void Close()
	{
		if (stream != null)
		{
			stream.Close();
			stream = null;
		}
		if (tcpClient != null)
		{
			tcpClient.Close();
			tcpClient = null;
		}
	}

	public override bool IsOpen()
	{
		return stream != null;
	}
}
