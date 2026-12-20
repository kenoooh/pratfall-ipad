using Godot;

[GlobalClass]
public partial class CCGenericEffect : CCEffect
{
	[Export(PropertyHint.None, "")]
	public bool AllowedInHub;

	[Export(PropertyHint.None, "")]
	public bool AllowedWhileUnconscious;

	public override CCEffectResult Trigger(string username)
	{
		return CrowdControlEffects.OnEffectTriggered(Id, username, DisplayName);
	}

	public override bool CanRun()
	{
		return CrowdControlEffects.CanEffectBeRun(Id, AllowedInHub, AllowedWhileUnconscious);
	}
}
