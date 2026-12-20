using System;
using System.Collections.Generic;
using Epic.OnlineServices;

public abstract class EosNetworkLobbyManager : NetworkLobbyManagerBase
{
	private static readonly string HostIdKey = new string("HostId");

	private static readonly string NativeLobbyIdKey = new string("NativeLobby");

	private readonly Dictionary<ProductUserId, NetworkLobbyMember> _membersDict = new Dictionary<ProductUserId, NetworkLobbyMember>(8);

	public EosNetworkLobbyManager()
	{
		base.MaxLobbyMembers = ((Network.Config.MaxLobbyMembers != 0) ? Network.Config.MaxLobbyMembers : 16u);
		EosLobbyManager.OnLobbyMembersChanged = (Action)Delegate.Combine(EosLobbyManager.OnLobbyMembersChanged, new Action(OnLobbyMembersChanged));
	}

	public override void Cleanup()
	{
		base.Cleanup();
		EosLobbyManager.Cleanup();
		_membersDict.Clear();
	}

	~EosNetworkLobbyManager()
	{
		EosLobbyManager.OnLobbyMembersChanged = (Action)Delegate.Remove(EosLobbyManager.OnLobbyMembersChanged, new Action(OnLobbyMembersChanged));
	}

	protected void OnLobbyMembersChanged()
	{
		if (base.CurrentLobby != null)
		{
			CopyLobbyMembers();
		}
	}

	public override bool IsSupportingMultiplayer()
	{
		return true;
	}

	public override bool IsSupportingOverlay()
	{
		return false;
	}

	public override bool IsSupportingPlayerReporting()
	{
		return true;
	}

