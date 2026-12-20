using System.Text.Json.Serialization;

public struct NetworkId(uint id = 0u)
{
	public static readonly NetworkId Invalid = new NetworkId(0u);

	public const uint SceneObjectMask = 2147483648u;

	public const uint SceneObjectValueMask = 2147483647u;

	public const int RuntimeOwnerShift = 23;

	public const uint RuntimeOwnerMask = 2139095040u;

	public const uint RuntimeSequenceMask = 8388607u;

	public const uint MaxRuntimeOwnerId = 254u;

	public const uint MaxRuntimeSequence = 8388607u;

	public uint Id = id;

	[JsonIgnore]
	public NetworkComponent NetworkComponent
	{
		get
		{
			return Network.ComponentManager.GetNetworkComponent(Id);
		}
		set
		{
			Id = value?.NetworkId ?? Invalid;
		}
	}

	public static NetworkId CreateRuntimeNetworkId(byte ownerId, uint sequence)
	{
		if (ownerId == 0 || (uint)ownerId > 254u)
		{
			return Invalid;
		}
		if (sequence == 0 || sequence > 8388607)
		{
			return Invalid;
		}
		uint networkId = (uint)(ownerId << 23) | sequence;
		if (IsSceneNetworkId(networkId))
		{
			return Invalid;
		}
		return new NetworkId(networkId);
	}

	public static NetworkId CreateSceneNetworkId(uint stableValue)
	{
		uint value = stableValue & 0x7FFFFFFF;
		if (value == 0)
		{
			value = 1u;
		}
		return new NetworkId(0x80000000u | value);
	}

	public static bool IsSceneNetworkId(uint id)
	{
		return (id & 0x80000000u) != 0;
	}

	public static bool IsRuntimeNetworkId(uint id)
	{
		if (id != 0)
		{
			return !IsSceneNetworkId(id);
		}
		return false;
	}

	public static byte GetRuntimeOwnerId(uint id)
	{
		if (!IsRuntimeNetworkId(id))
		{
			return 0;
		}
		return (byte)((id & 0x7F800000) >> 23);
	}

	public static uint GetRuntimeSequence(uint id)
	{
		if (!IsRuntimeNetworkId(id))
		{
			return 0u;
		}
		return id & 0x7FFFFF;
	}

	public bool IsValid()
	{
		return Id != Invalid.Id;
	}

	public bool IsScene()
	{
		return IsSceneNetworkId(Id);
	}

	public bool IsRuntime()
	{
		return IsRuntimeNetworkId(Id);
	}

	public static bool operator ==(NetworkId left, NetworkId right)
	{
		return left.Id == right.Id;
	}

	public static bool operator !=(NetworkId left, NetworkId right)
	{
		return !(left == right);
	}

	public override bool Equals(object obj)
	{
		if (obj is NetworkId other)
		{
			return this == other;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	public override string ToString()
	{
		return Id.ToString();
	}

	public static implicit operator NetworkId(uint value)
	{
		return new NetworkId(value);
	}

	public static implicit operator uint(NetworkId networkId)
	{
		return networkId.Id;
	}
}
