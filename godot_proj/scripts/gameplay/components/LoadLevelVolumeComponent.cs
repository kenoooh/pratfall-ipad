using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class LoadLevelVolumeComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Area3D Volume;

	[Export(PropertyHint.None, "")]
	public float CountdownNotAllPlayersThere = 30f;

	[Export(PropertyHint.None, "")]
	public float CountdownAllPlayersThere = 3f;

	private NetworkVarBool _showCountdown = new NetworkVarBool();

	private NetworkVarFloat _countdown = new NetworkVarFloat();

	private int _playersInVolume;

	private int _lastPlayersInVolume;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_showCountdown);
		Entity.NetworkComponent.RegisterVar(_countdown);
		_showCountdown.OnValueChanged += delegate(bool b)
		{
			Network.SetAcceptNewConnections(!b);
			PlayerHudController.Instance.CountdownLabel.Visible = b;
		};
		_countdown.OnValueChanged += delegate(float time)
		{
			time = Mathf.Max(0f, time);
			PlayerHudController.Instance.CountdownLabel.Text = $"{time:0}";
		};
	}

	public void OnStart()
	{
		Volume.BodyEntered += VolumeOnBodyEntered;
		Volume.BodyExited += VolumeOnBodyExited;
	}

	public void OnDestroy()
	{
		if (PlayerHudController.Instance.IsValid())
		{
			PlayerHudController.Instance.CountdownLabel.Visible = false;
		}
	}

	private int GetMaxPlayers()
	{
		return PlayerManager.Instance.GetAllPlayer().Count;
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (_lastPlayersInVolume != _playersInVolume)
		{
			_showCountdown.Value = _playersInVolume > 0;
			if (_playersInVolume > 0)
			{
				if (_lastPlayersInVolume < _playersInVolume)
				{
					if (_playersInVolume == GetMaxPlayers())
					{
						_countdown.Value = CountdownAllPlayersThere;
					}
					else if (_lastPlayersInVolume == 0)
					{
						_countdown.Value = CountdownNotAllPlayersThere;
					}
				}
				else if (_lastPlayersInVolume == GetMaxPlayers())
				{
					_countdown.Value = CountdownNotAllPlayersThere;
				}
			}
			_lastPlayersInVolume = _playersInVolume;
		}
		if (_playersInVolume > 0 && _countdown.Value > 0f)
		{
			_countdown.Value -= (float)delta;
			if (_countdown.Value <= 0f)
			{
				_showCountdown.Value = false;
				LevelManager.Instance.RequestLevelLoad(1);
			}
		}
	}

	private void VolumeOnBodyEntered(Node3D body)
	{
		if (body is Player)
		{
			_playersInVolume++;
		}
	}

	private void VolumeOnBodyExited(Node3D body)
	{
		if (body is Player)
		{
			_playersInVolume--;
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.LoadLevelVolumeComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
