using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableColorBalloonComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshInstance;

	[Export(PropertyHint.None, "")]
	public float VelocityThreshold = 7f;

	[Export(PropertyHint.None, "")]
	public AudioClip HitPlayerSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ColorParticles;

	[Export(PropertyHint.None, "")]
	public float ColorParticlesDuration;

	private NetworkVarInt _colorIndex = new NetworkVarInt();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_colorIndex);
		_colorIndex.OnValueChanged += delegate(int i)
		{
			StandardMaterial3D standardMaterial3D = (StandardMaterial3D)MeshInstance.GetActiveMaterial(0).Duplicate();
			Color albedoColor = (standardMaterial3D.AlbedoColor = GameController.Instance.PlayerColorsConfig.GetColor(i));
			MeshInstance.SetSurfaceOverrideMaterial(0, standardMaterial3D);
			ColorParticles.DrawPass1 = (Mesh)ColorParticles.DrawPass1.Duplicate();
			StandardMaterial3D standardMaterial3D2 = (StandardMaterial3D)ColorParticles.DrawPass1.SurfaceGetMaterial(0).Duplicate();
			standardMaterial3D2.AlbedoColor = albedoColor;
			ColorParticles.DrawPass1.SurfaceSetMaterial(0, standardMaterial3D2);
		};
		if (Entity.NetworkComponent.HasAuthority())
		{
			_colorIndex.Value = GD.RandRange(0, GameController.Instance.PlayerColorsConfig.Colors.Length - 1);
		}
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 165)
		{
			NetworkEventNetworkId e = eventData.GetEvent<NetworkEventNetworkId>();
			NetworkComponent cmp = Network.ComponentManager.GetNetworkComponent(e.Value);
			if (cmp.IsValid())
			{
				Explode(cmp.GetEntity<Player>());
			}
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (obj.Velocity.Length() >= VelocityThreshold && obj.Body is Player player && player.IsValid() && Entity.NetworkComponent.HasAuthority())
		{
			Explode(player);
			Entity.NetworkComponent.SendEvent(165, new NetworkEventNetworkId(player.NetworkComponent.NetworkId), NetworkMessageSendOption.Reliable, "Constants.EventIdExplodePoop");
		}
	}

	private void Explode(Player player)
	{
		if (!LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		HitPlayerSound.Play(root.Position);
		root.Visible = false;
		ColorParticles.Reparent(worldRoot);
		ColorParticles.Restart();
		if (player.NetworkComponent.HasAuthority())
		{
			player.SetColor(_colorIndex);
		}
		WaitJob.Create(delegate
		{
			if (ColorParticles.IsValid())
			{
				ColorParticles.QueueFree();
			}
			if (root.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				root.QueueFree();
			}
		}, ColorParticlesDuration);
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
		return ComponentType.InteractableColorBalloonComponent;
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
