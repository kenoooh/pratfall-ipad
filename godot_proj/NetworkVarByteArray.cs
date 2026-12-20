using System;
using System.Linq;

public class NetworkVarByteArray : NetworkVar<byte[]>
{
	public NetworkVarByteArray(byte[] value = null)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.ByteArray;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.WriteBytesAndSize(new ReadOnlySpan<byte>(base.Value));
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		ReadOnlyMemory<byte> span = reader.ReadBytesAndSize();
		if (_stagedValue == null || _stagedValue.Length != span.Length || _stagedValue == _value)
		{
			_stagedValue = new byte[span.Length];
		}
		span.CopyTo(_stagedValue);
	}

	protected override bool SetValueIfChanged(byte[] value)
	{
		if (_value == value)
		{
			return false;
		}
		if (value != null && _value != null && _value.SequenceEqual(value))
		{
			return false;
		}
		base.HasUnappliedValueChange = true;
		_value = value;
		return true;
	}
}
