using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerHealthDrainComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float HealthDrainPerSecondLow = 0.2f;

	[Export(PropertyHint.None, "")]
	public float HealthDrainPerSecondHigh = 0.5f;

	private float _drainAmount;

	private CustomGameSettingsOffLowHigh _drainFrequency;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		if (this.IsValid())
		{
			_drainFrequency = CustomGameManager.GetGameSettings(CustomGameSettings.HealthDrain, CustomGameSettingsOffLowHigh.Off);
		}
	}

	public override void _Process(double delta)
	{
		if ((!PlayerManager.Instance.IsValid() || !PlayerManager.Instance.AreAllPlayersPaused) && Entity.NetworkComponent.HasAuthority() && !Entity.DeathComponent.IsDead() && _drainFrequency != CustomGameSettingsOffLowHigh.Off)
		{
			float amount = HealthDrainPerSecondLow;
			if (_drainFrequency == CustomGameSettingsOffLowHigh.High)
			{
				amount = HealthDrainPerSecondHigh;
			}
			_drainAmount += (float)delta * amount;
			if (_drainAmount >= 1f)
			{
				_drainAmount--;
				Entity.HitPointsComponent.TakeDamage(1, Entity.NetworkComponent, bypassBeforeTakeDamage: true);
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
		return ComponentType.PlayerHealthDrainComponent;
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
