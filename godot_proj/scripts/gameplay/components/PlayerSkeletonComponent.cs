using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<PlayerAnimationComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerSkeletonComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D LeftFootPosition;

	[Export(PropertyHint.None, "")]
	public Node3D LeftFoot;

	[Export(PropertyHint.None, "")]
	public Node3D RightFootPosition;

	[Export(PropertyHint.None, "")]
	public Node3D RightFoot;

	[Export(PropertyHint.None, "")]
	public float GroundCastDistance = 0.5f;

	[Export(PropertyHint.None, "")]
	public Vector3 FootOffset = new Vector3(0f, 0.1f, 0f);

	private Basis _initialLeftFootBasis;

	private Basis _initialRightFootBasis;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
	}

	public override void _Process(double delta)
	{
	}

	private void AlignFootWithGround(Node3D footPosition, Node3D foot, Basis initialBasis)
	{
		if (PhysicsHelper.RaycastGround(GetWorld3D().DirectSpaceState, footPosition.GlobalPosition, footPosition.GlobalPosition + Vector3.Down * GroundCastDistance, out var hitPos, out var normal, out var _))
		{
			foot.GlobalPosition = hitPos + FootOffset;
			Basis basis = Basis.LookingAt(-footPosition.GlobalBasis.Z, normal);
			basis *= initialBasis;
			foot.GlobalBasis = basis;
		}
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
		return ComponentType.PlayerSkeletonComponent;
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
