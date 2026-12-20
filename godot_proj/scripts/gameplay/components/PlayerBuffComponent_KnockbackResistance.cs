using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerBuffComponent_KnockbackResistance : PlayerBuffComponentBase, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public int BoneIdRoot;

	[Export(PropertyHint.None, "")]
	public Vector3 BoneScaleRoot = new Vector3(2f, 1.5f, 1f);

	[Export(PropertyHint.None, "")]
	public int BoneIdHead;

	[Export(PropertyHint.None, "")]
	public Vector3 BoneScaleHead = new Vector3(0.5f, 0.75f, 1f);

	[Export(PropertyHint.None, "")]
	public int BoneIdChest;

	[Export(PropertyHint.None, "")]
	public Vector3 BoneScaleChest = new Vector3(1.5f, 1f, 1f);

	private Node3D _oldParent;

	private Transform3D _localTransform;

	private bool _isReparented;

	private Transform3D _oldTransform;

	private JobHandle _resetJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		RegisterNetworkVars(Entity);
	}

	public void OnStart()
	{
		RegisterEvents();
	}

	public void OnDestroy()
	{
		UnregisterEvents();
	}

	protected override void OnEffectStart()
	{
		Skeleton3D skeleton = Entity.RagdollComponent.Skeleton;
		skeleton.SetBonePoseScale(BoneIdRoot, BoneScaleRoot);
		skeleton.SetBonePoseScale(BoneIdHead, BoneScaleHead);
		skeleton.SetBonePoseScale(BoneIdChest, BoneScaleChest);
		if (!_isReparented)
		{
			Player player = GetEntity<Player>();
			if (_resetJob.IsInQueue())
			{
				Job.Cancel(ref _resetJob);
				player.HatSlot.Reparent(_oldParent);
				player.HatSlot.Transform = _oldTransform;
			}
			_oldTransform = player.HatSlot.Transform;
			_oldParent = player.HatSlot.GetParentNode3D();
			_localTransform = _oldParent.GlobalTransform.AffineInverse() * player.HatSlot.GlobalTransform;
			player.HatSlot.Reparent(this);
			_isReparented = true;
		}
	}

	protected override void OnEffectEnd()
	{
		Skeleton3D skeleton = Entity.RagdollComponent.Skeleton;
		skeleton.SetBonePoseScale(BoneIdRoot, Vector3.One);
		skeleton.SetBonePoseScale(BoneIdHead, Vector3.One);
		skeleton.SetBonePoseScale(BoneIdChest, Vector3.One);
		if (_isReparented)
		{
			Job.Cancel(ref _resetJob);
			_resetJob = WaitFrameJob.Create(delegate
			{
				Player entity = GetEntity<Player>();
				entity.HatSlot.Reparent(_oldParent);
				entity.HatSlot.Transform = _oldTransform;
			}, 1uL);
			_isReparented = false;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (_isReparented)
		{
			Player entity = GetEntity<Player>();
			Transform3D transform = _oldParent.GlobalTransform * _localTransform;
			transform.Basis = new Basis(transform.Basis.GetRotationQuaternion());
			entity.HatSlot.GlobalTransform = transform;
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
		return ComponentType.PlayerBuffComponent_KnockbackResistance;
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
