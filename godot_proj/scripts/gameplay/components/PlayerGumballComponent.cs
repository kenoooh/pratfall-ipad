using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerGumballComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioClip BlowClip;

	[Export(PropertyHint.None, "")]
	public AudioClip PopClip;

	[Export(PropertyHint.None, "")]
	public Node3D GumballPosition;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D PopParticles;

	[Export(PropertyHint.None, "")]
	public Node3D GumBubble;

	[Export(PropertyHint.None, "")]
	public Node3D GumBubbleVisual;

	[Export(PropertyHint.None, "")]
	public Node3D LocalGumball;

	[Export(PropertyHint.None, "")]
	public float[] ScaleStates;

	[Export(PropertyHint.None, "")]
	public Curve ScaleCurve;

	[Export(PropertyHint.None, "")]
	public float ScaleDuration = 1f;

	private NetworkVarInt _currentScale = new NetworkVarInt();

	private NetworkVarBool _visible = new NetworkVarBool();

	private JobHandle _scaleJob;

	private int _oldScale;

	private IEntity __internalEntity;

	public bool IsBubbleVisible => _visible.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentScale);
		Entity.NetworkComponent.RegisterVar(_visible);
		_visible.OnValueChanged += delegate(bool b)
		{
			GumBubbleVisual.Visible = b;
		};
		_currentScale.OnValueChanged += delegate(int i)
		{
			if (i != 0)
			{
				BlowClip.Play(GumballPosition.GlobalPosition);
			}
			Vector3 fromScale = ScaleStates[_oldScale] * Vector3.One;
			Job.Cancel(ref _scaleJob);
			_scaleJob = LerpJob.Create(delegate(LerpJob j, float d)
			{
				if (this.IsValid())
				{
					GumBubble.Scale = fromScale.Lerp(Vector3.One * ScaleStates[i], ScaleCurve.Sample(d));
				}
			}, null, ScaleDuration);
			_oldScale = i;
		};
	}

	public void OnStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			GumBubble.Reparent(LocalGumball);
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 173)
		{
			Pop();
		}
	}

	public bool BlowOnce()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_visible.Value = true;
			if (_currentScale.Value >= ScaleStates.Length - 1)
			{
				Pop();
				return false;
			}
			_currentScale.Value++;
			return true;
		}
		return true;
	}

	public void Pop()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(173, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdGumballPop");
			_visible.Value = false;
			_currentScale.Value = 0;
		}
		PopClip.Play(GumballPosition.GlobalPosition);
		if (PopParticles.IsValid())
		{
			PopParticles.Restart();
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
		return ComponentType.PlayerGumballComponent;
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
