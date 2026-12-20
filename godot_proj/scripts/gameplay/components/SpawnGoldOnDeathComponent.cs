using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class SpawnGoldOnDeathComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Vector2I AmountRange = new Vector2I(20, 30);

	[Export(PropertyHint.None, "")]
	public Node3D SpawnPoint;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(OnDeath));
	}

	public void OnDestroy()
	{
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Remove(deathComponent.OnDeath, new Action(OnDeath));
	}

	private void OnDeath()
	{
		if (!Entity.NetworkComponent.IsValid() || Entity.NetworkComponent.HasAuthority())
		{
			int amount = ((!Entity.ChunkEntityComponent.IsValid()) ? new Pcg32(GD.Randi()) : new Pcg32(Entity.ChunkEntityComponent.GetEntityId())).Next(AmountRange.X, AmountRange.Y);
			for (int i = 0; i < amount; i++)
			{
				GoldManager.Instance.SpawnGoldAt(SpawnPoint.GlobalPosition, Vector3.Up, 2f);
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
		return ComponentType.SpawnGoldOnDeathComponent;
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
