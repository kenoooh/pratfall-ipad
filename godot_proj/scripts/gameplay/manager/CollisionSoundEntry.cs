using Godot;

[GlobalClass]
public partial class CollisionSoundEntry : Resource
{
	[Export(PropertyHint.None, "")]
	public GameplayTag Tag1;

	[Export(PropertyHint.None, "")]
	public GameplayTag Tag2;

	[Export(PropertyHint.None, "")]
	public AudioStream Sound;
}
