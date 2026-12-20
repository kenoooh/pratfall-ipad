#define QH_CRASH_REPORTER_ENABLED
#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

public partial class Network : Node, ILifecycleHandler
{
	public static Network Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Node GameRoot;

	private static NetworkConnectionManagerBase _nativeConnectionManager;

	private static NetworkLobbyManagerBase _nativeLobbyManager;

	private static EosNetworkConnectionManager _eosConnectionManager;

	private static EosNetworkLobbyManager _eosLobbyManager;

	private static OfflineNetworkConnectionManager _offlineConnectionManager;

	private static OfflineNetworkLobbyManager _offlineLobbyManager;

#if !IOS && !DISABLE_STEAMWORKS
	private static SteamNetworkLobbySync _steamNetworkLobbySync;
#endif

	private static ulong _receiveMaxUsec;

	private static ulong _sendMaxUsec;

	public static bool IsReady
	{
		get
		{
			if (LobbyManager != null)
			{
				return LobbyManager.IsInLobby;
			}
			return false;
		}
	}

	public static bool IsInOnlineLobby
	{
		get
		{
			if (IsReady && !IsShuttingDown)
			{
				return LobbyManager.IsSupportingMultiplayer();
			}
			return false;
		}
	}

	public static uint VersionNumber => Game.Version.GetShortVersionNumber();

	public static NetworkBackendType LobbyBackendType { get; private set; } = NetworkBackendType.Invalid;

	public static bool IsVoiceChatEnabled { get; private set; }

	public static bool IsCrossplayAllowed { get; private set; }

	public static bool IsPlatformAllowingCrossplay { get; private set; }

	public static bool IsCrossplayEnabled
	{
		get
		{
			if (IsCrossplayAllowed)
			{
				return IsPlatformAllowingCrossplay;
			}
			return false;
		}
	}

	public static int DebugLevel { get; set; } = -1;

	public static bool AcceptNewConnections { get; private set; } = true;

	public static bool IsShuttingDown { get; private set; }

	public static Queue<INetworkLobby> Invites { get; } = new Queue<INetworkLobby>();

	public static NetworkConfig Config { get; private set; }

	public static NetworkSignalBus SignalBus { get; } = new NetworkSignalBus();

	public static NetworkConnectionHandshakeHandler HandshakeHandler { get; } = new NetworkConnectionHandshakeHandler();

	public static NetworkUpdateManager UpdateManager { get; } = new NetworkUpdateManager();

	public static NetworkComponentManager ComponentManager { get; } = new NetworkComponentManager();

	public static NetworkPrefabManager PrefabManager { get; } = new NetworkPrefabManager();

	public static NetworkCacheManager CacheManager { get; } = new NetworkCacheManager();

	public static NetworkSceneComponentManager SceneComponentManager { get; } = new NetworkSceneComponentManager();

	public static NetworkEventManager EventManager { get; } = new NetworkEventManager();

	public static NetworkMessageManager MessageManager { get; } = new NetworkMessageManager();

	public static NetworkVoiceManager VoiceManager { get; } = new NetworkVoiceManager();

	public static NetworkConnectionManagerBase ConnectionManager { get; private set; }

	public static NetworkLobbyManagerBase LobbyManager { get; private set; }

	public static INetworkLobbyNativeSync LobbyNativeSync { get; private set; }

	public static ulong TotalReceiveUsec { get; private set; }

	public static ulong TotalSendUsec { get; private set; }

	public static ulong SendCount { get; private set; }

	public void OnEnterTree()
	{
		Instance = this;
	}

	public void OnReady()
	{
		base.ProcessPriority = int.MinValue;
		base.ProcessPhysicsPriority = int.MaxValue;
		ComponentManager.Prepare();
		Game.Platform.IsCrossplayAllowed(delegate(bool isCrossPlatformAllowed)
		{
			IsPlatformAllowingCrossplay = isCrossPlatformAllowed;
		}, showResolveUi: false);
	}

	public void OnExitTree()
	{
		EosManager.Shutdown();
	}

	public void Shutdown(NetworkShutdownReason reason)
	{
		if (!IsShuttingDown)
		{
			IsShuttingDown = true;
			AcceptNewConnections = true;
			HandshakeHandler.Cleanup();
			ComponentManager.Cleanup();
			CacheManager.Cleanup();
			SceneComponentManager.Cleanup();
			UpdateManager.Cleanup();
			EventManager.Cleanup();
			VoiceManager.Cleanup();
			_eosConnectionManager?.Cleanup();
			_eosLobbyManager?.Cleanup();
			_nativeConnectionManager?.Cleanup();
			_nativeLobbyManager?.Cleanup();
			_offlineConnectionManager?.Cleanup();
			_offlineLobbyManager?.Cleanup();
			IsShuttingDown = false;
			SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ShutdownComplete, reason));
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public static void Initialize()
	{
	}

