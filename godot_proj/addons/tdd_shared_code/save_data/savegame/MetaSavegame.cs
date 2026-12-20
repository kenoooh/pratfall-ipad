using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;
using MemoryPack;
using MemoryPack.Formatters;
using MemoryPack.Internal;

[MemoryPackable(GenerateType.Object)]
public class MetaSavegame : IMemoryPackable<MetaSavegame>, IMemoryPackFormatterRegister, IFixedSizeMemoryPackable
{
	private static Dictionary<string, Variant> _data = new Dictionary<string, Variant>();

	[MemoryPackOrder(0)]
	public uint GameVersion { get; set; }

	[Preserve]
	static int IFixedSizeMemoryPackable.Size => 1 + Unsafe.SizeOf<uint>();

	public void ApplyJson(string json)
	{
		if (!string.IsNullOrEmpty(json))
		{
			_data = Json.ParseString(json).AsGodotDictionary<string, Variant>();
			ReadFromDict(_data);
		}
	}

	public string ToJson()
	{
		WriteToDict(_data);
		return Json.Stringify(_data);
	}

	public void WriteToDict(Dictionary<string, Variant> data)
	{
		data["GameVersion"] = Variant.From<uint>(GameVersion);
	}

	public void ReadFromDict(Dictionary<string, Variant> data)
	{
		if (data.TryGetValue("GameVersion", out var gameVersion))
		{
			GameVersion = gameVersion.As<uint>();
		}
	}

	static MetaSavegame()
	{
		MemoryPackFormatterProvider.Register<MetaSavegame>();
	}

	[Preserve]
	static void IMemoryPackFormatterRegister.RegisterFormatter()
	{
		if (!MemoryPackFormatterProvider.IsRegistered<MetaSavegame>())
		{
			MemoryPackFormatterProvider.Register(new MemoryPackableFormatter<MetaSavegame>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<MetaSavegame[]>())
		{
			MemoryPackFormatterProvider.Register(new ArrayFormatter<MetaSavegame>());
		}
	}

	[Preserve]
	static void IMemoryPackable<MetaSavegame>.Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref MetaSavegame? value)
	{
		if (value == null)
		{
			writer.WriteNullObjectHeader();
		}
		else
		{
			writer.WriteUnmanagedWithObjectHeader<uint>(1, value.GameVersion);
		}
	}

	[Preserve]
	static void IMemoryPackable<MetaSavegame>.Deserialize(ref MemoryPackReader reader, scoped ref MetaSavegame? value)
	{
		if (!reader.TryReadObjectHeader(out var count))
		{
			value = null;
			return;
		}
		uint __GameVersion;
		if (count == 1)
		{
			if (value != null)
			{
				__GameVersion = value.GameVersion;
				reader.ReadUnmanaged<uint>(out __GameVersion);
				goto IL_006b;
			}
			reader.ReadUnmanaged<uint>(out __GameVersion);
		}
		else
		{
			if (count > 1)
			{
				MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof(MetaSavegame), 1, count);
				return;
			}
			__GameVersion = ((value != null) ? value.GameVersion : 0u);
			if (count != 0)
			{
				reader.ReadUnmanaged<uint>(out __GameVersion);
				_ = 1;
			}
			if (value != null)
			{
				goto IL_006b;
			}
		}
		value = new MetaSavegame
		{
			GameVersion = __GameVersion
		};
		return;
		IL_006b:
		value.GameVersion = __GameVersion;
	}
}
