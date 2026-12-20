using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class HalloweenPumpkinObjectHitComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public CosmeticConfig CosmeticConfig;

	[Export(PropertyHint.None, "")]
	public Area3D Area;

	[Export(PropertyHint.None, "")]
	public bool HasToBeFlare;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		Area.BodyEntered += AreaOnBodyEntered;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Area.BodyEntered -= AreaOnBodyEntered;
	}

	private void AreaOnBodyEntered(Node3D body)
	{
		if (HalloweenManager.Instance.IsValid() && HalloweenManager.Instance.IsEventInProgress)
		{
			IEntity entity = body as IEntity;
			if (body is RigidBody3D && entity != null && entity.NetworkComponent.IsValid() && entity.NetworkComponent.HasAuthority() && (!HasToBeFlare || entity.InteractableFlareComponent.IsValid()))
			{
				HalloweenManager.Instance.UnlockCosmetic(CosmeticConfig);
			}
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.HalloweenPumpkinObjectHitComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
