#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Logging;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAudio;
using Epic.OnlineServices.Sanctions;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

public static class EosManager
{
	public enum LoginMode
	{
		Unknown,
		Native,
		DeviceId
	}

	public static Action<bool> OnLoginComplete;

	public static Action<bool> OnSteamLoginComplete;

	private static int _failedLoginAttempts;

	private static readonly List<string> TempUsernames = new List<string>(32);

	private static bool _isRefreshing;

	public static bool IsInitialized { get; private set; }

	public static EosConfig Config { get; private set; }

	public static bool IsLoggingIn { get; private set; }

	public static bool IsLoggedIn { get; private set; }

	public static bool IsSanctioned { get; private set; }

	public static LoginMode CurrentLoginMode { get; private set; } = LoginMode.Unknown;

	public static PlatformInterface Platform { get; private set; }

	public static ProductUserId LocalUser { get; private set; }

	public static string LocalUserId { get; private set; }

	public static bool IsLocalUserValid => LocalUser != null;

	public static bool Initialize(EosConfig config, bool login)
	{
		try
		{
			if (IsInitialized)
			{
				return true;
			}
			IsInitialized = true;
			Config = config;
			if (!EosNativeLibrary.Load())
			{
				Log.Error("Failed to load EOS library", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 57);
				return false;
			}
			if (!InitializePlatform())
			{
				Log.Error("Failed to initialize EOS", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 63);
				return false;
			}
			InitializeLogging(Config.LogLevel);
			InitializeDiagnosticLogging();
			if (!CreatePlatform())
			{
				Log.Error("Failed to create EOS platform", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 72);
				return false;
			}
			SetupLoginRefresh();
			if (login)
			{
				InitialLogin();
			}
			if (Config.IsRtcEnabled)
			{
				EosRtcManager.UpdateInputDevices();
			}
			return true;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return false;
		}
	}

