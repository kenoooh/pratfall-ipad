using System.Collections.Generic;
using System.Diagnostics;
using Godot;

[GlobalClass]
public partial class LifecycleManager : Node
{
	public static LifecycleManager Instance;

	private readonly Queue<ILifecycleHandler> _addCommands = new Queue<ILifecycleHandler>(32);

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Ready()
	{
		base._Ready();
		base.ProcessPriority = int.MinValue;
		base.ProcessPhysicsPriority = int.MinValue;
	}

	public void Register(ILifecycleHandler handler)
	{
		_addCommands.Enqueue(handler);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		ProcessAddCommands();
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		ProcessAddCommands();
	}

	private void ProcessAddCommands()
	{
		while (_addCommands.Count > 0)
		{
			ILifecycleHandler handler = _addCommands.Dequeue();
			if (GodotObject.IsInstanceValid((GodotObject)handler))
			{
				long start = (LifecycleHelper.ProfileEnabled ? Stopwatch.GetTimestamp() : 0);
				handler.OnStart();
				if (LifecycleHelper.ProfileEnabled)
				{
					LifecycleHelper.Record(handler.GetType().Name + ".Start", start);
				}
			}
		}
	}
}
