using Godot;

[GlobalClass]
public partial class UISoundTypeMapping : Resource
{
	[Export(PropertyHint.None, "")]
	public UISoundType SoundType;

	[Export(PropertyHint.Range, "0,1")]
	public float Volume = 1f;

	[Export(PropertyHint.None, "")]
	public AudioStream AudioStream;
}