	private static bool InitializePlatform()
	{
		InitializeOptions initializeOptions = new InitializeOptions
		{
			ProductName = Game.Config.GameName,
			ProductVersion = Game.Version.ToString()
		};
		Epic.OnlineServices.Result initializeResult = PlatformInterface.Initialize(ref initializeOptions);
		if (initializeResult != Epic.OnlineServices.Result.Success)
		{
			Log.Error($"EOS_Initialize failed: {initializeResult}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 132);
		}
		return initializeResult == Epic.OnlineServices.Result.Success;
	}

	private static bool CreatePlatform()
	{
		WindowsOptions options = new WindowsOptions
		{
			ProductId = Config.ProductId,
			SandboxId = Config.SandboxId,
			DeploymentId = Config.DeploymentId,
			ClientCredentials = new ClientCredentials
			{
				ClientId = Config.ClientId,
				ClientSecret = Config.ClientSecret
			},
			IsServer = false,
			Flags = (PlatformFlags.DisableOverlay | PlatformFlags.DisableSocialOverlay)
		};
		if (Config.IsRtcEnabled)
		{
			options.RTCOptions = new WindowsRTCOptions
			{
				BackgroundMode = RTCBackgroundMode.KeepRoomsAlive,
				PlatformSpecificOptions = new WindowsRTCOptionsPlatformSpecificOptions
				{
					XAudio29DllPath = GetXAudioDllPath()
				}
			};
		}
		Platform = PlatformInterface.Create(ref options);
		return Platform != null;
	}

	public static void SetNetworkAvailable(bool isAvailable)
	{
		SetNetworkStatus(isAvailable ? NetworkStatus.Online : NetworkStatus.Disabled);
	}

	public static void SetNetworkStatus(NetworkStatus status)
	{
		if (!(Platform == null))
		{
			Platform.SetNetworkStatus(status);
		}
	}

	public static void SetApplicationStatus(ApplicationStatus status)
	{
		if (IsInitialized && !(Platform == null))
		{
			Platform.SetApplicationStatus(status);
		}
	}

	private static void InitializeLogging(LogLevel logLevel)
	{
		if (logLevel == LogLevel.Off)
		{
			return;
		}
		LoggingInterface.SetLogLevel(LogCategory.AllCategories, logLevel);
		LoggingInterface.SetCallback(delegate(ref LogMessage logMessage)
		{
			LogLevel level = logMessage.Level;
			if (level != LogLevel.Fatal && level != LogLevel.Error)
			{
				_ = 300;
			}
			else
			{
				Log.Error($"{logMessage.Category}: {logMessage.Message}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 253);
			}
		});
	}

	private static void InitializeDiagnosticLogging()
	{
		if (false)
		{
			if (Config.LogLevel == LogLevel.Off)
			{
				InitializeLogging(LogLevel.Warning);
			}
			LogCategory[] array = new LogCategory[6]
			{
				LogCategory.Lobby,
				LogCategory.Messaging,
				LogCategory.Connect,
				LogCategory.Presence,
				LogCategory.Rtc,
				LogCategory.P2P
			};
			int num = 0;
			while (num < array.Length)
			{
				LoggingInterface.SetLogLevel(array[num], LogLevel.Info);
				num++;
			}
			Log.Always("EOS diagnostic logging enabled (--qh-eos-log)", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 286);
		}
	}

	private static string GetXAudioDllPath()
	{
		return Path.Combine(AppContext.BaseDirectory, "xaudio2_9redist.dll");
	}

	public static void Update()
	{
		if (IsInitialized)
		{
			Platform?.Tick();
		}
	}

	public static void Shutdown()
	{
		if (!IsInitialized)
		{
			return;
		}
		IsInitialized = false;
		try
		{
			Platform?.Release();
			Platform = null;
			PlatformInterface.Shutdown();
			Log.Always("EOS shut down", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 341);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public static void InitialLogin()
	{
		if (Config != null)
		{
			Login(Config.TryNativeLogin ? LoginMode.Native : LoginMode.DeviceId);
		}
	}

	public static void Login(bool force, Action<bool> onComplete)
	{
		if (!IsInitialized || Platform == null)
		{
			onComplete?.Invoke(obj: false);
		}
		else if (IsLoggingIn)
		{
			OnLoginComplete = (Action<bool>)Delegate.Combine(OnLoginComplete, new Action<bool>(OnComplete));
		}
		else
		{
			Login(Config.TryNativeLogin ? LoginMode.Native : LoginMode.DeviceId, force, onComplete);
		}
		void OnComplete(bool success)
		{
			OnLoginComplete = (Action<bool>)Delegate.Remove(OnLoginComplete, new Action<bool>(OnComplete));
			onComplete?.Invoke(success);
		}
	}

	private static void Login(LoginMode mode, bool force = false, Action<bool> onComplete = null)
	{
		if ((IsLoggedIn && !force) || mode == LoginMode.Unknown)
		{
			onComplete?.Invoke(obj: true);
			return;
		}
		IsLoggingIn = true;
		if (mode == LoginMode.Native)
		{
			StartSteamLogin(delegate(bool loginSuccess, ProductUserId loggedInUser)
			{
				OnSteamLoginComplete?.Invoke(loginSuccess);
				if (!loginSuccess)
				{
					Login(LoginMode.DeviceId, force, onComplete);
				}
				else
				{
					ProcessLoginResult(loginSuccess: true, loggedInUser, mode, force, onComplete);
				}
			});
		}
		else
		{
			StartDeviceIdLogin(delegate(bool loginSuccess, ProductUserId loggedInUser)
			{
				ProcessLoginResult(loginSuccess, loggedInUser, mode, force, onComplete);
			});
		}
	}

	private static void ProcessLoginResult(bool loginSuccess, ProductUserId loggedInUser, LoginMode loginMode, bool force, Action<bool> onComplete)
	{
		if (!loginSuccess && _isRefreshing && LocalUser != null)
		{
			_failedLoginAttempts++;
			IsLoggingIn = false;
			int retrySeconds = ((_failedLoginAttempts < 5) ? 10 : 60);
			Log.Error($"EOS login refresh failed (attempt {_failedLoginAttempts}), keeping the current login, retry in {retrySeconds} s", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 492);
			WaitJob.Create(delegate
			{
				Login(loginMode, force: true, onComplete);
			}, retrySeconds);
			return;
		}
		if (loginSuccess)
		{
			_isRefreshing = false;
		}
		IsLoggedIn = loginSuccess;
		LocalUser = loggedInUser;
		LocalUserId = ((LocalUser != null) ? LocalUser.ToString() : null);
		if (loginSuccess)
		{
			CurrentLoginMode = loginMode;
			if (Config.IsLobbyEnabled)
			{
				EosLobbyManager.Initialize();
			}
			if (Config.IsP2PEnabled)
			{
				EosP2PManager.Initialize();
			}
		}
		else
		{
			_failedLoginAttempts++;
			if (_failedLoginAttempts < Config.MaxLoginAttempts)
			{
				WaitJob.Create(delegate
				{
					Login(loginMode, force, onComplete);
				}, 0.5);
				return;
			}
		}
		_failedLoginAttempts = 0;
		IsLoggingIn = false;
		IsSanctioned = false;
		Log.Always($"Login completed: {loginSuccess} ({CurrentLoginMode})", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 526);
		if (loginSuccess)
		{
			GetIsSanctioned(delegate(bool sanctioned)
			{
				IsSanctioned = sanctioned;
			});
		}
		OnLoginComplete?.Invoke(loginSuccess);
		onComplete?.Invoke(loginSuccess);
	}

	private static void StartDeviceIdLogin(Action<bool, ProductUserId> onComplete)
	{
		Log.Always("DeviceId login started", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 548);
		CreateDeviceId(delegate(bool createSuccess)
		{
			if (createSuccess)
			{
				LoginWithDeviceId(onComplete);
			}
			else
			{
				onComplete?.Invoke(arg1: false, null);
			}
		});
	}

	private static void CreateDeviceId(Action<bool> onComplete)
	{
		if (IsLoggedIn)
		{
			onComplete?.Invoke(obj: true);
			return;
		}
		DeleteDeviceId(delegate
		{
			CreateDeviceIdOptions options = new CreateDeviceIdOptions
			{
				DeviceModel = "DesktopSteam"
			};
			Platform.GetConnectInterface().CreateDeviceId(ref options, null, delegate(ref CreateDeviceIdCallbackInfo data)
			{
				if (data.ResultCode.IsOperationComplete())
				{
					bool flag = data.ResultCode == Epic.OnlineServices.Result.Success || data.ResultCode == Epic.OnlineServices.Result.DuplicateNotAllowed;
					if (!flag)
					{
						Log.Error($"DeviceId create failed:\n{data.ResultCode}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 591);
					}
					onComplete?.Invoke(flag);
				}
			});
		});
	}

	private static void DeleteDeviceId(Action onComplete = null)
	{
		if (!Game.IsRunningInEditor || !Config.ResetDeviceId)
		{
			onComplete?.Invoke();
			return;
		}
		DeleteDeviceIdOptions deleteDeviceIdOpts = default(DeleteDeviceIdOptions);
		Platform.GetConnectInterface().DeleteDeviceId(ref deleteDeviceIdOpts, null, delegate
		{
			onComplete?.Invoke();
		});
	}

	private static void LoginWithDeviceId(Action<bool, ProductUserId> onComplete)
	{
		LoginOptions loginOptions = new LoginOptions
		{
			Credentials = new Credentials
			{
				Type = ExternalCredentialType.DeviceidAccessToken
			},
			UserLoginInfo = new UserLoginInfo
			{
				DisplayName = Game.Platform.GetUser().Name
			}
		};
		Platform.GetConnectInterface().Login(ref loginOptions, null, delegate(ref LoginCallbackInfo data)
		{
			if (data.ResultCode.IsOperationComplete())
			{
				bool flag = data.ResultCode == Epic.OnlineServices.Result.Success;
				if (!flag)
				{
					Log.Error($"DeviceId login failed:\n{data.ResultCode}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 632);
				}
				onComplete?.Invoke(flag, data.LocalUserId);
			}
		});
	}

	private static async Task StartSteamLogin(Action<bool, ProductUserId> onComplete)
	{
		Log.Always("Steam login started", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 644);
		await GetSteamAuthTicket(delegate(string token)
		{
			if (string.IsNullOrEmpty(token))
			{
				onComplete?.Invoke(arg1: false, null);
			}
			else
			{
				LoginOptions options = new LoginOptions
				{
					Credentials = new Credentials
					{
						Type = ExternalCredentialType.SteamSessionTicket,
						Token = token
					}
				};
				Platform.GetConnectInterface().Login(ref options, null, delegate(ref LoginCallbackInfo loginData)
				{
					if (loginData.ResultCode.IsOperationComplete())
					{
						if (loginData.ResultCode == Epic.OnlineServices.Result.InvalidUser)
						{
							CreateUserOptions options2 = new CreateUserOptions
							{
								ContinuanceToken = loginData.ContinuanceToken
							};
							Platform.GetConnectInterface().CreateUser(ref options2, null, delegate(ref CreateUserCallbackInfo createData)
							{
								if (createData.ResultCode.IsOperationComplete())
								{
									bool flag2 = createData.ResultCode == Epic.OnlineServices.Result.Success;
									if (!flag2)
									{
										Log.Error($"Steam user create error:\n{createData.ResultCode}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 682);
									}
									onComplete?.Invoke(flag2, createData.LocalUserId);
								}
							});
						}
						else
						{
							bool flag = loginData.ResultCode == Epic.OnlineServices.Result.Success;
							if (!flag)
							{
								Log.Error($"Steam login error:\n{loginData.ResultCode}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 690);
							}
							onComplete?.Invoke(flag, loginData.LocalUserId);
						}
					}
				});
			}
		});
	}

	private static async Task GetSteamAuthTicket(Action<string> onComplete, int tryCount = 0)
	{
#if !IOS && !DISABLE_STEAMWORKS
		if (!SteamClient.IsValid || tryCount > 3)
		{
			Log.Error("Failed to get Steam auth ticket, max retries reached", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 701);
			onComplete?.Invoke(null);
			return;
		}
		AuthTicket ticket = await SteamUser.GetAuthTicketForWebApiAsync(Config.SteamIdentity);
		if (ticket == null || ticket.Data == null)
		{
			Log.Always("Steam ticket is null", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 710);
			await Task.Delay(500);
			await GetSteamAuthTicket(onComplete, tryCount + 1);
			return;
		}
		string token = BitConverter.ToString(ticket.Data);
		if (string.IsNullOrEmpty(token))
		{
			Log.Always("Steam ticket data is empty", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 720);
			await Task.Delay(500);
			await GetSteamAuthTicket(onComplete, tryCount + 1);
		}
		else
		{
			onComplete?.Invoke(token.Replace("-", ""));
		}
#else
		await Task.CompletedTask;
		onComplete?.Invoke(null);
#endif
	}

	private static void SetupLoginRefresh()
	{
		try
		{
			AddNotifyAuthExpirationOptions options = default(AddNotifyAuthExpirationOptions);
			Platform.GetConnectInterface().AddNotifyAuthExpiration(ref options, null, delegate
			{
				Log.Always("Refreshing EOS login", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 921);
				_isRefreshing = true;
				_failedLoginAttempts = 0;
				Login(CurrentLoginMode, force: true, delegate(bool success)
				{
					Log.Always($"EOS login refreshed with success: {success}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 925);
				});
			});
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public static ulong RegisterAudioBeforeRenderNotify(Action<ProductUserId, uint, short[]> onBeforeRender)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			return 0uL;
		}
		return EosRtcAudioCallbacks.RegisterBeforeRender(roomName, LocalUser, unmixedAudio: true, onBeforeRender);
	}

	public static void UnregisterAudioBeforeRenderNotify(ulong notificationId)
	{
		EosRtcAudioCallbacks.UnregisterBeforeRender(notificationId);
	}

	public static ulong RegisterAddNotifyParticipantStatusChanged(Action onChange)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			return 0uL;
		}
		AddNotifyParticipantStatusChangedOptions options = new AddNotifyParticipantStatusChangedOptions
		{
			LocalUserId = LocalUser,
			RoomName = roomName
		};
		return Platform.GetRTCInterface().AddNotifyParticipantStatusChanged(ref options, null, delegate
		{
			onChange?.Invoke();
		});
	}

	public static void UnregisterAddNotifyParticipantStatusChanged(ulong notificationId)
	{
		Platform.GetRTCInterface().RemoveNotifyParticipantStatusChanged(notificationId);
	}

	public static ulong RegisterAddNotifyParticipantUpdated(Action<(ProductUserId Participant, bool IsSpeaking, bool IsEnabled)> onChange)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			return 0uL;
		}
		AddNotifyParticipantUpdatedOptions options = new AddNotifyParticipantUpdatedOptions
		{
			LocalUserId = LocalUser,
			RoomName = roomName
		};
		return Platform.GetRTCInterface().GetAudioInterface().AddNotifyParticipantUpdated(ref options, null, delegate(ref ParticipantUpdatedCallbackInfo data)
		{
			onChange?.Invoke((data.ParticipantId, data.Speaking, data.AudioStatus == RTCAudioStatus.Enabled));
		});
	}

	public static void UnregisterAddNotifyParticipantUpdated(ulong notificationId)
	{
		Platform.GetRTCInterface().GetAudioInterface().RemoveNotifyParticipantUpdated(notificationId);
	}

	public static ulong RegisterAddNotifyAudioBeforeSend(Action<(short[] Frames, uint SampleRate)> onChange)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			return 0uL;
		}
		return EosRtcAudioCallbacks.RegisterBeforeSend(roomName, LocalUser, onChange);
	}

	public static void UnregisterAddNotifyAudioBeforeSend(ulong notificationId)
	{
		EosRtcAudioCallbacks.UnregisterBeforeSend(notificationId);
	}

	public static void UpdateParticipantRtcVolume(ProductUserId otherPlayer, float volume, Action<bool> onComplete = null)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		UpdateParticipantVolumeOptions options = new UpdateParticipantVolumeOptions
		{
			LocalUserId = LocalUser,
			RoomName = roomName,
			ParticipantId = otherPlayer,
			Volume = volume
		};
		Platform.GetRTCInterface().GetAudioInterface().UpdateParticipantVolume(ref options, null, delegate(ref UpdateParticipantVolumeCallbackInfo data)
		{
			onComplete?.Invoke(data.ResultCode == Epic.OnlineServices.Result.Success);
		});
	}

	public static void UpdateSendingRtcVolume(float volume, Action<bool> onComplete = null)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		UpdateSendingVolumeOptions options = new UpdateSendingVolumeOptions
		{
			LocalUserId = LocalUser,
			RoomName = roomName
		};
		Platform.GetRTCInterface().GetAudioInterface().UpdateSendingVolume(ref options, null, delegate(ref UpdateSendingVolumeCallbackInfo data)
		{
			onComplete?.Invoke(data.ResultCode == Epic.OnlineServices.Result.Success);
		});
	}

	public static void UpdateReceivingRtcVolume(float volume, Action<bool> onComplete = null)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		UpdateReceivingVolumeOptions options = new UpdateReceivingVolumeOptions
		{
			LocalUserId = LocalUser,
			RoomName = roomName
		};
		Platform.GetRTCInterface().GetAudioInterface().UpdateReceivingVolume(ref options, null, delegate(ref UpdateReceivingVolumeCallbackInfo data)
		{
			onComplete?.Invoke(data.ResultCode == Epic.OnlineServices.Result.Success);
		});
	}

