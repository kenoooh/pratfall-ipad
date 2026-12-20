using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class WinGameOnDeathComponent : Node, IComponent, ILifecycleHandler
{
	public static bool IsWinning;

	[Export(PropertyHint.None, "")]
	public float Delay = 5f;

	private bool _gameOver;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		IsWinning = false;
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(OnDeath));
	}

	private void OnDeath()
	{
		if (!Entity.NetworkComponent.HasAuthority() || _gameOver)
		{
			return;
		}
		_gameOver = true;
		IsWinning = true;
		LiveSplitManager.Instance.Split("End");
		GameModeManager.Instance.OnGameModeEnd(success: true);
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				ShowGameOver();
				Entity.NetworkComponent.SendEvent(115, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdGameOver");
			}
		}, Delay);
	}

	[DebugAction("Win Game")]
	private void DebugTriggerWinGame()
	{
		OnDeath();
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		IsWinning = false;
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 115)
		{
			ShowGameOver();
		}
	}

	public void Reset()
	{
		_gameOver = false;
	}

	private void ShowGameOver()
	{
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Finish_Game, new GameEvent());
		GameOverUIController.Instance.Show(success: true);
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
		return ComponentType.WinGameOnDeathComponent;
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
