using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerHealthComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public ushort MaxArmor = 50;

	private readonly NetworkVarUShort _armorValue = new NetworkVarUShort(0);

	private IEntity __internalEntity;

	public ushort ArmorValue => _armorValue.Value;

	public int CurrentTotalHealth => Entity.HitPointsComponent.CurrentHealth;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_armorValue);
		ResetHealth();
	}

	public void OnStart()
	{
		GameEventBus.OnGameEventReceived += OnOnGameEventReceived;
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnBeforeTakeDamage = (Func<ushort, NetworkComponent, ushort>)Delegate.Combine(hitPointsComponent.OnBeforeTakeDamage, new Func<ushort, NetworkComponent, ushort>(OnBeforeTakeDamage));
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnOnGameEventReceived;
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnBeforeTakeDamage = (Func<ushort, NetworkComponent, ushort>)Delegate.Remove(hitPointsComponent.OnBeforeTakeDamage, new Func<ushort, NetworkComponent, ushort>(OnBeforeTakeDamage));
	}

	public void SetArmor(ushort armor)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_armorValue.Value = armor;
		}
	}

	private void OnOnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart)
		{
			ResetHealth();
			Entity.HitPointsComponent.MarkInvincibleAfterRevive(1f);
		}
	}

	private void ResetHealth()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_armorValue.Value = 0;
			Entity.HitPointsComponent.Heal(150);
		}
	}

	private ushort OnBeforeTakeDamage(ushort damage, NetworkComponent origin)
	{
		if (Entity.NetworkComponent.HasAuthority() && _armorValue.Value > 0)
		{
			if (_armorValue.Value >= damage)
			{
				_armorValue.Value -= damage;
				damage = 0;
			}
			else
			{
				damage -= _armorValue.Value;
				_armorValue.Value = 0;
			}
		}
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Player_Damage, new GameEvent<IEntity, int>(Entity, damage));
		return damage;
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
		return ComponentType.PlayerHealthComponent;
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