	public static void SetPlayerRtcAudioEnabled(bool audioEnabled, Action<bool> onComplete = null)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		UpdateSendingOptions options = new UpdateSendingOptions
		{
			LocalUserId = LocalUser,
			RoomName = roomName,
			AudioStatus = (audioEnabled ? RTCAudioStatus.Enabled : RTCAudioStatus.Disabled)
		};
		Platform.GetRTCInterface().GetAudioInterface().UpdateSending(ref options, null, delegate(ref UpdateSendingCallbackInfo data)
		{
			onComplete?.Invoke(data.ResultCode == Epic.OnlineServices.Result.Success);
		});
	}

	public static void SetPlayerRtcAudioEnabled(bool audioEnabled, ProductUserId otherPlayer, Action<bool> onComplete = null)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		UpdateReceivingOptions options = new UpdateReceivingOptions
		{
			LocalUserId = LocalUser,
			ParticipantId = otherPlayer,
			RoomName = roomName,
			AudioEnabled = audioEnabled
		};
		Platform.GetRTCInterface().GetAudioInterface().UpdateReceiving(ref options, null, delegate(ref UpdateReceivingCallbackInfo data)
		{
			onComplete?.Invoke(data.ResultCode == Epic.OnlineServices.Result.Success);
		});
	}

	public static bool SetRtcSettings(Utf8String settingName, Utf8String settingValue)
	{
		SetSettingOptions option = new SetSettingOptions
		{
			SettingName = settingName,
			SettingValue = settingValue
		};
		Epic.OnlineServices.Result result = Platform.GetRTCInterface().SetSetting(ref option);
		if (result != Epic.OnlineServices.Result.Success)
		{
			Log.Error($"SetRtcSettings failed: {result}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosManager.cs", 1123);
		}
		return result == Epic.OnlineServices.Result.Success;
	}

	public static void SetRtcUserBlocked(ProductUserId otherPlayer, bool isBlocked, Action<bool> onComplete = null)
	{
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId);
		if (roomName == null)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		BlockParticipantOptions options = new BlockParticipantOptions
		{
			LocalUserId = LocalUser,
			RoomName = roomName,
			ParticipantId = otherPlayer,
			Blocked = isBlocked
		};
		Platform.GetRTCInterface().BlockParticipant(ref options, null, delegate(ref BlockParticipantCallbackInfo data)
		{
			onComplete?.Invoke(data.ResultCode == Epic.OnlineServices.Result.Success);
		});
	}

	private static void GetIsSanctioned(Action<bool> onComplete)
	{
		QueryActivePlayerSanctionsOptions options = new QueryActivePlayerSanctionsOptions
		{
			LocalUserId = LocalUser,
			TargetUserId = LocalUser
		};
		Platform.GetSanctionsInterface().QueryActivePlayerSanctions(ref options, null, delegate(ref QueryActivePlayerSanctionsCallbackInfo data)
		{
			if (data.ResultCode != Epic.OnlineServices.Result.Success)
			{
				onComplete?.Invoke(obj: false);
			}
			else
			{
				GetPlayerSanctionCountOptions options2 = new GetPlayerSanctionCountOptions
				{
					TargetUserId = data.TargetUserId
				};
				uint playerSanctionCount = Platform.GetSanctionsInterface().GetPlayerSanctionCount(ref options2);
				onComplete?.Invoke(playerSanctionCount != 0);
			}
		});
	}

	public static void ResolveUserNames(List<ProductUserId> userIds, Action<bool, List<string>> onComplete = null)
	{
		QueryProductUserIdMappingsOptions options = new QueryProductUserIdMappingsOptions
		{
			LocalUserId = LocalUser,
			ProductUserIds = userIds.ToArray()
		};
		Platform.GetConnectInterface().QueryProductUserIdMappings(ref options, null, delegate(ref QueryProductUserIdMappingsCallbackInfo data)
		{
			if (data.ResultCode != Epic.OnlineServices.Result.Success)
			{
				onComplete?.Invoke(arg1: false, null);
			}
			else
			{
				TempUsernames.Clear();
				for (int i = 0; i < userIds.Count; i++)
				{
					CopyProductUserInfoOptions options2 = new CopyProductUserInfoOptions
					{
						TargetUserId = userIds[i]
					};
					if (Platform.GetConnectInterface().CopyProductUserInfo(ref options2, out var outExternalAccountInfo) != Epic.OnlineServices.Result.Success || !outExternalAccountInfo.HasValue)
					{
						TempUsernames.Add(null);
					}
					else
					{
						TempUsernames.Add(outExternalAccountInfo.Value.DisplayName);
					}
				}
				onComplete?.Invoke(arg1: true, TempUsernames);
			}
		});
	}
}
