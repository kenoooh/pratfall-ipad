using System;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;

public class EosNetworkConnectionManager_Cs : EosNetworkConnectionManager
{
	public EosNetworkConnectionManager_Cs()
	{
		EosP2PManager.OnPacketReceived = (Action<ProductUserId, byte, SocketId, ReadOnlyMemory<byte>>)Delegate.Combine(EosP2PManager.OnPacketReceived, new Action<ProductUserId, byte, SocketId, ReadOnlyMemory<byte>>(OnPacketReceived_Cs));
		EosP2PManager.OnConnectionInterrupted = (Action<ProductUserId>)Delegate.Combine(EosP2PManager.OnConnectionInterrupted, new Action<ProductUserId>(OnConnectionInterrupted_Cs));
		EosP2PManager.OnConnectionAccepted = (Action<ProductUserId>)Delegate.Combine(EosP2PManager.OnConnectionAccepted, new Action<ProductUserId>(OnConnectionAccepted_Cs));
		EosP2PManager.OnConnectionEstablished = (Action<ProductUserId>)Delegate.Combine(EosP2PManager.OnConnectionEstablished, new Action<ProductUserId>(OnConnectionAccepted_Cs));
	}

	~EosNetworkConnectionManager_Cs()
	{
		EosP2PManager.OnPacketReceived = (Action<ProductUserId, byte, SocketId, ReadOnlyMemory<byte>>)Delegate.Remove(EosP2PManager.OnPacketReceived, new Action<ProductUserId, byte, SocketId, ReadOnlyMemory<byte>>(OnPacketReceived_Cs));
		EosP2PManager.OnConnectionInterrupted = (Action<ProductUserId>)Delegate.Remove(EosP2PManager.OnConnectionInterrupted, new Action<ProductUserId>(OnConnectionInterrupted_Cs));
		EosP2PManager.OnConnectionAccepted = (Action<ProductUserId>)Delegate.Remove(EosP2PManager.OnConnectionAccepted, new Action<ProductUserId>(OnConnectionAccepted_Cs));
		EosP2PManager.OnConnectionEstablished = (Action<ProductUserId>)Delegate.Remove(EosP2PManager.OnConnectionEstablished, new Action<ProductUserId>(OnConnectionAccepted_Cs));
	}

	private void OnPacketReceived_Cs(ProductUserId senderId, byte channel, SocketId socket, ReadOnlyMemory<byte> data)
	{
		OnPacketReceived(senderId, channel, data);
	}

	private static void OnConnectionAccepted_Cs(ProductUserId remoteUserId)
	{
		if (Network.LobbyManager != null)
		{
			NetworkConnectionManagerBase.MarkTransportAccepted(Network.LobbyManager.GetMemberByEosId(remoteUserId));
		}
	}

	private static void OnConnectionInterrupted_Cs(ProductUserId remoteUserId)
	{
		if (Network.LobbyManager != null)
		{
			NetworkConnectionManagerBase.MarkTransportInterrupted(Network.LobbyManager.GetMemberByEosId(remoteUserId));
		}
	}

	public override void UpdateNatType(Action<NetworkNatType> onComplete = null)
	{
		if (base.NatType != NetworkNatType.Unknown && base.NatType != NetworkNatType.NotSupported)
		{
			onComplete?.Invoke(base.NatType);
			return;
		}
		EosP2PManager.GetNatType(delegate(NATType natType)
		{
			onComplete?.Invoke(ConvertNatType(natType));
		});
	}

	public static NetworkNatType ConvertNatType(NATType natType)
	{
		return natType switch
		{
			NATType.Strict => NetworkNatType.Strict, 
			NATType.Moderate => NetworkNatType.Moderate, 
			NATType.Open => NetworkNatType.Open, 
			_ => NetworkNatType.Unknown, 
		};
	}
}
