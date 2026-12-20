using System;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class RotateHolderComponent : Node, IComponent
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public InteractableHolderComponent InteractableHolder;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D Audio;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public float RotationAngle = 90f;

	private NetworkVarFloat _holderRotation;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		_holderRotation = new NetworkVarFloat(InteractableHolder.HoldTransform.Rotation.Y);
		Interactable.Entity.NetworkComponent.RegisterVar(_holderRotation);
		_holderRotation.OnValueChanged += OnRotateHolderNetwork;
		InteractableComponent interactable = Interactable;
		interactable.OnRotation = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnRotation, new Action<InteractionComponent, InteractableComponent>(OnRotateHolder));
	}

	private void OnRotateHolderNetwork(float newRotation)
	{
		InteractableHolder.HoldTransform.SetRotation(Vector3.Up * Mathf.DegToRad(newRotation));
		Audio.Play();
	}

	private void OnRotateHolder(InteractionComponent interactionComponent, InteractableComponent interactableComponent)
	{
		if (Interactable.Entity.NetworkComponent.HasAuthority())
		{
			_holderRotation.Value = (_holderRotation.Value - RotationAngle) % 360f;
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.RotateHolderComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
