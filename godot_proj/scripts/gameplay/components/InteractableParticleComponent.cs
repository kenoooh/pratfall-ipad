using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableParticleComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public float DestroyDelay;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StartEmittingActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StopEmittingActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy DelayDestroyActivation;

	private JobHandle _delayJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		StartEmittingActivation = StartEmittingActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Particles.IsValid())
			{
				Particles.Emitting = true;
			}
		});
		StopEmittingActivation = StopEmittingActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Particles.IsValid())
			{
				Particles.Emitting = false;
			}
		});
		DelayDestroyActivation = DelayDestroyActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (this.IsValid())
			{
				DelayDestruction();
			}
		});
	}

	public void OnDestroy()
	{
		StartEmittingActivation.CleanupIfNotNull();
		StopEmittingActivation.CleanupIfNotNull();
		DelayDestroyActivation.CleanupIfNotNull();
	}

	private void DelayDestruction()
	{
		if (!(DestroyDelay > 0f) || _delayJob.IsValid() || !Particles.IsValid())
		{
			return;
		}
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			Particles.Reparent(worldRoot);
		}
		_delayJob = WaitJob.Create(delegate
		{
			if (Particles.IsValid())
			{
				Particles.QueueFree();
			}
		}, DestroyDelay);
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
		return ComponentType.InteractableParticleComponent;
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
