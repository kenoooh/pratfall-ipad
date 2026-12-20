using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class StatsRuntimeComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public StatsConfig[] StatsConfigs;

	[Export(PropertyHint.None, "")]
	public bool ResetOnMissionStart = true;

	[Export(PropertyHint.None, "")]
	public bool LoadSaveToSavegame = true;

	[Export(PropertyHint.None, "")]
	public double ToastShowDuration = 5.0;

	private List<StatsRuntimeBehavior> _behaviors = new List<StatsRuntimeBehavior>();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public List<StatsRuntimeBehavior> GetStatBehaviors()
	{
		return _behaviors;
	}

	public override void _Ready()
	{
		base._Ready();
		StartBehaviors();
	}

	public void OnStart()
	{
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
		StopBehaviors();
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart && ResetOnMissionStart)
		{
			ResetBehaviors();
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		UpdateBehaviors(delta);
	}

	public bool IsUnlocked(StatsConfig config)
	{
		foreach (StatsRuntimeBehavior statsRuntimeBehavior in _behaviors)
		{
			if (statsRuntimeBehavior.StatsConfig == config)
			{
				return statsRuntimeBehavior.IsUnlocked;
			}
		}
		return false;
	}

	public void CheatUnlock(StatsConfig config)
	{
		foreach (StatsRuntimeBehavior statsRuntimeBehavior in _behaviors)
		{
			if (statsRuntimeBehavior.StatsConfig == config)
			{
				statsRuntimeBehavior.SetUnlocked(unlocked: true);
			}
		}
	}

	public void CheatLock(StatsConfig config)
	{
		foreach (StatsRuntimeBehavior statsRuntimeBehavior in _behaviors)
		{
			if (statsRuntimeBehavior.StatsConfig == config)
			{
				statsRuntimeBehavior.SetUnlocked(unlocked: false);
			}
		}
	}

	private void StartBehaviors()
	{
		if (StatsConfigs == null)
		{
			return;
		}
		StatsConfig[] statsConfigs = StatsConfigs;
		foreach (StatsConfig statsConfig in statsConfigs)
		{
			if (!statsConfig.IsValid() || !statsConfig.BehaviorType.IsValid())
			{
				continue;
			}
			StatsRuntimeBehavior behavior = (StatsRuntimeBehavior)statsConfig.BehaviorType.Duplicate();
			_behaviors.Add(behavior);
			behavior.Start(this, statsConfig);
			behavior.OnUnlockedCallback = (Action<StatsRuntimeBehavior>)Delegate.Combine(behavior.OnUnlockedCallback, (Action<StatsRuntimeBehavior>)delegate
			{
				if (this.IsValid() && LoadSaveToSavegame && !BenchmarkMode.IsRequested())
				{
					NetworkComponent networkComponent = Entity.NetworkComponent;
					if (networkComponent.IsValid() && networkComponent.HasAuthority() && statsConfig.IsValid())
					{
						string persistentId = statsConfig.PersistentId;
						if (!SavegameManager.CurrentSavegame.UnlockedStatConfigs.Contains(persistentId))
						{
							SavegameManager.CurrentSavegame.UnlockedStatConfigs.Add(persistentId);
							SavegameManager.CurrentSavegame.NewlyUnlockedStats.Add(persistentId);
							SavegameManager.Save();
							if (statsConfig.ShowToastOnUnlock && ToastUIController.Instance.IsValid())
							{
								string toastUnlockedStatsText = Localization.ToastUnlockedStatsText;
								ToastUIController.Instance.Show(string.Format(toastUnlockedStatsText, TranslationServer.Translate(new StringName(statsConfig.Name))), ToastShowDuration);
							}
							Analytics.Track("Unlock", new AnalyticsUnlock(persistentId, PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, GameModeManager.Instance.GetCurrentModeIndex()));
							if (statsConfig.Achievement.IsValid())
							{
								Game.Platform.UnlockAchievement(statsConfig.Achievement);
							}
						}
					}
				}
			});
		}
		if (LoadSaveToSavegame)
		{
			LoadUnlockedStateFromSavegame();
		}
	}

	private void LoadUnlockedStateFromSavegame()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		foreach (string unlockedStatConfig in SavegameManager.CurrentSavegame.UnlockedStatConfigs)
		{
			StatsConfig config = PersistentIds.GetPersistentId<StatsConfig>(unlockedStatConfig);
			if (config == null || !config.LoadFromSavegame)
			{
				continue;
			}
			foreach (StatsRuntimeBehavior behavior in _behaviors)
			{
				if (behavior.IsValid() && behavior.StatsConfig == config)
				{
					behavior.SetUnlocked(unlocked: true);
				}
			}
		}
	}

	private void UpdateBehaviors(double delta)
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			behavior.Update(delta);
		}
	}

	private void StopBehaviors()
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			behavior.Stop();
		}
	}

	private void ResetBehaviors()
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			behavior.Reset(!LoadSaveToSavegame || !behavior.StatsConfig.LoadFromSavegame);
		}
	}

	public StatsRuntimeBehavior GetStatsRuntimeBehavior(StatsConfig config)
	{
		foreach (StatsRuntimeBehavior behavior in _behaviors)
		{
			if (behavior.StatsConfig == config)
			{
				return behavior;
			}
		}
		return null;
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
		return ComponentType.StatsRuntimeComponent;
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
