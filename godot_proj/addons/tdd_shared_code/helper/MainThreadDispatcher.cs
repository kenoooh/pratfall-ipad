#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Concurrent;
using Godot;

public partial class MainThreadDispatcher : Node
{
	public static MainThreadDispatcher Instance;

	private readonly ConcurrentQueue<Action> _actions = new ConcurrentQueue<Action>();

	private readonly ConcurrentQueue<Action> _physicsActions = new ConcurrentQueue<Action>();

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		SetProcess(enable: true);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		try
		{
			Action action;
			while (_actions.TryDequeue(out action))
			{
				action();
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		try
		{
			Action action;
			while (_physicsActions.TryDequeue(out action))
			{
				action();
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public void Enqueue(Action action)
	{
		_actions.Enqueue(action);
	}

	public void EnqueuePhysics(Action action)
	{
		_physicsActions.Enqueue(action);
	}

	public void Clear()
	{
		_actions.Clear();
		_physicsActions.Clear();
	}
}
