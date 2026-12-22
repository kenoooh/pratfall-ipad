#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Runtime;
using Godot;

public partial class GcManager : Node
{
	private enum GcBlockMode
	{
		None,
		NoGcRegion,
		SustainedLowLatency
	}

	private struct BlockDetails(byte tag, ulong maxBlockTime)
	{
		public readonly ulong Timestamp = Time.GetTicksMsec();

		public readonly byte Tag = tag;

		public readonly ulong MaxBlockTime = maxBlockTime;
	}

	public static GcManager Instance;

	private const int InitialGcBudget = 268435456;

	private readonly Dictionary<object, BlockDetails> _blockRequests = new Dictionary<object, BlockDetails>(8);

	private readonly List<object> _expiredBlocks = new List<object>(8);

	private GCLatencyMode _lastGcLatencyMode;

	private GcBlockMode _activeBlockMode;

	private double _passedTime;

	public bool IsBlocked { get; private set; }

	public int BlockedCount => _blockRequests.Count;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		_passedTime += delta;
		if (!(_passedTime < 5.0))
		{
			_passedTime = 0.0;
			RemoveExpiredBlockRequests();
		}
	}

	private void RemoveExpiredBlockRequests()
	{
		if (_blockRequests.Count == 0)
		{
			return;
		}
		ulong time = Time.GetTicksMsec();
		foreach (KeyValuePair<object, BlockDetails> block in _blockRequests)
		{
			if (time - block.Value.Timestamp > block.Value.MaxBlockTime)
			{
				_expiredBlocks.Add(block.Key);
				Log.Always($"GC block request expired with tag: {block.Value.Tag}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\helper\\GcManager.cs", 76);
			}
		}
		if (_expiredBlocks.Count == 0)
		{
			return;
		}
		foreach (object block2 in _expiredBlocks)
		{
			_blockRequests.Remove(block2);
		}
		Log.Error($"GC block requests expired:\n{_expiredBlocks.Count}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\helper\\GcManager.cs", 87);
		_expiredBlocks.Clear();
		UpdateBlockRequests();
	}

	[DebugAction("Garbage Collector")]
	public void Collect()
	{
		if (!IsBlocked)
		{
			GC.Collect();
		}
	}

	public void RequestCollectBlock(object requester, byte tag, ulong maxBlockTime = 30000uL)
	{
		_blockRequests[requester] = new BlockDetails(tag, maxBlockTime);
		UpdateBlockRequests();
	}

	public void ReleaseCollectBlock(object requester)
	{
		if (_blockRequests.Remove(requester))
		{
			UpdateBlockRequests();
		}
	}

	private void UpdateBlockRequests()
	{
		if (_blockRequests.Count > 0)
		{
			if (!IsBlocked)
			{
				EnterGcBlock();
				IsBlocked = true;
			}
		}
		else if (IsBlocked)
		{
			ExitGcBlock();
			IsBlocked = false;
		}
	}

	private void EnterGcBlock()
	{
		// The bundled .NET runtime does not implement the GC latency controls on Android.
		// GC blocking is only a hitch-reduction hint, so keep the request bookkeeping but
		// skip runtime calls that throw while the first scene is loading on mobile.
		if (Game.IsRunningOnMobile)
		{
			_activeBlockMode = GcBlockMode.None;
			return;
		}

		if (GCSettings.LatencyMode == GCLatencyMode.NoGCRegion)
		{
			try
			{
				GC.EndNoGCRegion();
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
		// Mobile devices have a tighter memory budget. A 256 MiB no-GC region can be rejected by the runtime during startup.
		int gcBudget = Game.IsRunningOnMobile ? 16 * 1024 * 1024 : InitialGcBudget;
		if (TryStartNoGcRegion(gcBudget))
		{
			_activeBlockMode = GcBlockMode.NoGcRegion;
			return;
		}
		_lastGcLatencyMode = GCSettings.LatencyMode;
		GCSettings.LatencyMode = GCLatencyMode.SustainedLowLatency;
		_activeBlockMode = GcBlockMode.SustainedLowLatency;
	}

	private void ExitGcBlock()
	{
		try
		{
			switch (_activeBlockMode)
			{
			case GcBlockMode.NoGcRegion:
				if (GCSettings.LatencyMode == GCLatencyMode.NoGCRegion)
				{
					GC.EndNoGCRegion();
				}
				break;
			case GcBlockMode.SustainedLowLatency:
				_ = GCSettings.LatencyMode;
				_ = 3;
				GCSettings.LatencyMode = _lastGcLatencyMode;
				break;
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		_activeBlockMode = GcBlockMode.None;
	}

	private static bool TryStartNoGcRegion(int value, int tryCount = 0)
	{
		try
		{
			return GC.TryStartNoGCRegion(value, disallowFullBlockingGC: true);
		}
		catch (ArgumentException exception)
		{
			if (tryCount < 5 && value > 1)
			{
				return TryStartNoGcRegion(value / 2, tryCount + 1);
			}
			CrashReporter.CaptureException(exception);
			return false;
		}
		catch (Exception exception2)
		{
			CrashReporter.CaptureException(exception2);
			return false;
		}
	}
}
