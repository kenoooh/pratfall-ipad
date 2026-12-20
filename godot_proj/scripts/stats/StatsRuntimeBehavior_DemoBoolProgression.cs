using System;
using System.IO;
using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_DemoBoolProgression : StatsRuntimeBehavior_Bool
{
	[Export(PropertyHint.None, "")]
	public string Filename = "demo_won_no_eating.sav";

	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority() && HasDemoWinState())
		{
			SetUnlocked(unlocked: true);
		}
	}

	protected override void OnUnlocked()
	{
		base.OnUnlocked();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SaveDemoWinState();
		}
	}

	private void SaveDemoWinState()
	{
		using Godot.FileAccess file = Godot.FileAccess.Open("user://save_data/" + Filename, Godot.FileAccess.ModeFlags.Write);
		file?.StoreString("");
	}

	private bool HasDemoWinState()
	{
		try
		{
			return Godot.FileAccess.FileExists(Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "Pratfall Demo\\save_data\\" + Filename));
		}
		catch (Exception)
		{
		}
		return false;
	}
}
