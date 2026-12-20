using System;
using Godot;

public static class NetworkCompression
{
	private const float MaxByteValue = 255f;

	private const float MaxUshortValue = 65535f;

	private const float QuaternionRange = 0.70710677f;

	private const int QuaternionBits = 10;

	private const int QuaternionCenter = 511;

	private const uint QuaternionMask = 1023u;

	private const int AngularCenter = 511;

	public static uint CompressQuaternion(Quaternion q)
	{
		q = q.Normalized();
		int largestIndex = 0;
		float largestValue = MathF.Abs(q.X);
		if (MathF.Abs(q.Y) > largestValue)
		{
			largestIndex = 1;
			largestValue = MathF.Abs(q.Y);
		}
		if (MathF.Abs(q.Z) > largestValue)
		{
			largestIndex = 2;
			largestValue = MathF.Abs(q.Z);
		}
		if (MathF.Abs(q.W) > largestValue)
		{
			largestIndex = 3;
		}
		if (GetComponent(q, largestIndex) < 0f)
		{
			q = new Quaternion(0f - q.X, 0f - q.Y, 0f - q.Z, 0f - q.W);
		}
		uint result = 0u;
		int slot = 0;
		for (int i = 0; i < 4; i++)
		{
			if (i != largestIndex)
			{
				result |= EncodeQuaternionComponent(GetComponent(q, i)) << slot * 10;
				slot++;
			}
		}
		return result | (uint)(largestIndex << 30);
	}

	public static Quaternion DecompressQuaternion(uint compressed)
	{
		int largestIndex = (int)((compressed >> 30) & 3);
		float a = DecodeQuaternionComponent(compressed & 0x3FF);
		float b = DecodeQuaternionComponent((compressed >> 10) & 0x3FF);
		float c = DecodeQuaternionComponent((compressed >> 20) & 0x3FF);
		float largest = MathF.Sqrt(MathF.Max(1f - a * a - b * b - c * c, 0f));
		return (largestIndex switch
		{
			0 => new Quaternion(largest, a, b, c), 
			1 => new Quaternion(a, largest, b, c), 
			2 => new Quaternion(a, b, largest, c), 
			_ => new Quaternion(a, b, c, largest), 
		}).Normalized();
	}

	private static uint EncodeQuaternionComponent(float value)
	{
		return (uint)Math.Clamp(MathF.Round(value / 0.70710677f * 511f) + 511f, 0f, 1022f);
	}

	private static float DecodeQuaternionComponent(uint value)
	{
		return (float)(int)(value - 511) / 511f * 0.70710677f;
	}

	private static float GetComponent(Quaternion q, int index)
	{
		return index switch
		{
			0 => q.X, 
			1 => q.Y, 
			2 => q.Z, 
			_ => q.W, 
		};
	}

	public static byte EncodeToByte(float value, float max)
	{
		return (byte)Math.Clamp(MathF.Round(value / max * 255f), 0f, 255f);
	}

	public static byte EncodeToByte(float value, float min, float max)
	{
		return EncodeToByte(value - min, max - min);
	}

	public static float DecodeFromByte(byte value, float max)
	{
		return (float)(int)value / 255f * max;
	}

	public static float DecodeFromByte(byte value, float min, float max)
	{
		return DecodeFromByte(value, max - min) + min;
	}

	public static ushort EncodeToUshort(float value, float max)
	{
		return (ushort)Math.Clamp(MathF.Round(value / max * 65535f), 0f, 65535f);
	}

	public static ushort EncodeToUshort(float value, float min, float max)
	{
		return EncodeToUshort(value - min, max - min);
	}

	public static float DecodeFromUshort(ushort value, float max)
	{
		return (float)(int)value / 65535f * max;
	}

	public static float DecodeFromUshort(ushort value, float min, float max)
	{
		return DecodeFromUshort(value, max - min) + min;
	}

	public static ushort EncodeVelocity(float v, float max = 100f)
	{
		return (ushort)MathF.Round(Math.Clamp(v / max, -1f, 1f) * 32767f + 32768f);
	}

	public static float DecodeVelocity(ushort enc, float max = 100f)
	{
		return ((float)(int)enc - 32768f) / 32767f * max;
	}

