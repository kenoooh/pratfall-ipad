using System;

public class OfflineNetworkConnectionManager : NetworkConnectionManagerBase
{
	public override string GetLocalUserId()
	{
		return "offline";
	}

	public override bool IsInitialized()
	{
		return true;
	}

	public override void Connect(NetworkLobbyMember member, Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: true);
	}

	public override void Disconnect(NetworkLobbyMember member, Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: true);
	}

	protected override void InternalSendData(NetworkMessageSendParams sendParams)
	{
	}
}
