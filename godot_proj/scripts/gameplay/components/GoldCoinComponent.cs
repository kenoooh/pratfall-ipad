using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GoldCoinComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public int Value = 1;

	public double SpawnTime;

	public ulong Id;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		SpawnTime = Time.GetTicksMsec();
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		GetEntity<RigidBody3DCheapEntity>().GravityScale = 1f;
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.GoldCoinComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
