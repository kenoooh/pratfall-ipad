#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Reports;

public static class EosLobbyManager
{
	private const float TooManyRequestsRetryDelay = 10f;

	public static Action<Utf8String> OnLobbyJoined;

	public static Action OnLobbyMembersChanged;

	private static string _kickedLobbyId;

	private static bool _isRtcJoinPending;

	public static readonly AttributeData[] Attributes1 = new AttributeData[1];

	public static readonly AttributeData[] Attributes4 = new AttributeData[4];

	public static bool IsInitialized { get; private set; }

	public static Utf8String LobbyId { get; private set; }

	public static ProductUserId LobbyOwner { get; private set; }

	public static List<ProductUserId> LobbyMembers { get; } = new List<ProductUserId>(8);

	public static bool IsLastFindBlockedByCrossplay { get; private set; }

	public static void Initialize()
	{
		if (IsInitialized)
		{
			return;
		}
		IsInitialized = true;
		AddNotifyLobbyMemberStatusReceivedOptions lobbyMemberStatusOptions = default(AddNotifyLobbyMemberStatusReceivedOptions);
		EosManager.Platform.GetLobbyInterface().AddNotifyLobbyMemberStatusReceived(ref lobbyMemberStatusOptions, null, delegate(ref LobbyMemberStatusReceivedCallbackInfo data)
		{
			if (data.LobbyId == LobbyId)
			{
				UpdateLobbyMembers(data.LobbyId);
			}
			if (data.TargetUserId == EosManager.LocalUser && data.CurrentStatus == LobbyMemberStatus.Kicked)
			{
				_kickedLobbyId = data.LobbyId?.ToString();
				Network.Instance.Shutdown(NetworkShutdownReason.Kicked);
			}
		});
	}

	public static void Cleanup()
	{
		LobbyOwner = null;
		LobbyMembers.Clear();
	}

