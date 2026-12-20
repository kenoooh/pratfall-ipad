#if !IOS && !DISABLE_STEAMWORKS
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Steamworks;
using Steamworks.Data;
using Steamworks.Ugc;

public static class Steam
{
	private static SteamId? _userId;

	private static string _userName;

	private static bool _hasCheckedSteamDeck;

	private static bool _isRunningOnSteamDeck;

	public static SteamId UserId
	{
		get
		{
			if (!_userId.HasValue && SteamClient.IsValid)
			{
				_userId = SteamClient.SteamId;
			}
			return _userId ?? ((SteamId)0uL);
		}
	}

	public static string UserName
	{
		get
		{
			if (string.IsNullOrEmpty(_userName) && SteamClient.IsValid)
			{
				_userName = SteamClient.Name;
			}
			return _userName;
		}
	}

	public static bool IsOverlayOpen { get; private set; }

	public static void Setup()
	{
		SteamFriends.OnGameOverlayActivated += SteamFriendsOnOnGameOverlayActivated;
	}

	public static void Shutdown()
	{
		SteamFriends.OnGameOverlayActivated -= SteamFriendsOnOnGameOverlayActivated;
		StopPlaytimeTrackingForAllItems();
	}

	private static void SteamFriendsOnOnGameOverlayActivated(bool open)
	{
		IsOverlayOpen = open;
	}

	public static string GetSteamGameLanguage()
	{
		if (!SteamClient.IsValid)
		{
			return null;
		}
		return SteamApps.GameLanguage;
	}

	public static string GetSteamUiLanguage()
	{
		if (!SteamClient.IsValid)
		{
			return null;
		}
		return SteamUtils.SteamUILanguage;
	}

	public static bool IsRunningOnSteamDeck()
	{
		try
		{
			if (!SteamClient.IsValid)
			{
				return false;
			}
			if (!_hasCheckedSteamDeck)
			{
				_isRunningOnSteamDeck = SteamUtils.IsRunningOnSteamDeck;
				_hasCheckedSteamDeck = true;
			}
			return _isRunningOnSteamDeck;
		}
		catch
		{
			return false;
		}
	}

	public static bool OpenSteamWishlistOverlay(uint appId)
	{
		if (!SteamClient.IsValid || IsOverlayOpen)
		{
			return false;
		}
		SteamFriends.OpenStoreOverlay(new AppId
		{
			Value = appId
		});
		return true;
	}

	public static bool OpenSteamFriendsListOverlay()
	{
		if (!SteamClient.IsValid || IsOverlayOpen)
		{
			return false;
		}
		SteamFriends.OpenOverlay("friends");
		return true;
	}

	public static bool OpenSteamSettingsOverlay()
	{
		if (!SteamClient.IsValid || IsOverlayOpen)
		{
			return false;
		}
		SteamFriends.OpenOverlay("settings");
		return true;
	}

	public static bool OpenSteamWebOverlay(string url)
	{
		if (!SteamClient.IsValid || IsOverlayOpen)
		{
			return false;
		}
		SteamFriends.OpenWebOverlay(url);
		return true;
	}

	public static Screenshot? UploadScreenshot(string path, int width = 1920, int height = 1080)
	{
		if (!SteamClient.IsValid)
		{
			return null;
		}
		return SteamScreenshots.AddScreenshot(ProjectSettings.GlobalizePath(path), null, width, height);
	}

