using System;

public static class OnlineService
{
	private static bool _hasPendingNetworkAvailable;

	private static bool _pendingNetworkAvailable;

	public static IOnlineService Current { get; private set; }

	public static void Register(IOnlineService service)
	{
		Current = service;
		if (service != null && _hasPendingNetworkAvailable)
		{
			_hasPendingNetworkAvailable = false;
			service.SetNetworkAvailable(_pendingNetworkAvailable);
		}
	}

	public static void Login(bool force, Action<bool> onComplete)
	{
		if (Current == null)
		{
			onComplete?.Invoke(obj: false);
		}
		else
		{
			Current.Login(force, onComplete);
		}
	}

	public static void SetNetworkAvailable(bool isAvailable)
	{
		if (Current == null)
		{
			_hasPendingNetworkAvailable = true;
			_pendingNetworkAvailable = isAvailable;
		}
		else
		{
			Current.SetNetworkAvailable(isAvailable);
		}
	}

	public static OnlinePlayPermission GetOnlinePlayPermission()
	{
		return Current?.GetOnlinePlayPermission() ?? OnlinePlayPermission.Failed;
	}
}
