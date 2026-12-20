using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerAmbientParticleComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float ParticleFadeoutDuration = 8f;

	private BiomeConfig _lastBiome;

	private GpuParticles3D _particleSystem;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub)
		{
			if (_particleSystem.IsValid())
			{
				_particleSystem.QueueFree();
				_lastBiome = null;
			}
			return;
		}
		Node3D root = GetEntity<Node3D>();
		int index = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(root.GlobalPosition.RoundToVector3I());
		BiomeDepthMapping biome = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(index);
		if (biome == null || _lastBiome == biome.Biome || biome.Biome.AmbientParticlesScene == null)
		{
			return;
		}
		_lastBiome = biome.Biome;
		if (_particleSystem.IsValid())
		{
			GpuParticles3D oldSystem = _particleSystem;
			oldSystem.Emitting = false;
			WaitJob.Create(delegate
			{
				if (oldSystem.IsValid())
				{
					oldSystem.QueueFree();
				}
			}, ParticleFadeoutDuration);
		}
		_particleSystem = (GpuParticles3D)_lastBiome.AmbientParticlesScene.Instantiate(PackedScene.GenEditState.Disabled);
		AddChild(_particleSystem, forceReadableName: false, InternalMode.Disabled);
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
		return ComponentType.PlayerAmbientParticleComponent;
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
