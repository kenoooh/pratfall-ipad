using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ParticleComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles3D;

	[Export(PropertyHint.None, "")]
	public float LifeTime = 3f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		Particles3D.Emitting = true;
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetEntity<Node3D>().QueueFree();
			}
		}, LifeTime);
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
		return ComponentType.ParticleComponent;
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
