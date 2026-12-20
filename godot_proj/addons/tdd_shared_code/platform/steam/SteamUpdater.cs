#if !IOS && !DISABLE_STEAMWORKS
using Godot;
using Steamworks;

public partial class SteamUpdater : Node
{
	public static SteamUpdater Instance;

	private bool _hasChanges;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	public override void _Process(double delta)
	{
		try
		{
			if (SteamClient.IsValid)
			{
				SteamClient.RunCallbacks();
				if (_hasChanges && SteamUserStats.StoreStats())
				{
					_hasChanges = false;
				}
			}
		}
		catch
		{
		}
	}

	public void SetHasChangesFlag()
	{
		_hasChanges = true;
	}
}

#endif
