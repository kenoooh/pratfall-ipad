using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class ChaosTricksManager : Node, ILifecycleHandler
{
	public static ChaosTricksManager Instance;

	[Export(PropertyHint.None, "")]
	public AudioClip EffectTriggeredSound;

	[Export(PropertyHint.File, "*.tres")]
	public string CrowdControlEffectMappingPath;

	private CrowdControlEffectMapping _crowdControlEffectMapping;

	public Action OnConnectionChanged;

	private ChaosTricksConnection _ccConn;

	private bool _wasConnected;

	public CrowdControlEffectMapping CrowdControlEffectMapping => _crowdControlEffectMapping ?? (_crowdControlEffectMapping = GD.Load<CrowdControlEffectMapping>(CrowdControlEffectMappingPath));

	public void OnReady()
	{
		Instance = this;
	}

	public void OnDestroy()
	{
		if (IsConnected())
		{
			Disconnect();
		}
	}

	public void Connect()
	{
		if (IsConnected())
		{
			Disconnect();
		}
		_ccConn = new ChaosTricksConnection("pratfall", CrowdControlEffectMapping);
		AddChild(_ccConn, forceReadableName: false, InternalMode.Disabled);
	}

	public void Disconnect()
	{
		if (_ccConn.IsValid())
		{
			_ccConn.QueueFree();
		}
	}

	public override void _Process(double delta)
	{
		if (_wasConnected != IsConnected())
		{
			_wasConnected = IsConnected();
			OnConnectionChanged?.Invoke();
			if (!IsConnected() && _ccConn.IsValid() && _ccConn.IsInsideTree())
			{
				ToastUIController.Instance.Show(Localization.ChaosTricksDisconnectToast, -1.0, playSound: false);
			}
		}
	}

	public bool IsConnected()
	{
		if (_ccConn.IsValid())
		{
			return _ccConn.IsConnected();
		}
		return false;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
