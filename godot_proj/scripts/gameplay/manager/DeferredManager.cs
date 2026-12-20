using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class DeferredManager : Node
{
	private struct ScheduledDestroyTarget
	{
		public double Time;

		public Node Target;
	}

	public static DeferredManager Instance;

	private readonly StringName _methodName = new StringName("Invoke");

	private readonly List<ScheduledDestroyTarget> _timedDestroy = new List<ScheduledDestroyTarget>(16);

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		for (int i = _timedDestroy.Count - 1; i >= 0; i--)
		{
			ScheduledDestroyTarget item = _timedDestroy[i];
			item.Time -= delta;
			if (item.Time <= 0.0)
			{
				if (item.Target.IsValid())
				{
					item.Target.QueueFree();
				}
				_timedDestroy.RemoveAt(i);
			}
			else
			{
				_timedDestroy[i] = item;
			}
		}
	}

	public void ScheduleDestroy(double time, Node target)
	{
		_timedDestroy.Add(new ScheduledDestroyTarget
		{
			Time = time,
			Target = target
		});
	}

	public void Schedule(Action action)
	{
		CallDeferred(_methodName, Callable.From(action));
	}

	private void Invoke(Callable action)
	{
		try
		{
			action.Call();
		}
		catch
		{
		}
	}
}