	public static void GetUserAvatar(SteamId userId, Action<Godot.Image> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(null);
		}
		else
		{
			GetUserAvatarAsync(userId, onComplete);
		}
	}

	private static async Task GetUserAvatarAsync(SteamId userId, Action<Godot.Image> onComplete)
	{
		Steamworks.Data.Image? avatar = await SteamFriends.GetLargeAvatarAsync(userId);
		if (!avatar.HasValue)
		{
			onComplete?.Invoke(null);
			return;
		}
		uint width = avatar.Value.Width;
		int height = (int)avatar.Value.Height;
		Godot.Image image = Godot.Image.CreateFromData((int)width, height, useMipmaps: false, Godot.Image.Format.Rgba8, avatar.Value.Data);
		onComplete?.Invoke(image);
	}

	public static void SetupWorkshopCallbacks(Action onItemDownloaded)
	{
		SteamUGC.OnDownloadItemResult += delegate(Result result)
		{
			if (result == Result.OK)
			{
				onItemDownloaded?.Invoke();
			}
		};
	}

	public static void GetAllSubscribedWorkshopItems(Action<List<Item>> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(null);
		}
		else
		{
			GetAllSubscribedWorkshopItemsAsync(onComplete);
		}
	}

	private static async Task GetAllSubscribedWorkshopItemsAsync(Action<List<Item>> onComplete)
	{
		List<Item> allItems = new List<Item>(16);
		int page = 1;
		while (true)
		{
			try
			{
				ResultPage? result = await Query.Items.WhereUserSubscribed().GetPageAsync(page);
				if (result.HasValue)
				{
					Item[] items = result.Value.Entries.ToArray();
					if (items.Length != 0)
					{
						allItems.AddRange(items);
						page++;
						continue;
					}
				}
			}
			catch
			{
			}
			break;
		}
		onComplete?.Invoke(allItems);
	}

	public static void DownloadWorkshopItem(ulong workshopItemId, bool highPriority = false)
	{
		if (SteamClient.IsValid && workshopItemId != 0L)
		{
			SteamUGC.Download(workshopItemId, highPriority);
		}
	}

	public static void StartPlaytimeTracking(ulong workshopItemId)
	{
		if (SteamClient.IsValid && workshopItemId != 0L)
		{
			SteamUGC.StartPlaytimeTracking(workshopItemId);
		}
	}

	public static void StopPlaytimeTracking(ulong workshopItemId)
	{
		if (SteamClient.IsValid && workshopItemId != 0L)
		{
			SteamUGC.StopPlaytimeTracking(workshopItemId);
		}
	}

	public static void StopPlaytimeTrackingForAllItems()
	{
		if (SteamClient.IsValid)
		{
			SteamUGC.StopPlaytimeTrackingForAllItems();
		}
	}

	public static void StartTimelineGamePhase()
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.StartGamePhase();
		}
	}

	public static void EndTimelineGamePhase()
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.EndGamePhase();
		}
	}

	public static void AddTimelineEvent(string title, string description, string icon, uint priority = 0u, float startOffsetSeconds = 0f)
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.AddInstantaneousTimelineEvent(title, description, icon, priority, startOffsetSeconds, TimelineEventClipPriority.Standard);
		}
	}

	public static void SetTimelineTooltip(string description, float startOffsetSeconds = 0f)
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.SetTimelineTooltip(description, startOffsetSeconds);
		}
	}

	public static void ClearTimelineTooltip(float timeOffsetSeconds = 0f)
	{
		if (SteamClient.IsValid)
		{
			SteamTimeline.ClearTimelineTooltip(timeOffsetSeconds);
		}
	}
}
#else
using System;
using Godot;

public static class Steam
{
	public static ulong UserId => 0uL;
	public static string UserName => string.Empty;
	public static bool IsOverlayOpen => false;

	public static void Setup() { }
	public static void Shutdown() { }
	public static string GetSteamGameLanguage() => null;
	public static string GetSteamUiLanguage() => null;
	public static bool IsRunningOnSteamDeck() => false;
	public static bool OpenSteamWishlistOverlay(uint appId) => false;
	public static bool OpenSteamFriendsListOverlay() => false;
	public static bool OpenSteamSettingsOverlay() => false;
	public static bool OpenSteamWebOverlay(string url) => false;
	public static void GetUserAvatar(ulong userId, Action<Godot.Image> onComplete) => onComplete?.Invoke(null);
	public static void SetupWorkshopCallbacks(Action onItemDownloaded) { }
	public static void DownloadWorkshopItem(ulong workshopItemId, bool highPriority = false) { }
	public static void StartPlaytimeTracking(ulong workshopItemId) { }
	public static void StopPlaytimeTracking(ulong workshopItemId) { }
	public static void StopPlaytimeTrackingForAllItems() { }
	public static void StartTimelineGamePhase() { }
	public static void EndTimelineGamePhase() { }
	public static void AddTimelineEvent(string title, string description, string icon, uint priority = 0u, float startOffsetSeconds = 0f) { }
	public static void SetTimelineTooltip(string description, float startOffsetSeconds = 0f) { }
	public static void ClearTimelineTooltip(float timeOffsetSeconds = 0f) { }
}
#endif
