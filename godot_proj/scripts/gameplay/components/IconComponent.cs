using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class IconComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public Texture2D Icon;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.IconComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