	public static void CreateLobby(string roomCode, uint maxLobbyMembers, NetworkLobbyVisibility permissionLevel, NetworkCrossplayPlatform crossplayPlatform, Action<bool, Utf8String> onComplete = null)
	{
		LobbyPermissionLevel eosPermissionLevel = ToPermissionLevel(permissionLevel);
		CreateLobbyOptions lobbyOptions = new CreateLobbyOptions
		{
			LocalUserId = EosManager.LocalUser,
			PermissionLevel = eosPermissionLevel,
			PresenceEnabled = true,
			EnableJoinById = true,
			MaxLobbyMembers = maxLobbyMembers,
			BucketId = EosConstants.Bucket
		};
		if (EosManager.Config.IsRtcEnabled)
		{
			lobbyOptions.EnableRTCRoom = true;
			lobbyOptions.RTCRoomJoinActionType = LobbyRTCRoomJoinActionType.AutomaticJoin;
			lobbyOptions.LocalRTCOptions = new LocalRTCOptions
			{
				UseManualAudioInput = false,
				UseManualAudioOutput = EosManager.Config.RtcUseManualAudioOutput,
				LocalAudioDeviceInputStartsMuted = false
			};
		}
		EosManager.Platform.GetLobbyInterface().CreateLobby(ref lobbyOptions, null, delegate(ref CreateLobbyCallbackInfo data)
		{
			if (data.ResultCode == Result.Success)
			{
				Utf8String createdLobbyId = data.LobbyId;
				int num = 1;
				Attributes4[0] = new AttributeData
				{
					Key = EosConstants.NetworkBackendKey,
					Value = num.ToString()
				};
				Attributes4[1] = new AttributeData
				{
					Key = EosConstants.HostIdKey,
					Value = Network.ConnectionManager.GetLocalUserId()
				};
				Attributes4[2] = new AttributeData
				{
					Key = EosConstants.RoomCodeKey,
					Value = roomCode
				};
				AttributeData[] attributes = Attributes4;
				AttributeData attributeData = new AttributeData
				{
					Key = EosConstants.PlatformKey
				};
				int num2 = (int)crossplayPlatform;
				attributeData.Value = num2.ToString();
				attributes[3] = attributeData;
				AddAttributesToLobby(createdLobbyId, Attributes4, delegate(bool addAttributeSuccess)
				{
					if (addAttributeSuccess)
					{
						LobbyId = createdLobbyId;
						OnLobbyJoined?.Invoke(createdLobbyId);
						onComplete?.Invoke(arg1: true, createdLobbyId);
					}
					else
					{
						Log.Error("[EOS] Creating Lobby failed: Failed to set attributes", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 148);
						onComplete?.Invoke(arg1: false, null);
					}
				});
			}
			else
			{
				Log.Error($"[EOS] Creating Lobby failed: {data.ResultCode}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 155);
				onComplete?.Invoke(arg1: false, null);
			}
		});
	}

	public static void AddAttributeToLobby(Utf8String lobbyId, string key, string value, Action<bool> onComplete = null)
	{
		AddAttributesToLobby(lobbyId, new AttributeData[1]
		{
			new AttributeData
			{
				Key = key,
				Value = value
			}
		});
	}

	public static void AddAttributesToLobby(Utf8String lobbyId, AttributeData[] attributes, Action<bool> onComplete = null)
	{
		UpdateLobbyModificationOptions lobbyModificationHandle = new UpdateLobbyModificationOptions
		{
			LobbyId = lobbyId,
			LocalUserId = EosManager.LocalUser
		};
		EosManager.Platform.GetLobbyInterface().UpdateLobbyModification(ref lobbyModificationHandle, out var lobbyModification);
		foreach (AttributeData attribute in attributes)
		{
			LobbyModificationAddAttributeOptions addAttributeOptions = new LobbyModificationAddAttributeOptions
			{
				Attribute = attribute,
				Visibility = LobbyAttributeVisibility.Public
			};
			lobbyModification.AddAttribute(ref addAttributeOptions);
		}
		UpdateLobbyOptions updateOptions = new UpdateLobbyOptions
		{
			LobbyModificationHandle = lobbyModification
		};
		EosManager.Platform.GetLobbyInterface().UpdateLobby(ref updateOptions, null, delegate(ref UpdateLobbyCallbackInfo data)
		{
			bool flag = data.ResultCode == Result.Success;
			if (!flag)
			{
				Log.Error($"Adding attribute to Lobby failed: {data.ResultCode}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 207);
			}
			onComplete?.Invoke(flag);
		});
	}

	public static void UpdateLobbyPermissionLevel(Utf8String lobbyId, NetworkLobbyVisibility visibility, Action<bool> onComplete = null)
	{
		UpdateLobbyModificationOptions lobbyModificationOptions = new UpdateLobbyModificationOptions
		{
			LobbyId = lobbyId,
			LocalUserId = EosManager.LocalUser
		};
		Result modResult = EosManager.Platform.GetLobbyInterface().UpdateLobbyModification(ref lobbyModificationOptions, out var lobbyModification);
		if (modResult != Result.Success || lobbyModification == null)
		{
			Log.Error($"Creating lobby modification for permission level failed: {modResult}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 229);
			onComplete?.Invoke(obj: false);
			return;
		}
		LobbyModificationSetPermissionLevelOptions permissionOptions = new LobbyModificationSetPermissionLevelOptions
		{
			PermissionLevel = ToPermissionLevel(visibility)
		};
		Result setResult = lobbyModification.SetPermissionLevel(ref permissionOptions);
		if (setResult != Result.Success)
		{
			Log.Error($"Setting lobby permission level failed: {setResult}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 243);
			lobbyModification.Release();
			onComplete?.Invoke(obj: false);
			return;
		}
		UpdateLobbyOptions updateOptions = new UpdateLobbyOptions
		{
			LobbyModificationHandle = lobbyModification
		};
		EosManager.Platform.GetLobbyInterface().UpdateLobby(ref updateOptions, null, delegate(ref UpdateLobbyCallbackInfo data)
		{
			lobbyModification.Release();
			bool flag = data.ResultCode == Result.Success;
			if (!flag)
			{
				Log.Error($"Updating lobby permission level failed: {data.ResultCode}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 262);
			}
			onComplete?.Invoke(flag);
		});
	}

	private static LobbyPermissionLevel ToPermissionLevel(NetworkLobbyVisibility visibility)
	{
		return visibility switch
		{
			NetworkLobbyVisibility.Private => LobbyPermissionLevel.Inviteonly, 
			NetworkLobbyVisibility.FriendsOnly => LobbyPermissionLevel.Joinviapresence, 
			_ => LobbyPermissionLevel.Publicadvertised, 
		};
	}

	public static string GetAttributeFromLobby(Utf8String lobbyId, Utf8String attributeName)
	{
		CopyLobbyDetailsHandleOptions copyOptions = new CopyLobbyDetailsHandleOptions
		{
			LocalUserId = EosManager.LocalUser,
			LobbyId = lobbyId
		};
		Result result = EosManager.Platform.GetLobbyInterface().CopyLobbyDetailsHandle(ref copyOptions, out var lobbyDetails);
		if (result != Result.Success)
		{
			Log.Error($"Failed to copy lobby details handle: {result}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 289);
			lobbyDetails?.Release();
			return null;
		}
		LobbyDetailsCopyAttributeByKeyOptions attrKeyOptions = new LobbyDetailsCopyAttributeByKeyOptions
		{
			AttrKey = attributeName
		};
		if (lobbyDetails.CopyAttributeByKey(ref attrKeyOptions, out var myAttr) == Result.Success)
		{
			Utf8String obj = myAttr?.Data.GetValueOrDefault().Value.AsUtf8;
			lobbyDetails?.Release();
			return obj;
		}
		lobbyDetails?.Release();
		return null;
	}

	private static string GetAttribute(LobbyDetails lobbyDetails, Utf8String attributeName)
	{
		LobbyDetailsCopyAttributeByKeyOptions attrKeyOptions = new LobbyDetailsCopyAttributeByKeyOptions
		{
			AttrKey = attributeName
		};
		if (lobbyDetails.CopyAttributeByKey(ref attrKeyOptions, out var attribute) != Result.Success)
		{
			return null;
		}
		return attribute?.Data.GetValueOrDefault().Value.AsUtf8;
	}

	public static void FindLobby(Utf8String roomCode, NetworkCrossplayPlatform crossplayPlatform, int retryCount, Action<bool, Utf8String> onComplete = null)
	{
		IsLastFindBlockedByCrossplay = false;
		CreateLobbySearchOptions lobbySearchOptions = new CreateLobbySearchOptions
		{
			MaxResults = 8u
		};
		EosManager.Platform.GetLobbyInterface().CreateLobbySearch(ref lobbySearchOptions, out var lobbySearchHandle);
		LobbySearchSetParameterOptions roomCodeFilterOptions = new LobbySearchSetParameterOptions
		{
			Parameter = new AttributeData
			{
				Key = EosConstants.RoomCodeKey,
				Value = roomCode
			},
			ComparisonOp = ComparisonOp.Equal
		};
		lobbySearchHandle.SetParameter(ref roomCodeFilterOptions);
		LobbySearchFindOptions searchFindOptions = new LobbySearchFindOptions
		{
			LocalUserId = EosManager.LocalUser
		};
		lobbySearchHandle.Find(ref searchFindOptions, null, delegate(ref LobbySearchFindCallbackInfo data)
		{
			if (data.ResultCode == Result.Success)
			{
				LobbySearchGetSearchResultCountOptions options = default(LobbySearchGetSearchResultCountOptions);
				uint searchResultCount = lobbySearchHandle.GetSearchResultCount(ref options);
				for (uint num = 0u; num < searchResultCount; num++)
				{
					LobbySearchCopySearchResultByIndexOptions options2 = new LobbySearchCopySearchResultByIndexOptions
					{
						LobbyIndex = num
					};
					if (lobbySearchHandle.CopySearchResultByIndex(ref options2, out var outLobbyDetailsHandle) == Result.Success && outLobbyDetailsHandle != null)
					{
						if (!Network.CanJoinLobby(GetAttribute(outLobbyDetailsHandle, EosConstants.PlatformKey)))
						{
							IsLastFindBlockedByCrossplay = true;
							outLobbyDetailsHandle.Release();
						}
						else
						{
							LobbyDetailsCopyInfoOptions options3 = default(LobbyDetailsCopyInfoOptions);
							if (outLobbyDetailsHandle.CopyInfo(ref options3, out var outLobbyDetailsInfo) == Result.Success && outLobbyDetailsInfo.HasValue)
							{
								outLobbyDetailsHandle.Release();
								onComplete?.Invoke(arg1: true, outLobbyDetailsInfo.Value.LobbyId);
								return;
							}
							outLobbyDetailsHandle.Release();
						}
					}
				}
			}
			if (retryCount > 0 && !IsLastFindBlockedByCrossplay)
			{
				float num2 = ((data.ResultCode == Result.TooManyRequests) ? 10f : 2f);
				WaitJob.Create(delegate
				{
					FindLobby(roomCode, crossplayPlatform, retryCount - 1, onComplete);
				}, num2);
			}
			else
			{
				onComplete?.Invoke(arg1: false, null);
			}
		});
	}

	public static void JoinLobby(Utf8String lobbyId, Action<bool, Utf8String> onComplete = null)
	{
		if (EosManager.IsSanctioned)
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		JoinLobbyByIdOptions joinLobbyOptions = new JoinLobbyByIdOptions
		{
			LocalUserId = EosManager.LocalUser,
			LobbyId = lobbyId
		};
		_isRtcJoinPending = false;
		if (EosManager.Config.IsRtcEnabled)
		{
			joinLobbyOptions.RTCRoomJoinActionType = (EosManager.Config.RtcJoinAfterReady ? LobbyRTCRoomJoinActionType.ManualJoin : LobbyRTCRoomJoinActionType.AutomaticJoin);
			joinLobbyOptions.LocalRTCOptions = CreateJoinRtcOptions();
			_isRtcJoinPending = EosManager.Config.RtcJoinAfterReady;
		}
		EosManager.Platform.GetLobbyInterface().JoinLobbyById(ref joinLobbyOptions, null, delegate(ref JoinLobbyByIdCallbackInfo data)
		{
			bool flag = data.ResultCode == Result.Success;
			Utf8String arg;
			if (flag)
			{
				arg = (LobbyId = data.LobbyId);
				OnLobbyJoined?.Invoke(lobbyId);
			}
			else
			{
				Log.Error($"Joining Lobby failed: {data.ResultCode}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 444);
				arg = null;
			}
			onComplete?.Invoke(flag, arg);
		});
	}

	public static void JoinRtcRoomIfPending()
	{
		if (!_isRtcJoinPending || LobbyId == null)
		{
			return;
		}
		_isRtcJoinPending = false;
		JoinRTCRoomOptions options = new JoinRTCRoomOptions
		{
			LobbyId = LobbyId,
			LocalUserId = EosManager.LocalUser,
			LocalRTCOptions = CreateJoinRtcOptions()
		};
		EosManager.Platform.GetLobbyInterface().JoinRTCRoom(ref options, null, delegate(ref JoinRTCRoomCallbackInfo data)
		{
			if (data.ResultCode != Result.Success)
			{
				Log.Error($"Joining the lobby RTC room failed: {data.ResultCode}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 477);
			}
		});
	}

	private static LocalRTCOptions CreateJoinRtcOptions()
	{
		return new LocalRTCOptions
		{
			UseManualAudioInput = false,
			UseManualAudioOutput = EosManager.Config.RtcUseManualAudioOutput,
			LocalAudioDeviceInputStartsMuted = false
		};
	}

	public static void LeaveLobby(Utf8String lobbyId, Action<bool> onComplete = null)
	{
		LeaveLobbyOptions leaveLobbyOptions = new LeaveLobbyOptions
		{
			LocalUserId = EosManager.LocalUser,
			LobbyId = lobbyId
		};
		EosManager.Platform.GetLobbyInterface().LeaveLobby(ref leaveLobbyOptions, null, delegate(ref LeaveLobbyCallbackInfo data)
		{
			LobbyOwner = null;
			LobbyMembers.Clear();
			LobbyId = null;
			_isRtcJoinPending = false;
			bool flag = data.ResultCode == Result.Success;
			if (!flag && (_kickedLobbyId == null || !(_kickedLobbyId == lobbyId?.ToString())))
			{
				Log.Error($"Leaving Lobby failed: {data.ResultCode}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 519);
			}
			_kickedLobbyId = null;
			onComplete?.Invoke(flag);
		});
	}

	public static void KickLobbyMember(Utf8String lobbyId, ProductUserId targetUserId, Action<bool> onComplete = null)
	{
		KickMemberOptions options = new KickMemberOptions
		{
			LobbyId = lobbyId,
			LocalUserId = EosManager.LocalUser,
			TargetUserId = targetUserId
		};
		EosManager.Platform.GetLobbyInterface().KickMember(ref options, null, delegate(ref KickMemberCallbackInfo data)
		{
			bool obj = data.ResultCode == Result.Success;
			onComplete?.Invoke(obj);
		});
	}

	public static void UpdateLobbyMembers(Utf8String lobbyId, Action<bool> onComplete = null)
	{
		CopyLobbyDetailsHandleOptions copyOpts = new CopyLobbyDetailsHandleOptions
		{
			LobbyId = lobbyId,
			LocalUserId = EosManager.LocalUser
		};
		if (EosManager.Platform.GetLobbyInterface().CopyLobbyDetailsHandle(ref copyOpts, out var details) == Result.Success)
		{
			LobbyMembers.Clear();
			LobbyDetailsGetLobbyOwnerOptions lobbyOwnerOpts = default(LobbyDetailsGetLobbyOwnerOptions);
			LobbyOwner = details.GetLobbyOwner(ref lobbyOwnerOpts);
			LobbyDetailsGetMemberCountOptions opt = default(LobbyDetailsGetMemberCountOptions);
			uint count = details.GetMemberCount(ref opt);
			LobbyDetailsGetMemberByIndexOptions memberOpts = default(LobbyDetailsGetMemberByIndexOptions);
			for (uint i = 0u; i < count; i++)
			{
				memberOpts.MemberIndex = i;
				ProductUserId member = details.GetMemberByIndex(ref memberOpts);
				LobbyMembers.Add(member);
			}
			OnLobbyMembersChanged?.Invoke();
			onComplete?.Invoke(obj: true);
			details.Release();
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	public static Utf8String GetRtcRoomName(Utf8String lobbyId, bool logError = true)
	{
		GetRTCRoomNameOptions options = new GetRTCRoomNameOptions
		{
			LocalUserId = EosManager.LocalUser,
			LobbyId = lobbyId
		};
		Result result = EosManager.Platform.GetLobbyInterface().GetRTCRoomName(ref options, out var roomName);
		if (result == Result.Success)
		{
			return roomName;
		}
		if (logError)
		{
			Log.Error($"Failed to get RTC room name for lobby id: {LobbyId} with result: {result}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosLobbyManager.cs", 600);
		}
		return null;
	}

	public static void ReportPlayer(NetworkLobbyMember member, string text, Action<bool> onComplete = null)
	{
		SendPlayerBehaviorReportOptions options = new SendPlayerBehaviorReportOptions
		{
			Category = PlayerReportsCategory.Other,
			Message = text,
			ReportedUserId = member.EosUserId,
			ReporterUserId = EosManager.LocalUser
		};
		EosManager.Platform.GetReportsInterface().SendPlayerBehaviorReport(ref options, null, delegate(ref SendPlayerBehaviorReportCompleteCallbackInfo data)
		{
			bool obj = data.ResultCode == Result.Success;
			onComplete?.Invoke(obj);
		});
	}
}
