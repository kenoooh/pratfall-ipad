using System;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class DestroyOnDeathComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public float Delay = 1f;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem DynamicParticles;

	[Export(PropertyHint.None, "")]
	public Node3D[] DisableNodesOnDeath;

	[Export(PropertyHint.None, "")]
	public Vector3 DynamicParticlesOffset = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public AudioClip DeathClip;

	[Export(PropertyHint.None, "")]
	public AudioClip AudioClipAfterDelay;

	[Export(PropertyHint.None, "")]
	public bool SetInvisible = true;

	[Export(PropertyHint.None, "")]
	public bool EmitParticlesOnDestroy;

	[Export(PropertyHint.None, "")]
	public float ParticleLifetime = 6f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (DisableNodesOnDeath != null)
			{
				Node3D[] disableNodesOnDeath = DisableNodesOnDeath;
				foreach (Node3D node3D in disableNodesOnDeath)
				{
					if (node3D.IsValid())
					{
						node3D.Visible = false;
					}
				}
			}
			PhysicsBody3D physicsBody3D = Entity as PhysicsBody3D;
			Node3D node3D2 = Entity as Node3D;
			if (SetInvisible)
			{
				if (physicsBody3D.IsValid())
				{
					physicsBody3D.SetPhysicsProcess(enable: false);
				}
				node3D2.Visible = false;
			}
			if (DynamicParticles.IsValid())
			{
				DynamicParticleManager.Instance.SpawnParticleSystem(DynamicParticles, node3D2.GlobalTransform * DynamicParticlesOffset, Colors.White);
			}
			if (Particles.IsValid() && !EmitParticlesOnDestroy)
			{
				StartParticles();
			}
			DeathClip.Play(node3D2.GlobalPosition);
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					if (Particles.IsValid() && EmitParticlesOnDestroy)
					{
						StartParticles();
					}
					Node3D entity = GetEntity<Node3D>();
					AudioClipAfterDelay.Play(entity.GlobalPosition);
				}
				if (this.IsValid() && (!Entity.NetworkComponent.IsValid() || Entity.NetworkComponent.HasAuthority()))
				{
					GetParent().QueueFree();
				}
			}, Delay);
		});
	}

	private void StartParticles()
	{
		Particles.Emitting = true;
		Particles.Reparent(GetEntity<Node3D>().GetParent());
		WaitJob.Create(delegate
		{
			if (Particles.IsValid())
			{
				Particles.QueueFree();
			}
		}, ParticleLifetime);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.DestroyOnDeathComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
