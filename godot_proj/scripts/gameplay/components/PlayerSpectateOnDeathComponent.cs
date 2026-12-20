using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerSpectateOnDeathComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene SpectatorCameraPrefab;

	[Export(PropertyHint.None, "")]
	public Node3D GhostVisual;

	[Export(PropertyHint.None, "")]
	public float DurationToBeStillUntilSpectate = 1f;

	[Export(PropertyHint.None, "")]
	public Node3D Spotlight;

	private SpectatorCamera _spectatorCamera;

	private float _durationStill;

	private static readonly NodePath GhostAnimationTreePath = new NodePath("AnimationTree");

	private AnimationTree _ghostAnimationTree;

	private IEntity __internalEntity;

	public SpectatorCamera SpectatorCamera => _spectatorCamera;

	public bool IsGhostAnimationActive
	{
		get
		{
			if (_ghostAnimationTree.IsValid())
			{
				return _ghostAnimationTree.Active;
			}
			return false;
		}
	}

	public bool IsGhostVisible
	{
		get
		{
			if (GhostVisual.IsValid())
			{
				return GhostVisual.Visible;
			}
			return false;
		}
	}

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_ghostAnimationTree = GhostVisual.GetNodeOrNull<AnimationTree>(GhostAnimationTreePath);
		SetGhostAnimationActive(active: false);
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			SetSpectate(spectate: true);
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Player_Death, new GameEvent<IEntity>(Entity));
			if (Entity.NetworkComponent.HasAuthority())
			{
				Analytics.Track("Death:Depth", new AnalyticsDepthData((int)Entity.DepthScoreComponent.MaxDepth, PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, GameModeManager.Instance.GetCurrentModeIndex()));
			}
		});
		DeathComponent deathComponent2 = Entity.DeathComponent;
		deathComponent2.OnResurrect = (Action)Delegate.Combine(deathComponent2.OnResurrect, (Action)delegate
		{
			SetSpectate(spectate: false);
			if (Entity.NetworkComponent.IsValid() && Entity.ChunkLoaderComponent.IsValid())
			{
				Entity.ChunkLoaderComponent.SetVisuallyLoadMesh(load: true);
			}
		});
	}

	private void SetGhostAnimationActive(bool active)
	{
		if (_ghostAnimationTree.IsValid())
		{
			_ghostAnimationTree.Active = active;
		}
	}

	[DebugAction("Player")]
	private void EnableSpectate()
	{
		if (_spectatorCamera.IsValid())
		{
			SetSpectate(spectate: false);
			Entity.FirstPersonMovementComponent.ProcessMovementInput = true;
			Entity.FirstPersonMovementComponent.ProcessRotationInput = true;
		}
		else
		{
			SetSpectate(spectate: true);
			Entity.FirstPersonMovementComponent.ProcessMovementInput = false;
			Entity.FirstPersonMovementComponent.ProcessRotationInput = false;
		}
	}

	public override void _Process(double delta)
	{
		if (Network.LobbyManager.LobbyMembers.Count <= 1)
		{
			return;
		}
		if (_spectatorCamera.IsValid())
		{
			if (GetEntity<RigidBody3D>().LinearVelocity.LengthSquared() < 0.01f)
			{
				_durationStill += (float)delta;
				if (_durationStill >= DurationToBeStillUntilSpectate && _spectatorCamera.IsValid() && !_spectatorCamera.AllowedToSpectateOtherPlayers)
				{
					_spectatorCamera.AllowedToSpectateOtherPlayers = true;
					PlayerHudController.Instance.SetSpectatorButtonPromptsVisible(isVisible: true);
				}
			}
		}
		else
		{
			_durationStill = 0f;
		}
	}

	public void SetSpectate(bool spectate)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			GhostVisual.Visible = spectate;
		}
		SetGhostAnimationActive(spectate && !Entity.NetworkComponent.HasAuthority());
		Spotlight.Visible = spectate;
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (spectate)
		{
			PlayerHudController.Instance.SetSpectatorButtonPromptsVisible(isVisible: false);
			PlayerHudController.Instance.SetSpectatorMode(isSpectating: true, delegate
			{
				if (Entity is Player player)
				{
					player.SetNodesHiddenLocally(hidden: false);
				}
				if (!_spectatorCamera.IsValid())
				{
					_spectatorCamera = Network.ComponentManager.SpawnNetworkPrefab(SpectatorCameraPrefab).RootNode as SpectatorCamera;
					if (_spectatorCamera.IsValid())
					{
						_spectatorCamera.OwningPlayerNetworkCmp.Value = Entity.NetworkComponent;
						_spectatorCamera.Spectate(Entity.RagdollComponent.RagdollRoot);
					}
				}
			});
			return;
		}
		PlayerHudController.Instance.SetSpectatorMode(isSpectating: false, delegate
		{
			if (Entity is Player player)
			{
				player.SetNodesHiddenLocally(hidden: true);
			}
			if (_spectatorCamera.IsValid())
			{
				_spectatorCamera.QueueFree();
				_spectatorCamera = null;
			}
			PlayerHudController.Instance.SetSpectatorButtonPromptsVisible(isVisible: false);
		});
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
		return ComponentType.PlayerSpectateOnDeathComponent;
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
