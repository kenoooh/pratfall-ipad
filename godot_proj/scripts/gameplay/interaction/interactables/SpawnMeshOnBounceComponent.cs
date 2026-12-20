using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class SpawnMeshOnBounceComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public PackedScene MeshScene;

	[Export(PropertyHint.None, "")]
	public AudioClip BounceSound;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public int MaxBounceCount = 5;

	[Export(PropertyHint.None, "")]
	public float SpawnDelay = 2f;

	private int _bounceCount;

	private NetworkVarBool _isActive = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isActive);
		_isActive.OnValueChanged += delegate
		{
			Interactable.IsInteractable = false;
		};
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
				Activate();
			}
		});
	}

	public void Activate()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isActive.Value = true;
		}
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if (!_isActive)
		{
			return;
		}
		_bounceCount++;
		if (_bounceCount > MaxBounceCount)
		{
			return;
		}
		bool isFinalBounce = _bounceCount == MaxBounceCount;
		BounceSound.Play(contact.Position);
		WaitJob.Create(delegate
		{
			if (this.IsValid() && Network.ComponentManager != null && Entity.NetworkComponent.HasAuthority())
			{
				(Network.ComponentManager.SpawnNetworkPrefab(MeshScene).RootNode as Node3D).GlobalPosition = contact.Position;
				if (isFinalBounce)
				{
					GetEntity<Node3D>().QueueFree();
				}
			}
		}, SpawnDelay);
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
		return ComponentType.SpawnMeshOnBounceComponent;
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
