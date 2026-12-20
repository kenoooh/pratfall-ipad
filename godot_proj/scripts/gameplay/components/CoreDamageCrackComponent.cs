using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class CoreDamageCrackComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public int CracksPerHit = 1;

	[Export(PropertyHint.None, "")]
	public int CrackLength = 10;

	[Export(PropertyHint.None, "")]
	public float CrackRadius = 1f;

	[Export(PropertyHint.None, "")]
	public float AnglePerCrack = 10f;

	[Export(PropertyHint.None, "")]
	public float CrackDelay = 0.1f;

	[Export(PropertyHint.None, "")]
	public float CrackRandomDirectionPercent = 0.3f;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem ParticleSystem;

	[Export(PropertyHint.None, "")]
	public MaterialConfig ParticleMaterial;

	[Export(PropertyHint.None, "")]
	public AudioClip DeathAudioClip;

	[Export(PropertyHint.None, "")]
	public int DeathCraterRadius = 25;

	[Export(PropertyHint.None, "")]
	public Node3D NodeToDisable;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D ShapeToDisable;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, new Action<Vector3, IEntity>(OnPickaxeHit));
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(OnDeath));
	}

	private void OnDeath()
	{
		StaticBody3DEntity root = GetEntity<StaticBody3DEntity>();
		DeathAudioClip.Play(root.GlobalPosition);
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(root.GlobalPosition, DeathCraterRadius, null, cut: true);
		Particles.Emitting = true;
		NodeToDisable.Visible = false;
		ShapeToDisable.Disabled = true;
	}

	private void OnPickaxeHit(Vector3 worldPos, IEntity entity)
	{
		for (int i = 0; i < CracksPerHit; i++)
		{
			SpawnCrack(worldPos);
		}
	}

	private void SpawnCrack(Vector3 worldPos)
	{
		StaticBody3DEntity root = GetEntity<StaticBody3DEntity>();
		CreateHoleAt(worldPos);
		Vector3 dir = default(Vector3);
		dir.X = GD.RandRange(-1, 1);
		dir.Y = GD.RandRange(-1, 1);
		dir.Z = GD.RandRange(-1, 1);
		Vector3 randomAxis = default(Vector3);
		for (int i = 0; i < CrackLength; i++)
		{
			Vector3 localPos = root.GlobalTransform.Inverse() * worldPos;
			randomAxis.X = GD.RandRange(-1, 1);
			randomAxis.Y = GD.RandRange(-1, 1);
			randomAxis.Z = GD.RandRange(-1, 1);
			randomAxis = (dir + randomAxis * CrackRandomDirectionPercent).Normalized();
			localPos = new Basis(randomAxis, float.DegreesToRadians(AnglePerCrack)) * localPos;
			worldPos = root.GlobalTransform * localPos;
			Vector3 pos = worldPos;
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					CreateHoleAt(pos);
				}
			}, (float)(i + 1) * CrackDelay);
		}
	}

	private void CreateHoleAt(Vector3 worldPos)
	{
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(worldPos, CrackRadius, null, cut: true);
		StaticBody3DEntity root = GetEntity<StaticBody3DEntity>();
		for (int i = 0; i < 2; i++)
		{
			worldPos += (worldPos - root.GlobalPosition).Normalized();
			ProceduralCaveComponent.Instance.VoxelField.AddSphere(worldPos, CrackRadius, null, cut: true);
		}
		ParticleMaterial.HitClip.Play(worldPos);
		SpawnParticles(worldPos);
	}

	private void SpawnParticles(Vector3 pos)
	{
		DynamicParticleManager.Instance.SpawnParticleSystem(ParticleSystem, pos, ParticleMaterial.ParticleColor);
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
		return ComponentType.CoreDamageCrackComponent;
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
