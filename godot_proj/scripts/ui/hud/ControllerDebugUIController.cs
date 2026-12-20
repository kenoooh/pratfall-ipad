using Godot;

[GlobalClass]
public partial class ControllerDebugUIController : UIViewControllerBase
{
	public static ControllerDebugUIController Instance;

	[Export(PropertyHint.None, "")]
	public Button CloseButton;

	[Export(PropertyHint.None, "")]
	public Button ButtonAddGold;

	[Export(PropertyHint.None, "")]
	public Button ButtonGodMod;

	[Export(PropertyHint.None, "")]
	public Button ButtonReviveSelf;

	[Export(PropertyHint.None, "")]
	public Button ButtonUnlockAllVending;

	[Export(PropertyHint.None, "")]
	public Button ButtonClearAllVending;

	[Export(PropertyHint.None, "")]
	public Button ButtonUnlockAllProgression;

	[Export(PropertyHint.None, "")]
	public Button ButtonClearAllProgression;

	[Export(PropertyHint.None, "")]
	public Button ButtonShowRescueVictory;

	[Export(PropertyHint.None, "")]
	public Button ButtonTeleportToStart;

	[Export(PropertyHint.None, "")]
	public Button ButtonTeleportToBiome1End;

	[Export(PropertyHint.None, "")]
	public Button ButtonTeleportToBiome2;

	[Export(PropertyHint.None, "")]
	public Button ButtonTeleportToBiome2End;

	[Export(PropertyHint.None, "")]
	public Button ButtonTeleportToBiome3;

	[Export(PropertyHint.None, "")]
	public Button ButtonTeleportToBiome3End;

	[Export(PropertyHint.None, "")]
	public Button ButtonTeleportToEnd;

	[Export(PropertyHint.None, "")]
	public Button ButtonTeleportDown100;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnFakePlayers;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnFakePlayersFullMesh;

	[Export(PropertyHint.None, "")]
	public Button ButtonTogglePhysicsTicks;

	[Export(PropertyHint.None, "")]
	public Button ButtonClearAllAchievements;

	[Export(PropertyHint.None, "")]
	public Button ButtonUnlockAllAchievements;

	[Export(PropertyHint.None, "")]
	public Button ButtonUnlockParkour;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnTeleporter;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnSproutPod;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnSplashBerry;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnGoldBean;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnBoomStick;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnMegaphone;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnDrillLauncher;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnThumper;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnFlareGun;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnFoamCannon;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnMilk;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnDeepDishPizza;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnSqueakers;

	[Export(PropertyHint.None, "")]
	public Button ButtonSpawnTreasure;

	[Export(PropertyHint.None, "")]
	public StatsConfig ParkourStatsConfig;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneSproutPod;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneSplashBerry;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneGoldBean;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneBoomStick;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneMegaphone;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneDrillLauncher;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneThumper;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneFlareGun;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneFoamCannon;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneMilk;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneDeepDishPizza;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneSqueakers;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneTreasure;

	[Export(PropertyHint.None, "")]
	public PackedScene SceneTeleporter;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Ready()
	{
		base._Ready();
	}

	private void TeleportDown(int depth)
	{
		Player.LocalPlayer.GlobalPosition = new Vector3(0f, Player.LocalPlayer.GlobalPosition.Y - (float)depth, 0f);
	}

	private void TeleportToDepth(int depth, int targetX)
	{
		Player.LocalPlayer.GlobalPosition = new Vector3(targetX, -depth, 0f);
	}

	private void UnlockAllAchievements()
	{
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		for (int i = 0; i < allPersistendIds.Length; i++)
		{
			if (allPersistendIds[i] is StatsConfig statsConfig && statsConfig.Achievement.IsValid())
			{
				Game.Platform.UnlockAchievement(statsConfig.Achievement);
			}
		}
	}

	private void SpawnPackedScene(PackedScene scene)
	{
		Vector3 pos = Player.LocalPlayer.Camera.GlobalPosition + Player.LocalPlayer.Camera.GlobalBasis.Z * -1f;
		(Network.ComponentManager.SpawnNetworkPrefab(scene).RootNode as Node3D).GlobalPosition = pos;
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible || !inputEvent.IsActionReleased(InputActions.UiCancel))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetViewport().SetInputAsHandled();
				OnCloseButtonClicked();
			}
		}, 1uL);
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			UpdateUI();
			InputManager.Instance.RequestShowCursor(this);
		}
		base.Show();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			InputManager.Instance.ReleaseShowCursor(this);
		}
		base.Hide();
	}

	private void UpdateUI()
	{
	}

	private void OnCloseButtonClicked()
	{
		Hide();
	}

	private void UpdatePhysicsTicksButton()
	{
		if (ButtonTogglePhysicsTicks.IsValid())
		{
			ButtonTogglePhysicsTicks.Text = $"Physics Ticks: {Engine.PhysicsTicksPerSecond} (toggle 30 / 60)";
		}
	}
}
