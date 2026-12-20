using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerEmoteComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float EmoteTypeNoDuration = 1f;

	private JobHandle _emoteJobHandle;

	private JobHandle _freezeMovementJobHandle;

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
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 101)
		{
			PlayEmote((AnimationStateEmoteType)eventData.GetEvent<NetworkEventInt>().Value);
		}
	}

	public void PlayEmote(AnimationStateEmoteType type)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Job.Cancel(ref _emoteJobHandle);
			Job.Cancel(ref _freezeMovementJobHandle);
			if (type != AnimationStateEmoteType.None)
			{
				Entity.InventoryComponent.SetCurrentSelectedSlot(-1);
				Entity.PlayerHandSlotComponent.SetCurrentSlot(Entity.PlayerHandSlotComponent.EmptySlot);
				bool abortAfterDelay = true;
				if (type == AnimationStateEmoteType.Sit || type == AnimationStateEmoteType.Dance)
				{
					abortAfterDelay = false;
				}
				if (abortAfterDelay)
				{
					float duration = 3f;
					if (type == AnimationStateEmoteType.No)
					{
						duration = EmoteTypeNoDuration;
					}
					_emoteJobHandle = WaitJob.Create(delegate
					{
						if (this.IsValid())
						{
							PlayEmote(AnimationStateEmoteType.None);
						}
					}, duration);
				}
				if (InputManager.IsInputSourceGamepad(InputManager.LastInputSource) && Player.LocalPlayer.FirstPersonMovementComponent.ProcessMovementInput && !Player.LocalPlayer.PlayerUnconsciousComponent.IsUnconscious)
				{
					Player.LocalPlayer.FirstPersonMovementComponent.ProcessMovementInput = false;
					_freezeMovementJobHandle = WaitJob.Create(delegate
					{
						if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.FirstPersonMovementComponent.IsValid() && !Player.LocalPlayer.PlayerUnconsciousComponent.IsUnconscious)
						{
							Player.LocalPlayer.FirstPersonMovementComponent.ProcessMovementInput = true;
						}
					}, 0.5);
				}
			}
			Entity.NetworkComponent.SendEvent(101, new NetworkEventInt((int)type), NetworkMessageSendOption.Reliable, "Constants.EventIdEmote");
		}
		Entity.PlayerAnimationComponent.PlayEmote(type);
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
		return ComponentType.PlayerEmoteComponent;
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
