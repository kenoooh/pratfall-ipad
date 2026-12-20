#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using Godot;

public class NetworkCacheManager
{
	private readonly ByteBufferReader _reader = new ByteBufferReader(0);

	private readonly List<NetworkVarCacheData> _varData = new List<NetworkVarCacheData>(256);

	private bool _isApplying;

	public static TrackedArrayPool<byte> ArrayPool { get; } = new TrackedArrayPool<byte>();

	public void Cleanup()
	{
		_reader.SeekZero();
		ClearCache();
	}

	public void ApplyData()
	{
		if (_varData.Count == 0)
		{
			return;
		}
		_isApplying = true;
		ulong now = Time.GetTicksMsec();
		int keep = 0;
		try
		{
			for (int i = 0; i < _varData.Count; i++)
			{
				NetworkVarCacheData varData = _varData[i];
				if (varData.Data == null)
				{
					continue;
				}
				NetworkVarBase networkVar = Network.ComponentManager.GetNetworkVar(varData.NetworkId, varData.Index);
				if (networkVar == null)
				{
					if (now - varData.Time >= Network.Config.MaxNetVarCacheAgeInMs && Network.Config.RemoveOutdatedNetVarsFromCache)
					{
						_varData[i] = default(NetworkVarCacheData);
						ArrayPool.Return(varData.Data);
						continue;
					}
					if (keep != i)
					{
						_varData[keep] = varData;
						_varData[i] = default(NetworkVarCacheData);
					}
					keep++;
					continue;
				}
				_varData[i] = default(NetworkVarCacheData);
				try
				{
					_reader.SeekZero();
					_reader.Replace(varData.Data);
					networkVar.Deserialize(_reader);
					networkVar.ApplyData();
				}
				catch (Exception exception)
				{
					CrashReporter.CaptureException(exception);
				}
				ArrayPool.Return(varData.Data);
			}
		}
		finally
		{
			_isApplying = false;
		}
		int count = keep;
		keep = 0;
		for (int j = 0; j < count; j++)
		{
			if (_varData[j].Data != null)
			{
				_varData[keep++] = _varData[j];
			}
		}
		for (int i2 = _varData.Count - 1; i2 >= keep; i2--)
		{
			_varData.RemoveAt(i2);
		}
	}

	public void AddNetworkVarDataToCache(NetworkId networkId, byte index, ReadOnlyMemory<byte> data)
	{
		RemoveNetworkVarDataFromCache(networkId, index);
		byte[] dataArray = ArrayPool.Rent(data.Length);
		data.CopyTo(dataArray);
		NetworkVarCacheData networkVarData = new NetworkVarCacheData
		{
			NetworkId = networkId,
			Index = index,
			Data = dataArray,
			Time = Time.GetTicksMsec()
		};
		_varData.Add(networkVarData);
	}

	private void RemoveDataAtIndex(int index)
	{
		NetworkVarCacheData varData = _varData[index];
		if (varData.Data != null)
		{
			if (_isApplying)
			{
				_varData[index] = default(NetworkVarCacheData);
			}
			else
			{
				_varData.RemoveAt(index);
			}
			ArrayPool.Return(varData.Data);
		}
	}

	private void RemoveNetworkVarDataFromCache(NetworkId networkId, byte index)
	{
		for (int i = _varData.Count - 1; i >= 0; i--)
		{
			NetworkVarCacheData varData = _varData[i];
			if (varData.NetworkId.Id == networkId.Id && varData.Index == index)
			{
				RemoveDataAtIndex(i);
			}
		}
	}

	private void ClearCache()
	{
		for (int i = _varData.Count - 1; i >= 0; i--)
		{
			RemoveDataAtIndex(i);
		}
	}

	public void ClearCache(NetworkId networkId)
	{
		for (int i = _varData.Count - 1; i >= 0; i--)
		{
			if (_varData[i].NetworkId.Id == networkId.Id)
			{
				RemoveDataAtIndex(i);
			}
		}
	}

	public List<NetworkVarCacheData> GetNetworkVarDataCache()
	{
		return _varData;
	}
}
