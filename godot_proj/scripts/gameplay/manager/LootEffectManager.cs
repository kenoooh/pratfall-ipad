using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class LootEffectManager : Node
{
	public override void _EnterTree()
	{
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
	}

	public override void _ExitTree()
	{
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
	}

	private void OnSettingsSaved()
	{
		if (!NodeInstanceRegistry.Instance.IsValid())
		{
			return;
		}
		List<Node> instances = NodeInstanceRegistry.Instance.GetInstances(typeof(LootEffectComponent));
		if (instances == null || instances.Count == 0)
		{
			return;
		}
		foreach (LootEffectComponent item in instances)
		{
			item.UpdateEffects();
		}
	}
}
