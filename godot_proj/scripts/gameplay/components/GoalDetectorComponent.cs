using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GoalDetectorComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Area3D Area;

	[Export(PropertyHint.None, "")]
	public AudioClip DetectedClip;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D DetectedParticles;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnEnterTree()
	{
		Area.BodyEntered += AreaOnBodyEntered;
	}

	public void OnExitTree()
	{
		Area.BodyEntered -= AreaOnBodyEntered;
	}

	private void AreaOnBodyEntered(Node3D body)
	{
		DetectedClip.Play(base.GlobalPosition);
		if (DetectedParticles.IsValid())
		{
			DetectedParticles.Restart();
		}
		if (body is IEntity entity && entity.HalloweenPumpkinGoalComponent.IsValid() && entity.NetworkComponent.IsValid() && entity.NetworkComponent.HasAuthority())
		{
			entity.HalloweenPumpkinGoalComponent.TriggerScoreGoal();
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
		return ComponentType.GoalDetectorComponent;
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