	public static void Setup(NetworkConfig config)
	{
		Config = config;
		Log.Always($"Network update every {UpdateManager.TicksPerUpdate} physics tick(s), {Engine.GetPhysicsTicksPerSecond()} Hz physics -> {UpdateManager.UpdatesPerSecond:F0} Hz", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\Network.cs", 178);
#if !IOS && !DISABLE_STEAMWORKS
		_steamNetworkLobbySync = new SteamNetworkLobbySync();
		SteamNetworkLobbyInviteHandler.Setup();
#endif
		_eosConnectionManager = new EosNetworkConnectionManager_Cs();
		_eosLobbyManager = new EosNetworkLobbyManager_Cs();
		_offlineConnectionManager = new OfflineNetworkConnectionManager();
		_offlineLobbyManager = new OfflineNetworkLobbyManager();
		OnlineService.Register(new EosOnlineService());
		GamePlatformEvents.OnUserSignedOut = (Action<GamePlatformUser>)Delegate.Combine(GamePlatformEvents.OnUserSignedOut, new Action<GamePlatformUser>(OnPlatformUserSignedOut));
		CrashReporter.AddContextProvider(AddCrashReportContext);
	}

	private static void OnPlatformUserSignedOut(GamePlatformUser user)
	{
		if (IsInOnlineLobby && Instance != null)
		{
			Instance.Shutdown(NetworkShutdownReason.LocalUserLeftLobby);
		}
	}

	private static void AddCrashReportContext(Dictionary<string, object> context)
	{
		context["IsOnline"] = NetworkCheck.Status;
		if (LobbyManager != null)
		{
			context["IsHost"] = LobbyManager.IsLobbyOwner;
			context["LobbyMembers"] = LobbyManager.LobbyMembers.Count;
			context["PlayerIndex"] = ((int?)LobbyManager.LocalLobbyMember?.Index) ?? (-1);
		}
	}

	public static void SetupNativePlatform(NetworkConnectionManagerBase connectionManager, NetworkLobbyManagerBase lobbyManager)
	{
		_nativeConnectionManager = connectionManager;
		_nativeLobbyManager = lobbyManager;
		LobbyManager = _nativeLobbyManager;
	}

	public static void SetupEosAsNativePlatform()
	{
		_nativeConnectionManager = _eosConnectionManager;
		_nativeLobbyManager = _eosLobbyManager;
		LobbyManager = _nativeLobbyManager;
	}

	public override void _Process(double delta)
	{
		ulong startUsec = Time.GetTicksUsec();
		ConnectionManager?.Poll();
		LobbyManager?.Update();
		VoiceManager.Update(delta);
		try
		{
			EosManager.Update();
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		ulong receiveUsec = Time.GetTicksUsec() - startUsec;
		if (receiveUsec > _receiveMaxUsec)
		{
			_receiveMaxUsec = receiveUsec;
		}
		TotalReceiveUsec += receiveUsec;
	}

	public override void _PhysicsProcess(double delta)
	{
		HandshakeHandler.CheckTimeout(delta);
		ComponentManager.CheckBlockedNetworkIds(delta);
		VoiceManager.FixedUpdate(delta);
		if (IsReady)
		{
			ulong startUsec = Time.GetTicksUsec();
			UpdateManager.NetworkUpdate(delta);
			ConnectionManager?.Flush();
			ulong sendUsec = Time.GetTicksUsec() - startUsec;
			if (sendUsec > _sendMaxUsec)
			{
				_sendMaxUsec = sendUsec;
			}
			TotalSendUsec += sendUsec;
			SendCount++;
		}
	}

	public static void TakeMaxTimes(out double receiveMs, out double sendMs)
	{
		receiveMs = (double)_receiveMaxUsec / 1000.0;
		sendMs = (double)_sendMaxUsec / 1000.0;
		_receiveMaxUsec = 0uL;
		_sendMaxUsec = 0uL;
	}

	public static double GetMaxPing()
	{
		NetworkLobbyManagerBase lobbyManager = LobbyManager;
		if (lobbyManager == null || !lobbyManager.IsInLobby)
		{
			return 0.0;
		}
		double maxPing = 0.0;
		List<NetworkLobbyMember> members = lobbyManager.LobbyMembers;
		for (int i = 0; i < members.Count; i++)
		{
			NetworkLobbyMember member = members[i];
			if (!(member == null) && !member.IsLocal && member.Ping > maxPing)
			{
				maxPing = member.Ping;
			}
		}
		return maxPing;
	}

	public static void SetVoiceChatEnabled(bool enabled)
	{
		if (IsVoiceChatEnabled != enabled)
		{
			IsVoiceChatEnabled = enabled;
			if (!IsVoiceChatEnabled)
			{
				VoiceManager.StopRecording();
			}
		}
	}

	public static void SetAcceptNewConnections(bool accept)
	{
		if (AcceptNewConnections != accept)
		{
			AcceptNewConnections = accept;
			LobbyManager?.OnSetAcceptNewConnections(accept);
		}
	}

	public static void EnableOfflineMode(bool isOffline)
	{
		if (isOffline)
		{
			ConnectionManager = _offlineConnectionManager;
			LobbyManager = _offlineLobbyManager;
		}
		else
		{
			ConnectionManager = _nativeConnectionManager;
			LobbyManager = _nativeLobbyManager;
		}
		LobbyManager?.OnEnable();
	}

	public static void EnableNetworkBackend(NetworkBackendType backendType)
	{
		LobbyBackendType = backendType;
		LobbyNativeSync = null;
		switch (backendType)
		{
		case NetworkBackendType.Eos:
			LobbyManager = _eosLobbyManager;
			ConnectionManager = _eosConnectionManager;
#if !IOS && !DISABLE_STEAMWORKS
			LobbyNativeSync = _steamNetworkLobbySync;
#endif
			break;
		case NetworkBackendType.Native:
			LobbyManager = _nativeLobbyManager;
			ConnectionManager = _nativeConnectionManager;
			break;
		default:
			LobbyManager = _offlineLobbyManager;
			ConnectionManager = _offlineConnectionManager;
			break;
		}
		if (LobbyManager == null || ConnectionManager == null)
		{
			Log.Error("Failed to enable backend", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\Network.cs", 513);
			LobbyManager = _offlineLobbyManager;
			ConnectionManager = _offlineConnectionManager;
		}
		Log.Always($"Enabled network backend manager: {LobbyManager?.GetType()} {ConnectionManager?.GetType()}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\Network.cs", 518);
	}

	public static bool IsConnectionBackendAvailable(NetworkBackendType backendType)
	{
		switch (backendType)
		{
		case NetworkBackendType.Eos:
			if (EosManager.IsInitialized)
			{
				return EosManager.IsLoggedIn;
			}
			return false;
		case NetworkBackendType.Native:
#if !IOS && !DISABLE_STEAMWORKS
			return SteamClient.IsValid;
#else
			return false;
#endif
		default:
			return false;
		}
	}

	public static void SetCrossplayAllowed(bool isAllowed)
	{
		IsCrossplayAllowed = isAllowed;
		if (LobbyManager != null && LobbyManager.IsInLobby && LobbyManager.IsLobbyOwner)
		{
			LobbyManager.OnSetCrossplayAllowed(isAllowed);
		}
	}

	public static void UpdatePlatformCrossplayAllowed(Action onComplete)
	{
		if (!IsCrossplayAllowed)
		{
			onComplete?.Invoke();
			return;
		}
		Game.Platform.IsCrossplayAllowed(delegate(bool isAllowed)
		{
			IsPlatformAllowingCrossplay = isAllowed;
			onComplete?.Invoke();
		});
	}

	public static NetworkCrossplayPlatform GetCrossplayPlatform()
	{
		if (IsCrossplayEnabled)
		{
			return NetworkCrossplayPlatform.All;
		}
		return GetActualCrossplayPlatform();
	}

	private static NetworkCrossplayPlatform GetActualCrossplayPlatform()
	{
		return NetworkCrossplayPlatform.Steam;
	}

	public static bool CanJoinLobby(NetworkCrossplayPlatform hostLobbyValue)
	{
		NetworkCrossplayPlatform localValue = GetCrossplayPlatform();
		NetworkCrossplayPlatform localPlatform = GetActualCrossplayPlatform();
		bool num = (hostLobbyValue & localPlatform) != 0;
		bool iAllowHost = localValue == NetworkCrossplayPlatform.All || (hostLobbyValue & localValue) != 0;
		return num & iAllowHost;
	}

	public static bool CanJoinLobby(string hostLobbyValue)
	{
		if (string.IsNullOrEmpty(hostLobbyValue) || !int.TryParse(hostLobbyValue, out var value))
		{
			return true;
		}
		return CanJoinLobby((NetworkCrossplayPlatform)value);
	}

	public static void AddAcceptedInviteToQueue(INetworkLobby lobby)
	{
		Invites.Enqueue(lobby);
		SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinRequested));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
