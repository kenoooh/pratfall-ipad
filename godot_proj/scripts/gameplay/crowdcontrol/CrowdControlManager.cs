using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class CrowdControlManager : Node, ILifecycleHandler
{
	public static CrowdControlManager Instance;

	[Export(PropertyHint.None, "")]
	public AudioClip EffectTriggeredSound;

	[Export(PropertyHint.File, "*.tres")]
	public string CrowdControlEffectMappingPath;

	private CrowdControlEffectMapping _crowdControlEffectMapping;

	public Action OnReadyToLogin;

	public Action OnLoggedIn;

	private CrowdControlConnection _ccConn;

	public CrowdControlEffectMapping CrowdControlEffectMapping => _crowdControlEffectMapping ?? (_crowdControlEffectMapping = GD.Load<CrowdControlEffectMapping>(CrowdControlEffectMappingPath));

	public void OnReady()
	{
		Instance = this;
		CrowdControlEffectMapping.LogJson();
	}

	public void OnDestroy()
	{
		if (IsConnected())
		{
			_ccConn.StopSession();
		}
	}

	public void Connect()
	{
		_ccConn = new CrowdControlConnection("Pratfall", CrowdControlEffectMapping);
		CrowdControlConnection ccConn = _ccConn;
		ccConn.OnReadyToLogin = (Action)Delegate.Combine(ccConn.OnReadyToLogin, (Action)delegate
		{
			OnReadyToLogin?.Invoke();
		});
		CrowdControlConnection ccConn2 = _ccConn;
		ccConn2.OnLoggedIn = (Action)Delegate.Combine(ccConn2.OnLoggedIn, (Action)delegate
		{
			OnLoggedIn?.Invoke();
		});
		AddChild(_ccConn, forceReadableName: false, InternalMode.Disabled);
	}

	public void Disconnect()
	{
		if (!_ccConn.IsValid())
		{
			return;
		}
		_ccConn.StopSession();
		WaitJob.Create(delegate
		{
			if (_ccConn.IsValid())
			{
				_ccConn.QueueFree();
			}
		}, 1.0);
	}

	public bool IsLoggedIn()
	{
		if (_ccConn.IsValid())
		{
			return _ccConn.IsLoggedIn;
		}
		return false;
	}

	public bool IsConnected()
	{
		return _ccConn.IsValid();
	}

	public void LoginWithPlatform(string platform)
	{
		if (_ccConn.IsValid())
		{
			_ccConn.LoginWith(platform);
		}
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
