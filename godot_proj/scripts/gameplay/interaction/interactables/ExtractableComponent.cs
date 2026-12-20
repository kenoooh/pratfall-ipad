using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ExtractableComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public PackedScene Scene;

	[Export(PropertyHint.None, "")]
	public bool IsSelfNetworkComponent;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialOverride;

	[Export(PropertyHint.None, "")]
	public int Amount = 3;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ExtractableComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
