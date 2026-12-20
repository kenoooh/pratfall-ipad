using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GameOverOnAllPlayersDeadComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float GameOverDelay = 2f;

	[Export(PropertyHint.None, "")]
	public float MinVelocity = 0.5f;

	[Export(PropertyHint.None, "")]
	public float Timeout = 20f;

	private bool _gameOver;

	private bool _isFinished;

	private JobHandle _timeoutJob;

	private JobHandle _gameOverJob;

	private int _fullRevivesLeft;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnStart()
	{
		switch (CustomGameManager.GetGameSettings(CustomGameSettings.CheckpointAtHydrant, CustomGameSettingsCheckPointAtHydrant.Off))
		{
		case CustomGameSettingsCheckPointAtHydrant.Off:
			_fullRevivesLeft = 0;
			break;
		case CustomGameSettingsCheckPointAtHydrant.One:
			_fullRevivesLeft = 1;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Two:
			_fullRevivesLeft = 2;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Three:
			_fullRevivesLeft = 3;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Four:
			_fullRevivesLeft = 4;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Five:
			_fullRevivesLeft = 5;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Infinite:
			_fullRevivesLeft = -1;
			break;
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 115)
		{
			ShowGameOver(eventData.GetEvent<NetworkEventBool>().Value);
		}
	}

	public void Reset()
	{
		_gameOver = false;
		_isFinished = false;
		Job.Cancel(ref _timeoutJob);
		Job.Cancel(ref _gameOverJob);
	}

	private void ShowGameOver(bool success)
	{
		GameOverUIController.Instance.Show(success);
	}

	private bool AreAllPlayersDead()
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return false;
		}
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid() && (!player.DeathComponent.IsDead() || player.PlayerCheckpointComponent.HasCheckpoint))
			{
				return false;
			}
		}
		return PlayerManager.Instance.GetAllPlayer().Count > 0;
	}

	private bool AreAllPlayersStill()
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.LinearVelocity.LengthSquared() > MinVelocity * MinVelocity)
			{
				return false;
			}
		}
		return true;
	}

	private void ReviveAllPlayers()
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return;
		}
		Vector3 revivePosition = new Vector3(0f, 0f, 0f);
		if (PlayerSpawnManager.Instance.IsValid())
		{
			revivePosition = PlayerSpawnManager.Instance.GlobalPosition;
		}
		foreach (Node instance in NodeInstanceRegistry.Instance.GetInstances(typeof(BiomeFlagPoleComponent)))
		{
			BiomeFlagPoleComponent flag = instance as BiomeFlagPoleComponent;
			if (flag.IsValid() && flag.IsActivated && flag.GlobalPosition.Y < revivePosition.Y && flag.Entity.InteractableReviveAllComponent.IsValid())
			{
				revivePosition = flag.Entity.InteractableReviveAllComponent.RevivePoint.GlobalPosition;
			}
		}
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid() && player.PlayerReviveComponent.IsValid() && player.DeathComponent.IsDead())
			{
				player.PlayerReviveComponent.RequestRevive(revivePosition, 150, freeze: true, directRevive: false, playEffects: true);
			}
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (WinGameOnDeathComponent.IsWinning || !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (!_gameOver && AreAllPlayersDead())
		{
			if (_fullRevivesLeft == -1 || _fullRevivesLeft > 0)
			{
				if (AreAllPlayersStill())
				{
					if (_fullRevivesLeft != -1)
					{
						_fullRevivesLeft--;
					}
					ReviveAllPlayers();
				}
				return;
			}
			_gameOver = true;
			_isFinished = false;
			_timeoutJob = WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					FinishGameOver();
				}
			}, Timeout);
		}
		if (_isFinished || !_gameOver)
		{
			return;
		}
		if (AreAllPlayersStill())
		{
			_isFinished = true;
			_gameOverJob = WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					FinishGameOver();
				}
			}, GameOverDelay);
		}
		if (Input.IsActionJustPressed(InputActions.TogglePauseMenu))
		{
			_isFinished = true;
			FinishGameOver();
		}
	}

	private void FinishGameOver()
	{
		Job.Cancel(ref _timeoutJob);
		Job.Cancel(ref _gameOverJob);
		if (AreAllPlayersDead())
		{
			ShowGameOver(success: false);
			Entity.NetworkComponent.SendEvent(115, new NetworkEventBool(value: false), NetworkMessageSendOption.Reliable, "Constants.EventIdGameOver");
		}
		else
		{
			Reset();
		}
	}

	public void TriggerGameOverFromOutside(bool success)
	{
		ShowGameOver(success);
		Entity.NetworkComponent.SendEvent(115, new NetworkEventBool(success), NetworkMessageSendOption.Reliable, "Constants.EventIdGameOver");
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
		return ComponentType.GameOverOnAllPlayersDeadComponent;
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
