using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class PlayAnimationSimple : Node, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AnimationPlayer AnimationPlayer;

	[Export(PropertyHint.None, "")]
	public StringName Animation;

	public void OnStart()
	{
		AnimationPlayer.Play(Animation);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