	public static (ushort, ushort) EncodeOctahedral(Vector3 n)
	{
		float length = MathF.Abs(n.X) + MathF.Abs(n.Y) + MathF.Abs(n.Z);
		if (length <= 0f)
		{
			n = Vector3.Back;
		}
		else
		{
			n /= length;
		}
		if (n.Z < 0f)
		{
			float oldX = n.X;
			n.X = (1f - MathF.Abs(n.Y)) * SignNotZero(oldX);
			n.Y = (1f - MathF.Abs(oldX)) * SignNotZero(n.Y);
		}
		ushort item = (ushort)Math.Clamp(MathF.Round((n.X * 0.5f + 0.5f) * 65535f), 0f, 65535f);
		ushort py = (ushort)Math.Clamp(MathF.Round((n.Y * 0.5f + 0.5f) * 65535f), 0f, 65535f);
		return (item, py);
	}

	public static Vector3 DecodeOctahedral(ushort px, ushort py)
	{
		float x = (float)(int)px / 65535f * 2f - 1f;
		float y = (float)(int)py / 65535f * 2f - 1f;
		Vector3 n = new Vector3(x, y, 1f - MathF.Abs(x) - MathF.Abs(y));
		if (n.Z < 0f)
		{
			float oldX = n.X;
			n.X = (1f - MathF.Abs(n.Y)) * SignNotZero(oldX);
			n.Y = (1f - MathF.Abs(oldX)) * SignNotZero(n.Y);
		}
		return n.Normalized();
	}

	private static float SignNotZero(float value)
	{
		if (!(value >= 0f))
		{
			return -1f;
		}
		return 1f;
	}

	public static ulong CompressPosition(Vector3 pos, Vector3 min, Vector3 max)
	{
		uint num = (uint)Math.Clamp(MathF.Round((pos.X - min.X) / (max.X - min.X) * 1048575f), 0f, 1048575f);
		uint y = (uint)Math.Clamp(MathF.Round((pos.Y - min.Y) / (max.Y - min.Y) * 1048575f), 0f, 1048575f);
		uint z = (uint)Math.Clamp(MathF.Round((pos.Z - min.Z) / (max.Z - min.Z) * 1048575f), 0f, 1048575f);
		return num | ((ulong)y << 20) | ((ulong)z << 40);
	}

	public static Vector3 DecompressPosition(ulong compressed, Vector3 min, Vector3 max)
	{
		uint x = (uint)(compressed & 0xFFFFF);
		uint y = (uint)((compressed >> 20) & 0xFFFFF);
		uint z = (uint)((compressed >> 40) & 0xFFFFF);
		return new Vector3(min.X + (float)x / 1048575f * (max.X - min.X), min.Y + (float)y / 1048575f * (max.Y - min.Y), min.Z + (float)z / 1048575f * (max.Z - min.Z));
	}

	public static ulong CompressVelocity(Vector3 vel, float maxSpeed = 100f)
	{
		ushort num = EncodeVelocity(vel.X, maxSpeed);
		ushort y = EncodeVelocity(vel.Y, maxSpeed);
		ushort z = EncodeVelocity(vel.Z, maxSpeed);
		return num | ((ulong)y << 16) | ((ulong)z << 32);
	}

	public static Vector3 DecompressVelocity(ulong compressed, float maxSpeed = 100f)
	{
		ushort enc = (ushort)(compressed & 0xFFFF);
		ushort y = (ushort)((compressed >> 16) & 0xFFFF);
		ushort z = (ushort)((compressed >> 32) & 0xFFFF);
		return new Vector3(DecodeVelocity(enc, maxSpeed), DecodeVelocity(y, maxSpeed), DecodeVelocity(z, maxSpeed));
	}

	public static uint CompressAngularVelocity(Vector3 angVel, float maxAngularSpeed = 10f)
	{
		return EncodeAngular(angVel.X, maxAngularSpeed) | (EncodeAngular(angVel.Y, maxAngularSpeed) << 10) | (EncodeAngular(angVel.Z, maxAngularSpeed) << 20);
	}

	public static Vector3 DecompressAngularVelocity(uint compressed, float maxAngularSpeed = 10f)
	{
		return new Vector3(DecodeAngular(compressed & 0x3FF, maxAngularSpeed), DecodeAngular((compressed >> 10) & 0x3FF, maxAngularSpeed), DecodeAngular((compressed >> 20) & 0x3FF, maxAngularSpeed));
	}

	private static uint EncodeAngular(float value, float max)
	{
		return (uint)Math.Clamp(MathF.Round(Math.Clamp(value / max, -1f, 1f) * 511f) + 511f, 0f, 1022f);
	}

	private static float DecodeAngular(uint value, float max)
	{
		return (float)(int)(value - 511) / 511f * max;
	}
}
