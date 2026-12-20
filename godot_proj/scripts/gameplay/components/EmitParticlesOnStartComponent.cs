using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class EmitParticlesOnStartComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles3D;

	[Export(PropertyHint.None, "")]
	public float LifeTime = 1f;

	[Export(PropertyHint.None, "")]
	public float Delay;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		if (Delay != 0f)
		{
			WaitJob.Create(delegate
			{
				EmitParticles();
			}, Delay);
		}
		else
		{
			EmitParticles();
		}
	}

	private void EmitParticles()
	{
		if (!Particles3D.IsValid())
		{
			return;
		}
		Particles3D.Emitting = true;
		WaitJob.Create(delegate
		{
			if (Particles3D.IsValid())
			{
				Particles3D.Emitting = false;
			}
		}, LifeTime);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.EmitParticlesOnStartComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
