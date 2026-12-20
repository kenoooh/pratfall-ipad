using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ImposterReplaceComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene Scene;

	[Export(PropertyHint.None, "")]
	public bool Networked = true;

	[Export(PropertyHint.None, "")]
	public bool Freeze;

	private Vector3I _chunkId;

	private bool _isLoaded;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		VoxelField3D field = ProceduralCaveComponent.Instance.VoxelField;
		if (field != null)
		{
			field.OnChunkImposterLoaded = (Action<Vector3I>)Delegate.Combine(field.OnChunkImposterLoaded, new Action<Vector3I>(OnChunkImposterLoaded));
			Node3D root = GetEntity<Node3D>();
			_chunkId = field.GetChunkIdFromWorldPosition(root.GlobalPosition);
			VoxelChunk3DComponent chunk = field.GetChunkAtWorldPosition(root.GlobalPosition);
			if (chunk != null && chunk.IsImposterLoaded)
			{
				HandleChunkIdImposterLoaded(chunk.ChunkID);
			}
		}
	}

	public void OnDestroy()
	{
		VoxelField3D field = ProceduralCaveComponent.Instance.VoxelField;
		if (field != null)
		{
			field.OnChunkImposterLoaded = (Action<Vector3I>)Delegate.Remove(field.OnChunkImposterLoaded, new Action<Vector3I>(OnChunkImposterLoaded));
		}
	}

	private void OnChunkImposterLoaded(Vector3I chunkId)
	{
		if (chunkId == _chunkId)
		{
			HandleChunkIdImposterLoaded(chunkId);
		}
	}

	private void HandleChunkIdImposterLoaded(Vector3I chunkId)
	{
		Node3D root = GetEntity<Node3D>();
		if (Networked && !LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			root.QueueFree();
		}
		else
		{
			if (!root.IsValid() || _isLoaded)
			{
				return;
			}
			_isLoaded = true;
			BudgetWorker.Instance.Enqueue(delegate
			{
				if (this.IsValid() && ProceduralCaveComponent.Instance.IsValid())
				{
					Vector3 euler = root.GlobalBasis.GetEuler(EulerOrder.Yxz);
					euler.X = Mathf.RadToDeg(euler.X);
					euler.Y = Mathf.RadToDeg(euler.Y);
					euler.Z = Mathf.RadToDeg(euler.Z);
					ProceduralCaveComponent.Instance.SpawnProceduralEntity(root.GlobalPosition, Networked, Scene, euler, null, delegate(Node3D node)
					{
						if (node.IsValid() && Freeze)
						{
							(node as RigidBody3D).Freeze = true;
						}
						if (root.IsValid())
						{
							root.QueueFree();
						}
					});
				}
			});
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
		return ComponentType.ImposterReplaceComponent;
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
