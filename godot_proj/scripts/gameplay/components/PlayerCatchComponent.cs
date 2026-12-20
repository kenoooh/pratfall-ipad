using System;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerCatchComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public AudioClip RaiseHandAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip LowerHandAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip CatchAudio;

	[Export(PropertyHint.None, "")]
	public Vector2 OverlapCheckRange = new Vector2(5f, 100f);

	[Export(PropertyHint.None, "")]
	public float OverlapCheckHeight = 4f;

	[Export(PropertyHint.None, "")]
	public float GamepadTargetAngleDegrees = 4f;

	private bool _catchToggle;

	private bool _wasPickaxePressed;

	private static readonly PhysicsRayQueryParameters3D RaycastParams = new PhysicsRayQueryParameters3D();

	private readonly NetworkVarBool _isCatching = new NetworkVarBool();

	private readonly NetworkVarInt _isPromptingToJump = new NetworkVarInt();

	private IEntity __internalEntity;

	public bool IsCatching => _isCatching.Value;

	public Player CatchTarget { get; private set; }

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isCatching);
		Entity.NetworkComponent.RegisterVar(_isPromptingToJump);
		_isCatching.OnValueChanged += delegate(bool isCatching)
		{
			Entity.PlayerAnimationComponent.SetCatching(isCatching);
			Node3D entity = GetEntity<Node3D>();
			if (isCatching)
			{
				RaiseHandAudio.Play(entity.GlobalPosition);
			}
			else
			{
				LowerHandAudio.Play(entity.GlobalPosition);
			}
			if (Entity.NetworkComponent.HasAuthority() && isCatching)
			{
				Entity.InventoryComponent.SetCurrentSelectedSlot(-1, toggleOff: false);
				Entity.PlayerHandSlotComponent.SetCurrentSlot(Entity.PlayerHandSlotComponent.EmptySlot);
			}
		};
		_isPromptingToJump.OnValueChanged += delegate(int b)
		{
			if (Player.LocalPlayer.IsValid())
			{
				if (b == Player.LocalPlayer.GetPlayerId())
				{
					Entity.PlayerCosmeticsComponent.SetOutlineEnabled(enabled: true);
				}
				else
				{
					Entity.PlayerCosmeticsComponent.SetOutlineEnabled(enabled: false);
				}
			}
		};
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 118)
		{
			NetworkPlayerCatchEvent e = eventData.GetEvent<NetworkPlayerCatchEvent>();
			if (e.CatchingPlayerId == Entity.NetworkComponent.NetworkId)
			{
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Caught_Player, new GameEvent<IEntity>(Entity));
			}
			if (Entity.NetworkComponent.HasAuthority())
			{
				VibrationHelper.Vibrate(0.4f, 0.6f, 0.15f);
			}
			Node3D root = GetEntity<Node3D>();
			CatchAudio.Play(root.GlobalPosition, e.TargetPlayerId);
		}
	}

	public void OnStart()
	{
		Trigger.BodyEntered += delegate(Node3D node)
		{
			if (node != GetEntity<Player>() && _isCatching.Value && Entity.FirstPersonMovementComponent.IsGrounded)
			{
				Player player = node as Player;
				if (player.NetworkComponent.HasAuthority() && player.PlayerFallDamageComponent.IsFalling(0.5f))
				{
					player.PlayerFallDamageComponent.ResetFallDamage();
					VibrationHelper.Vibrate(0.4f, 0.6f, 0.15f);
					Node3D entity = GetEntity<Node3D>();
					int targetPlayerId = CatchAudio.Play(entity.GlobalPosition);
					Entity.NetworkComponent.SendEvent(118, new NetworkPlayerCatchEvent(Entity.NetworkComponent.NetworkId, targetPlayerId), NetworkMessageSendOption.Reliable, "Constants.EventIdCaughtPlayer");
					GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Caught_Player, new GameEvent<IEntity>(Entity));
				}
			}
		};
	}

	public void ClearCatchToggle()
	{
		_catchToggle = false;
	}

	public override void _Process(double delta)
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		if (InputManager.IsCursorVisible || !networkComponent.IsValid() || !networkComponent.HasAuthority())
		{
			return;
		}
		bool isTrailerCamera = InputHelper.IsTrailerCameraActive();
		if (Input.IsActionJustPressed(InputActions.CatchToggle) && !Entity.DeathComponent.IsDead() && !isTrailerCamera)
		{
			_catchToggle = !_catchToggle;
			if (Entity.PlayerAnimationComponent.CurrentEmote != AnimationStateEmoteType.None)
			{
				Entity.PlayerEmoteComponent.PlayEmote(AnimationStateEmoteType.None);
			}
		}
		bool isPickaxePressed = InputHelper.IsUsePickaxeActionPressed();
		if (isPickaxePressed && !_wasPickaxePressed)
		{
			ClearCatchToggle();
		}
		_wasPickaxePressed = isPickaxePressed;
		if (Entity.DeathComponent.IsDead() || Entity.PlayerUnconsciousComponent.IsUnconscious)
		{
			ClearCatchToggle();
		}
		_isCatching.Value = (Input.IsActionPressed(InputActions.Catch) || _catchToggle) && !Entity.DeathComponent.IsDead() && !isTrailerCamera;
		if (Entity.InventoryComponent.CurrentSelectedSlot != -1)
		{
			ClearCatchToggle();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		if (InputManager.IsCursorVisible || !networkComponent.IsValid() || !networkComponent.HasAuthority())
		{
			return;
		}
		bool showButtonPrompt = false;
		CatchTarget = null;
		Camera3D camera = Entity.FirstPersonMovementComponent.Camera;
		if (camera.IsValid())
		{
			Vector3 origin = camera.GlobalPosition;
			Vector3 dir = -camera.GlobalBasis.Z;
			Player targetPlayer = null;
			Player otherPlayer = null;
			if (RaycastOtherPlayers(GetWorld3D().DirectSpaceState, origin, origin + dir * OverlapCheckRange.Y, out var _, out var _, out var otherPlayerNode))
			{
				otherPlayer = Helper.GetParentOfType<Player>(otherPlayerNode);
			}
			else if (InputManager.IsInputSourceGamepad(InputManager.LastInputSource))
			{
				otherPlayer = GetPlayerNearCrosshair(origin, dir);
			}
			if (IsCatchablePlayer(otherPlayer, origin))
			{
				showButtonPrompt = true;
				targetPlayer = otherPlayer;
			}
			CatchTarget = targetPlayer;
			if (showButtonPrompt && _isCatching.Value)
			{
				_isPromptingToJump.Value = targetPlayer.GetPlayerId();
			}
			else
			{
				_isPromptingToJump.Value = -1;
			}
			PlayerHudController.Instance.CatchButtonPromptParent.Visible = showButtonPrompt;
		}
	}

	private bool IsCatchablePlayer(Player otherPlayer, Vector3 origin)
	{
		if (!otherPlayer.IsValid() || otherPlayer.DeathComponent.IsDead())
		{
			return false;
		}
		Vector3 diff = otherPlayer.GlobalPosition - origin;
		if (diff.LengthSquared() > OverlapCheckRange.X * OverlapCheckRange.X)
		{
			return diff.Y > OverlapCheckHeight;
		}
		return false;
	}

	private Player GetPlayerNearCrosshair(Vector3 origin, Vector3 dir)
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return null;
		}
		Player self = GetEntity<Player>();
		float maxRange = OverlapCheckRange.Y;
		float bestAngle = Mathf.DegToRad(GamepadTargetAngleDegrees);
		Player best = null;
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player == self || !IsCatchablePlayer(player, origin))
			{
				continue;
			}
			Vector3 diff = player.GlobalPosition - origin;
			if (!(diff.LengthSquared() > maxRange * maxRange))
			{
				float angle = dir.AngleTo(diff);
				if (angle < bestAngle)
				{
					bestAngle = angle;
					best = player;
				}
			}
		}
		return best;
	}

	private static bool RaycastOtherPlayers(PhysicsDirectSpaceState3D spaceState, Vector3 from, Vector3 to, out Vector3 pos, out Vector3 normal, out Node obj)
	{
		RaycastParams.From = from;
		RaycastParams.To = to;
		RaycastParams.CollisionMask = 1024u;
		RaycastParams.CollideWithAreas = true;
		RaycastParams.CollideWithBodies = false;
		using Dictionary result = spaceState.IntersectRay(RaycastParams);
		if (result.Count > 0)
		{
			pos = (Vector3)result[Constants.PositionVariant];
			normal = (Vector3)result[Constants.NormalVariant];
			obj = result[Constants.ColliderVariant].As<Node>();
			return true;
		}
		pos = Vector3.Zero;
		normal = Vector3.Zero;
		obj = null;
		return false;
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
		return ComponentType.PlayerCatchComponent;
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
