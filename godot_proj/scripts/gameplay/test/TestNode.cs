using System.Runtime.CompilerServices;
using Godot;

public partial class TestNode : Node, ILifecycleHandler
{
	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public void OnEnterTree()
	{
	}

	public void OnStart()
	{
	}

	public void OnReady()
	{
	}

	public override void _Process(double delta)
	{
	}

	public override void _PhysicsProcess(double delta)
	{
	}

	public void OnExitTree()
	{
	}

	public void OnDestroy()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
