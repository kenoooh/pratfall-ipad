#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class RagdollComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D OriginalBody;

	[Export(PropertyHint.None, "")]
	public PhysicalBoneSimulator3D BoneSimulator;

	[Export(PropertyHint.None, "")]
	public Skeleton3D Skeleton;

	[Export(PropertyHint.None, "")]
	public PhysicalBone3D TargetBone;

	[Export(PropertyHint.None, "")]
	public CustomPhysicalBone3D ApplyTorqueBone;

	[Export(PropertyHint.None, "")]
	public LookAtModifier3D HeadBone;

	[Export(PropertyHint.None, "")]
	public float TorqueStrength = 5f;

	[Export(PropertyHint.None, "")]
	public AudioClip RagdollSound;

	[Export(PropertyHint.None, "")]
	public Curve RagdollStandUpCurve;

	[Export(PropertyHint.None, "")]
	public float RagdollStandUpDuration = 0.3f;

	[Export(PropertyHint.None, "")]
	public PackedScene RagdollScene;

	public ulong TimeOfLastRagdoll;

	public ulong TimeOfLastRagdollReset;

	public Vector3 RagdollStartRoot;

	public Vector3 RagdollStartBone;

	public bool RagdollStartJointExisted;

	private static readonly StringName FeedInteractableName = new StringName("FeedInteractable");

	private static readonly StringName ReviveInteractableName = new StringName("ReviveInteractable");

	public Action<bool> OnRagdollChanged;

	private bool _isRagdollEnabled;

	private Generic6DofJoint3D _joint;

	private List<PhysicalBone3D> _physicalBones = new List<PhysicalBone3D>();

	private Transform3D _initialHeadBoneTransform;

	private JobHandle _standUpJob;

	private const double SimulatorDeactivateDelay = 0.25;

	private int _simulatorDeactivateRequest;

	private IEntity __internalEntity;

	public Node3D RagdollRoot => GetParent<Node3D>();

	public bool IsRagdollEnabled => _isRagdollEnabled;

	public List<PhysicalBone3D> PhysicalBones => _physicalBones;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		Helper.IterateChildrenRecursively(Skeleton, (Node bone) => true, delegate(PhysicalBone3D bone)
		{
			_physicalBones.Add(bone);
		});
		_initialHeadBoneTransform = HeadBone.Transform;
		BoneSimulator.Active = false;
		SetRagdollEnabled(enabled: false);
	}

	private void SetBoneBodiesFollow(bool follow)
	{
		foreach (PhysicalBone3D bone in _physicalBones)
		{
			if (bone.IsValid())
			{
				bone.SetNotifyTransform(follow);
			}
		}
	}

	private void DeactivateSimulatorDelayed()
	{
		int request = ++_simulatorDeactivateRequest;
		WaitJob.Create(delegate
		{
			if (this.IsValid() && !_isRagdollEnabled && request == _simulatorDeactivateRequest && BoneSimulator.IsValid())
			{
				BoneSimulator.Active = false;
				SetBoneBodiesFollow(follow: false);
			}
		}, 0.25);
	}

	public void MoveRagdoll(Vector3 offset)
	{
		if (!_isRagdollEnabled || !offset.IsFinite())
		{
			return;
		}
		foreach (PhysicalBone3D bone in _physicalBones)
		{
			if (bone.IsValid())
			{
				bone.GlobalPosition += offset;
			}
		}
	}

	public void ApplyImpulseSafe(Vector3 impulse)
	{
		GetEntity<RigidBody3DEntity>().ApplyCentralImpulseSafe(impulse);
	}

	public Generic6DofJoint3D AddAttachmentJoint(Node3D attachment)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		Generic6DofJoint3D joint = new Generic6DofJoint3D();
		joint.NodeA = attachment.GetPath();
		joint.NodeB = TargetBone.GetPath();
		joint.SetFlagX(Generic6DofJoint3D.Flag.EnableAngularLimit, value: false);
		joint.SetFlagY(Generic6DofJoint3D.Flag.EnableAngularLimit, value: false);
		joint.SetFlagZ(Generic6DofJoint3D.Flag.EnableAngularLimit, value: false);
		entity.AddChild(joint, forceReadableName: false, InternalMode.Disabled);
		return joint;
	}

	[DebugAction("Player")]
	private void EnableRagdollWithNan()
	{
		SetRagdollEnabled(!_isRagdollEnabled);
		if (_isRagdollEnabled)
		{
			TargetBone.ApplyCentralImpulse(new Vector3(float.NaN, 0f, 0f));
		}
	}

	[DebugAction("Player")]
	private void EnableRagdollWithNanOtherPlayer()
	{
		List<Player> players = PlayerManager.Instance.GetAllPlayer();
		players[(players.IndexOf(Player.LocalPlayer) + 1) % players.Count].RagdollComponent.EnableRagdollWithNan();
	}

	[DebugAction("Player")]
	private void EnableRagdoll()
	{
		SetRagdollEnabled(!_isRagdollEnabled);
	}

	public void ReplaceRagdollScene()
	{
		Node parent = TargetBone.GetParent();
		Node parent2 = parent.GetParent();
		parent.Free();
		Node3D newRagdoll = (Node3D)RagdollScene.Instantiate(PackedScene.GenEditState.Disabled);
		parent2.AddChild(newRagdoll, forceReadableName: false, InternalMode.Disabled);
		TargetBone = (PhysicalBone3D)newRagdoll.GetChild(0);
		ApplyTorqueBone = (CustomPhysicalBone3D)newRagdoll.GetChild(1);
		BoneSimulator = (PhysicalBoneSimulator3D)newRagdoll;
		_physicalBones.Clear();
		Helper.IterateChildrenRecursively(Skeleton, (Node bone) => true, delegate(PhysicalBone3D bone)
		{
			_physicalBones.Add(bone);
		});
		BoneSimulator.Active = _isRagdollEnabled;
		SetBoneBodiesFollow(_isRagdollEnabled);
		if (_isRagdollEnabled)
		{
			BoneSimulator.PhysicalBonesStartSimulation();
		}
		Entity.InteractableFeedFoodToPlayer.Interactable = (InteractableComponent)FindNodeWithName(FeedInteractableName);
		Entity.InteractableFeedFoodToPlayer.RegisterInteractableCallbacks();
		Entity.PlayerReviveComponent.ReviveInteractable = (InteractableComponent)FindNodeWithName(ReviveInteractableName);
		Entity.PlayerReviveComponent.RegisterInteractableCallbacks();
	}

	private Node FindNodeWithName(StringName name)
	{
		Node target = null;
		Helper.IterateChildrenRecursively(Skeleton, (Node bone) => true, delegate(Node node)
		{
			if (node.Name == name)
			{
				target = node;
			}
		});
		return target;
	}

	public void SetRagdollEnabled(bool enabled, bool force = false, bool applyTorque = true)
	{
		_isRagdollEnabled = enabled;
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (enabled & applyTorque)
		{
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid() && _isRagdollEnabled && ApplyTorqueBone.IsValid())
				{
					ApplyTorqueBone.ApplyCentralImpulseSafe(-root.GlobalBasis.Z * TorqueStrength);
				}
			}, 1uL);
		}
		if (enabled)
		{
			TimeOfLastRagdoll = Time.GetTicksMsec();
			SetBoneBodiesFollow(follow: true);
		}
		else
		{
			TimeOfLastRagdollReset = Time.GetTicksMsec();
		}
		if (enabled)
		{
			RagdollStartJointExisted = _joint.IsValid();
		}
		if (enabled && !_joint.IsValid())
		{
			Vector3 diff = root.GlobalPosition - TargetBone.GlobalPosition;
			if (diff.IsFinite())
			{
				foreach (PhysicalBone3D physicalBone in _physicalBones)
				{
					physicalBone.GlobalPosition += diff;
				}
			}
			else
			{
				Log.Error($"Error ragdolling\n {root.GlobalPosition} {TargetBone.GlobalPosition} {diff}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\RagdollComponent.cs", 228);
			}
			RagdollSound.Play(root.GlobalPosition);
			_joint = AddAttachmentJoint(root);
		}
		if (enabled)
		{
			RagdollStartRoot = root.GlobalPosition;
			RagdollStartBone = TargetBone.GlobalPosition;
		}
		Job.Cancel(ref _standUpJob);
		if (enabled)
		{
			BoneSimulator.Active = true;
			BoneSimulator.PhysicalBonesStartSimulation();
			BoneSimulator.Influence = 1f;
			if (HeadBone.IsValid())
			{
				HeadBone.Active = false;
			}
		}
		else if (force)
		{
			foreach (PhysicalBone3D physicalBone2 in _physicalBones)
			{
				physicalBone2.GlobalPosition = Vector3.Zero;
				physicalBone2.LinearVelocity = Vector3.Zero;
				physicalBone2.AngularVelocity = Vector3.Zero;
			}
			BoneSimulator.Influence = 0f;
			if (!_isRagdollEnabled && _joint.IsValid())
			{
				_joint.QueueFree();
				_joint = null;
			}
			BoneSimulator.PhysicalBonesStopSimulation();
			DeactivateSimulatorDelayed();
			HeadBone.Active = true;
			HeadBone.Transform = _initialHeadBoneTransform;
		}
		else
		{
			_standUpJob = LerpJob.Create(delegate(LerpJob j, float p)
			{
				if (this.IsValid())
				{
					BoneSimulator.Influence = RagdollStandUpCurve.Sample(p);
				}
			}, delegate
			{
				if (this.IsValid())
				{
					if (!_isRagdollEnabled && _joint.IsValid())
					{
						_joint.QueueFree();
						_joint = null;
					}
					BoneSimulator.PhysicalBonesStopSimulation();
					if (!_isRagdollEnabled)
					{
						DeactivateSimulatorDelayed();
					}
					if (HeadBone.IsValid())
					{
						HeadBone.Active = true;
						HeadBone.Transform = _initialHeadBoneTransform;
					}
				}
			}, RagdollStandUpDuration);
		}
		OnRagdollChanged?.Invoke(enabled);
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
		return ComponentType.RagdollComponent;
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
