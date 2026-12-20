using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class NetworkGroupComponent : Node3D, IComponent
{
	public int Id;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		RegisterComponent();
		NetworkGroupManager.Instance.RegisterNetworkGroupComponent(this);
	}

	public override void _ExitTree()
	{
		NetworkGroupManager.Instance.UnregisterNetworkGroupComponent(this);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.NetworkGroupComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
