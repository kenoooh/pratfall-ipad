using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class BossHealthComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public int HealthPerPlayer = 200;

	private bool _isTriggered;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		int playerCount = PlayerManager.Instance.GetAllPlayer().Count;
		Entity.HitPointsComponent.MaxHitPoints = (ushort)(HealthPerPlayer * playerCount);
		Entity.HitPointsComponent.StartHitPoints = (ushort)(HealthPerPlayer * playerCount);
	}

	public void OnStart()
	{
		Trigger.BodyEntered += TriggerOnBodyEntered;
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			PlayerHudController.Instance.BossHealthBar.Visible = false;
		});
	}

	public void OnDestroy()
	{
		if (PlayerHudController.Instance.IsValid())
		{
			PlayerHudController.Instance.BossHealthBar.Visible = false;
		}
	}

	private void TriggerOnBodyEntered(Node3D body)
	{
		if (_isTriggered || !(body is Player))
		{
			return;
		}
		_isTriggered = true;
		PlayerHudController.Instance.BossHealthBar.SetTargetEntity(Entity);
		PlayerHudController.Instance.BossHealthBar.Visible = true;
		PlayerHudController.Instance.BossHealthBar.Label.Text = Localization.EnemyEvilYarnball;
		PlayerHudController.Instance.BossHealthBar.Modulate = Colors.Transparent;
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				PlayerHudController.Instance.BossHealthBar.Modulate = Colors.Transparent.Lerp(Colors.White, p);
			}
		}, null, 0.5);
		PlayerHudController.Instance.BossHealthBar.AnimateSize(800f, 2000f, 5f);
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
		return ComponentType.BossHealthComponent;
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
