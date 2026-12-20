using System;
using Godot;

[GlobalClass]
public abstract partial class PlayerBuffComponentBase : Node3D
{
	[Export(PropertyHint.None, "")]
	public PlayerBuffType BuffType;

	[Export(PropertyHint.None, "")]
	public bool DisableOnGameRestart = true;

	[Export(PropertyHint.None, "")]
	public bool ShowCooldownInBuffBar = true;

	[Export(PropertyHint.None, "")]
	public Texture2D Icon;

	[Export(PropertyHint.None, "")]
	public Color IconColor;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public PackedScene BeanParticles;

	[Export(PropertyHint.None, "")]
	public AudioClip BeanAteClip;

	[Export(PropertyHint.None, "")]
	public Node3D BeanParticleTarget;

	[Export(PropertyHint.None, "")]
	public AudioClip OnEnabledClip;

	[Export(PropertyHint.None, "")]
	public AudioClip OnDisabledClip;

	[Export(PropertyHint.None, "")]
	public float ActivationDelay = 1f;

	private JobHandle _jobHandle;

	private JobHandle _jobActivationHandle;

	private NetworkVarBool _enabled = new NetworkVarBool();

	private NetworkVarBool _enabledEffect = new NetworkVarBool();

	private NetworkVarFloat _duration = new NetworkVarFloat();

	private NetworkVarInt _durationLeft = new NetworkVarInt();

	private float _localTime;

	private IEntity _entity;

	public bool IsEnabled => _enabled.Value;

	public float PercentageLeft
	{
		get
		{
			if (_duration.Value == 0f)
			{
				return 0f;
			}
			return (float)_durationLeft.Value / _duration.Value;
		}
	}

	public void RegisterNetworkVars(IEntity entity)
	{
		_entity = entity;
		entity.NetworkComponent.RegisterVar(_enabled);
		entity.NetworkComponent.RegisterVar(_enabledEffect);
		entity.NetworkComponent.RegisterVar(_duration);
		entity.NetworkComponent.RegisterVar(_durationLeft);
		_enabledEffect.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				if (BeanParticles.IsValid())
				{
					GpuParticles3D particles = BeanParticles.Instantiate(PackedScene.GenEditState.Disabled) as GpuParticles3D;
					AddChild(particles, forceReadableName: false, InternalMode.Disabled);
					particles.GlobalPosition = BeanParticleTarget.GetGlobalPosition();
					particles.SetEmitting(emitting: true);
					WaitJob.Create(delegate
					{
						if (particles.IsValid())
						{
							particles.QueueFree();
						}
					}, particles.Lifetime + 1.0);
				}
				RigidBody3D rigidBody3D = entity as RigidBody3D;
				BeanAteClip.Play(rigidBody3D.GlobalPosition);
			}
		};
		_enabled.OnValueChanged += delegate(bool b)
		{
			RigidBody3D rigidBody3D = entity as RigidBody3D;
			if (b)
			{
				OnEnabledClip.Play(rigidBody3D.GlobalPosition);
			}
			else
			{
				OnDisabledClip.Play(rigidBody3D.GlobalPosition);
			}
			if (Particles.IsValid())
			{
				if (b && !Particles.IsEmitting())
				{
					Particles.Emitting = true;
				}
				else if (!b && Particles.IsEmitting())
				{
					Particles.Emitting = false;
				}
			}
			if (b)
			{
				OnEffectStart();
			}
			else
			{
				OnEffectEnd();
			}
		};
	}

	public void RegisterEvents()
	{
		NetworkComponent networkComponent = _entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	public void UnregisterEvents()
	{
		NetworkComponent networkComponent = _entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart && DisableOnGameRestart)
		{
			Job.Cancel(ref _jobHandle);
			Job.Cancel(ref _jobActivationHandle);
			if (_entity.NetworkComponent.HasAuthority())
			{
				_enabled.Value = false;
				_enabledEffect.Value = false;
			}
		}
	}

	public void RequestEnableForSeconds(float seconds)
	{
		if (_entity.NetworkComponent.HasAuthority())
		{
			EnableForSeconds(seconds);
		}
		else
		{
			_entity.NetworkComponent.SendEvent(176, new NetworkPlayerBuffStartEvent(new NetworkPath(this, _entity.NetworkComponent), seconds), NetworkMessageSendOption.Reliable, "Constants.EventIdPlayerBuffStart");
		}
	}

	public void EnableForSeconds(float seconds)
	{
		if (!_entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		_enabledEffect.Value = true;
		Job.Cancel(ref _jobHandle);
		Job.Cancel(ref _jobActivationHandle);
		_jobActivationHandle = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				_enabled.Value = true;
				_duration.Value = seconds;
				_durationLeft.Value = (int)seconds;
				_localTime = 0f;
				Job.Cancel(ref _jobHandle);
				_jobHandle = WaitJob.Create(delegate
				{
					if (this.IsValid())
					{
						_enabled.Value = false;
						_enabledEffect.Value = false;
					}
				}, seconds);
				SetProcess(enable: true);
				OnEffectStart();
			}
		}, ActivationDelay);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (IsEnabled)
		{
			_localTime += (float)delta;
			if (_localTime >= 1f)
			{
				_localTime--;
				_durationLeft.Value--;
			}
		}
		else
		{
			_durationLeft.Value = 0;
			_duration.Value = 0f;
			SetProcess(enable: false);
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 176)
		{
			NetworkPlayerBuffStartEvent e = eventData.GetEvent<NetworkPlayerBuffStartEvent>();
			if (e.Path.GetNode<PlayerBuffComponentBase>() == this)
			{
				EnableForSeconds(e.Duration);
			}
		}
	}

	protected virtual void OnEffectStart()
	{
	}

	protected virtual void OnEffectEnd()
	{
	}
}
