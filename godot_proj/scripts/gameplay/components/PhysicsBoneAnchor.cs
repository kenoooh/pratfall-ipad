using Godot;

[GlobalClass]
public partial class PhysicsBoneAnchor : SkeletonModifier3D
{
	[Export(PropertyHint.None, "")]
	public int BoneIndex = -1;

	private Transform3D _captured = Transform3D.Identity;

	private bool _has;

	public override void _SkeletonChanged(Skeleton3D oldSkeleton, Skeleton3D newSkeleton)
	{
		_has = false;
	}

	public override void _ProcessModificationWithDelta(double delta)
	{
		Skeleton3D skel = GetSkeleton();
		if (skel != null && BoneIndex >= 0)
		{
			_captured = skel.GetBoneGlobalPose(BoneIndex);
			_has = true;
			if (Engine.IsInPhysicsFrame())
			{
				base.Transform = _captured;
			}
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_has)
		{
			base.Transform = _captured;
		}
	}
}
