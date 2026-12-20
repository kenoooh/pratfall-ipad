using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class YarnBallEntity : StaticBody3DEntity, ILifecycleHandler
{
	public static YarnBallEntity Instance;

	public void OnReady()
	{
		Instance = this;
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
