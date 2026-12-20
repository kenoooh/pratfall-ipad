using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class HalloweenManager : Node3DEntity
{
	public static HalloweenManager Instance;

	[Export(PropertyHint.File, "*.tscn")]
	public string HalloweenHubScenePath;

	[Export(PropertyHint.File, "*.tscn")]
	public string PumpkinBallScenePath;

	[Export(PropertyHint.File, "*.mp3,*.ogg,*.wav")]
	public string NightAmbiencePath;

	[Export(PropertyHint.None, "")]
	public AudioClip UnlockSound;

	[Export(PropertyHint.None, "")]
	public CosmeticConfig PumpkinHitCosmetic;

	[Export(PropertyHint.None, "")]
	public Node3D PumpkinBallSpawnPoint;

	[Export(PropertyHint.None, "")]
	public Node3D NormalDirectionalLight;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer AmbiencePlayer;

	private NetworkVarBool _isHalloweenEvent = new NetworkVarBool();

	private HashSet<int> _pumpkinHitIds = new HashSet<int>();

	public bool IsEventInProgress
	{
		get
		{
			if (_isHalloweenEvent.Value)
			{
				return !SeasonalEvents.AreEventsDisabledByCommandLine();
			}
			return false;
		}
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Ready()
	{
		base._Ready();
		_pumpkinHitIds.Clear();
		base.NetworkComponent.RegisterVar(_isHalloweenEvent);
		_isHalloweenEvent.OnValueChanged += delegate(bool b)
		{
			if (b && !SeasonalEvents.AreEventsDisabledByCommandLine())
			{
				StartEvent();
			}
		};
		if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority() && IsHalloweenEvent())
		{
			_isHalloweenEvent.Value = true;
		}
	}

	public void RegisterPumpkinHit(int id)
	{
		if (_pumpkinHitIds.Contains(id))
		{
			ClearPumpkinHits();
		}
		_pumpkinHitIds.Add(id);
		if (_pumpkinHitIds.Count == 3 && !PumpkinHitCosmetic.IsLocallyUnlocked())
		{
			UnlockCosmetic(PumpkinHitCosmetic);
		}
	}

	public void ClearPumpkinHits()
	{
		_pumpkinHitIds.Clear();
	}

	public void UnlockCosmetic(CosmeticConfig cosmetic)
	{
		if (!cosmetic.IsLocallyUnlocked())
		{
			SavegameManager.CurrentSavegame.NewlyUnlockedStats.Add(cosmetic.PersistentId);
			SavegameManager.CurrentSavegame.UnlockedVendingMachineCosmetics.Add(cosmetic.PersistentId);
			SavegameManager.Save();
			Analytics.Track("HalloweenUnlock", new AnalyticsHalloweenUnlock(cosmetic.PersistentId));
			ToastUIController.Instance.ShowPrice(cosmetic.GetDisplayName());
			UnlockSound.Play();
		}
	}

	public static bool IsHalloweenEvent()
	{
		return SeasonalEvents.IsActive(SeasonalEvent.Halloween);
	}

	private void StartEvent()
	{
		AudioStream nightAmbience = SeasonalEvents.LoadContent<AudioStream>(NightAmbiencePath);
		if (nightAmbience.IsValid() && AmbiencePlayer.IsValid())
		{
			AmbiencePlayer.Stream = nightAmbience;
			AmbiencePlayer.Play();
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				PackedScene packedScene = SeasonalEvents.LoadContent<PackedScene>(HalloweenHubScenePath);
				if (packedScene.IsValid())
				{
					if (NormalDirectionalLight.IsValid())
					{
						NormalDirectionalLight.Visible = false;
					}
					Node3D node3D = packedScene.Instantiate<Node3D>(PackedScene.GenEditState.Disabled);
					AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
					GraphicsProfile.ApplyToHalloweenScene(node3D);
					if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
					{
						PackedScene packedScene2 = SeasonalEvents.LoadContent<PackedScene>(PumpkinBallScenePath);
						if (packedScene2.IsValid())
						{
							NetworkSpawnResult networkSpawnResult = Network.ComponentManager.SpawnNetworkPrefab(packedScene2);
							if (networkSpawnResult.IsValid() && networkSpawnResult.RootNode is Node3D node3D2)
							{
								node3D2.GlobalPosition = PumpkinBallSpawnPoint.GlobalPosition;
								node3D2.GlobalRotation = PumpkinBallSpawnPoint.GlobalRotation;
							}
						}
					}
				}
			}
		}, 1uL);
	}
}
