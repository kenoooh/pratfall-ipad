using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerHonkComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D SoundPlayer;

	[Export(PropertyHint.None, "")]
	public float VisibleThroughWallDuration = 5f;

	[Export(PropertyHint.None, "")]
	public float VisibleThroughWallAfterBiomeReachDuration = 10f;

	[Export(PropertyHint.None, "")]
	public float BarkDelay = 2f;

	[Export(PropertyHint.None, "")]
	public float PlayerMarkerDuration = 5f;

	[Export(PropertyHint.None, "")]
	public float PlayerMarkerMinDistance = 10f;

	[Export(PropertyHint.None, "")]
	public HudMarkerComponent PlayerHonkMarker;

	private JobHandle _barkJob;

	private int _lastDepth;

	private JobHandle _showMarkerJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		Job.Cancel(ref _barkJob);
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 123)
		{
			Honk(eventData.GetEvent<NetworkEventFloat>().Value);
		}
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (Input.IsActionJustPressed(InputActions.Honk) && !InputHelper.IsTrailerCameraActive() && !Entity.DeathComponent.IsDead() && !InputManager.IsCursorVisible)
		{
			DoHonk(VisibleThroughWallDuration);
		}
		int depth = Mathf.RoundToInt(0f - GetEntity<Node3D>().GlobalPosition.Y);
		if (_lastDepth < depth)
		{
			int indexForDepthPosition = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(new Vector3I(0, -_lastDepth - 3, 0));
			int nowIndex = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(new Vector3I(0, -depth - 3, 0));
			if (indexForDepthPosition != nowIndex && CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default) != CustomGameSettingsBiomeLength.Infinite)
			{
				DoHonk(VisibleThroughWallAfterBiomeReachDuration);
			}
			_lastDepth = depth;
		}
	}

	public void DoHonk(float duration)
	{
		Entity.PlayerCatchComponent.ClearCatchToggle();
		Entity.PlayerHandSlotComponent.SetCurrentSlot(Entity.PlayerHandSlotComponent.HornSlot);
		Honk(duration);
		Entity.NetworkComponent.SendEvent(123, new NetworkEventFloat(duration), NetworkMessageSendOption.Reliable, "Constants.EventIdHonk");
	}

	private void Honk(float duration)
	{
		SoundPlayer.Play();
		HandleLocalPlayerMarker();
		BiomeFlagPoleComponent nextInactiveFlag = GetNextInactiveBiomeFlag(GetCurrentPlayerBiomeMapping());
		if (!nextInactiveFlag.IsValid())
		{
			return;
		}
		nextInactiveFlag.ShowThroughWallFor(duration);
		Job.Cancel(ref _barkJob);
		_barkJob = WaitJob.Create(delegate
		{
			if (this.IsValid() && nextInactiveFlag.IsValid() && WorldEntity.Instance.IsValid())
			{
				WorldEntity.Instance.DogBarkComponent.PlayBarkAt(nextInactiveFlag.GlobalPosition);
			}
		}, BarkDelay);
	}

	private void HandleLocalPlayerMarker()
	{
		Node3D root = GetEntity<Node3D>();
		if (!Player.LocalPlayer.IsValid() || !(Player.LocalPlayer.GlobalPosition.DistanceSquaredTo(root.GlobalPosition) > PlayerMarkerMinDistance * PlayerMarkerMinDistance))
		{
			return;
		}
		Job.Cancel(ref _showMarkerJob);
		PlayerHonkMarker.Enabled = true;
		_showMarkerJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				PlayerHonkMarker.Enabled = false;
			}
		}, PlayerMarkerDuration);
	}

	private BiomeFlagPoleComponent GetNextInactiveBiomeFlag(BiomeDepthMapping biome)
	{
		BiomeFlagPoleComponent flag = GetBiomeFlagForBiomeMapping(biome);
		if (flag != null && !flag.IsActivated)
		{
			return flag;
		}
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			int index = ProceduralCaveComponent.Instance.GetIndexForBiomeMapping(biome);
			BiomeDepthMapping nextBiome = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(index + 1);
			int nextBiomeIndex = ProceduralCaveComponent.Instance.GetIndexForBiomeMapping(nextBiome);
			if (nextBiomeIndex != -1 && index != nextBiomeIndex)
			{
				return GetNextInactiveBiomeFlag(nextBiome);
			}
		}
		return null;
	}

	private BiomeFlagPoleComponent GetTargetBiomeFlagPole()
	{
		BiomeDepthMapping currentBiome = GetCurrentPlayerBiomeMapping();
		return GetBiomeFlagForBiomeMapping(currentBiome);
	}

	private BiomeFlagPoleComponent GetBiomeFlagForBiomeMapping(BiomeDepthMapping mapping)
	{
		if (!mapping.IsValid())
		{
			return null;
		}
		foreach (Node instance in NodeInstanceRegistry.Instance.GetInstances(typeof(BiomeFlagPoleComponent)))
		{
			BiomeFlagPoleComponent cmp = instance as BiomeFlagPoleComponent;
			if (cmp.IsValid() && cmp.BiomeDepthMapping == mapping)
			{
				return cmp;
			}
		}
		return null;
	}

	private BiomeDepthMapping GetCurrentPlayerBiomeMapping()
	{
		if (!Player.LocalPlayer.IsValid())
		{
			return null;
		}
		int offset = 5;
		Vector3 center = Player.LocalPlayer.GlobalPosition;
		center.Y = 0f;
		if (center.LengthSquared() < 4f)
		{
			offset = -20;
		}
		return ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(ProceduralCaveComponent.Instance.GetIndexForDepthPosition(Player.LocalPlayer.GlobalPosition.RoundToVector3I() + Vector3I.Up * offset));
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
		return ComponentType.PlayerHonkComponent;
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
