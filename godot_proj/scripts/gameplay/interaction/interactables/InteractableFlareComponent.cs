using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableFlareComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public float Duration = 60f;

	[Export(PropertyHint.None, "")]
	public float DurationWhenStuckToPlayer = 20f;

	[Export(PropertyHint.None, "")]
	public OmniLight3D Light;

	[Export(PropertyHint.None, "")]
	public Curve Curve;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D Mesh;

	[Export(PropertyHint.None, "")]
	public bool ApplyBiomeFlareColor = true;

	[Export(PropertyHint.None, "")]
	public float LightEnergyMin = 1f;

	[Export(PropertyHint.None, "")]
	public float LightEnergyMax = 9.5f;

	[Export(PropertyHint.None, "")]
	public float LightEnergyGainPerDistance = 0.5f;

	[Export(PropertyHint.None, "")]
	public float LightAttenuationMin;

	[Export(PropertyHint.None, "")]
	public float LightAttenuationMax = 1f;

	[Export(PropertyHint.None, "")]
	public float LightAttenuationGainPerDistance = 0.1f;

	[Export(PropertyHint.None, "")]
	public float LightEnergyHub = 0.3f;

	[Export(PropertyHint.None, "")]
	public float LightAttenuationHub;

	public NetworkVarByte OwnerId = new NetworkVarByte(0);

	private float _currentTime;

	private float _startingEnergy;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(OwnerId);
		OwnerId.OnValueChanged += delegate(byte b)
		{
			if (PlayerManager.Instance.IsValid())
			{
				Player player = PlayerManager.Instance.GetPlayer(b);
				if (player.IsValid())
				{
					ThrowFlareComponent throwFlareComponent = player.ThrowFlareComponent;
					if (throwFlareComponent.IsValid())
					{
						Mesh.SetSurfaceOverrideMaterial(0, throwFlareComponent.CurrentFlareMaterial);
					}
				}
			}
		};
		UpdateLight();
	}

	public void OnStart()
	{
		if (!Enabled)
		{
			return;
		}
		_startingEnergy = Light.LightEnergy;
		if (Entity.StickyComponent.IsValid())
		{
			StickyComponent stickyComponent = Entity.StickyComponent;
			stickyComponent.OnStuckToObject = (Action<Node3D>)Delegate.Combine(stickyComponent.OnStuckToObject, (Action<Node3D>)delegate(Node3D obj)
			{
				if (this.IsValid())
				{
					Player player = obj as Player;
					if (player.IsValid())
					{
						Duration = DurationWhenStuckToPlayer;
						if (!Entity.NetworkComponent.HasAuthority() && player.NetworkComponent.HasAuthority())
						{
							Entity.NetworkComponent.SendEvent(149, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdNotifyFlareStick");
						}
					}
				}
			});
		}
		if (ApplyBiomeFlareColor && WorldEntity.Instance.IsValid())
		{
			Light.LightColor = WorldEntity.Instance.WorldEnvironmentBlendComponent.GetFlareColor();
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
		if (eventId == 149 && Entity.NetworkComponent.HasAuthority())
		{
			Duration = DurationWhenStuckToPlayer;
		}
	}

	private void UpdateLight()
	{
		Node3D root = GetEntity<Node3D>();
		if (!WorldEntity.Instance.IsValid())
		{
			return;
		}
		if (WorldEntity.Instance.IsHub)
		{
			Light.LightEnergy = LightEnergyHub * Curve.Sample(_currentTime / Duration);
			Light.OmniAttenuation = LightAttenuationHub;
		}
		else if (Player.LocalPlayer.IsValid())
		{
			float lightMax = LightEnergyMax;
			float lightAttenMax = LightAttenuationMax;
			float lightMin = LightEnergyMin;
			float lightEnergyGain = LightEnergyGainPerDistance;
			float lightAttenuationGain = LightAttenuationGainPerDistance;
			float lightAttenMin = LightAttenuationMin;
			if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
			{
				lightMax *= 0.25f;
				lightAttenMax *= 0.25f;
				lightMin *= 0.25f;
				lightEnergyGain *= 0.25f;
				lightAttenuationGain *= 0.25f;
				lightAttenMin *= 0.25f;
			}
			float distanceToLocalPlayer = Player.LocalPlayer.GlobalPosition.DistanceTo(root.GlobalPosition);
			float energy = lightMin + distanceToLocalPlayer * lightEnergyGain;
			energy = Mathf.Clamp(energy, lightMin, lightMax);
			Light.LightEnergy = energy * Curve.Sample(_currentTime / Duration);
			Light.LightEnergy = Mathf.Min(Light.LightEnergy, LightEnergyMax);
			Light.OmniAttenuation = Mathf.Clamp(lightAttenMin + distanceToLocalPlayer * lightAttenuationGain, lightAttenMin, lightAttenMax);
		}
	}

	public override void _Process(double delta)
	{
		if (!Enabled)
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		_currentTime += (float)delta;
		UpdateLight();
		if (_currentTime > Duration)
		{
			NetworkComponent networkComponent = Entity.NetworkComponent;
			if (networkComponent.IsValid() && networkComponent.HasAuthority())
			{
				root.QueueFree();
			}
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
		return ComponentType.InteractableFlareComponent;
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