	public override void CreateLobby(NetworkLobbyCreateParams createParams, Action<bool, INetworkLobby> onComplete = null)
	{
		if (base.CurrentLobby != null || base.Status == NetworkLobbyManagerStatus.CreatingLobby)
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		IsMultiplayerAllowed(delegate(NetworkResult isAllowed)
		{
			if (isAllowed == NetworkResult.Ok)
			{
				if (!Network.ConnectionManager.CanHost)
				{
					onComplete?.Invoke(arg1: false, null);
					Network.Instance.Shutdown(NetworkShutdownReason.Error);
					Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreateFailed));
				}
				else
				{
					base.Status = NetworkLobbyManagerStatus.CreatingLobby;
					string roomCode = createParams.RoomCode;
					createParams.CrossplayPlatform = Network.GetCrossplayPlatform();
					EosLobbyManager.CreateLobby(roomCode, base.MaxLobbyMembers, createParams.Visibility, createParams.CrossplayPlatform, delegate(bool lobbySuccess, Utf8String lobbyId)
					{
						if (lobbySuccess)
						{
							base.IsLobbyOwner = true;
							EosNetworkLobby eosNetworkLobby = new EosNetworkLobby
							{
								RoomCode = roomCode,
								LobbyId = lobbyId,
								HostId = Network.ConnectionManager.GetLocalUserId()
							};
							base.CurrentLobby = eosNetworkLobby;
							Network.PrefabManager.EnsureDataIsLoaded();
							if (Network.LobbyNativeSync != null)
							{
								createParams.EosLobbyId = eosNetworkLobby.LobbyId;
								Network.LobbyNativeSync.CreateLobby(createParams, eosNetworkLobby, delegate(bool success, string nativeLobbyId)
								{
									if (success)
									{
										EosLobbyManager.AddAttributeToLobby(lobbyId, NativeLobbyIdKey, nativeLobbyId);
										base.CurrentLobby.NativeLobbyId = nativeLobbyId;
									}
								});
							}
							if (EosManager.Config.IsRtcEnabled)
							{
								NetworkEosVoiceRecorder.RegisterCallback();
							}
							UpdateLobbyMembers(delegate(bool updateSuccess)
							{
								if (updateSuccess)
								{
									onComplete?.Invoke(arg1: true, base.CurrentLobby);
									if (base.IsLobbyOwner)
									{
										Network.ConnectionManager.SetReady();
										Network.UpdateManager.HasReceivedFullState = true;
									}
									base.Status = NetworkLobbyManagerStatus.InLobby;
									Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreated));
								}
								else
								{
									Network.Instance.Shutdown(NetworkShutdownReason.Error);
									onComplete?.Invoke(arg1: false, null);
									Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreateFailed));
								}
							});
						}
						else
						{
							base.CurrentLobby = null;
							Network.Instance.Shutdown(NetworkShutdownReason.Error);
							onComplete?.Invoke(arg1: false, null);
							Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreateFailed));
						}
					});
				}
			}
			else
			{
				Network.Instance.Shutdown((isAllowed == NetworkResult.MultiplayerNotAllowed) ? NetworkShutdownReason.MultiplayerNotAllowed : NetworkShutdownReason.CrossplayNotAllowed);
				onComplete?.Invoke(arg1: false, null);
			}
		});
	}

	public override void JoinLobby(string roomCode, Action<bool, INetworkLobby> onComplete = null)
	{
		if (base.CurrentLobby != null || base.Status == NetworkLobbyManagerStatus.JoiningLobby)
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		IsMultiplayerAllowed(delegate(NetworkResult isAllowed)
		{
			if (isAllowed == NetworkResult.Ok)
			{
				base.Status = NetworkLobbyManagerStatus.JoiningLobby;
				EosLobbyManager.FindLobby(roomCode, Network.GetCrossplayPlatform(), 5, delegate(bool findSuccess, Utf8String lobbyId)
				{
					if (findSuccess)
					{
						JoinAllowedLobby(new EosNetworkLobby
						{
							RoomCode = roomCode,
							LobbyId = lobbyId
						}, onComplete);
					}
					else if (EosLobbyManager.IsLastFindBlockedByCrossplay)
					{
						onComplete?.Invoke(arg1: false, null);
						Network.Instance.Shutdown(NetworkShutdownReason.CrossplayNotAllowed);
					}
					else
					{
						onComplete?.Invoke(arg1: false, null);
						Network.Instance.Shutdown(NetworkShutdownReason.Error);
						Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyNotFound));
					}
				});
			}
			else
			{
				Network.Instance.Shutdown((isAllowed == NetworkResult.MultiplayerNotAllowed) ? NetworkShutdownReason.MultiplayerNotAllowed : NetworkShutdownReason.CrossplayNotAllowed);
				onComplete?.Invoke(arg1: false, null);
			}
		});
	}

	public override void JoinLobby(INetworkLobby lobby, Action<bool, INetworkLobby> onComplete = null)
	{
		if (base.CurrentLobby != null || base.Status == NetworkLobbyManagerStatus.JoiningLobby)
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		IsMultiplayerAllowed(delegate(NetworkResult isAllowed)
		{
			if (isAllowed == NetworkResult.Ok)
			{
				JoinAllowedLobby(lobby, onComplete);
			}
			else
			{
				Network.Instance.Shutdown((isAllowed == NetworkResult.MultiplayerNotAllowed) ? NetworkShutdownReason.MultiplayerNotAllowed : NetworkShutdownReason.CrossplayNotAllowed);
				onComplete?.Invoke(arg1: false, null);
			}
		});
	}

	private void JoinAllowedLobby(INetworkLobby lobby, Action<bool, INetworkLobby> onComplete)
	{
		base.Status = NetworkLobbyManagerStatus.JoiningLobby;
		if (!(lobby is EosNetworkLobby eosLobby))
		{
			onComplete?.Invoke(arg1: false, null);
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinFailed));
			return;
		}
		EosLobbyManager.JoinLobby(eosLobby.LobbyId, delegate(bool joinSuccess, Utf8String lobbyId)
		{
			if (joinSuccess)
			{
				if (!Network.CanJoinLobby(EosLobbyManager.GetAttributeFromLobby(lobbyId, EosConstants.PlatformKey)))
				{
					EosLobbyManager.LeaveLobby(lobbyId, delegate
					{
					});
					Network.Instance.Shutdown(NetworkShutdownReason.CrossplayNotAllowed);
					onComplete?.Invoke(arg1: false, null);
				}
				else
				{
					base.IsLobbyOwner = false;
					EosNetworkLobby eosNetworkLobby = new EosNetworkLobby
					{
						LobbyId = lobbyId,
						RoomCode = lobby.RoomCode,
						HostId = EosLobbyManager.GetAttributeFromLobby(lobbyId, HostIdKey),
						NativeLobbyId = EosLobbyManager.GetAttributeFromLobby(lobbyId, NativeLobbyIdKey)
					};
					base.CurrentLobby = eosNetworkLobby;
					Network.PrefabManager.EnsureDataIsLoaded();
					if (Network.LobbyNativeSync != null && !string.IsNullOrEmpty(base.CurrentLobby.NativeLobbyId))
					{
						Network.LobbyNativeSync.JoinLobby(eosNetworkLobby);
					}
					if (EosManager.Config.IsRtcEnabled)
					{
						NetworkEosVoiceRecorder.RegisterCallback();
					}
					UpdateLobbyMembers(delegate(bool updateSuccess)
					{
						if (updateSuccess)
						{
							NetworkLobbyMember memberByEosId = GetMemberByEosId(base.CurrentLobby.HostId);
							Network.ConnectionManager.Connect(memberByEosId, delegate(bool connectSuccess)
							{
								if (connectSuccess)
								{
									base.Status = NetworkLobbyManagerStatus.InLobby;
									onComplete?.Invoke(arg1: true, base.CurrentLobby);
									Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoined));
								}
								else
								{
									Network.Instance.Shutdown(NetworkShutdownReason.Error);
									onComplete?.Invoke(arg1: false, null);
									Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinFailed));
								}
							});
						}
						else
						{
							Network.Instance.Shutdown(NetworkShutdownReason.Error);
							onComplete?.Invoke(arg1: false, null);
							Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinFailed));
						}
					});
				}
			}
			else
			{
				Network.Instance.Shutdown(NetworkShutdownReason.Error);
				onComplete?.Invoke(arg1: false, null);
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinFailed));
			}
		});
	}

	public override void LeaveLobby()
	{
		if (base.CurrentLobby == null || base.Status == NetworkLobbyManagerStatus.LeavingLobby)
		{
			base.Status = NetworkLobbyManagerStatus.Ready;
			return;
		}
		base.Status = NetworkLobbyManagerStatus.LeavingLobby;
		Network.LobbyNativeSync?.LeaveLobby();
		if (base.CurrentLobby is EosNetworkLobby eosLobby)
		{
			EosLobbyManager.LeaveLobby(eosLobby.LobbyId, delegate
			{
				if (EosManager.Config.IsRtcEnabled)
				{
					NetworkEosVoiceRecorder.UnregisterCallback();
				}
				base.Status = NetworkLobbyManagerStatus.Ready;
				Network.ConnectionManager.DisconnectAll();
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyLeft));
			});
		}
		base.CurrentLobby = null;
		base.IsLobbyOwner = false;
	}

	public override void ReportPlayer(NetworkLobbyMember member, string text, Action<bool> onComplete = null)
	{
		EosLobbyManager.ReportPlayer(member, text, onComplete);
	}

	public override void OnSetAcceptNewConnections(bool accept)
	{
	}

	public override void UpdateLobbyVisibility(NetworkLobbyVisibility visibility, Action<bool> onComplete = null)
	{
		Network.LobbyNativeSync?.UpdateLobbyVisibility(visibility);
		if (!base.IsLobbyOwner || !(base.CurrentLobby is EosNetworkLobby eosLobby) || string.IsNullOrEmpty(eosLobby.LobbyId))
		{
			onComplete?.Invoke(obj: true);
		}
		else
		{
			EosLobbyManager.UpdateLobbyPermissionLevel(eosLobby.LobbyId, visibility, onComplete);
		}
	}

	protected void UpdateLobbyMembers(Action<bool> onComplete = null)
	{
		if (base.CurrentLobby is EosNetworkLobby eosLobby)
		{
			EosLobbyManager.UpdateLobbyMembers(eosLobby.LobbyId, delegate(bool updateSuccess)
			{
				CopyLobbyMembers();
				onComplete?.Invoke(updateSuccess);
			});
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	public override NetworkLobbyMember GetMemberByUserId(string userId)
	{
		foreach (NetworkLobbyMember member in base.LobbyMembers)
		{
			if (member != null && member.EosUserId.ToString() == userId)
			{
				return member;
			}
		}
		return null;
	}

	private NetworkLobbyMember GetMember(ProductUserId userId)
	{
		_membersDict.TryGetValue(userId, out var member);
		return member;
	}

	public override NetworkLobbyMemberData GetNetworkLobbyMemberData(NetworkLobbyMember member)
	{
		return new NetworkLobbyMemberData
		{
			UserId = member.EosUserId.ToString(),
			Index = member.Index,
			User = member.User
		};
	}

	public override void KickPlayer(NetworkLobbyMember member, NetworkMemberKickReason reason = NetworkMemberKickReason.Unknown)
	{
		if (base.CurrentLobby is EosNetworkLobby eosLobby)
		{
			EosLobbyManager.KickLobbyMember(eosLobby.LobbyId, member.EosUserId);
		}
	}

	private static void IsMultiplayerAllowed(Action<NetworkResult> onComplete)
	{
		Game.Platform.IsMultiplayerAllowed(delegate(bool isAllowed)
		{
			if (!isAllowed)
			{
				onComplete?.Invoke(NetworkResult.MultiplayerNotAllowed);
			}
			else
			{
				Network.UpdatePlatformCrossplayAllowed(delegate
				{
					onComplete?.Invoke(NetworkResult.Ok);
				});
			}
		});
	}

	private void CopyLobbyMembers()
	{
		base.LobbyOwner = null;
		foreach (ProductUserId member in EosLobbyManager.LobbyMembers)
		{
			NetworkLobbyMember eosMember = GetMember(member);
			if (eosMember == null)
			{
				eosMember = new NetworkLobbyMember
				{
					MemberType = NetworkBackendType.Eos,
					EosUserId = member,
					IsServer = (EosLobbyManager.LobbyOwner == member),
					IsLocal = (member == EosManager.LocalUser),
					User = Game.Platform.GetUser()
				};
				base.LobbyMembers.Add(eosMember);
				_membersDict[member] = eosMember;
				SetupNewMember(eosMember);
				ApplyPendingMemberJoinedData();
				if (base.LobbyMembers.Count > base.LobbyMemberPeakCount)
				{
					base.LobbyMemberPeakCount = base.LobbyMembers.Count;
				}
				OnMemberJoined?.Invoke(eosMember);
			}
			if (eosMember.IsServer)
			{
				base.LobbyOwner = eosMember;
			}
		}
		bool didServerLeave = false;
		for (int i = base.LobbyMembers.Count - 1; i >= 0; i--)
		{
			NetworkLobbyMember member2 = base.LobbyMembers[i];
			if (member2 != null && !EosLobbyManager.LobbyMembers.Contains(member2.EosUserId))
			{
				if (!base.IsLobbyOwner && member2.IsServer)
				{
					didServerLeave = true;
				}
				CleanupNetworkComponentsAfterMemberLeave(member2);
				CleanupMember(member2);
				Network.ConnectionManager?.Disconnect(member2);
				base.LobbyMembers.RemoveAt(i);
				_membersDict[member2.EosUserId] = null;
				OnMemberLeft?.Invoke(member2);
			}
		}
		if (didServerLeave)
		{
			Network.Instance.Shutdown(NetworkShutdownReason.ServerLeft);
		}
	}

	private void SetupNewMember(NetworkLobbyMember member)
	{
		if (member.IsLocal)
		{
			base.LocalLobbyMember = member;
			member.Status = NetworkConnectionStatus.IsLocal;
			if (base.IsLobbyOwner)
			{
				member.Index = CreateMemberIndex(member);
			}
		}
	}

	private void CleanupMember(NetworkLobbyMember member)
	{
		if (member.IsLocal)
		{
			base.LocalLobbyMember = null;
		}
	}
}
