using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class RandomBarkComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioClip BarkSound;

	[Export(PropertyHint.None, "")]
	public Vector2 BarkDelay = new Vector2(3f, 8f);

	private float _barkTimer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_barkTimer = (float)GD.RandRange(BarkDelay.X, BarkDelay.Y);
	}

	public override void _Process(double delta)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (!Entity.DeathComponent.IsDead())
		{
			_barkTimer -= (float)delta;
			if (_barkTimer <= 0f)
			{
				_barkTimer = (float)GD.RandRange(BarkDelay.X, BarkDelay.Y);
				BarkSound.Play(root.GlobalPosition);
			}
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
		return ComponentType.RandomBarkComponent;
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
