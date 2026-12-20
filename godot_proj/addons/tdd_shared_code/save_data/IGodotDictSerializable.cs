using Godot;
using Godot.Collections;

public interface IGodotDictSerializable
{
	void WriteToDict(Dictionary<string, Variant> data);

	void ReadFromDict(Dictionary<string, Variant> data);
}
