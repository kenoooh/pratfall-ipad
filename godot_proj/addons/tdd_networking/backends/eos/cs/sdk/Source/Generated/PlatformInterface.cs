using System;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatServer;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.CustomInvites;
using Epic.OnlineServices.Ecom;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.KWS;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.Mods;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.ProgressionSnapshot;
using Epic.OnlineServices.Reports;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAdmin;
using Epic.OnlineServices.Sanctions;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.Stats;
using Epic.OnlineServices.TitleStorage;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;

namespace Epic.OnlineServices.Platform;

public sealed class PlatformInterface : Handle
{
	public static readonly Utf8String CHECKFORLAUNCHERANDRESTART_ENV_VAR = "EOS_LAUNCHED_BY_EPIC";

	public const int CLIENTCREDENTIALS_CLIENTID_MAX_LENGTH = 64;

	public const int CLIENTCREDENTIALS_CLIENTSECRET_MAX_LENGTH = 64;

	public const int COUNTRYCODE_MAX_BUFFER_LEN = 5;

	public const int COUNTRYCODE_MAX_LENGTH = 4;

	public const int GETDESKTOPCROSSPLAYSTATUS_API_LATEST = 1;

	public const int INITIALIZEOPTIONS_PRODUCTNAME_MAX_LENGTH = 64;

	public const int INITIALIZEOPTIONS_PRODUCTVERSION_MAX_LENGTH = 64;

	public const int INITIALIZE_API_LATEST = 5;

	public const int INITIALIZE_THREADAFFINITY_API_LATEST = 4;

	public const int LOCALECODE_MAX_BUFFER_LEN = 10;

	public const int LOCALECODE_MAX_LENGTH = 9;

	public const int OPTIONS_API_LATEST = 15;

	public const int OPTIONS_DEPLOYMENTID_MAX_LENGTH = 64;

	public const int OPTIONS_ENCRYPTIONKEY_LENGTH = 64;

	public const int OPTIONS_PRODUCTID_MAX_LENGTH = 64;

	public const int OPTIONS_SANDBOXID_MAX_LENGTH = 64;

	public const int RTCOPTIONS_API_LATEST = 3;

	public const int WINDOWS_RTCOPTIONS_API_LATEST = 1;

	public PlatformInterface()
	{
	}

	public PlatformInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public static Utf8String ToString(ApplicationStatus applicationStatus)
	{
		Helper.Get(Bindings.EOS_EApplicationStatus_ToString(applicationStatus), out Utf8String callResultReturn);
		return callResultReturn;
	}

	public static Utf8String ToString(NetworkStatus networkStatus)
	{
		Helper.Get(Bindings.EOS_ENetworkStatus_ToString(networkStatus), out Utf8String callResultReturn);
		return callResultReturn;
	}

