using System;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableColliderTrackingComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public CollisionShape3D OriginalShape;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D ShapeCopy;

	[Export(PropertyHint.None, "")]
	public InteractableComponent OriginalInteractable;

	[Export(PropertyHint.None, "")]
	public InteractableComponent CurrentInteractable;

	[Export(PropertyHint.None, "")]
	public Node3D SimulatedParentNode;

	[Export(PropertyHint.None, "")]
	public Transform3D SimulatedLocalTransform;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void SetupDropCallback()
	{
		InteractableComponent originalInteractable = OriginalInteractable;
		originalInteractable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(originalInteractable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDroppedInteractable));
		InteractableComponent currentInteractable = CurrentInteractable;
		currentInteractable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(currentInteractable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDroppedInteractable));
	}

	private void OnDroppedInteractable(InteractableComponent interactable, InteractableHolderComponent interactableHolder, bool wasThrown)
	{
		InteractableComponent currentInteractable = CurrentInteractable;
		currentInteractable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(currentInteractable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDroppedInteractable));
		InteractableComponent originalInteractable = OriginalInteractable;
		originalInteractable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(originalInteractable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDroppedInteractable));
		ShapeCopy.QueueFree();
		QueueFree();
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (SimulatedParentNode.IsValid())
		{
			Transform3D transform = SimulatedParentNode.GlobalTransform * SimulatedLocalTransform;
			if (transform.IsFinite())
			{
				ShapeCopy.GlobalTransform = transform;
			}
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableColliderTrackingComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
