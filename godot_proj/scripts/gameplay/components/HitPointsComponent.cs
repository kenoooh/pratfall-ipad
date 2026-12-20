using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class HitPointsComponent : Node, IComponent, ILifecycleHandler
{
	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public ushort MaxHitPoints = 100;

	[Export(PropertyHint.None, "")]
	public bool HasInfiniteHitPoints;

	[Export(PropertyHint.None, "")]
	public ushort StartHitPoints = 100;

	[Export(PropertyHint.None, "")]
	public double TimeUntilDeath = 3.0;

	[Export(PropertyHint.None, "")]
	public bool IsNetworked = true;

	[Export(PropertyHint.None, "")]
	public float InvincibilityTimeAfterRevive = -1f;

	public Action<ushort, NetworkComponent> OnHitPointsChange;

	public Func<ushort, NetworkComponent, ushort> OnBeforeTakeDamage;

	public Func<ushort, ushort> OnBeforeHeal;

	public Action<ushort> OnOverHeal;

	public Action OnHealFull;

	private NetworkVarUShort _currentHitPoints;

	private bool _isDead;

	private double _passedDeathTime;

	private double _lastReviveTime;

	private IEntity __internalEntity;

	public int CurrentHealth => _currentHitPoints.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public virtual void OnReady()
	{
		SetProcess(enable: false);
		_currentHitPoints = new NetworkVarUShort(StartHitPoints);
		_currentHitPoints.OnValueChanged += delegate
		{
		};
		if (IsNetworked)
		{
			Entity.NetworkComponent.RegisterVar(_currentHitPoints, NetworkMessageSendOption.Unreliable);
			NetworkComponent networkComponent = Entity.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEvent));
		}
		else
		{
			_currentHitPoints.EmitNetworkComponentError = false;
		}
		if (InvincibilityTimeAfterRevive > 0f)
		{
			DeathComponent deathComponent = Entity.DeathComponent;
			deathComponent.OnResurrect = (Action)Delegate.Combine(deathComponent.OnResurrect, (Action)delegate
			{
				_lastReviveTime = Time.GetTicksMsec();
			});
		}
	}

	public virtual void OnDestroy()
	{
		if (IsNetworked)
		{
			NetworkComponent networkComponent = Entity.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEvent));
		}
	}

	public void MarkInvincibleAfterRevive(float durationOffset)
	{
		_lastReviveTime = (float)Time.GetTicksMsec() + durationOffset;
	}

	private void OnNetworkEvent(ushort id, NetworkFrameEvent data)
	{
		switch (id)
		{
		case 107:
			if (Entity.NetworkComponent.HasAuthority())
			{
				NetworkDamageEvent damageEvent3 = data.GetEvent<NetworkDamageEvent>();
				TakeDamage(damageEvent3.Damage, Network.ComponentManager.GetNetworkComponent(damageEvent3.NetId));
			}
			break;
		case 112:
		{
			NetworkDamageEvent damageEvent2 = data.GetEvent<NetworkDamageEvent>();
			OnHitPointsChange?.Invoke(damageEvent2.Damage, Network.ComponentManager.GetNetworkComponent(damageEvent2.NetId));
			break;
		}
		}
	}

	public override void _Process(double delta)
	{
		_passedDeathTime += delta;
		CheckDeath();
	}

	private void CheckDeath()
	{
		if (_passedDeathTime >= TimeUntilDeath)
		{
			Entity.DeathComponent.Kill();
			_isDead = true;
			StopDeathCountdown();
		}
	}

	public void RequestDamage(ushort damage, NetworkComponent origin = null)
	{
		if (IsNetworked && !Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(107, new NetworkDamageEvent(damage, origin.IsValid() ? origin.NetworkId : NetworkId.Invalid), NetworkMessageSendOption.Reliable, "Constants.EventIdTakeDamage");
		}
		else
		{
			TakeDamage(damage, origin);
		}
	}

	public bool IsCurrentlyInvincible()
	{
		if (InvincibilityTimeAfterRevive > 0f && (double)Time.GetTicksMsec() < _lastReviveTime + (double)(InvincibilityTimeAfterRevive * 1000f))
		{
			return true;
		}
		return false;
	}

	public void TakeDamage(ushort damage, NetworkComponent origin = null, bool bypassBeforeTakeDamage = false)
	{
		if ((IsNetworked && !Entity.NetworkComponent.HasAuthority()) || IsCurrentlyInvincible())
		{
			return;
		}
		if (!bypassBeforeTakeDamage && OnBeforeTakeDamage != null)
		{
			damage = OnBeforeTakeDamage(damage, origin);
		}
		if (_currentHitPoints.Value == 0 || damage == 0 || _isDead || HasInfiniteHitPoints)
		{
			return;
		}
		ushort hitPoints = _currentHitPoints.Value;
		if (damage >= hitPoints)
		{
			hitPoints = 0;
			StartDeathCountdown();
		}
		else
		{
			hitPoints -= damage;
		}
		_currentHitPoints.Value = hitPoints;
		OnHitPointsChange?.Invoke(hitPoints, origin);
		if (GetEntity<Node>() == Player.LocalPlayer)
		{
			if (hitPoints == 0)
			{
				VibrationHelper.Vibrate(1f, 1f, 0.4f);
			}
			else
			{
				float strength = Mathf.Clamp((float)(int)damage * 2f / (float)(int)MaxHitPoints, 0.3f, 1f);
				VibrationHelper.Vibrate(strength * 0.6f, strength, 0.25f);
			}
		}
		if (IsNetworked)
		{
			Entity.NetworkComponent.SendEvent(112, new NetworkDamageEvent(hitPoints, origin.IsValid() ? origin.NetworkId : NetworkId.Invalid), NetworkMessageSendOption.Reliable, "Constants.EventIdTookDamage");
		}
	}

	public void Heal(ushort heal)
	{
		if (IsNetworked && !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (OnBeforeHeal != null)
		{
			heal = OnBeforeHeal(heal);
		}
		if (_currentHitPoints.Value == MaxHitPoints || heal == 0 || HasInfiniteHitPoints)
		{
			if (heal > 0)
			{
				OnOverHeal?.Invoke(heal);
			}
			return;
		}
		_isDead = false;
		ushort hitPoints = _currentHitPoints.Value;
		if (heal >= MaxHitPoints - hitPoints)
		{
			ushort over = (ushort)(heal - (MaxHitPoints - hitPoints));
			hitPoints = MaxHitPoints;
			OnOverHeal?.Invoke(over);
		}
		else
		{
			hitPoints += heal;
		}
		StopDeathCountdown();
		_currentHitPoints.Value = hitPoints;
		OnHitPointsChange?.Invoke(hitPoints, null);
		if (IsNetworked)
		{
			Entity.NetworkComponent.SendEvent(112, new NetworkDamageEvent(hitPoints, NetworkId.Invalid), NetworkMessageSendOption.Reliable, "Constants.EventIdTookDamage");
		}
	}

	public void HealFull()
	{
		if (IsNetworked && !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		OnHealFull?.Invoke();
		if (_currentHitPoints.Value != MaxHitPoints && !HasInfiniteHitPoints)
		{
			_isDead = false;
			StopDeathCountdown();
			_currentHitPoints.Value = MaxHitPoints;
			OnHitPointsChange?.Invoke(MaxHitPoints, null);
			if (IsNetworked)
			{
				Entity.NetworkComponent.SendEvent(112, new NetworkDamageEvent(MaxHitPoints, NetworkId.Invalid), NetworkMessageSendOption.Reliable, "Constants.EventIdTookDamage");
			}
		}
	}

	public ushort GetHitPoints()
	{
		return _currentHitPoints.Value;
	}

	public bool IsDead()
	{
		return _isDead;
	}

	public float GetNormalizedHitPoints()
	{
		if (HasInfiniteHitPoints)
		{
			return 1f;
		}
		return Mathf.Clamp((float)(int)_currentHitPoints.Value / (float)(int)MaxHitPoints, 0f, 1f);
	}

	private void StartDeathCountdown()
	{
		_passedDeathTime = 0.0;
		SetProcess(enable: true);
		CheckDeath();
	}

	private void StopDeathCountdown()
	{
		_passedDeathTime = 0.0;
		SetProcess(enable: false);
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
		return ComponentType.HitPointsComponent;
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
