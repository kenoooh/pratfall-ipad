using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public static class GodotDictSerializableExtensions
{
	public static void WriteList<T>(this Godot.Collections.Dictionary<string, Variant> data, string key, IEnumerable<T> items) where T : IGodotDictSerializable
	{
		Godot.Collections.Array array = new Godot.Collections.Array();
		foreach (T item in items)
		{
			Godot.Collections.Dictionary<string, Variant> itemData = new Godot.Collections.Dictionary<string, Variant>();
			item.WriteToDict(itemData);
			array.Add(itemData);
		}
		data[key] = array;
	}

	public static List<T> ReadList<T>(this Godot.Collections.Dictionary<string, Variant> data, string key, Func<T> create) where T : IGodotDictSerializable
	{
		List<T> result = new List<T>();
		if (!data.TryGetValue(key, out var value) || value.VariantType != Variant.Type.Array)
		{
			return result;
		}
		foreach (Variant entry in value.AsGodotArray())
		{
			if (entry.VariantType == Variant.Type.Dictionary)
			{
				T item = create();
				item.ReadFromDict(entry.AsGodotDictionary<string, Variant>());
				result.Add(item);
			}
		}
		return result;
	}
}
