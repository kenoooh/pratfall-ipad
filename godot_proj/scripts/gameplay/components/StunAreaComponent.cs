using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class StunAreaComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public float StunDuration = 10f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		Trigger.BodyEntered += delegate(Node3D body)
		{
			Player player = body as Player;
			if (player.IsValid())
			{
				player.PlayerUnconsciousComponent.SetUnconsciousFor(StunDuration);
			}
		};
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.StunAreaComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
