using System;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PickaxeHittableComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	[Export(PropertyHint.None, "")]
	public bool DestroySelfOnHit;

	[Export(PropertyHint.None, "")]
	public bool SkipDecalOnHit;

	[Export(PropertyHint.None, "")]
	public bool CanBreak = true;

	[Export(PropertyHint.None, "")]
	public bool UseOverrideMaterial;

	[Export(PropertyHint.None, "")]
	public MaterialConfig OverrideMaterial;

	[Export(PropertyHint.None, "")]
	public bool ApplyForceOnHit;

	[Export(PropertyHint.None, "")]
	public float ForceOnHit;

	public Action<Vector3, IEntity> OnHit;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		RegisterComponent();
		if (ApplyForceOnHit)
		{
			NetworkComponent networkComponent = Entity.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		}
	}

	public override void _ExitTree()
	{
		if (ApplyForceOnHit)
		{
			NetworkComponent networkComponent = Entity.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 175)
		{
			NetworkKnockbackFromPickaxeEvent e = eventData.GetEvent<NetworkKnockbackFromPickaxeEvent>();
			if (Entity.NetworkComponent.HasAuthority())
			{
				ApplyForce(e.Point, e.Normal, propagate: false);
			}
		}
	}

	public void TriggerHit(Vector3 pos, IEntity entity)
	{
		OnHit?.Invoke(pos, entity);
		if (!DestroySelfOnHit || (Entity.NetworkComponent.IsValid() && !Entity.NetworkComponent.HasAuthority()))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (Entity.IsEntityValid())
			{
				GetEntity<Node>().QueueFree();
			}
		}, 1uL);
	}

	public void ApplyForce(Vector3 point, Vector3 normal, bool propagate = true)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (Entity.NetworkComponent.HasAuthority())
		{
			root.ApplyImpulse(normal * ForceOnHit);
		}
		else if (propagate)
		{
			Entity.NetworkComponent.SendEvent(175, new NetworkKnockbackFromPickaxeEvent(point, normal), NetworkMessageSendOption.Reliable, "Constants.EventIdApplyForceFromPickaxe");
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PickaxeHittableComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
