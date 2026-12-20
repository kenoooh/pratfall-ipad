using Godot;
using Godot.Collections;

[GlobalClass]
public partial class GameplayTagFilter : Resource
{
	[Export(PropertyHint.None, "")]
	public Array<GameplayTag> HasAllTags = new Array<GameplayTag>();

	[Export(PropertyHint.None, "")]
	public Array<GameplayTag> HasNotTags = new Array<GameplayTag>();

	[Export(PropertyHint.None, "")]
	public Array<GameplayTag> HasAnyTags = new Array<GameplayTag>();
}
