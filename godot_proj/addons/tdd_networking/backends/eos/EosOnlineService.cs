using System;

public class EosOnlineService : IOnlineService
{
	public void Login(bool force, Action<bool> onComplete)
	{
		EosManager.Login(force, onComplete);
	}

	public void SetNetworkAvailable(bool isAvailable)
	{
		EosManager.SetNetworkAvailable(isAvailable);
	}

	public OnlinePlayPermission GetOnlinePlayPermission()
	{
		return OnlinePlayPermission.Allowed;
	}
}
