using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerTeleportEffectComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public Vector2 ParticleSpeedScale = new Vector2(0.8f, 2f);

	[Export(PropertyHint.None, "")]
	public Curve EffectCurve;

	[Export(PropertyHint.None, "")]
	public float WormHoleAnimationPreloadTime = 0.5f;

	private JobHandle _spawnJob;

	private NetworkVarBool _effectActive = new NetworkVarBool();

	private NetworkVarFloat _effectSpeedScale = new NetworkVarFloat();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_effectActive);
		Entity.NetworkComponent.RegisterVar(_effectSpeedScale);
		_effectActive.OnValueChanged += delegate(bool b)
		{
			Particles.Emitting = b;
			AudioPlayer.Playing = b;
		};
		_effectSpeedScale.OnValueChanged += delegate(float f)
		{
			Particles.SpeedScale = Mathf.Lerp(ParticleSpeedScale.X, ParticleSpeedScale.Y, EffectCurve.Sample(f));
			Particles.AmountRatio = EffectCurve.Sample(f);
		};
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		Job.Cancel(ref _spawnJob);
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 144 && Entity.NetworkComponent.HasAuthority())
		{
			PlayEffect(eventData.GetEvent<NetworkEventFloat>().Value);
		}
	}

	public void PlayEffect(float duration)
	{
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				Player entity = GetEntity<Player>();
				ExplosionManager.Instance.PlayWormholeAnimation(entity.GlobalPosition + entity.PlayerHeight * Vector3.Up * 0.5f);
			}
		}, duration - WormHoleAnimationPreloadTime);
		if (!Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(144, new NetworkEventFloat(duration), NetworkMessageSendOption.Reliable, "Constants.EventIdRequestStartTeleportEffect");
			return;
		}
		_effectSpeedScale.Value = ParticleSpeedScale.X;
		_effectActive.Value = true;
		_spawnJob = LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				_effectSpeedScale.Value = p;
			}
		}, delegate
		{
			if (this.IsValid())
			{
				_effectSpeedScale.Value = ParticleSpeedScale.X;
				_effectActive.Value = false;
			}
		}, duration, delegate
		{
			if (this.IsValid())
			{
				_effectSpeedScale.Value = ParticleSpeedScale.X;
				_effectActive.Value = false;
			}
		});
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
		return ComponentType.PlayerTeleportEffectComponent;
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
