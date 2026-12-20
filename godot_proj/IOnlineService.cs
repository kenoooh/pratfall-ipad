using System;

public interface IOnlineService
{
	void Login(bool force, Action<bool> onComplete);

	void SetNetworkAvailable(bool isAvailable);

	OnlinePlayPermission GetOnlinePlayPermission();
}
