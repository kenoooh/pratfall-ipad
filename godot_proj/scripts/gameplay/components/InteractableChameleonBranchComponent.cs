using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableChameleonBranchComponent : Node, IComponent, ILifecycleHandler
{
	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InverseExplosionSnakeComponent inverseExplosionSnakeComponent = Entity.InverseExplosionSnakeComponent;
		inverseExplosionSnakeComponent.OnBeforeSpawnBranches = (Action)Delegate.Combine(inverseExplosionSnakeComponent.OnBeforeSpawnBranches, (Action)delegate
		{
			Vector3 globalPosition = GetEntity<Node3D>().GlobalPosition;
			Vector3 vector = ProceduralCaveComponent.Instance.VoxelField.VoxelNormalFunction(globalPosition.X, globalPosition.Y, globalPosition.Z);
			if (vector.IsZeroApprox())
			{
				vector = Vector3.Down;
			}
			if (ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(globalPosition - vector * 0.1f, vector * 0.2f, out var materialId))
			{
				Entity.InverseExplosionSnakeComponent.Material = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
			}
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Stick_Chameleon_Grenade, new GameEvent<MaterialConfig>(Entity.InverseExplosionSnakeComponent.Material));
		});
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
		return ComponentType.InteractableChameleonBranchComponent;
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
