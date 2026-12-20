using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GameplayTagComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public GameplayTagContainer Tags;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		if (Tags.IsValid())
		{
			Tags.Init();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.GameplayTagComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
