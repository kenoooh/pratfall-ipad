using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerToastComponent : Node, IComponent, ILifecycleHandler
{
	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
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
		if (eventId == 138)
		{
			NetworkPlayerToastEvent e = eventData.GetEvent<NetworkPlayerToastEvent>();
			if (e.PlayerId == -1 || e.PlayerId == Player.LocalPlayer.GetPlayerId())
			{
				ToastUIController.Instance.Show(e.Message);
			}
		}
	}

	public void ShowToast(bool allPlayers, string message)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			ToastUIController.Instance.Show(message);
			if (allPlayers)
			{
				Entity.NetworkComponent.SendEvent(138, new NetworkPlayerToastEvent(message, -1), NetworkMessageSendOption.Reliable, "Constants.EventIdShowToast");
			}
		}
		else
		{
			Entity.NetworkComponent.SendEvent(138, new NetworkPlayerToastEvent(message, allPlayers ? (-1) : GetEntity<Player>().GetPlayerId()), NetworkMessageSendOption.Reliable, "Constants.EventIdShowToast");
			if (allPlayers)
			{
				ToastUIController.Instance.Show(message);
			}
		}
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
		return ComponentType.PlayerToastComponent;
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
