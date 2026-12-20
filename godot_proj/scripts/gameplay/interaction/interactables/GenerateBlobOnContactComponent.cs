using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GenerateBlobOnContactComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float Radius = 1f;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D BlobMesh;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles3D;

	public NetworkVarByte MaterialId = new NetworkVarByte(0);

	private bool _isActive;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(MaterialId);
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent interactableComponent, bool wasThrown)
		{
			if (wasThrown)
			{
				Interactable.IsInteractable = false;
				Activate();
			}
		});
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			MaterialConfig mat = ProceduralCaveComponent.Instance.GetMaterialForId(MaterialId.Value);
			StandardMaterial3D material = (StandardMaterial3D)BlobMesh.GetSurfaceOverrideMaterial(0).Duplicate();
			material.AlbedoColor = mat.ParticleColor;
			BlobMesh.SetSurfaceOverrideMaterial(0, material);
			Mesh drawPassMesh = Particles3D.GetDrawPassMesh(0);
			StandardMaterial3D particleMaterial = (StandardMaterial3D)drawPassMesh.SurfaceGetMaterial(0).Duplicate();
			particleMaterial.AlbedoColor = mat.ParticleColor;
			drawPassMesh.SurfaceSetMaterial(0, particleMaterial);
		}
	}

	public void Activate()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isActive = true;
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 113)
		{
			GenerateBlob(eventData.GetEvent<NetworkEventVector3>().Value);
		}
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if (_isActive && this.IsValid() && Entity.NetworkComponent.HasAuthority())
		{
			GenerateBlob(contact.Position);
			Entity.NetworkComponent.SendEvent(113, new NetworkEventVector3(contact.Position), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
			GetEntity<Node3D>().QueueFree();
		}
	}

	private void GenerateBlob(Vector3 pos)
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			MaterialConfig mat = ProceduralCaveComponent.Instance.GetMaterialForId(MaterialId.Value);
			ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, Radius, mat, cut: false, null, isSetup: false, null, useCustomGameSettings: false);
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
		return ComponentType.GenerateBlobOnContactComponent;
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
