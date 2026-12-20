using Godot;

[GlobalClass]
public partial class AudioClip : Resource
{
	[Export(PropertyHint.None, "")]
	public AudioStream[] AudioStreams;

	[Export(PropertyHint.None, "")]
	public float UnitSize = 10f;

	[Export(PropertyHint.None, "")]
	public float Volume = 1f;

	[Export(PropertyHint.None, "")]
	public StringName BusName = new StringName("Effects");

	[Export(PropertyHint.None, "")]
	public float MaxDB = 3f;

	[Export(PropertyHint.None, "")]
	public Vector2 PitchRange = new Vector2(1f, 1f);

	[Export(PropertyHint.None, "")]
	public float PanningStrength = 1f;

	[Export(PropertyHint.None, "")]
	public bool Is1D;

	[Export(PropertyHint.None, "")]
	public int MaxConcurrent = -1;

	[Export(PropertyHint.None, "")]
	public bool UseDelay;

	[Export(PropertyHint.None, "")]
	public Vector2 RandomDelay = Vector2.Zero;

	public int lastIndex;
}
