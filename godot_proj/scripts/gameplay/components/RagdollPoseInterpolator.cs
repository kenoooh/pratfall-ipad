using System;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class RagdollPoseInterpolator : SkeletonModifier3D, IComponent
{
	[Export(PropertyHint.None, "")]
	public float DelayOnRagdoll = 0.1f;

	private Transform3D[] _prev;

	private Transform3D[] _curr;

	private bool _primed;

	private ulong _lastTick = ulong.MaxValue;

	private float _cooldown;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		RagdollComponent ragdollComponent = Entity.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Combine(ragdollComponent.OnRagdollChanged, new Action<bool>(OnRagdollChanged));
	}

	public override void _ExitTree()
	{
		RagdollComponent ragdollComponent = Entity.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Remove(ragdollComponent.OnRagdollChanged, new Action<bool>(OnRagdollChanged));
	}

	private void OnRagdollChanged(bool obj)
	{
		if (obj)
		{
			_cooldown = DelayOnRagdoll;
		}
	}

	private bool EnsureBones()
	{
		if (_prev.IsNullOrEmpty())
		{
			_primed = false;
			int n = GetSkeleton().GetBoneCount();
			_prev = new Transform3D[n];
			_curr = new Transform3D[n];
		}
		return true;
	}

	public override void _ProcessModificationWithDelta(double delta)
	{
		if (Engine.PhysicsTicksPerSecond == 60)
		{
			return;
		}
		if (_cooldown > 0f)
		{
			_cooldown -= (float)delta;
		}
		else
		{
			if (!EnsureBones())
			{
				return;
			}
			Skeleton3D skel = GetSkeleton();
			if (skel == null || _curr.Length != skel.GetBoneCount())
			{
				return;
			}
			ulong tick = Engine.GetPhysicsFrames();
			if (tick != _lastTick)
			{
				_lastTick = tick;
				Transform3D[] curr = _curr;
				Transform3D[] prev = _prev;
				_prev = curr;
				_curr = prev;
				for (int i = 0; i < _curr.Length; i++)
				{
					_curr[i] = skel.GetBonePose(i);
				}
				if (!_primed)
				{
					Array.Copy(_curr, _prev, _curr.Length);
					_primed = true;
				}
			}
			float f = (float)Engine.GetPhysicsInterpolationFraction();
			for (int j = 0; j < _curr.Length; j++)
			{
				skel.SetBonePose(j, _prev[j].InterpolateWith(_curr[j], f));
			}
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.RagdollPoseInterpolator;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
