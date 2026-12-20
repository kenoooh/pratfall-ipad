using Godot;

[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class TestComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public Node NewParent;

	[Export(PropertyHint.None, "")]
	public int Value;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		WaitJob.Create(delegate
		{
			if (NewParent.IsValid())
			{
				GetEntity<Node>().Reparent(NewParent);
			}
		}, 20.0);
	}

	public override string ToString()
	{
		return $"Test Value: {Value}";
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.TestComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
