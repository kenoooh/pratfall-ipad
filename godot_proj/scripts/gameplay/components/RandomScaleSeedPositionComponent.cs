using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class RandomScaleSeedPositionComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D NodeToScale;

	[Export(PropertyHint.None, "")]
	public Vector2 ScaleRange = new Vector2(1f, 1f);

	[Export(PropertyHint.None, "")]
	public Vector3 NodeScale = Vector3.One;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		Node3D root = GetEntity<Node3D>();
		ulong seed = ProceduralCaveComponent.Instance.GetPositionSeed(root.GlobalPosition.RoundToVector3I());
		Pcg32 pcg = new Pcg32(seed);
		root.Scale = NodeScale * pcg.Next(ScaleRange.X, ScaleRange.Y);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.RandomScaleSeedPositionComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
