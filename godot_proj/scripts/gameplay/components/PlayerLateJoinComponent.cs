using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerLateJoinComponent : Node, IComponent, ILifecycleHandler
{
	public NetworkVarBool IsLateJoining = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(IsLateJoining);
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		if (Entity.NetworkComponent.HasAuthority() && WorldEntity.Instance.IsValid() && (bool)WorldEntity.Instance.IsLateJoining)
		{
			HandleLateJoin();
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		if (!Entity.NetworkComponent.HasAuthority() || !WorldEntity.Instance.IsValid())
		{
			return;
		}
		DeferredManager.Instance.Schedule(delegate
		{
			if (this.IsValid() && IsLateJoining.Value)
			{
				HandleLateJoin();
			}
		});
	}

	private void HandleLateJoin()
	{
		Log.Always("[LateJoin] local player teleporting", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\PlayerLateJoinComponent.cs", 49);
		Player player = GetEntity<Player>();
		if (player.DeathComponent.IsDead())
		{
			player.PlayerReviveComponent.RequestRevive(WorldEntity.Instance.LateJoinPosition, 150);
		}
		else
		{
			player.Teleport(WorldEntity.Instance.LateJoinPosition);
		}
		player.InventoryComponent.ClearInventory();
		IsLateJoining.Value = false;
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 154 && Entity.NetworkComponent.HasAuthority())
		{
			IsLateJoining.Value = true;
			LoadingScreenManager.Instance.ShowLoadingScreen(animated: true);
		}
	}

	public void RequestMarkLateJoin()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			IsLateJoining.Value = true;
			LoadingScreenManager.Instance.ShowLoadingScreen(animated: true);
		}
		else
		{
			Entity.NetworkComponent.SendEvent(154, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdRequestMarkLateJoin");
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
		return ComponentType.PlayerLateJoinComponent;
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
