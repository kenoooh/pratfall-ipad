using System.Runtime.InteropServices;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatCommon;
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
using Epic.OnlineServices.Logging;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.Mods;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.ProgressionSnapshot;
using Epic.OnlineServices.Reports;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAdmin;
using Epic.OnlineServices.RTCAudio;
using Epic.OnlineServices.RTCData;
using Epic.OnlineServices.Sanctions;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.Stats;
using Epic.OnlineServices.TitleStorage;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;

namespace Epic.OnlineServices;

public static class Bindings
{
	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Achievements_AddNotifyAchievementsUnlocked(nint handle, ref AddNotifyAchievementsUnlockedOptionsInternal options, nint clientData, OnAchievementsUnlockedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Achievements_AddNotifyAchievementsUnlockedV2(nint handle, ref AddNotifyAchievementsUnlockedV2OptionsInternal options, nint clientData, OnAchievementsUnlockedCallbackV2Internal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Achievements_CopyAchievementDefinitionByAchievementId(nint handle, ref CopyAchievementDefinitionByAchievementIdOptionsInternal options, out nint outDefinition);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Achievements_CopyAchievementDefinitionByIndex(nint handle, ref CopyAchievementDefinitionByIndexOptionsInternal options, out nint outDefinition);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Achievements_CopyAchievementDefinitionV2ByAchievementId(nint handle, ref CopyAchievementDefinitionV2ByAchievementIdOptionsInternal options, out nint outDefinition);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Achievements_CopyAchievementDefinitionV2ByIndex(nint handle, ref CopyAchievementDefinitionV2ByIndexOptionsInternal options, out nint outDefinition);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Achievements_CopyPlayerAchievementByAchievementId(nint handle, ref CopyPlayerAchievementByAchievementIdOptionsInternal options, out nint outAchievement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Achievements_CopyPlayerAchievementByIndex(nint handle, ref CopyPlayerAchievementByIndexOptionsInternal options, out nint outAchievement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Achievements_CopyUnlockedAchievementByAchievementId(nint handle, ref CopyUnlockedAchievementByAchievementIdOptionsInternal options, out nint outAchievement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Achievements_CopyUnlockedAchievementByIndex(nint handle, ref CopyUnlockedAchievementByIndexOptionsInternal options, out nint outAchievement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Achievements_DefinitionV2_Release(nint achievementDefinition);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Achievements_Definition_Release(nint achievementDefinition);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Achievements_GetAchievementDefinitionCount(nint handle, ref GetAchievementDefinitionCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Achievements_GetPlayerAchievementCount(nint handle, ref GetPlayerAchievementCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Achievements_GetUnlockedAchievementCount(nint handle, ref GetUnlockedAchievementCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Achievements_PlayerAchievement_Release(nint achievement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Achievements_QueryDefinitions(nint handle, ref QueryDefinitionsOptionsInternal options, nint clientData, OnQueryDefinitionsCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Achievements_QueryPlayerAchievements(nint handle, ref QueryPlayerAchievementsOptionsInternal options, nint clientData, OnQueryPlayerAchievementsCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Achievements_RemoveNotifyAchievementsUnlocked(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Achievements_UnlockAchievements(nint handle, ref UnlockAchievementsOptionsInternal options, nint clientData, OnUnlockAchievementsCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Achievements_UnlockedAchievement_Release(nint achievement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_ActiveSession_CopyInfo(nint handle, ref ActiveSessionCopyInfoOptionsInternal options, out nint outActiveSessionInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_ActiveSession_GetRegisteredPlayerByIndex(nint handle, ref ActiveSessionGetRegisteredPlayerByIndexOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_ActiveSession_GetRegisteredPlayerCount(nint handle, ref ActiveSessionGetRegisteredPlayerCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_ActiveSession_Info_Release(nint activeSessionInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_ActiveSession_Release(nint activeSessionHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_AddExternalIntegrityCatalog(nint handle, ref AddExternalIntegrityCatalogOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyClientIntegrityViolated(nint handle, ref AddNotifyClientIntegrityViolatedOptionsInternal options, nint clientData, OnClientIntegrityViolatedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyMessageToPeer(nint handle, ref AddNotifyMessageToPeerOptionsInternal options, nint clientData, OnMessageToPeerCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyMessageToServer(nint handle, ref AddNotifyMessageToServerOptionsInternal options, nint clientData, OnMessageToServerCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyPeerActionRequired(nint handle, ref AddNotifyPeerActionRequiredOptionsInternal options, nint clientData, OnPeerActionRequiredCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_AntiCheatClient_AddNotifyPeerAuthStatusChanged(nint handle, ref AddNotifyPeerAuthStatusChangedOptionsInternal options, nint clientData, OnPeerAuthStatusChangedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_BeginSession(nint handle, ref Epic.OnlineServices.AntiCheatClient.BeginSessionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_EndSession(nint handle, ref Epic.OnlineServices.AntiCheatClient.EndSessionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_GetModuleBuildId(nint handle, ref GetModuleBuildIdOptionsInternal options, out uint outModuleBuildId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_GetProtectMessageOutputLength(nint handle, ref Epic.OnlineServices.AntiCheatClient.GetProtectMessageOutputLengthOptionsInternal options, out uint outBufferSizeBytes);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_GetSystemRequirementStatus(nint handle, ref GetSystemRequirementStatusOptionsInternal options, out AntiCheatClientSystemRequirementStatus outRequirementStatus, nint outReason);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_PollStatus(nint handle, ref PollStatusOptionsInternal options, out AntiCheatClientViolationType outViolationType, nint outMessage);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_ProtectMessage(nint handle, ref Epic.OnlineServices.AntiCheatClient.ProtectMessageOptionsInternal options, nint outBuffer, out uint outBytesWritten);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_ReceiveMessageFromPeer(nint handle, ref ReceiveMessageFromPeerOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_ReceiveMessageFromServer(nint handle, ref ReceiveMessageFromServerOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_RegisterPeer(nint handle, ref RegisterPeerOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyClientIntegrityViolated(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyMessageToPeer(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyMessageToServer(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyPeerActionRequired(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_AntiCheatClient_RemoveNotifyPeerAuthStatusChanged(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_Reserved01(nint handle, ref Reserved01OptionsInternal options, out int outValue);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_Reserved02(nint handle, ref Reserved02OptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_UnprotectMessage(nint handle, ref Epic.OnlineServices.AntiCheatClient.UnprotectMessageOptionsInternal options, nint outBuffer, out uint outBytesWritten);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatClient_UnregisterPeer(nint handle, ref UnregisterPeerOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_AntiCheatServer_AddNotifyClientActionRequired(nint handle, ref AddNotifyClientActionRequiredOptionsInternal options, nint clientData, OnClientActionRequiredCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_AntiCheatServer_AddNotifyClientAuthStatusChanged(nint handle, ref AddNotifyClientAuthStatusChangedOptionsInternal options, nint clientData, OnClientAuthStatusChangedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_AntiCheatServer_AddNotifyMessageToClient(nint handle, ref AddNotifyMessageToClientOptionsInternal options, nint clientData, OnMessageToClientCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_BeginSession(nint handle, ref Epic.OnlineServices.AntiCheatServer.BeginSessionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_EndSession(nint handle, ref Epic.OnlineServices.AntiCheatServer.EndSessionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_GetProtectMessageOutputLength(nint handle, ref Epic.OnlineServices.AntiCheatServer.GetProtectMessageOutputLengthOptionsInternal options, out uint outBufferSizeBytes);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogEvent(nint handle, ref LogEventOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogGameRoundEnd(nint handle, ref LogGameRoundEndOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogGameRoundStart(nint handle, ref LogGameRoundStartOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogPlayerDespawn(nint handle, ref LogPlayerDespawnOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogPlayerRevive(nint handle, ref LogPlayerReviveOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogPlayerSpawn(nint handle, ref LogPlayerSpawnOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogPlayerTakeDamage(nint handle, ref LogPlayerTakeDamageOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogPlayerTick(nint handle, ref LogPlayerTickOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogPlayerUseAbility(nint handle, ref LogPlayerUseAbilityOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_LogPlayerUseWeapon(nint handle, ref LogPlayerUseWeaponOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_ProtectMessage(nint handle, ref Epic.OnlineServices.AntiCheatServer.ProtectMessageOptionsInternal options, nint outBuffer, out uint outBytesWritten);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_ReceiveMessageFromClient(nint handle, ref ReceiveMessageFromClientOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_RegisterClient(nint handle, ref RegisterClientOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_RegisterEvent(nint handle, ref RegisterEventOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_AntiCheatServer_RemoveNotifyClientActionRequired(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_AntiCheatServer_RemoveNotifyClientAuthStatusChanged(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_AntiCheatServer_RemoveNotifyMessageToClient(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_SetClientDetails(nint handle, ref SetClientDetailsOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_SetClientNetworkState(nint handle, ref SetClientNetworkStateOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_SetGameSessionId(nint handle, ref SetGameSessionIdOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_UnprotectMessage(nint handle, ref Epic.OnlineServices.AntiCheatServer.UnprotectMessageOptionsInternal options, nint outBuffer, out uint outBytesWritten);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_AntiCheatServer_UnregisterClient(nint handle, ref UnregisterClientOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Auth_AddNotifyLoginStatusChanged(nint handle, ref Epic.OnlineServices.Auth.AddNotifyLoginStatusChangedOptionsInternal options, nint clientData, Epic.OnlineServices.Auth.OnLoginStatusChangedCallbackInternal notification);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Auth_CopyIdToken(nint handle, ref Epic.OnlineServices.Auth.CopyIdTokenOptionsInternal options, out nint outIdToken);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Auth_CopyUserAuthToken(nint handle, ref CopyUserAuthTokenOptionsInternal options, nint localUserId, out nint outUserAuthToken);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_DeletePersistentAuth(nint handle, ref DeletePersistentAuthOptionsInternal options, nint clientData, OnDeletePersistentAuthCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Auth_GetLoggedInAccountByIndex(nint handle, int index);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_Auth_GetLoggedInAccountsCount(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern LoginStatus EOS_Auth_GetLoginStatus(nint handle, nint localUserId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Auth_GetMergedAccountByIndex(nint handle, nint localUserId, uint index);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Auth_GetMergedAccountsCount(nint handle, nint localUserId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Auth_GetSelectedAccountId(nint handle, nint localUserId, out nint outSelectedAccountId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_IdToken_Release(nint idToken);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_LinkAccount(nint handle, ref Epic.OnlineServices.Auth.LinkAccountOptionsInternal options, nint clientData, Epic.OnlineServices.Auth.OnLinkAccountCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_Login(nint handle, ref Epic.OnlineServices.Auth.LoginOptionsInternal options, nint clientData, Epic.OnlineServices.Auth.OnLoginCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_Logout(nint handle, ref Epic.OnlineServices.Auth.LogoutOptionsInternal options, nint clientData, Epic.OnlineServices.Auth.OnLogoutCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_QueryIdToken(nint handle, ref QueryIdTokenOptionsInternal options, nint clientData, OnQueryIdTokenCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_RemoveNotifyLoginStatusChanged(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_Token_Release(nint authToken);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_VerifyIdToken(nint handle, ref Epic.OnlineServices.Auth.VerifyIdTokenOptionsInternal options, nint clientData, Epic.OnlineServices.Auth.OnVerifyIdTokenCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Auth_VerifyUserAuth(nint handle, ref VerifyUserAuthOptionsInternal options, nint clientData, OnVerifyUserAuthCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_ByteArray_ToString(nint byteArray, uint length, nint outBuffer, ref uint inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Connect_AddNotifyAuthExpiration(nint handle, ref AddNotifyAuthExpirationOptionsInternal options, nint clientData, OnAuthExpirationCallbackInternal notification);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Connect_AddNotifyLoginStatusChanged(nint handle, ref Epic.OnlineServices.Connect.AddNotifyLoginStatusChangedOptionsInternal options, nint clientData, Epic.OnlineServices.Connect.OnLoginStatusChangedCallbackInternal notification);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Connect_CopyIdToken(nint handle, ref Epic.OnlineServices.Connect.CopyIdTokenOptionsInternal options, out nint outIdToken);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Connect_CopyProductUserExternalAccountByAccountId(nint handle, ref CopyProductUserExternalAccountByAccountIdOptionsInternal options, out nint outExternalAccountInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Connect_CopyProductUserExternalAccountByAccountType(nint handle, ref CopyProductUserExternalAccountByAccountTypeOptionsInternal options, out nint outExternalAccountInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Connect_CopyProductUserExternalAccountByIndex(nint handle, ref CopyProductUserExternalAccountByIndexOptionsInternal options, out nint outExternalAccountInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Connect_CopyProductUserInfo(nint handle, ref CopyProductUserInfoOptionsInternal options, out nint outExternalAccountInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_CreateDeviceId(nint handle, ref CreateDeviceIdOptionsInternal options, nint clientData, OnCreateDeviceIdCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_CreateUser(nint handle, ref Epic.OnlineServices.Connect.CreateUserOptionsInternal options, nint clientData, Epic.OnlineServices.Connect.OnCreateUserCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_DeleteDeviceId(nint handle, ref DeleteDeviceIdOptionsInternal options, nint clientData, OnDeleteDeviceIdCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_ExternalAccountInfo_Release(nint externalAccountInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Connect_GetExternalAccountMapping(nint handle, ref GetExternalAccountMappingsOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Connect_GetLoggedInUserByIndex(nint handle, int index);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_Connect_GetLoggedInUsersCount(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern LoginStatus EOS_Connect_GetLoginStatus(nint handle, nint localUserId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Connect_GetProductUserExternalAccountCount(nint handle, ref GetProductUserExternalAccountCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Connect_GetProductUserIdMapping(nint handle, ref GetProductUserIdMappingOptionsInternal options, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_IdToken_Release(nint idToken);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_LinkAccount(nint handle, ref Epic.OnlineServices.Connect.LinkAccountOptionsInternal options, nint clientData, Epic.OnlineServices.Connect.OnLinkAccountCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_Login(nint handle, ref Epic.OnlineServices.Connect.LoginOptionsInternal options, nint clientData, Epic.OnlineServices.Connect.OnLoginCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_Logout(nint handle, ref Epic.OnlineServices.Connect.LogoutOptionsInternal options, nint clientData, Epic.OnlineServices.Connect.OnLogoutCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_QueryExternalAccountMappings(nint handle, ref QueryExternalAccountMappingsOptionsInternal options, nint clientData, OnQueryExternalAccountMappingsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_QueryProductUserIdMappings(nint handle, ref QueryProductUserIdMappingsOptionsInternal options, nint clientData, OnQueryProductUserIdMappingsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_RemoveNotifyAuthExpiration(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_RemoveNotifyLoginStatusChanged(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_TransferDeviceIdAccount(nint handle, ref TransferDeviceIdAccountOptionsInternal options, nint clientData, OnTransferDeviceIdAccountCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_UnlinkAccount(nint handle, ref UnlinkAccountOptionsInternal options, nint clientData, OnUnlinkAccountCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Connect_VerifyIdToken(nint handle, ref Epic.OnlineServices.Connect.VerifyIdTokenOptionsInternal options, nint clientData, Epic.OnlineServices.Connect.OnVerifyIdTokenCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_ContinuanceToken_ToString(nint continuanceToken, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_AcceptRequestToJoin(nint handle, ref AcceptRequestToJoinOptionsInternal options, nint clientData, OnAcceptRequestToJoinCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_CustomInvites_AddNotifyCustomInviteAccepted(nint handle, ref AddNotifyCustomInviteAcceptedOptionsInternal options, nint clientData, OnCustomInviteAcceptedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_CustomInvites_AddNotifyCustomInviteReceived(nint handle, ref AddNotifyCustomInviteReceivedOptionsInternal options, nint clientData, OnCustomInviteReceivedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_CustomInvites_AddNotifyCustomInviteRejected(nint handle, ref AddNotifyCustomInviteRejectedOptionsInternal options, nint clientData, OnCustomInviteRejectedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_CustomInvites_AddNotifyRequestToJoinAccepted(nint handle, ref AddNotifyRequestToJoinAcceptedOptionsInternal options, nint clientData, OnRequestToJoinAcceptedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_CustomInvites_AddNotifyRequestToJoinReceived(nint handle, ref AddNotifyRequestToJoinReceivedOptionsInternal options, nint clientData, OnRequestToJoinReceivedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_CustomInvites_AddNotifyRequestToJoinRejected(nint handle, ref AddNotifyRequestToJoinRejectedOptionsInternal options, nint clientData, OnRequestToJoinRejectedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_CustomInvites_AddNotifyRequestToJoinResponseReceived(nint handle, ref AddNotifyRequestToJoinResponseReceivedOptionsInternal options, nint clientData, OnRequestToJoinResponseReceivedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_CustomInvites_AddNotifySendCustomNativeInviteRequested(nint handle, ref AddNotifySendCustomNativeInviteRequestedOptionsInternal options, nint clientData, OnSendCustomNativeInviteRequestedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_CustomInvites_DisableRequestToJoin(nint handle, ref DisableRequestToJoinOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_CustomInvites_FinalizeInvite(nint handle, ref FinalizeInviteOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_RejectRequestToJoin(nint handle, ref RejectRequestToJoinOptionsInternal options, nint clientData, OnRejectRequestToJoinCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_RemoveNotifyCustomInviteAccepted(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_RemoveNotifyCustomInviteReceived(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_RemoveNotifyCustomInviteRejected(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_RemoveNotifyRequestToJoinAccepted(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_RemoveNotifyRequestToJoinReceived(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_RemoveNotifyRequestToJoinRejected(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_RemoveNotifyRequestToJoinResponseReceived(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_RemoveNotifySendCustomNativeInviteRequested(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_SendCustomInvite(nint handle, ref SendCustomInviteOptionsInternal options, nint clientData, OnSendCustomInviteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_CustomInvites_SendRequestToJoin(nint handle, ref SendRequestToJoinOptionsInternal options, nint clientData, OnSendRequestToJoinCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_CustomInvites_SetCustomInvite(nint handle, ref SetCustomInviteOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_EApplicationStatus_ToString(ApplicationStatus applicationStatus);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_ENetworkStatus_ToString(NetworkStatus networkStatus);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_EResult_IsOperationComplete(Result result);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_EResult_ToString(Result result);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_CatalogItem_Release(nint catalogItem);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_CatalogOffer_Release(nint catalogOffer);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_CatalogRelease_Release(nint catalogRelease);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_Checkout(nint handle, ref CheckoutOptionsInternal options, nint clientData, OnCheckoutCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyEntitlementById(nint handle, ref CopyEntitlementByIdOptionsInternal options, out nint outEntitlement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyEntitlementByIndex(nint handle, ref CopyEntitlementByIndexOptionsInternal options, out nint outEntitlement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyEntitlementByNameAndIndex(nint handle, ref CopyEntitlementByNameAndIndexOptionsInternal options, out nint outEntitlement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyItemById(nint handle, ref CopyItemByIdOptionsInternal options, out nint outItem);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyItemImageInfoByIndex(nint handle, ref CopyItemImageInfoByIndexOptionsInternal options, out nint outImageInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyItemReleaseByIndex(nint handle, ref CopyItemReleaseByIndexOptionsInternal options, out nint outRelease);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyLastRedeemEntitlementsResultByIndex(nint handle, ref CopyLastRedeemEntitlementsResultByIndexOptionsInternal options, nint outEntitlementId, ref int inOutEntitlementIdLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyLastRedeemedEntitlementByIndex(nint handle, ref CopyLastRedeemedEntitlementByIndexOptionsInternal options, nint outRedeemedEntitlementId, ref int inOutRedeemedEntitlementIdLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyOfferById(nint handle, ref CopyOfferByIdOptionsInternal options, out nint outOffer);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyOfferByIndex(nint handle, ref CopyOfferByIndexOptionsInternal options, out nint outOffer);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyOfferImageInfoByIndex(nint handle, ref CopyOfferImageInfoByIndexOptionsInternal options, out nint outImageInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyOfferItemByIndex(nint handle, ref CopyOfferItemByIndexOptionsInternal options, out nint outItem);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyTransactionById(nint handle, ref CopyTransactionByIdOptionsInternal options, out nint outTransaction);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_CopyTransactionByIndex(nint handle, ref CopyTransactionByIndexOptionsInternal options, out nint outTransaction);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_Entitlement_Release(nint entitlement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetEntitlementsByNameCount(nint handle, ref GetEntitlementsByNameCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetEntitlementsCount(nint handle, ref GetEntitlementsCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetItemImageInfoCount(nint handle, ref GetItemImageInfoCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetItemReleaseCount(nint handle, ref GetItemReleaseCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetLastRedeemEntitlementsResultCount(nint handle, ref GetLastRedeemEntitlementsResultCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetLastRedeemedEntitlementsCount(nint handle, ref GetLastRedeemedEntitlementsCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetOfferCount(nint handle, ref GetOfferCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetOfferImageInfoCount(nint handle, ref GetOfferImageInfoCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetOfferItemCount(nint handle, ref GetOfferItemCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_GetTransactionCount(nint handle, ref GetTransactionCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_KeyImageInfo_Release(nint keyImageInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_QueryEntitlementToken(nint handle, ref QueryEntitlementTokenOptionsInternal options, nint clientData, OnQueryEntitlementTokenCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_QueryEntitlements(nint handle, ref QueryEntitlementsOptionsInternal options, nint clientData, OnQueryEntitlementsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_QueryOffers(nint handle, ref QueryOffersOptionsInternal options, nint clientData, OnQueryOffersCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_QueryOwnership(nint handle, ref QueryOwnershipOptionsInternal options, nint clientData, OnQueryOwnershipCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_QueryOwnershipBySandboxIds(nint handle, ref QueryOwnershipBySandboxIdsOptionsInternal options, nint clientData, OnQueryOwnershipBySandboxIdsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_QueryOwnershipToken(nint handle, ref QueryOwnershipTokenOptionsInternal options, nint clientData, OnQueryOwnershipTokenCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_RedeemEntitlements(nint handle, ref RedeemEntitlementsOptionsInternal options, nint clientData, OnRedeemEntitlementsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_Transaction_CopyEntitlementByIndex(nint handle, ref TransactionCopyEntitlementByIndexOptionsInternal options, out nint outEntitlement);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Ecom_Transaction_GetEntitlementsCount(nint handle, ref TransactionGetEntitlementsCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Ecom_Transaction_GetTransactionId(nint handle, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Ecom_Transaction_Release(nint transaction);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_EpicAccountId_FromString(nint accountIdString);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_EpicAccountId_IsValid(nint accountId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_EpicAccountId_ToString(nint accountId, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Friends_AcceptInvite(nint handle, ref AcceptInviteOptionsInternal options, nint clientData, OnAcceptInviteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Friends_AddNotifyBlockedUsersUpdate(nint handle, ref AddNotifyBlockedUsersUpdateOptionsInternal options, nint clientData, OnBlockedUsersUpdateCallbackInternal blockedUsersUpdateHandler);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Friends_AddNotifyFriendsUpdate(nint handle, ref AddNotifyFriendsUpdateOptionsInternal options, nint clientData, OnFriendsUpdateCallbackInternal friendsUpdateHandler);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Friends_GetBlockedUserAtIndex(nint handle, ref GetBlockedUserAtIndexOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_Friends_GetBlockedUsersCount(nint handle, ref GetBlockedUsersCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Friends_GetFriendAtIndex(nint handle, ref GetFriendAtIndexOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_Friends_GetFriendsCount(nint handle, ref GetFriendsCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern FriendsStatus EOS_Friends_GetStatus(nint handle, ref GetStatusOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Friends_QueryFriends(nint handle, ref QueryFriendsOptionsInternal options, nint clientData, OnQueryFriendsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Friends_RejectInvite(nint handle, ref Epic.OnlineServices.Friends.RejectInviteOptionsInternal options, nint clientData, Epic.OnlineServices.Friends.OnRejectInviteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Friends_RemoveNotifyBlockedUsersUpdate(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Friends_RemoveNotifyFriendsUpdate(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Friends_SendInvite(nint handle, ref Epic.OnlineServices.Friends.SendInviteOptionsInternal options, nint clientData, Epic.OnlineServices.Friends.OnSendInviteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_GetVersion();

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Initialize(ref InitializeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_IntegratedPlatformOptionsContainer_Add(nint handle, ref IntegratedPlatformOptionsContainerAddOptionsInternal inOptions);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_IntegratedPlatformOptionsContainer_Release(nint integratedPlatformOptionsContainerHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_IntegratedPlatform_AddNotifyUserLoginStatusChanged(nint handle, ref AddNotifyUserLoginStatusChangedOptionsInternal options, nint clientData, OnUserLoginStatusChangedCallbackInternal callbackFunction);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_IntegratedPlatform_ClearUserPreLogoutCallback(nint handle, ref ClearUserPreLogoutCallbackOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_IntegratedPlatform_CreateIntegratedPlatformOptionsContainer(ref CreateIntegratedPlatformOptionsContainerOptionsInternal options, out nint outIntegratedPlatformOptionsContainerHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_IntegratedPlatform_FinalizeDeferredUserLogout(nint handle, ref FinalizeDeferredUserLogoutOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_IntegratedPlatform_RemoveNotifyUserLoginStatusChanged(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_IntegratedPlatform_SetUserLoginStatus(nint handle, ref SetUserLoginStatusOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_IntegratedPlatform_SetUserPreLogoutCallback(nint handle, ref SetUserPreLogoutCallbackOptionsInternal options, nint clientData, OnUserPreLogoutCallbackInternal callbackFunction);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_KWS_AddNotifyPermissionsUpdateReceived(nint handle, ref AddNotifyPermissionsUpdateReceivedOptionsInternal options, nint clientData, OnPermissionsUpdateReceivedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_KWS_CopyPermissionByIndex(nint handle, ref CopyPermissionByIndexOptionsInternal options, out nint outPermission);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_KWS_CreateUser(nint handle, ref Epic.OnlineServices.KWS.CreateUserOptionsInternal options, nint clientData, Epic.OnlineServices.KWS.OnCreateUserCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_KWS_GetPermissionByKey(nint handle, ref GetPermissionByKeyOptionsInternal options, out KWSPermissionStatus outPermission);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_KWS_GetPermissionsCount(nint handle, ref GetPermissionsCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_KWS_PermissionStatus_Release(nint permissionStatus);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_KWS_QueryAgeGate(nint handle, ref QueryAgeGateOptionsInternal options, nint clientData, OnQueryAgeGateCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_KWS_QueryPermissions(nint handle, ref QueryPermissionsOptionsInternal options, nint clientData, OnQueryPermissionsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_KWS_RemoveNotifyPermissionsUpdateReceived(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_KWS_RequestPermissions(nint handle, ref RequestPermissionsOptionsInternal options, nint clientData, OnRequestPermissionsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_KWS_UpdateParentEmail(nint handle, ref UpdateParentEmailOptionsInternal options, nint clientData, OnUpdateParentEmailCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardDefinitionByIndex(nint handle, ref CopyLeaderboardDefinitionByIndexOptionsInternal options, out nint outLeaderboardDefinition);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardDefinitionByLeaderboardId(nint handle, ref CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal options, out nint outLeaderboardDefinition);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardRecordByIndex(nint handle, ref CopyLeaderboardRecordByIndexOptionsInternal options, out nint outLeaderboardRecord);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardRecordByUserId(nint handle, ref CopyLeaderboardRecordByUserIdOptionsInternal options, out nint outLeaderboardRecord);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardUserScoreByIndex(nint handle, ref CopyLeaderboardUserScoreByIndexOptionsInternal options, out nint outLeaderboardUserScore);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Leaderboards_CopyLeaderboardUserScoreByUserId(nint handle, ref CopyLeaderboardUserScoreByUserIdOptionsInternal options, out nint outLeaderboardUserScore);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Leaderboards_Definition_Release(nint leaderboardDefinition);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Leaderboards_GetLeaderboardDefinitionCount(nint handle, ref GetLeaderboardDefinitionCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Leaderboards_GetLeaderboardRecordCount(nint handle, ref GetLeaderboardRecordCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Leaderboards_GetLeaderboardUserScoreCount(nint handle, ref GetLeaderboardUserScoreCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Leaderboards_LeaderboardRecord_Release(nint leaderboardRecord);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Leaderboards_LeaderboardUserScore_Release(nint leaderboardUserScore);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Leaderboards_QueryLeaderboardDefinitions(nint handle, ref QueryLeaderboardDefinitionsOptionsInternal options, nint clientData, OnQueryLeaderboardDefinitionsCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Leaderboards_QueryLeaderboardRanks(nint handle, ref QueryLeaderboardRanksOptionsInternal options, nint clientData, OnQueryLeaderboardRanksCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Leaderboards_QueryLeaderboardUserScores(nint handle, ref QueryLeaderboardUserScoresOptionsInternal options, nint clientData, OnQueryLeaderboardUserScoresCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyDetails_CopyAttributeByIndex(nint handle, ref LobbyDetailsCopyAttributeByIndexOptionsInternal options, out nint outAttribute);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyDetails_CopyAttributeByKey(nint handle, ref LobbyDetailsCopyAttributeByKeyOptionsInternal options, out nint outAttribute);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyDetails_CopyInfo(nint handle, ref LobbyDetailsCopyInfoOptionsInternal options, out nint outLobbyDetailsInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyDetails_CopyMemberAttributeByIndex(nint handle, ref LobbyDetailsCopyMemberAttributeByIndexOptionsInternal options, out nint outAttribute);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyDetails_CopyMemberAttributeByKey(nint handle, ref LobbyDetailsCopyMemberAttributeByKeyOptionsInternal options, out nint outAttribute);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyDetails_CopyMemberInfo(nint handle, ref LobbyDetailsCopyMemberInfoOptionsInternal options, out nint outLobbyDetailsMemberInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_LobbyDetails_GetAttributeCount(nint handle, ref LobbyDetailsGetAttributeCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_LobbyDetails_GetLobbyOwner(nint handle, ref LobbyDetailsGetLobbyOwnerOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_LobbyDetails_GetMemberAttributeCount(nint handle, ref LobbyDetailsGetMemberAttributeCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_LobbyDetails_GetMemberByIndex(nint handle, ref LobbyDetailsGetMemberByIndexOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_LobbyDetails_GetMemberCount(nint handle, ref LobbyDetailsGetMemberCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_LobbyDetails_Info_Release(nint lobbyDetailsInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_LobbyDetails_MemberInfo_Release(nint lobbyDetailsMemberInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_LobbyDetails_Release(nint lobbyHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyModification_AddAttribute(nint handle, ref LobbyModificationAddAttributeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyModification_AddMemberAttribute(nint handle, ref LobbyModificationAddMemberAttributeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_LobbyModification_Release(nint lobbyModificationHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyModification_RemoveAttribute(nint handle, ref LobbyModificationRemoveAttributeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyModification_RemoveMemberAttribute(nint handle, ref LobbyModificationRemoveMemberAttributeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyModification_SetAllowedPlatformIds(nint handle, ref LobbyModificationSetAllowedPlatformIdsOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyModification_SetBucketId(nint handle, ref LobbyModificationSetBucketIdOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyModification_SetInvitesAllowed(nint handle, ref LobbyModificationSetInvitesAllowedOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyModification_SetMaxMembers(nint handle, ref LobbyModificationSetMaxMembersOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbyModification_SetPermissionLevel(nint handle, ref LobbyModificationSetPermissionLevelOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbySearch_CopySearchResultByIndex(nint handle, ref LobbySearchCopySearchResultByIndexOptionsInternal options, out nint outLobbyDetailsHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_LobbySearch_Find(nint handle, ref LobbySearchFindOptionsInternal options, nint clientData, LobbySearchOnFindCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_LobbySearch_GetSearchResultCount(nint handle, ref LobbySearchGetSearchResultCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_LobbySearch_Release(nint lobbySearchHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbySearch_RemoveParameter(nint handle, ref LobbySearchRemoveParameterOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbySearch_SetLobbyId(nint handle, ref LobbySearchSetLobbyIdOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbySearch_SetMaxResults(nint handle, ref LobbySearchSetMaxResultsOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbySearch_SetParameter(nint handle, ref LobbySearchSetParameterOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_LobbySearch_SetTargetUserId(nint handle, ref LobbySearchSetTargetUserIdOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifyJoinLobbyAccepted(nint handle, ref AddNotifyJoinLobbyAcceptedOptionsInternal options, nint clientData, OnJoinLobbyAcceptedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifyLeaveLobbyRequested(nint handle, ref AddNotifyLeaveLobbyRequestedOptionsInternal options, nint clientData, OnLeaveLobbyRequestedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyInviteAccepted(nint handle, ref AddNotifyLobbyInviteAcceptedOptionsInternal options, nint clientData, OnLobbyInviteAcceptedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyInviteReceived(nint handle, ref AddNotifyLobbyInviteReceivedOptionsInternal options, nint clientData, OnLobbyInviteReceivedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyInviteRejected(nint handle, ref AddNotifyLobbyInviteRejectedOptionsInternal options, nint clientData, OnLobbyInviteRejectedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyMemberStatusReceived(nint handle, ref AddNotifyLobbyMemberStatusReceivedOptionsInternal options, nint clientData, OnLobbyMemberStatusReceivedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyMemberUpdateReceived(nint handle, ref AddNotifyLobbyMemberUpdateReceivedOptionsInternal options, nint clientData, OnLobbyMemberUpdateReceivedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifyLobbyUpdateReceived(nint handle, ref AddNotifyLobbyUpdateReceivedOptionsInternal options, nint clientData, OnLobbyUpdateReceivedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifyRTCRoomConnectionChanged(nint handle, ref AddNotifyRTCRoomConnectionChangedOptionsInternal options, nint clientData, OnRTCRoomConnectionChangedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Lobby_AddNotifySendLobbyNativeInviteRequested(nint handle, ref AddNotifySendLobbyNativeInviteRequestedOptionsInternal options, nint clientData, OnSendLobbyNativeInviteRequestedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_Attribute_Release(nint lobbyAttribute);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_CopyLobbyDetailsHandle(nint handle, ref CopyLobbyDetailsHandleOptionsInternal options, out nint outLobbyDetailsHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_CopyLobbyDetailsHandleByInviteId(nint handle, ref CopyLobbyDetailsHandleByInviteIdOptionsInternal options, out nint outLobbyDetailsHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_CopyLobbyDetailsHandleByUiEventId(nint handle, ref CopyLobbyDetailsHandleByUiEventIdOptionsInternal options, out nint outLobbyDetailsHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_CreateLobby(nint handle, ref CreateLobbyOptionsInternal options, nint clientData, OnCreateLobbyCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_CreateLobbySearch(nint handle, ref CreateLobbySearchOptionsInternal options, out nint outLobbySearchHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_DestroyLobby(nint handle, ref DestroyLobbyOptionsInternal options, nint clientData, OnDestroyLobbyCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_GetConnectString(nint handle, ref GetConnectStringOptionsInternal options, nint outBuffer, ref uint inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Lobby_GetInviteCount(nint handle, ref Epic.OnlineServices.Lobby.GetInviteCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_GetInviteIdByIndex(nint handle, ref Epic.OnlineServices.Lobby.GetInviteIdByIndexOptionsInternal options, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_GetRTCRoomName(nint handle, ref GetRTCRoomNameOptionsInternal options, nint outBuffer, ref uint inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_HardMuteMember(nint handle, ref HardMuteMemberOptionsInternal options, nint clientData, OnHardMuteMemberCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_IsRTCRoomConnected(nint handle, ref IsRTCRoomConnectedOptionsInternal options, out int outIsConnected);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_JoinLobby(nint handle, ref JoinLobbyOptionsInternal options, nint clientData, OnJoinLobbyCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_JoinLobbyById(nint handle, ref JoinLobbyByIdOptionsInternal options, nint clientData, OnJoinLobbyByIdCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_JoinRTCRoom(nint handle, ref JoinRTCRoomOptionsInternal options, nint clientData, OnJoinRTCRoomCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_KickMember(nint handle, ref KickMemberOptionsInternal options, nint clientData, OnKickMemberCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_LeaveLobby(nint handle, ref LeaveLobbyOptionsInternal options, nint clientData, OnLeaveLobbyCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_LeaveRTCRoom(nint handle, ref LeaveRTCRoomOptionsInternal options, nint clientData, OnLeaveRTCRoomCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_ParseConnectString(nint handle, ref ParseConnectStringOptionsInternal options, nint outBuffer, ref uint inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_PromoteMember(nint handle, ref PromoteMemberOptionsInternal options, nint clientData, OnPromoteMemberCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_QueryInvites(nint handle, ref Epic.OnlineServices.Lobby.QueryInvitesOptionsInternal options, nint clientData, Epic.OnlineServices.Lobby.OnQueryInvitesCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RejectInvite(nint handle, ref Epic.OnlineServices.Lobby.RejectInviteOptionsInternal options, nint clientData, Epic.OnlineServices.Lobby.OnRejectInviteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifyJoinLobbyAccepted(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifyLeaveLobbyRequested(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyInviteAccepted(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyInviteReceived(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyInviteRejected(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyMemberStatusReceived(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyMemberUpdateReceived(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifyLobbyUpdateReceived(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifyRTCRoomConnectionChanged(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_RemoveNotifySendLobbyNativeInviteRequested(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_SendInvite(nint handle, ref Epic.OnlineServices.Lobby.SendInviteOptionsInternal options, nint clientData, Epic.OnlineServices.Lobby.OnSendInviteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Lobby_UpdateLobby(nint handle, ref UpdateLobbyOptionsInternal options, nint clientData, OnUpdateLobbyCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Lobby_UpdateLobbyModification(nint handle, ref UpdateLobbyModificationOptionsInternal options, out nint outLobbyModificationHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Logging_SetCallback(LogMessageFuncInternal callback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Logging_SetLogLevel(LogCategory logCategory, LogLevel logLevel);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Metrics_BeginPlayerSession(nint handle, ref BeginPlayerSessionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Metrics_EndPlayerSession(nint handle, ref EndPlayerSessionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Mods_CopyModInfo(nint handle, ref CopyModInfoOptionsInternal options, out nint outEnumeratedMods);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Mods_EnumerateMods(nint handle, ref EnumerateModsOptionsInternal options, nint clientData, OnEnumerateModsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Mods_InstallMod(nint handle, ref InstallModOptionsInternal options, nint clientData, OnInstallModCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Mods_ModInfo_Release(nint modInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Mods_UninstallMod(nint handle, ref UninstallModOptionsInternal options, nint clientData, OnUninstallModCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Mods_UpdateMod(nint handle, ref UpdateModOptionsInternal options, nint clientData, OnUpdateModCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_AcceptConnection(nint handle, ref AcceptConnectionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_P2P_AddNotifyIncomingPacketQueueFull(nint handle, ref AddNotifyIncomingPacketQueueFullOptionsInternal options, nint clientData, OnIncomingPacketQueueFullCallbackInternal incomingPacketQueueFullHandler);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_P2P_AddNotifyPeerConnectionClosed(nint handle, ref AddNotifyPeerConnectionClosedOptionsInternal options, nint clientData, OnRemoteConnectionClosedCallbackInternal connectionClosedHandler);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_P2P_AddNotifyPeerConnectionEstablished(nint handle, ref AddNotifyPeerConnectionEstablishedOptionsInternal options, nint clientData, OnPeerConnectionEstablishedCallbackInternal connectionEstablishedHandler);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_P2P_AddNotifyPeerConnectionInterrupted(nint handle, ref AddNotifyPeerConnectionInterruptedOptionsInternal options, nint clientData, OnPeerConnectionInterruptedCallbackInternal connectionInterruptedHandler);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_P2P_AddNotifyPeerConnectionRequest(nint handle, ref AddNotifyPeerConnectionRequestOptionsInternal options, nint clientData, OnIncomingConnectionRequestCallbackInternal connectionRequestHandler);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_ClearPacketQueue(nint handle, ref ClearPacketQueueOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_CloseConnection(nint handle, ref CloseConnectionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_CloseConnections(nint handle, ref CloseConnectionsOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_GetNATType(nint handle, ref GetNATTypeOptionsInternal options, out NATType outNATType);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_GetNextReceivedPacketSize(nint handle, ref GetNextReceivedPacketSizeOptionsInternal options, out uint outPacketSizeBytes);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_GetPacketQueueInfo(nint handle, ref GetPacketQueueInfoOptionsInternal options, out PacketQueueInfoInternal outPacketQueueInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_GetPortRange(nint handle, ref GetPortRangeOptionsInternal options, out ushort outPort, out ushort outNumAdditionalPortsToTry);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_GetRelayControl(nint handle, ref GetRelayControlOptionsInternal options, out RelayControl outRelayControl);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_P2P_QueryNATType(nint handle, ref QueryNATTypeOptionsInternal options, nint clientData, OnQueryNATTypeCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_ReceivePacket(nint handle, ref ReceivePacketOptionsInternal options, out nint outPeerId, nint outSocketId, out byte outChannel, nint outData, out uint outBytesWritten);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_P2P_RemoveNotifyIncomingPacketQueueFull(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_P2P_RemoveNotifyPeerConnectionClosed(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_P2P_RemoveNotifyPeerConnectionEstablished(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_P2P_RemoveNotifyPeerConnectionInterrupted(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_P2P_RemoveNotifyPeerConnectionRequest(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_SendPacket(nint handle, ref SendPacketOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_SetPacketQueueSize(nint handle, ref SetPacketQueueSizeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_SetPortRange(nint handle, ref SetPortRangeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_P2P_SetRelayControl(nint handle, ref SetRelayControlOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_CheckForLauncherAndRestart(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_Create(ref Epic.OnlineServices.Platform.OptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetAchievementsInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_GetActiveCountryCode(nint handle, nint localUserId, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_GetActiveLocaleCode(nint handle, nint localUserId, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetAntiCheatClientInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetAntiCheatServerInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ApplicationStatus EOS_Platform_GetApplicationStatus(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetAuthInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetConnectInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetCustomInvitesInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_GetDesktopCrossplayStatus(nint handle, ref GetDesktopCrossplayStatusOptionsInternal options, out DesktopCrossplayStatusInfoInternal outDesktopCrossplayStatusInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetEcomInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetFriendsInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetIntegratedPlatformInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetKWSInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetLeaderboardsInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetLobbyInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetMetricsInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetModsInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern NetworkStatus EOS_Platform_GetNetworkStatus(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_GetOverrideCountryCode(nint handle, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_GetOverrideLocaleCode(nint handle, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetP2PInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetPlayerDataStorageInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetPresenceInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetProgressionSnapshotInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetRTCAdminInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetRTCInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetReportsInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetSanctionsInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetSessionsInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetStatsInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetTitleStorageInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetUIInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_Platform_GetUserInfoInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Platform_Release(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_SetApplicationStatus(nint handle, ApplicationStatus newStatus);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_SetNetworkStatus(nint handle, NetworkStatus newStatus);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_SetOverrideCountryCode(nint handle, nint newCountryCode);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Platform_SetOverrideLocaleCode(nint handle, nint newLocaleCode);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Platform_Tick(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PlayerDataStorageFileTransferRequest_CancelRequest(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PlayerDataStorageFileTransferRequest_GetFileRequestState(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PlayerDataStorageFileTransferRequest_GetFilename(nint handle, uint filenameStringBufferSizeBytes, nint outStringBuffer, out int outStringLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_PlayerDataStorageFileTransferRequest_Release(nint playerDataStorageFileTransferHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PlayerDataStorage_CopyFileMetadataAtIndex(nint handle, ref Epic.OnlineServices.PlayerDataStorage.CopyFileMetadataAtIndexOptionsInternal copyFileMetadataOptions, out nint outMetadata);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PlayerDataStorage_CopyFileMetadataByFilename(nint handle, ref Epic.OnlineServices.PlayerDataStorage.CopyFileMetadataByFilenameOptionsInternal copyFileMetadataOptions, out nint outMetadata);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PlayerDataStorage_DeleteCache(nint handle, ref Epic.OnlineServices.PlayerDataStorage.DeleteCacheOptionsInternal options, nint clientData, Epic.OnlineServices.PlayerDataStorage.OnDeleteCacheCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_PlayerDataStorage_DeleteFile(nint handle, ref DeleteFileOptionsInternal deleteOptions, nint clientData, OnDeleteFileCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_PlayerDataStorage_DuplicateFile(nint handle, ref DuplicateFileOptionsInternal duplicateOptions, nint clientData, OnDuplicateFileCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_PlayerDataStorage_FileMetadata_Release(nint fileMetadata);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PlayerDataStorage_GetFileMetadataCount(nint handle, ref Epic.OnlineServices.PlayerDataStorage.GetFileMetadataCountOptionsInternal getFileMetadataCountOptions, out int outFileMetadataCount);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_PlayerDataStorage_QueryFile(nint handle, ref Epic.OnlineServices.PlayerDataStorage.QueryFileOptionsInternal queryFileOptions, nint clientData, Epic.OnlineServices.PlayerDataStorage.OnQueryFileCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_PlayerDataStorage_QueryFileList(nint handle, ref Epic.OnlineServices.PlayerDataStorage.QueryFileListOptionsInternal queryFileListOptions, nint clientData, Epic.OnlineServices.PlayerDataStorage.OnQueryFileListCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_PlayerDataStorage_ReadFile(nint handle, ref Epic.OnlineServices.PlayerDataStorage.ReadFileOptionsInternal readOptions, nint clientData, Epic.OnlineServices.PlayerDataStorage.OnReadFileCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_PlayerDataStorage_WriteFile(nint handle, ref WriteFileOptionsInternal writeOptions, nint clientData, OnWriteFileCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PresenceModification_DeleteData(nint handle, ref PresenceModificationDeleteDataOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_PresenceModification_Release(nint presenceModificationHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PresenceModification_SetData(nint handle, ref PresenceModificationSetDataOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PresenceModification_SetJoinInfo(nint handle, ref PresenceModificationSetJoinInfoOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PresenceModification_SetRawRichText(nint handle, ref PresenceModificationSetRawRichTextOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PresenceModification_SetStatus(nint handle, ref PresenceModificationSetStatusOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PresenceModification_SetTemplateData(nint handle, ref PresenceModificationSetTemplateDataOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_PresenceModification_SetTemplateId(nint handle, ref PresenceModificationSetTemplateIdOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Presence_AddNotifyJoinGameAccepted(nint handle, ref AddNotifyJoinGameAcceptedOptionsInternal options, nint clientData, OnJoinGameAcceptedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Presence_AddNotifyOnPresenceChanged(nint handle, ref AddNotifyOnPresenceChangedOptionsInternal options, nint clientData, OnPresenceChangedCallbackInternal notificationHandler);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Presence_CopyPresence(nint handle, ref CopyPresenceOptionsInternal options, out nint outPresence);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Presence_CreatePresenceModification(nint handle, ref CreatePresenceModificationOptionsInternal options, out nint outPresenceModificationHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Presence_GetJoinInfo(nint handle, ref GetJoinInfoOptionsInternal options, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_Presence_HasPresence(nint handle, ref HasPresenceOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Presence_Info_Release(nint presenceInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Presence_QueryPresence(nint handle, ref QueryPresenceOptionsInternal options, nint clientData, OnQueryPresenceCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Presence_RemoveNotifyJoinGameAccepted(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Presence_RemoveNotifyOnPresenceChanged(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Presence_SetPresence(nint handle, ref SetPresenceOptionsInternal options, nint clientData, SetPresenceCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_ProductUserId_FromString(nint productUserIdString);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_ProductUserId_IsValid(nint accountId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_ProductUserId_ToString(nint accountId, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_ProgressionSnapshot_AddProgression(nint handle, ref AddProgressionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_ProgressionSnapshot_BeginSnapshot(nint handle, ref BeginSnapshotOptionsInternal options, out uint outSnapshotId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_ProgressionSnapshot_DeleteSnapshot(nint handle, ref DeleteSnapshotOptionsInternal options, nint clientData, OnDeleteSnapshotCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_ProgressionSnapshot_EndSnapshot(nint handle, ref EndSnapshotOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_ProgressionSnapshot_SubmitSnapshot(nint handle, ref SubmitSnapshotOptionsInternal options, nint clientData, OnSubmitSnapshotCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCAdmin_CopyUserTokenByIndex(nint handle, ref CopyUserTokenByIndexOptionsInternal options, out nint outUserToken);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCAdmin_CopyUserTokenByUserId(nint handle, ref CopyUserTokenByUserIdOptionsInternal options, out nint outUserToken);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAdmin_Kick(nint handle, ref KickOptionsInternal options, nint clientData, OnKickCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAdmin_QueryJoinRoomToken(nint handle, ref QueryJoinRoomTokenOptionsInternal options, nint clientData, OnQueryJoinRoomTokenCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAdmin_SetParticipantHardMute(nint handle, ref SetParticipantHardMuteOptionsInternal options, nint clientData, OnSetParticipantHardMuteCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAdmin_UserToken_Release(nint userToken);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioBeforeRender(nint handle, ref AddNotifyAudioBeforeRenderOptionsInternal options, nint clientData, OnAudioBeforeRenderCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioBeforeSend(nint handle, ref AddNotifyAudioBeforeSendOptionsInternal options, nint clientData, OnAudioBeforeSendCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioDevicesChanged(nint handle, ref AddNotifyAudioDevicesChangedOptionsInternal options, nint clientData, OnAudioDevicesChangedCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioInputState(nint handle, ref AddNotifyAudioInputStateOptionsInternal options, nint clientData, OnAudioInputStateCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTCAudio_AddNotifyAudioOutputState(nint handle, ref AddNotifyAudioOutputStateOptionsInternal options, nint clientData, OnAudioOutputStateCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTCAudio_AddNotifyParticipantUpdated(nint handle, ref Epic.OnlineServices.RTCAudio.AddNotifyParticipantUpdatedOptionsInternal options, nint clientData, Epic.OnlineServices.RTCAudio.OnParticipantUpdatedCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCAudio_CopyInputDeviceInformationByIndex(nint handle, ref CopyInputDeviceInformationByIndexOptionsInternal options, out nint outInputDeviceInformation);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCAudio_CopyOutputDeviceInformationByIndex(nint handle, ref CopyOutputDeviceInformationByIndexOptionsInternal options, out nint outOutputDeviceInformation);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_RTCAudio_GetAudioInputDeviceByIndex(nint handle, ref GetAudioInputDeviceByIndexOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_RTCAudio_GetAudioInputDevicesCount(nint handle, ref GetAudioInputDevicesCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_RTCAudio_GetAudioOutputDeviceByIndex(nint handle, ref GetAudioOutputDeviceByIndexOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_RTCAudio_GetAudioOutputDevicesCount(nint handle, ref GetAudioOutputDevicesCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_RTCAudio_GetInputDevicesCount(nint handle, ref GetInputDevicesCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_RTCAudio_GetOutputDevicesCount(nint handle, ref GetOutputDevicesCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_InputDeviceInformation_Release(nint deviceInformation);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_OutputDeviceInformation_Release(nint deviceInformation);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_QueryInputDevicesInformation(nint handle, ref QueryInputDevicesInformationOptionsInternal options, nint clientData, OnQueryInputDevicesInformationCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_QueryOutputDevicesInformation(nint handle, ref QueryOutputDevicesInformationOptionsInternal options, nint clientData, OnQueryOutputDevicesInformationCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCAudio_RegisterPlatformAudioUser(nint handle, ref RegisterPlatformAudioUserOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_RegisterPlatformUser(nint handle, ref RegisterPlatformUserOptionsInternal options, nint clientData, OnRegisterPlatformUserCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioBeforeRender(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioBeforeSend(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioDevicesChanged(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioInputState(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_RemoveNotifyAudioOutputState(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_RemoveNotifyParticipantUpdated(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCAudio_SendAudio(nint handle, ref SendAudioOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCAudio_SetAudioInputSettings(nint handle, ref SetAudioInputSettingsOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCAudio_SetAudioOutputSettings(nint handle, ref SetAudioOutputSettingsOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_SetInputDeviceSettings(nint handle, ref SetInputDeviceSettingsOptionsInternal options, nint clientData, OnSetInputDeviceSettingsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_SetOutputDeviceSettings(nint handle, ref SetOutputDeviceSettingsOptionsInternal options, nint clientData, OnSetOutputDeviceSettingsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCAudio_UnregisterPlatformAudioUser(nint handle, ref UnregisterPlatformAudioUserOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_UnregisterPlatformUser(nint handle, ref UnregisterPlatformUserOptionsInternal options, nint clientData, OnUnregisterPlatformUserCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_UpdateParticipantVolume(nint handle, ref UpdateParticipantVolumeOptionsInternal options, nint clientData, OnUpdateParticipantVolumeCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_UpdateReceiving(nint handle, ref Epic.OnlineServices.RTCAudio.UpdateReceivingOptionsInternal options, nint clientData, Epic.OnlineServices.RTCAudio.OnUpdateReceivingCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_UpdateReceivingVolume(nint handle, ref UpdateReceivingVolumeOptionsInternal options, nint clientData, OnUpdateReceivingVolumeCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_UpdateSending(nint handle, ref Epic.OnlineServices.RTCAudio.UpdateSendingOptionsInternal options, nint clientData, Epic.OnlineServices.RTCAudio.OnUpdateSendingCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCAudio_UpdateSendingVolume(nint handle, ref UpdateSendingVolumeOptionsInternal options, nint clientData, OnUpdateSendingVolumeCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTCData_AddNotifyDataReceived(nint handle, ref AddNotifyDataReceivedOptionsInternal options, nint clientData, OnDataReceivedCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTCData_AddNotifyParticipantUpdated(nint handle, ref Epic.OnlineServices.RTCData.AddNotifyParticipantUpdatedOptionsInternal options, nint clientData, Epic.OnlineServices.RTCData.OnParticipantUpdatedCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCData_RemoveNotifyDataReceived(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCData_RemoveNotifyParticipantUpdated(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTCData_SendData(nint handle, ref SendDataOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCData_UpdateReceiving(nint handle, ref Epic.OnlineServices.RTCData.UpdateReceivingOptionsInternal options, nint clientData, Epic.OnlineServices.RTCData.OnUpdateReceivingCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTCData_UpdateSending(nint handle, ref Epic.OnlineServices.RTCData.UpdateSendingOptionsInternal options, nint clientData, Epic.OnlineServices.RTCData.OnUpdateSendingCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTC_AddNotifyDisconnected(nint handle, ref AddNotifyDisconnectedOptionsInternal options, nint clientData, OnDisconnectedCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTC_AddNotifyParticipantStatusChanged(nint handle, ref AddNotifyParticipantStatusChangedOptionsInternal options, nint clientData, OnParticipantStatusChangedCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTC_AddNotifyRoomBeforeJoin(nint handle, ref AddNotifyRoomBeforeJoinOptionsInternal options, nint clientData, OnRoomBeforeJoinCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_RTC_AddNotifyRoomStatisticsUpdated(nint handle, ref AddNotifyRoomStatisticsUpdatedOptionsInternal options, nint clientData, OnRoomStatisticsUpdatedCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTC_BlockParticipant(nint handle, ref BlockParticipantOptionsInternal options, nint clientData, OnBlockParticipantCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_RTC_GetAudioInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_RTC_GetDataInterface(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTC_JoinRoom(nint handle, ref JoinRoomOptionsInternal options, nint clientData, OnJoinRoomCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTC_LeaveRoom(nint handle, ref LeaveRoomOptionsInternal options, nint clientData, OnLeaveRoomCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTC_RemoveNotifyDisconnected(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTC_RemoveNotifyParticipantStatusChanged(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTC_RemoveNotifyRoomBeforeJoin(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_RTC_RemoveNotifyRoomStatisticsUpdated(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTC_SetRoomSetting(nint handle, ref SetRoomSettingOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_RTC_SetSetting(nint handle, ref SetSettingOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Reports_SendPlayerBehaviorReport(nint handle, ref SendPlayerBehaviorReportOptionsInternal options, nint clientData, OnSendPlayerBehaviorReportCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sanctions_CopyPlayerSanctionByIndex(nint handle, ref CopyPlayerSanctionByIndexOptionsInternal options, out nint outSanction);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sanctions_CreatePlayerSanctionAppeal(nint handle, ref CreatePlayerSanctionAppealOptionsInternal options, nint clientData, CreatePlayerSanctionAppealCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Sanctions_GetPlayerSanctionCount(nint handle, ref GetPlayerSanctionCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sanctions_PlayerSanction_Release(nint sanction);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sanctions_QueryActivePlayerSanctions(nint handle, ref QueryActivePlayerSanctionsOptionsInternal options, nint clientData, OnQueryActivePlayerSanctionsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_SessionDetails_Attribute_Release(nint sessionAttribute);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionDetails_CopyInfo(nint handle, ref SessionDetailsCopyInfoOptionsInternal options, out nint outSessionInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionDetails_CopySessionAttributeByIndex(nint handle, ref SessionDetailsCopySessionAttributeByIndexOptionsInternal options, out nint outSessionAttribute);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionDetails_CopySessionAttributeByKey(nint handle, ref SessionDetailsCopySessionAttributeByKeyOptionsInternal options, out nint outSessionAttribute);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_SessionDetails_GetSessionAttributeCount(nint handle, ref SessionDetailsGetSessionAttributeCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_SessionDetails_Info_Release(nint sessionInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_SessionDetails_Release(nint sessionHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionModification_AddAttribute(nint handle, ref SessionModificationAddAttributeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_SessionModification_Release(nint sessionModificationHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionModification_RemoveAttribute(nint handle, ref SessionModificationRemoveAttributeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionModification_SetAllowedPlatformIds(nint handle, ref SessionModificationSetAllowedPlatformIdsOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionModification_SetBucketId(nint handle, ref SessionModificationSetBucketIdOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionModification_SetHostAddress(nint handle, ref SessionModificationSetHostAddressOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionModification_SetInvitesAllowed(nint handle, ref SessionModificationSetInvitesAllowedOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionModification_SetJoinInProgressAllowed(nint handle, ref SessionModificationSetJoinInProgressAllowedOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionModification_SetMaxPlayers(nint handle, ref SessionModificationSetMaxPlayersOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionModification_SetPermissionLevel(nint handle, ref SessionModificationSetPermissionLevelOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionSearch_CopySearchResultByIndex(nint handle, ref SessionSearchCopySearchResultByIndexOptionsInternal options, out nint outSessionHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_SessionSearch_Find(nint handle, ref SessionSearchFindOptionsInternal options, nint clientData, SessionSearchOnFindCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_SessionSearch_GetSearchResultCount(nint handle, ref SessionSearchGetSearchResultCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_SessionSearch_Release(nint sessionSearchHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionSearch_RemoveParameter(nint handle, ref SessionSearchRemoveParameterOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionSearch_SetMaxResults(nint handle, ref SessionSearchSetMaxResultsOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionSearch_SetParameter(nint handle, ref SessionSearchSetParameterOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionSearch_SetSessionId(nint handle, ref SessionSearchSetSessionIdOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_SessionSearch_SetTargetUserId(nint handle, ref SessionSearchSetTargetUserIdOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Sessions_AddNotifyJoinSessionAccepted(nint handle, ref AddNotifyJoinSessionAcceptedOptionsInternal options, nint clientData, OnJoinSessionAcceptedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Sessions_AddNotifyLeaveSessionRequested(nint handle, ref AddNotifyLeaveSessionRequestedOptionsInternal options, nint clientData, OnLeaveSessionRequestedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Sessions_AddNotifySendSessionNativeInviteRequested(nint handle, ref AddNotifySendSessionNativeInviteRequestedOptionsInternal options, nint clientData, OnSendSessionNativeInviteRequestedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Sessions_AddNotifySessionInviteAccepted(nint handle, ref AddNotifySessionInviteAcceptedOptionsInternal options, nint clientData, OnSessionInviteAcceptedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Sessions_AddNotifySessionInviteReceived(nint handle, ref AddNotifySessionInviteReceivedOptionsInternal options, nint clientData, OnSessionInviteReceivedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_Sessions_AddNotifySessionInviteRejected(nint handle, ref AddNotifySessionInviteRejectedOptionsInternal options, nint clientData, OnSessionInviteRejectedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_CopyActiveSessionHandle(nint handle, ref CopyActiveSessionHandleOptionsInternal options, out nint outSessionHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_CopySessionHandleByInviteId(nint handle, ref CopySessionHandleByInviteIdOptionsInternal options, out nint outSessionHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_CopySessionHandleByUiEventId(nint handle, ref CopySessionHandleByUiEventIdOptionsInternal options, out nint outSessionHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_CopySessionHandleForPresence(nint handle, ref CopySessionHandleForPresenceOptionsInternal options, out nint outSessionHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_CreateSessionModification(nint handle, ref CreateSessionModificationOptionsInternal options, out nint outSessionModificationHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_CreateSessionSearch(nint handle, ref CreateSessionSearchOptionsInternal options, out nint outSessionSearchHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_DestroySession(nint handle, ref DestroySessionOptionsInternal options, nint clientData, OnDestroySessionCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_DumpSessionState(nint handle, ref DumpSessionStateOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_EndSession(nint handle, ref Epic.OnlineServices.Sessions.EndSessionOptionsInternal options, nint clientData, OnEndSessionCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Sessions_GetInviteCount(nint handle, ref Epic.OnlineServices.Sessions.GetInviteCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_GetInviteIdByIndex(nint handle, ref Epic.OnlineServices.Sessions.GetInviteIdByIndexOptionsInternal options, nint outBuffer, ref int inOutBufferLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_IsUserInSession(nint handle, ref IsUserInSessionOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_JoinSession(nint handle, ref JoinSessionOptionsInternal options, nint clientData, OnJoinSessionCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_QueryInvites(nint handle, ref Epic.OnlineServices.Sessions.QueryInvitesOptionsInternal options, nint clientData, Epic.OnlineServices.Sessions.OnQueryInvitesCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_RegisterPlayers(nint handle, ref RegisterPlayersOptionsInternal options, nint clientData, OnRegisterPlayersCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_RejectInvite(nint handle, ref Epic.OnlineServices.Sessions.RejectInviteOptionsInternal options, nint clientData, Epic.OnlineServices.Sessions.OnRejectInviteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_RemoveNotifyJoinSessionAccepted(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_RemoveNotifyLeaveSessionRequested(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_RemoveNotifySendSessionNativeInviteRequested(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_RemoveNotifySessionInviteAccepted(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_RemoveNotifySessionInviteReceived(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_RemoveNotifySessionInviteRejected(nint handle, ulong inId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_SendInvite(nint handle, ref Epic.OnlineServices.Sessions.SendInviteOptionsInternal options, nint clientData, Epic.OnlineServices.Sessions.OnSendInviteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_StartSession(nint handle, ref StartSessionOptionsInternal options, nint clientData, OnStartSessionCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_UnregisterPlayers(nint handle, ref UnregisterPlayersOptionsInternal options, nint clientData, OnUnregisterPlayersCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Sessions_UpdateSession(nint handle, ref UpdateSessionOptionsInternal options, nint clientData, OnUpdateSessionCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Sessions_UpdateSessionModification(nint handle, ref UpdateSessionModificationOptionsInternal options, out nint outSessionModificationHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Shutdown();

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Stats_CopyStatByIndex(nint handle, ref CopyStatByIndexOptionsInternal options, out nint outStat);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_Stats_CopyStatByName(nint handle, ref CopyStatByNameOptionsInternal options, out nint outStat);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_Stats_GetStatsCount(nint handle, ref GetStatCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Stats_IngestStat(nint handle, ref IngestStatOptionsInternal options, nint clientData, OnIngestStatCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Stats_QueryStats(nint handle, ref QueryStatsOptionsInternal options, nint clientData, OnQueryStatsCompleteCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_Stats_Stat_Release(nint stat);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_TitleStorageFileTransferRequest_CancelRequest(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_TitleStorageFileTransferRequest_GetFileRequestState(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_TitleStorageFileTransferRequest_GetFilename(nint handle, uint filenameStringBufferSizeBytes, nint outStringBuffer, out int outStringLength);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_TitleStorageFileTransferRequest_Release(nint titleStorageFileTransferHandle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_TitleStorage_CopyFileMetadataAtIndex(nint handle, ref Epic.OnlineServices.TitleStorage.CopyFileMetadataAtIndexOptionsInternal options, out nint outMetadata);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_TitleStorage_CopyFileMetadataByFilename(nint handle, ref Epic.OnlineServices.TitleStorage.CopyFileMetadataByFilenameOptionsInternal options, out nint outMetadata);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_TitleStorage_DeleteCache(nint handle, ref Epic.OnlineServices.TitleStorage.DeleteCacheOptionsInternal options, nint clientData, Epic.OnlineServices.TitleStorage.OnDeleteCacheCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_TitleStorage_FileMetadata_Release(nint fileMetadata);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_TitleStorage_GetFileMetadataCount(nint handle, ref Epic.OnlineServices.TitleStorage.GetFileMetadataCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_TitleStorage_QueryFile(nint handle, ref Epic.OnlineServices.TitleStorage.QueryFileOptionsInternal options, nint clientData, Epic.OnlineServices.TitleStorage.OnQueryFileCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_TitleStorage_QueryFileList(nint handle, ref Epic.OnlineServices.TitleStorage.QueryFileListOptionsInternal options, nint clientData, Epic.OnlineServices.TitleStorage.OnQueryFileListCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern nint EOS_TitleStorage_ReadFile(nint handle, ref Epic.OnlineServices.TitleStorage.ReadFileOptionsInternal options, nint clientData, Epic.OnlineServices.TitleStorage.OnReadFileCompleteCallbackInternal completionCallback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UI_AcknowledgeEventId(nint handle, ref AcknowledgeEventIdOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_UI_AddNotifyDisplaySettingsUpdated(nint handle, ref AddNotifyDisplaySettingsUpdatedOptionsInternal options, nint clientData, OnDisplaySettingsUpdatedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_UI_AddNotifyMemoryMonitor(nint handle, ref AddNotifyMemoryMonitorOptionsInternal options, nint clientData, OnMemoryMonitorCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern ulong EOS_UI_AddNotifyOnScreenKeyboardRequested(nint handle, ref AddNotifyOnScreenKeyboardRequestedOptionsInternal options, nint clientData, OnScreenKeyboardRequestedCallbackInternal notificationFn);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UI_ConfigureOnScreenKeyboard(nint handle, ref ConfigureOnScreenKeyboardOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_UI_GetFriendsExclusiveInput(nint handle, ref GetFriendsExclusiveInputOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_UI_GetFriendsVisible(nint handle, ref GetFriendsVisibleOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern NotificationLocation EOS_UI_GetNotificationLocationPreference(nint handle);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern InputStateButtonFlags EOS_UI_GetToggleFriendsButton(nint handle, ref GetToggleFriendsButtonOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern KeyCombination EOS_UI_GetToggleFriendsKey(nint handle, ref GetToggleFriendsKeyOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UI_HideFriends(nint handle, ref HideFriendsOptionsInternal options, nint clientData, OnHideFriendsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_UI_IsSocialOverlayPaused(nint handle, ref IsSocialOverlayPausedOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_UI_IsValidButtonCombination(nint handle, InputStateButtonFlags buttonCombination);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern int EOS_UI_IsValidKeyCombination(nint handle, KeyCombination keyCombination);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UI_PauseSocialOverlay(nint handle, ref PauseSocialOverlayOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UI_PrePresent(nint handle, ref PrePresentOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UI_RemoveNotifyDisplaySettingsUpdated(nint handle, ulong id);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UI_RemoveNotifyMemoryMonitor(nint handle, ulong id);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UI_RemoveNotifyOnScreenKeyboardRequested(nint handle, ulong id);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UI_ReportInputState(nint handle, ref ReportInputStateOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UI_SetDisplayPreference(nint handle, ref SetDisplayPreferenceOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UI_SetToggleFriendsButton(nint handle, ref SetToggleFriendsButtonOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UI_SetToggleFriendsKey(nint handle, ref SetToggleFriendsKeyOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UI_ShowBlockPlayer(nint handle, ref ShowBlockPlayerOptionsInternal options, nint clientData, OnShowBlockPlayerCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UI_ShowFriends(nint handle, ref ShowFriendsOptionsInternal options, nint clientData, OnShowFriendsCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UI_ShowNativeProfile(nint handle, ref ShowNativeProfileOptionsInternal options, nint clientData, OnShowNativeProfileCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UI_ShowReportPlayer(nint handle, ref ShowReportPlayerOptionsInternal options, nint clientData, OnShowReportPlayerCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UserInfo_BestDisplayName_Release(nint bestDisplayName);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UserInfo_CopyBestDisplayName(nint handle, ref CopyBestDisplayNameOptionsInternal options, out nint outBestDisplayName);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UserInfo_CopyBestDisplayNameWithPlatform(nint handle, ref CopyBestDisplayNameWithPlatformOptionsInternal options, out nint outBestDisplayName);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UserInfo_CopyExternalUserInfoByAccountId(nint handle, ref CopyExternalUserInfoByAccountIdOptionsInternal options, out nint outExternalUserInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UserInfo_CopyExternalUserInfoByAccountType(nint handle, ref CopyExternalUserInfoByAccountTypeOptionsInternal options, out nint outExternalUserInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UserInfo_CopyExternalUserInfoByIndex(nint handle, ref CopyExternalUserInfoByIndexOptionsInternal options, out nint outExternalUserInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern Result EOS_UserInfo_CopyUserInfo(nint handle, ref CopyUserInfoOptionsInternal options, out nint outUserInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UserInfo_ExternalUserInfo_Release(nint externalUserInfo);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_UserInfo_GetExternalUserInfoCount(nint handle, ref GetExternalUserInfoCountOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern uint EOS_UserInfo_GetLocalPlatformType(nint handle, ref GetLocalPlatformTypeOptionsInternal options);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UserInfo_QueryUserInfo(nint handle, ref QueryUserInfoOptionsInternal options, nint clientData, OnQueryUserInfoCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UserInfo_QueryUserInfoByDisplayName(nint handle, ref QueryUserInfoByDisplayNameOptionsInternal options, nint clientData, OnQueryUserInfoByDisplayNameCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UserInfo_QueryUserInfoByExternalAccount(nint handle, ref QueryUserInfoByExternalAccountOptionsInternal options, nint clientData, OnQueryUserInfoByExternalAccountCallbackInternal completionDelegate);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl)]
	internal static extern void EOS_UserInfo_Release(nint userInfo);
}
