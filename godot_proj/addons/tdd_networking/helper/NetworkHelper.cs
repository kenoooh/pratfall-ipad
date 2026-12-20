using System;
using System.Net;
using System.Net.Sockets;
using Godot;

public static class NetworkHelper
{
	private static readonly char[] RoomAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789".ToCharArray();

	private const int RoomCodeLength = 6;

	public static string ConvertSenderIdToString(byte senderId)
	{
		if (senderId == byte.MaxValue)
		{
			return "All";
		}
		return senderId.ToString();
	}

	public static uint StableHash(string str)
	{
		uint hash = 2166136261u;
		foreach (char c in str)
		{
			hash ^= c;
			hash *= 16777619;
		}
		return hash;
	}

	public static string GetDeterministicSceneKey(Node node)
	{
		string obj = node.SceneFilePath ?? string.Empty;
		string nodePath = node.GetPath().ToString();
		return obj + ":" + nodePath;
	}

	public static uint GetDeterministicSceneStableValue(Node node)
	{
		uint value = StableHash(GetDeterministicSceneKey(node)) & 0x7FFFFFFF;
		if (value == 0)
		{
			value = 1u;
		}
		return value;
	}

	public static string GetRoomCode()
	{
		char[] alphabet = RoomAlphabet;
		Span<char> result = stackalloc char[6];
		RandomNumberGenerator rng = new RandomNumberGenerator();
		rng.Randomize();
		for (int i = 0; i < 6; i++)
		{
			result[i] = alphabet[rng.RandiRange(0, alphabet.Length - 1)];
		}
		return new string(result);
	}

	public static string SanitizeRoomCode(string input)
	{
		Span<char> result = stackalloc char[6];
		int i = 0;
		foreach (char c in input)
		{
			if (i >= 6)
			{
				break;
			}
			char upper = char.ToUpperInvariant(c);
			if (Array.IndexOf(RoomAlphabet, upper) >= 0)
			{
				result[i++] = upper;
			}
		}
		return new string(result.Slice(0, i));
	}

	public static void TriggerFirewallPrompt()
	{
		try
		{
			TcpListener listener = new TcpListener(IPAddress.Any, 0);
			listener.Start();
			using TcpClient client = new TcpClient();
			client.Connect(IPAddress.Loopback, ((IPEndPoint)listener.LocalEndpoint).Port);
			listener.Stop();
		}
		catch
		{
		}
	}
}
