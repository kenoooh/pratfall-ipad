using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class DestroyConditionalComponent : Node, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node Target;

	[ExportGroup("Build", "")]
	[Export(PropertyHint.None, "")]
	public bool DestroyInBuild;

	[Export(PropertyHint.None, "")]
	public bool DestroyInEditor;

	[Export(PropertyHint.None, "")]
	public bool DestroyInDemo;

	[Export(PropertyHint.None, "")]
	public bool DestroyInPlaytest;

	[Export(PropertyHint.None, "")]
	public bool DestroyInDebug;

	[Export(PropertyHint.None, "")]
	public bool DestroyInRelease;

	[Export(PropertyHint.None, "")]
	public bool DestroyInSteam;

	[Export(PropertyHint.None, "")]
	public bool DestroyInNonSteam;

	[ExportGroup("Network", "")]
	[Export(PropertyHint.None, "")]
	public bool DestroyInOfflineMode;

	[Export(PropertyHint.None, "")]
	public bool DestroyInOnline;

	public void OnReady()
	{
		base._Ready();
		if (DestroyInBuild)
		{
			DestroyTarget();
		}
		if (DestroyInRelease)
		{
			DestroyTarget();
		}
		if (DestroyInSteam)
		{
			DestroyTarget();
		}
		if (DestroyInOfflineMode && !Network.LobbyManager.IsSupportingMultiplayer())
		{
			DestroyTarget();
		}
		if (DestroyInOnline && Network.LobbyManager.IsSupportingMultiplayer())
		{
			DestroyTarget();
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	private void DestroyTarget()
	{
		if (Target.IsValid())
		{
			Target.QueueFree();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
