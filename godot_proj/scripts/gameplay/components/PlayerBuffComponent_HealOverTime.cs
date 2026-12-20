using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerBuffComponent_HealOverTime : PlayerBuffComponentBase, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public ushort HealAmount = 1;

	[Export(PropertyHint.None, "")]
	public float HealInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip HealSound;

	private float _localTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		RegisterNetworkVars(Entity);
	}

	public void OnStart()
	{
		RegisterEvents();
	}

	public void OnDestroy()
	{
		UnregisterEvents();
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (!base.IsEnabled || !Entity.NetworkComponent.HasAuthority() || Entity.DeathComponent.IsDead())
		{
			return;
		}
		_localTime += (float)delta;
		if (_localTime >= HealInterval)
		{
			_localTime -= HealInterval;
			if (Entity.HitPointsComponent.CurrentHealth < Entity.HitPointsComponent.MaxHitPoints)
			{
				RigidBody3D root = Entity as RigidBody3D;
				HealSound.Play(root.GlobalPosition);
			}
			Entity.HitPointsComponent.Heal(HealAmount);
		}
	}

	protected override void OnEffectStart()
	{
	}

	protected override void OnEffectEnd()
	{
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
		return ComponentType.PlayerBuffComponent_HealOverTime;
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
