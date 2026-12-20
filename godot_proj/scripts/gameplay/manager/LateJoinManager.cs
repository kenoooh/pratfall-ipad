using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class LateJoinManager : Node, ILifecycleHandler
{
	public static LateJoinManager Instance;

	[Export(PropertyHint.None, "")]
	public float JoinRequestDuration = 20f;

	public bool IsLateSpawning;

	public bool IsWaitingForSpawnFinish;

	public bool IsWaitingForPlayersMarked;

	public int Seed;

	public int Gold;

	public Vector3 RevivePosition;

	private bool _joinRequestRunning;

	private double _markResendTimer;

	private const double MarkResendSeconds = 3.0;

	private float _joinRequestTimer;

	private List<(uint, NetworkLobbyMember)> _joinRequests = new List<(uint, NetworkLobbyMember)>();

	private bool _dialogInProgress;

	private JobHandle _delayFinishJob;

	public bool IsMemberWaitingForLateJoin(NetworkLobbyMember member)
	{
		foreach (var joinRequest in _joinRequests)
		{
			if (joinRequest.Item2 == member)
			{
				return true;
			}
		}
		return false;
	}

	public void OnEnterTree()
	{
		Instance = this;
	}

	public void OnStart()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		NetworkConnectionHandshakeHandler handshakeHandler = Network.HandshakeHandler;
		handshakeHandler.CustomHandshakeHandlingCallback = (NetworkConnectionHandshakeHandler.CustomHandshakeHandling)Delegate.Combine(handshakeHandler.CustomHandshakeHandlingCallback, new NetworkConnectionHandshakeHandler.CustomHandshakeHandling(CustomHandshakeHandlingCallback));
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		NetworkConnectionHandshakeHandler handshakeHandler = Network.HandshakeHandler;
		handshakeHandler.CustomHandshakeHandlingCallback = (NetworkConnectionHandshakeHandler.CustomHandshakeHandling)Delegate.Remove(handshakeHandler.CustomHandshakeHandlingCallback, new NetworkConnectionHandshakeHandler.CustomHandshakeHandling(CustomHandshakeHandlingCallback));
	}

	private bool CustomHandshakeHandlingCallback(uint requestId, NetworkLobbyMember sender)
	{
		if (LevelManager.Instance.IsValid() && LevelManager.Instance.IsInLoadOperation)
		{
			Network.HandshakeHandler.AnswerHandshake(requestId, sender, NetworkHandshakeResponseType.RejectedJoinNotAllowed);
			return true;
		}
		if (WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub)
		{
			Log.Always("[LateJoin] received request mid game, handling late join", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\manager\\LateJoinManager.cs", 65);
			_joinRequests.Add((requestId, sender));
			SetJoinRequestRunning(running: true);
			return true;
		}
		return false;
	}

	private void OnPostLevelLoad()
	{
		SetJoinRequestRunning(running: false);
		if (_dialogInProgress)
		{
			_dialogInProgress = false;
			AnswerJoinRequests(NetworkHandshakeResponseType.RejectedJoinNotAllowed);
		}
		if (IsLateSpawning)
		{
			Log.Always("[LateJoin] level reloaded", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\manager\\LateJoinManager.cs", 86);
			AnswerJoinRequests(NetworkHandshakeResponseType.Approved);
			Job.Cancel(ref _delayFinishJob);
			_delayFinishJob = WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					IsWaitingForSpawnFinish = true;
				}
			}, 5.0);
		}
		if (!IsLateSpawning && _joinRequests.Count > 0)
		{
			bool approve = WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub && Network.AcceptNewConnections;
			AnswerJoinRequests((!approve) ? NetworkHandshakeResponseType.RejectedJoinNotAllowed : NetworkHandshakeResponseType.Approved);
		}
		IsWaitingForPlayersMarked = false;
	}

	[DebugAction("Level")]
	private void SimulateLateJoin()
	{
		SetJoinRequestRunning(running: true);
	}

	[DebugAction("Level")]
	private void TriggerLateJoin()
	{
		Log.Always("[LateJoin] starting late join", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\manager\\LateJoinManager.cs", 136);
		Network.SetAcceptNewConnections(accept: false);
		IsLateSpawning = true;
		IsWaitingForSpawnFinish = false;
		Job.Cancel(ref _delayFinishJob);
		Seed = ProceduralCaveComponent.Instance.WorldSeed;
		Gold = GoldManager.Instance.CurrentGoldCoins;
		RevivePosition = GetPlayerSpawnPosition();
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid())
			{
				player.PlayerLateJoinComponent.RequestMarkLateJoin();
			}
		}
		IsWaitingForPlayersMarked = true;
		_markResendTimer = 0.0;
	}

	private void AnswerJoinRequests(NetworkHandshakeResponseType type)
	{
		Log.Always($"[LateJoin] answering late join requests with {type}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\manager\\LateJoinManager.cs", 157);
		foreach (var request in _joinRequests)
		{
			Network.HandshakeHandler.AnswerHandshake(request.Item1, request.Item2, type);
		}
		_joinRequests.Clear();
	}

	private void SetJoinRequestRunning(bool running)
	{
		_joinRequestRunning = running;
		if (running)
		{
			_joinRequestTimer = 0f;
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.LateJoinToastControl.Visible = true;
			}
		}
		else if (PlayerHudController.Instance.IsValid())
		{
			PlayerHudController.Instance.LateJoinToastControl.Visible = false;
		}
	}

	public override void _Process(double delta)
	{
		if (!LevelManager.Instance.IsValid() || !LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (_joinRequestRunning)
		{
			if (GameOverUIController.Instance.IsValid() && GameOverUIController.Instance.IsVisible())
			{
				SetJoinRequestRunning(running: false);
				AnswerJoinRequests(NetworkHandshakeResponseType.RejectedJoinNotAllowed);
				return;
			}
			if (Input.IsActionJustPressed(InputActions.UiAcceptLateJoin))
			{
				SetJoinRequestRunning(running: false);
				DialogUIShowOptions options = new DialogUIShowOptions
				{
					Title = Localization.MidGameJoinPopupTitle,
					Message = Localization.MidGameJoinPopupDescription,
					OkButtonText = Localization.MidGameJoinPopupAccept,
					CancelButtonText = Localization.MidGameJoinPopupCancel,
					HideCancelButton = false
				};
				_dialogInProgress = true;
				DialogUIViewController.Instance.Show(options, delegate(bool b)
				{
					_dialogInProgress = false;
					if (b)
					{
						TriggerLateJoin();
					}
					else
					{
						AnswerJoinRequests(NetworkHandshakeResponseType.RejectedJoinNotAllowed);
					}
				});
				return;
			}
			if (Input.IsActionJustPressed(InputActions.UiDeclineLateJoin))
			{
				SetJoinRequestRunning(running: false);
				AnswerJoinRequests(NetworkHandshakeResponseType.RejectedJoinNotAllowed);
				return;
			}
			_joinRequestTimer += (float)delta;
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.LateJoinProgressBar.Value = _joinRequestTimer / JoinRequestDuration;
			}
			if (_joinRequestTimer >= JoinRequestDuration)
			{
				SetJoinRequestRunning(running: false);
				AnswerJoinRequests(NetworkHandshakeResponseType.RejectedJoinNotAllowed);
				return;
			}
		}
		if (!IsLateSpawning)
		{
			return;
		}
		bool allPlayersMarked = true;
		bool noPlayerMarked = true;
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid())
			{
				if (!player.PlayerLateJoinComponent.IsLateJoining.Value)
				{
					allPlayersMarked = false;
				}
				if (player.PlayerLateJoinComponent.IsLateJoining.Value)
				{
					noPlayerMarked = false;
				}
			}
		}
		if (IsWaitingForPlayersMarked)
		{
			if (!allPlayersMarked)
			{
				_markResendTimer += delta;
				if (_markResendTimer >= 3.0)
				{
					_markResendTimer = 0.0;
					foreach (Player player2 in PlayerManager.Instance.GetAllPlayer())
					{
						if (player2.IsValid() && !player2.PlayerLateJoinComponent.IsLateJoining.Value)
						{
							player2.PlayerLateJoinComponent.RequestMarkLateJoin();
						}
					}
				}
			}
			if (allPlayersMarked)
			{
				Log.Always("[LateJoin] late join, all players marked, reloading level", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\manager\\LateJoinManager.cs", 293);
				IsWaitingForPlayersMarked = false;
				LevelManager.Instance.RequestLevelLoad(1);
			}
		}
		else if (IsWaitingForSpawnFinish && noPlayerMarked)
		{
			IsLateSpawning = false;
			IsWaitingForSpawnFinish = false;
			if (WorldEntity.Instance.IsValid())
			{
				WorldEntity.Instance.IsLateJoining.Value = false;
			}
			Log.Always("[LateJoin] done late join", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\manager\\LateJoinManager.cs", 309);
			Network.SetAcceptNewConnections(accept: true);
		}
	}

	private Vector3 GetPlayerSpawnPosition()
	{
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
		return revivePosition;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
