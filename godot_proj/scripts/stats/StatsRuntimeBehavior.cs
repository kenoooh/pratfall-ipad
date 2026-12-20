using System;
using Godot;

[Tool]
[GlobalClass]
public abstract partial class StatsRuntimeBehavior : Resource
{
	public StatsConfig StatsConfig;

	public StatsRuntimeComponent StatsRuntimeComponent;

	public Action<StatsRuntimeBehavior> OnUnlockedCallback;

	private NetworkVarBool _isUnlocked = new NetworkVarBool();

	public bool IsUnlocked => _isUnlocked.Value;

	public void Start(StatsRuntimeComponent cmp, StatsConfig config)
	{
		StatsRuntimeComponent = cmp;
		StatsConfig = config;
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_isUnlocked);
		_isUnlocked.OnValueChanged += delegate(bool newUnlocked)
		{
			if (newUnlocked)
			{
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Unlocked, new GameEvent<StatsConfig, StatsRuntimeComponent>(StatsConfig, StatsRuntimeComponent));
				OnUnlockedCallback?.Invoke(this);
				OnUnlocked();
			}
		};
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
		OnStart();
	}

	public void Update(double delta)
	{
		OnUpdate(delta);
	}

	public void Stop()
	{
		OnStop();
		StatsRuntimeComponent = null;
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	public void Reset(bool clearUnlockedToo = true)
	{
		if (clearUnlockedToo && StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_isUnlocked.Value = false;
		}
		OnReset();
	}

	public void SetUnlocked(bool unlocked)
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			OnSetUnlocked(unlocked);
			_isUnlocked.Value = unlocked;
		}
	}

	protected virtual void OnSetUnlocked(bool unlocked)
	{
	}

	public void CheckUnlock()
	{
		if ((!StatsConfig.CanUnlockInHub && WorldEntity.Instance.IsHub) || CustomGameManager.IsCustomMode() || (CustomGameManager.IsProgressionMode() && !StatsConfig.CanUnlockInProgressionMode))
		{
			return;
		}
		if (GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig gamemode = GameModeManager.Instance.GetCurrentMode();
			if (gamemode.IsValid() && ((!StatsConfig.CanUnlockInStoryMode && gamemode.ModeType == GameModeType.Default) || (!StatsConfig.CanUnlockInChallengeMode && gamemode.ModeType == GameModeType.Speedrun)))
			{
				return;
			}
		}
		if (CanUnlock())
		{
			SetUnlocked(unlocked: true);
		}
	}

	protected bool HasAuthority()
	{
		return StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority();
	}

	protected bool CanProgress()
	{
		if (CustomGameManager.IsCustomMode() && !StatsConfig.AllowProgressInCustomMode)
		{
			return false;
		}
		return true;
	}

	protected virtual void OnReset()
	{
	}

	protected virtual void OnUnlocked()
	{
	}

	protected virtual bool CanUnlock()
	{
		return false;
	}

	protected virtual void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnUpdate(double delta)
	{
	}

	protected virtual void OnStop()
	{
	}

	public virtual bool GetProgress(out float current, out float max)
	{
		current = 0f;
		max = 0f;
		return false;
	}
}
