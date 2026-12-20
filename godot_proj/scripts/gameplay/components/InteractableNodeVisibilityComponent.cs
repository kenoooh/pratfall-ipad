using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableNodeVisibilityComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public Node3D Node3D;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public float DestroyDelay;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy VisibleActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy InvisibleActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy DelayDestroyActivation;

	private JobHandle _delayJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		VisibleActivation = VisibleActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Node3D.IsValid())
			{
				Node3D.Visible = true;
			}
		});
		InvisibleActivation = InvisibleActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Node3D.IsValid())
			{
				Node3D.Visible = false;
			}
		});
		DelayDestroyActivation = DelayDestroyActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			DelayDestruction();
		});
	}

	public void OnDestroy()
	{
		VisibleActivation.CleanupIfNotNull();
		InvisibleActivation.CleanupIfNotNull();
		DelayDestroyActivation.CleanupIfNotNull();
	}

	private void DelayDestruction()
	{
		if (!(DestroyDelay > 0f) || _delayJob.IsValid())
		{
			return;
		}
		if (Node3D.IsInsideTree())
		{
			if (LevelManager.GetActiveWorldRoot(out var worldRoot))
			{
				Node3D.Reparent(worldRoot);
			}
		}
		else
		{
			if (Node3D.GetParent().IsValid())
			{
				Node3D.GetParent().RemoveChild(Node3D);
			}
			if (LevelManager.GetActiveWorldRoot(out var worldRoot2))
			{
				worldRoot2.AddChild(Node3D, forceReadableName: false, InternalMode.Disabled);
			}
		}
		_delayJob = WaitJob.Create(delegate
		{
			if (Node3D.IsValid())
			{
				Node3D.QueueFree();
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
		return ComponentType.InteractableNodeVisibilityComponent;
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
