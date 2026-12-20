using Godot;

[GlobalClass]
public partial class CCGenericEffectGiveItem : CCGenericEffect
{
	[Export(PropertyHint.None, "")]
	public PackedScene ItemScene;

	public override CCEffectResult Trigger(string username)
	{
		return CrowdControlEffects.OnEffectTriggeredGiveItem(Id, ItemScene, username, DisplayName);
	}
}