	public static Result Initialize(ref InitializeOptions options)
	{
		InitializeOptionsInternal optionsInternal = default(InitializeOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_Initialize(ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result CheckForLauncherAndRestart()
	{
		return Bindings.EOS_Platform_CheckForLauncherAndRestart(base.InnerHandle);
	}

	public static PlatformInterface Create(ref Options options)
	{
		OptionsInternal optionsInternal = default(OptionsInternal);
		optionsInternal.Set(ref options);
		nint num = Bindings.EOS_Platform_Create(ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out PlatformInterface callResultReturn);
		return callResultReturn;
	}

	public AchievementsInterface GetAchievementsInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetAchievementsInterface(base.InnerHandle), out AchievementsInterface callResultReturn);
		return callResultReturn;
	}

	public Result GetActiveCountryCode(EpicAccountId localUserId, out Utf8String outBuffer)
	{
		int inOutBufferLength = 5;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Platform_GetActiveCountryCode(base.InnerHandle, localUserId.InnerHandle, outBufferPointer, ref inOutBufferLength);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public Result GetActiveLocaleCode(EpicAccountId localUserId, out Utf8String outBuffer)
	{
		int inOutBufferLength = 10;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Platform_GetActiveLocaleCode(base.InnerHandle, localUserId.InnerHandle, outBufferPointer, ref inOutBufferLength);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public AntiCheatClientInterface GetAntiCheatClientInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetAntiCheatClientInterface(base.InnerHandle), out AntiCheatClientInterface callResultReturn);
		return callResultReturn;
	}

	public AntiCheatServerInterface GetAntiCheatServerInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetAntiCheatServerInterface(base.InnerHandle), out AntiCheatServerInterface callResultReturn);
		return callResultReturn;
	}

	public ApplicationStatus GetApplicationStatus()
	{
		return Bindings.EOS_Platform_GetApplicationStatus(base.InnerHandle);
	}

	public AuthInterface GetAuthInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetAuthInterface(base.InnerHandle), out AuthInterface callResultReturn);
		return callResultReturn;
	}

	public ConnectInterface GetConnectInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetConnectInterface(base.InnerHandle), out ConnectInterface callResultReturn);
		return callResultReturn;
	}

	public CustomInvitesInterface GetCustomInvitesInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetCustomInvitesInterface(base.InnerHandle), out CustomInvitesInterface callResultReturn);
		return callResultReturn;
	}

	public Result GetDesktopCrossplayStatus(ref GetDesktopCrossplayStatusOptions options, out DesktopCrossplayStatusInfo outDesktopCrossplayStatusInfo)
	{
		GetDesktopCrossplayStatusOptionsInternal optionsInternal = default(GetDesktopCrossplayStatusOptionsInternal);
		optionsInternal.Set(ref options);
		DesktopCrossplayStatusInfoInternal outDesktopCrossplayStatusInfoInternal = default(DesktopCrossplayStatusInfoInternal);
		Result result = Bindings.EOS_Platform_GetDesktopCrossplayStatus(base.InnerHandle, ref optionsInternal, out outDesktopCrossplayStatusInfoInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<DesktopCrossplayStatusInfoInternal, DesktopCrossplayStatusInfo>(ref outDesktopCrossplayStatusInfoInternal, out outDesktopCrossplayStatusInfo);
		return result;
	}

	public EcomInterface GetEcomInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetEcomInterface(base.InnerHandle), out EcomInterface callResultReturn);
		return callResultReturn;
	}

	public FriendsInterface GetFriendsInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetFriendsInterface(base.InnerHandle), out FriendsInterface callResultReturn);
		return callResultReturn;
	}

	public IntegratedPlatformInterface GetIntegratedPlatformInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetIntegratedPlatformInterface(base.InnerHandle), out IntegratedPlatformInterface callResultReturn);
		return callResultReturn;
	}

	public KWSInterface GetKWSInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetKWSInterface(base.InnerHandle), out KWSInterface callResultReturn);
		return callResultReturn;
	}

	public LeaderboardsInterface GetLeaderboardsInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetLeaderboardsInterface(base.InnerHandle), out LeaderboardsInterface callResultReturn);
		return callResultReturn;
	}

	public LobbyInterface GetLobbyInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetLobbyInterface(base.InnerHandle), out LobbyInterface callResultReturn);
		return callResultReturn;
	}

	public MetricsInterface GetMetricsInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetMetricsInterface(base.InnerHandle), out MetricsInterface callResultReturn);
		return callResultReturn;
	}

	public ModsInterface GetModsInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetModsInterface(base.InnerHandle), out ModsInterface callResultReturn);
		return callResultReturn;
	}

	public NetworkStatus GetNetworkStatus()
	{
		return Bindings.EOS_Platform_GetNetworkStatus(base.InnerHandle);
	}

	public Result GetOverrideCountryCode(out Utf8String outBuffer)
	{
		int inOutBufferLength = 5;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Platform_GetOverrideCountryCode(base.InnerHandle, outBufferPointer, ref inOutBufferLength);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public Result GetOverrideLocaleCode(out Utf8String outBuffer)
	{
		int inOutBufferLength = 10;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Platform_GetOverrideLocaleCode(base.InnerHandle, outBufferPointer, ref inOutBufferLength);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public P2PInterface GetP2PInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetP2PInterface(base.InnerHandle), out P2PInterface callResultReturn);
		return callResultReturn;
	}

	public PlayerDataStorageInterface GetPlayerDataStorageInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetPlayerDataStorageInterface(base.InnerHandle), out PlayerDataStorageInterface callResultReturn);
		return callResultReturn;
	}

	public PresenceInterface GetPresenceInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetPresenceInterface(base.InnerHandle), out PresenceInterface callResultReturn);
		return callResultReturn;
	}

	public ProgressionSnapshotInterface GetProgressionSnapshotInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetProgressionSnapshotInterface(base.InnerHandle), out ProgressionSnapshotInterface callResultReturn);
		return callResultReturn;
	}

	public RTCAdminInterface GetRTCAdminInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetRTCAdminInterface(base.InnerHandle), out RTCAdminInterface callResultReturn);
		return callResultReturn;
	}

	public RTCInterface GetRTCInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetRTCInterface(base.InnerHandle), out RTCInterface callResultReturn);
		return callResultReturn;
	}

	public ReportsInterface GetReportsInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetReportsInterface(base.InnerHandle), out ReportsInterface callResultReturn);
		return callResultReturn;
	}

	public SanctionsInterface GetSanctionsInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetSanctionsInterface(base.InnerHandle), out SanctionsInterface callResultReturn);
		return callResultReturn;
	}

	public SessionsInterface GetSessionsInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetSessionsInterface(base.InnerHandle), out SessionsInterface callResultReturn);
		return callResultReturn;
	}

	public StatsInterface GetStatsInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetStatsInterface(base.InnerHandle), out StatsInterface callResultReturn);
		return callResultReturn;
	}

	public TitleStorageInterface GetTitleStorageInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetTitleStorageInterface(base.InnerHandle), out TitleStorageInterface callResultReturn);
		return callResultReturn;
	}

	public UIInterface GetUIInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetUIInterface(base.InnerHandle), out UIInterface callResultReturn);
		return callResultReturn;
	}

	public UserInfoInterface GetUserInfoInterface()
	{
		Helper.Get(Bindings.EOS_Platform_GetUserInfoInterface(base.InnerHandle), out UserInfoInterface callResultReturn);
		return callResultReturn;
	}

	public void Release()
	{
		Bindings.EOS_Platform_Release(base.InnerHandle);
	}

	public Result SetApplicationStatus(ApplicationStatus newStatus)
	{
		return Bindings.EOS_Platform_SetApplicationStatus(base.InnerHandle, newStatus);
	}

	public Result SetNetworkStatus(NetworkStatus newStatus)
	{
		return Bindings.EOS_Platform_SetNetworkStatus(base.InnerHandle, newStatus);
	}

	public Result SetOverrideCountryCode(Utf8String newCountryCode)
	{
		nint newCountryCodePointer = IntPtr.Zero;
		Helper.Set(newCountryCode, ref newCountryCodePointer);
		Result result = Bindings.EOS_Platform_SetOverrideCountryCode(base.InnerHandle, newCountryCodePointer);
		Helper.Dispose(ref newCountryCodePointer);
		return result;
	}

	public Result SetOverrideLocaleCode(Utf8String newLocaleCode)
	{
		nint newLocaleCodePointer = IntPtr.Zero;
		Helper.Set(newLocaleCode, ref newLocaleCodePointer);
		Result result = Bindings.EOS_Platform_SetOverrideLocaleCode(base.InnerHandle, newLocaleCodePointer);
		Helper.Dispose(ref newLocaleCodePointer);
		return result;
	}

	public void Tick()
	{
		Bindings.EOS_Platform_Tick(base.InnerHandle);
	}

	public static Result Shutdown()
	{
		return Bindings.EOS_Shutdown();
	}

	public static PlatformInterface Create(ref WindowsOptions options)
	{
		WindowsOptionsInternal optionsInternal = default(WindowsOptionsInternal);
		optionsInternal.Set(ref options);
		nint num = WindowsBindings.EOS_Platform_Create_Windows(ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out PlatformInterface callResultReturn);
		return callResultReturn;
	}
}
