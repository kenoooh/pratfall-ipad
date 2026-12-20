using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class BuriedMineComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public int DetectionRadius = 3;

	private bool _isRegisteredToVoxelChanged;

	private float _currentDensity;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		Vector3I pos = GetEntity<Node3D>().GlobalPosition.RoundToVector3I();
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			_isRegisteredToVoxelChanged = true;
			ProceduralCaveComponent.Instance.VoxelField.AddVoxelChangedNotification(pos, DetectionRadius, OnVoxelChanged);
			_currentDensity = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).density;
		}
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, (Action<Vector3, IEntity>)delegate
		{
			Entity.ExplosionComponent.StartDetonation();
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

	private void OnVoxelChanged(Vector3 pos, VoxelData value)
	{
		if (value.density > 0f && value.density > _currentDensity)
		{
			Entity.ExplosionComponent.StartDetonation();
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
		return ComponentType.BuriedMineComponent;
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
