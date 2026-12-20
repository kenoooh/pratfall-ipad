using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class EnableInteractableOnDugOut : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public bool MarkDeadForProceduralSpawn = true;

	[Export(PropertyHint.None, "")]
	public Node3D[] DisableNodesOnDugOut;

	[Export(PropertyHint.None, "")]
	public AudioClip DugOutSound;

	[Export(PropertyHint.None, "")]
	public bool DisableDigOut;

	private bool _isRegisteredToVoxelChanged;

	private readonly NetworkVarBool _isDugOut = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isDugOut);
		_isDugOut.OnValueChanged += delegate
		{
			if (this.IsValid())
			{
				UpdateDugOutState();
			}
		};
	}

	public void OnStart()
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		Vector3I pos = root.GlobalPosition.RoundToVector3I();
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			_isRegisteredToVoxelChanged = true;
			ProceduralCaveComponent.Instance.VoxelField.AddVoxelChangedNotification(pos, 1, OnVoxelChanged);
		}
		if (!DisableDigOut && Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkTransformComponent.IsStatic = true;
		}
		if (!Entity.PickaxeHittableComponent.IsValid())
		{
			return;
		}
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, (Action<Vector3, IEntity>)delegate
		{
			if (!_isDugOut)
			{
				if (IsDugOut())
				{
					_isDugOut.Value = true;
				}
				if (root.IsValid())
				{
					DigOut(checkForAuth: false);
				}
			}
		});
	}

	public void OnDestroy()
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null && _isRegisteredToVoxelChanged)
		{
			_isRegisteredToVoxelChanged = false;
			ProceduralCaveComponent.Instance.VoxelField.RemoveVoxelChangedNotification(OnVoxelChanged);
		}
	}

	private bool IsDugOut()
	{
		Vector3I pos = GetEntity<RigidBody3D>().GlobalPosition.RoundToVector3I();
		return ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).density > 0f;
	}

	private void DigOut(bool checkForAuth)
	{
		if (DisableDigOut || !ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		Entity.NetworkTransformComponent.IsStatic = true;
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!checkForAuth || LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			VoxelData voxel = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(root.GlobalPosition);
			Vector3 normal = ProceduralCaveComponent.Instance.VoxelField.VoxelNormalFunction(root.GlobalPosition.X, root.GlobalPosition.Y, root.GlobalPosition.Z);
			if (normal.IsZeroApprox())
			{
				normal = Vector3.Up;
			}
			ExplosionManager.Instance.DoShovel(root.GlobalPosition, normal, voxel.materialId, 1f, spawnChunk: false);
		}
	}

	private void UpdateDugOutState()
	{
		if (!_isDugOut)
		{
			return;
		}
		DigOut(checkForAuth: true);
		RigidBody3D root = GetEntity<RigidBody3D>();
		root.Freeze = false;
		DugOutSound.Play(root.GlobalPosition);
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.RemoveVoxelChangedNotification(OnVoxelChanged);
		}
		Interactable.IsInteractable = true;
		if (MarkDeadForProceduralSpawn)
		{
			Entity.ChunkEntityComponent.MarkDead();
		}
		if (DisableNodesOnDugOut != null)
		{
			Node3D[] disableNodesOnDugOut = DisableNodesOnDugOut;
			for (int i = 0; i < disableNodesOnDugOut.Length; i++)
			{
				disableNodesOnDugOut[i].Visible = false;
			}
		}
		if (Entity.ChunkEntityComponent.IsValid())
		{
			Entity.ChunkEntityComponent.UnRegister();
		}
	}

	private void OnVoxelChanged(Vector3 pos, VoxelData value)
	{
		if (Entity.NetworkComponent.HasAuthority() && !_isDugOut && IsDugOut())
		{
			_isDugOut.Value = true;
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
		return ComponentType.EnableInteractableOnDugOut;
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
