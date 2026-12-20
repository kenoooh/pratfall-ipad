using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class CrownFloatComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D CrownHolder;

	[Export(PropertyHint.None, "")]
	public Node3D Crown;

	[Export(PropertyHint.None, "")]
	public Node3D FakeCrownHolder;

	[Export(PropertyHint.None, "")]
	public Node3D FakeCrown;

	[Export(PropertyHint.None, "")]
	public float FloatHeight = 1f;

	[Export(PropertyHint.None, "")]
	public float FloatSpeed = 1f;

	[Export(PropertyHint.None, "")]
	public float SpinSpeed = -10f;

	[Export(PropertyHint.None, "")]
	public float LoopSpeed = 5f;

	private float _startHeight;

	private float _fakeStartHeight;

	private float _time;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_startHeight = CrownHolder.Position.Z;
		if (FakeCrownHolder.IsValid())
		{
			_fakeStartHeight = FakeCrownHolder.Position.Y;
		}
	}

	public override void _Process(double delta)
	{
		CrownHolder.Rotate(CrownHolder.Basis.Y.Normalized(), LoopSpeed * (float)delta);
		if (FakeCrownHolder.IsValid())
		{
			FakeCrownHolder.Rotate(FakeCrownHolder.Basis.Y.Normalized(), LoopSpeed * (float)delta);
		}
		Crown.Rotate(Crown.Basis.Y.Normalized(), SpinSpeed * (float)delta);
		_time += (float)delta;
		CrownHolder.SetPosition(new Vector3(CrownHolder.Position.X, CrownHolder.Position.Y, _startHeight + Mathf.Sin(_time * FloatSpeed) * FloatHeight));
		if (FakeCrownHolder.IsValid())
		{
			FakeCrownHolder.SetPosition(new Vector3(FakeCrownHolder.Position.X, _fakeStartHeight + Mathf.Sin(_time * FloatSpeed) * FloatHeight, FakeCrownHolder.Position.Z));
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.CrownFloatComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
