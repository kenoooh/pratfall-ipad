using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ChangeMaterialContinuouslyComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public MaterialConfig ChangeMaterialFrom;

	[Export(PropertyHint.None, "")]
	public MaterialConfig ChangeMaterialTo;

	[Export(PropertyHint.None, "")]
	public int MaxSteps = 6;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ChangeActivation;

	[Export(PropertyHint.None, "")]
	public float StepDelay = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip SplashSound;

	[Export(PropertyHint.None, "")]
	public PackedScene WaterSplashScene;

	[Export(PropertyHint.None, "")]
	public float WaterSplashEffectChance = 10f;

	[Export(PropertyHint.None, "")]
	public Vector2 WaterSplashDensityRange = new Vector2(-0.2f, 0.2f);

	private bool _isActivated;

	private static bool[] _visited = Array.Empty<bool>();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		ChangeActivation = ChangeActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			InteractableComponent.IsInteractable = false;
			if (Entity.NetworkComponent.HasAuthority() && !_isActivated)
			{
				_isActivated = true;
				Entity.NetworkComponent.CanChangeOwner = false;
				Node3D entity2 = GetEntity<Node3D>();
				ChangeMaterialAt(entity2.GlobalPosition.RoundToVector3I());
			}
		});
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		ChangeActivation.CleanupIfNotNull();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 133)
		{
			ChangeMaterialAt(eventData.GetEvent<NetworkEventVector3I>().Value);
		}
	}

	private void GetVoxelPositions(Vector3I startPos, int maxSteps, List<Vector3I>[] positions, Queue<(Vector3I pos, int step)> queue)
	{
		int side = 2 * maxSteps + 1;
		if (_visited.Length < side * side * side)
		{
			_visited = new bool[side * side * side];
		}
		else
		{
			Array.Clear(_visited, 0, side * side * side);
		}
		queue.Enqueue((startPos, 0));
		_visited[VisitedIndex(Vector3I.Zero, maxSteps, side)] = true;
		VoxelField3D voxelField = ProceduralCaveComponent.Instance.VoxelField;
		while (queue.Count > 0)
		{
			var (pos, step) = queue.Dequeue();
			if (step >= maxSteps)
			{
				continue;
			}
			for (int x = -1; x <= 1; x++)
			{
				for (int y = -1; y <= 1; y++)
				{
					for (int z = -1; z <= 1; z++)
					{
						if (x == 0 && y == 0 && z == 0)
						{
							continue;
						}
						Vector3I voxelPos = pos + new Vector3I(x, y, z);
						int index = VisitedIndex(voxelPos - startPos, maxSteps, side);
						if (!_visited[index])
						{
							_visited[index] = true;
							VoxelData data = voxelField.GetVoxelAtWorldPosition(voxelPos);
							if (!(data.density > 0f) && data.materialId == ChangeMaterialFrom.MaterialId)
							{
								positions[step].Add(voxelPos);
								queue.Enqueue((voxelPos, step + 1));
							}
						}
					}
				}
			}
		}
	}

	private static int VisitedIndex(Vector3I offset, int maxSteps, int side)
	{
		return ((offset.X + maxSteps) * side + offset.Y + maxSteps) * side + offset.Z + maxSteps;
	}

	private void ChangeMaterialAt(Vector3I pos)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(133, new NetworkEventVector3I(pos), NetworkMessageSendOption.Reliable, "Constants.EventIdChangeMaterialAt");
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		root.Freeze = true;
		root.Visible = false;
		List<Vector3I>[] voxelPositions = new List<Vector3I>[MaxSteps];
		for (int i = 0; i < MaxSteps; i++)
		{
			voxelPositions[i] = new List<Vector3I>();
		}
		Queue<(Vector3I, int)> queue = new Queue<(Vector3I, int)>();
		GetVoxelPositions(pos, MaxSteps, voxelPositions, queue);
		for (int j = 0; j < MaxSteps; j++)
		{
			List<Vector3I> voxelPos = voxelPositions[j];
			if (voxelPos.Count == 0)
			{
				continue;
			}
			int step = j;
			WaitJob.Create(delegate
			{
				if (!this.IsValid() || !root.IsValid())
				{
					return;
				}
				SplashSound.Play(pos);
				foreach (Vector3I current in voxelPos)
				{
					for (int k = -1; k <= 1; k++)
					{
						for (int l = -1; l <= 1; l++)
						{
							for (int m = -1; m <= 1; m++)
							{
								Vector3I vector3I = current + new Vector3I(k, l, m);
								VoxelData voxelAtWorldPosition = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(vector3I);
								if (voxelAtWorldPosition.materialId == ChangeMaterialFrom.MaterialId)
								{
									voxelAtWorldPosition.materialId = ChangeMaterialTo.MaterialId;
									ProceduralCaveComponent.Instance.VoxelField.SetVoxelAt(vector3I, voxelAtWorldPosition);
								}
							}
						}
					}
					VoxelData voxelAtWorldPosition2 = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(current);
					if (voxelAtWorldPosition2.density >= WaterSplashDensityRange.X && voxelAtWorldPosition2.density <= WaterSplashDensityRange.Y && (float)new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(current) + (ulong)step).Next(0, 100) < WaterSplashEffectChance)
					{
						Node3D node3D = (Node3D)WaterSplashScene.Instantiate(PackedScene.GenEditState.Disabled);
						if (LevelManager.GetActiveWorldRoot(out var worldRoot))
						{
							worldRoot.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
							node3D.GlobalPosition = current;
						}
					}
				}
			}, StepDelay * (float)j);
		}
		WaitJob.Create(delegate
		{
			if (root.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				root.QueueFree();
			}
		}, (float)(MaxSteps + 1) * StepDelay);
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
		return ComponentType.ChangeMaterialContinuouslyComponent;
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
