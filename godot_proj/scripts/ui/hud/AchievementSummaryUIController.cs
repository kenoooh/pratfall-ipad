using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class AchievementSummaryUIController : MarginContainer, ILifecycleHandler
{
	public static AchievementSummaryUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control List;

	[Export(PropertyHint.None, "")]
	public PackedScene EntryScene;

	private List<StatsConfig> _currentUnlockedStats = new List<StatsConfig>();

	private List<Control> _spawnedEntries = new List<Control>();

	public void OnReady()
	{
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Stats_Unlocked)
		{
			GameEvent<StatsConfig, StatsRuntimeComponent> data = (GameEvent<StatsConfig, StatsRuntimeComponent>)(object)eventData;
			if (data.Value2.Entity == Player.LocalPlayer)
			{
				_currentUnlockedStats.Add(data.Value1);
			}
		}
	}

	public void UpdateUI()
	{
		foreach (Control spawnedEntry in _spawnedEntries)
		{
			spawnedEntry.QueueFree();
		}
		_spawnedEntries.Clear();
		foreach (StatsConfig stats in _currentUnlockedStats)
		{
			if (stats.ShowToastOnUnlock)
			{
				AchievementSummaryEntryControl control = (AchievementSummaryEntryControl)EntryScene.Instantiate(PackedScene.GenEditState.Disabled);
				control.Icon.Texture = stats.Icon;
				control.Title.Text = stats.Name;
				List.AddChild(control, forceReadableName: false, InternalMode.Disabled);
				_spawnedEntries.Add(control);
			}
		}
		_currentUnlockedStats.Clear();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
