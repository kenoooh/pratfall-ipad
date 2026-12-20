using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ExplosionInstanceComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D ExplosionVisuals;

	[Export(PropertyHint.None, "")]
	public OmniLight3D ExplosionLight;

	[Export(PropertyHint.None, "")]
	public AudioClip ExplosionSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public Curve LightCurve;

	public NetworkVarFloat ExplosionRadius = new NetworkVarFloat();

	public NetworkVarFloat ExplosionDamage = new NetworkVarFloat();

	public NetworkVarFloat ExplosionKnockback = new NetworkVarFloat(1f);

	public NetworkVarInt MaterialId = new NetworkVarInt(-1);

	public NetworkVarBool IsRandomExplosion = new NetworkVarBool();

	public NetworkVarVector3 ExplosionPosition = new NetworkVarVector3();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(ExplosionRadius);
		Entity.NetworkComponent.RegisterVar(ExplosionDamage);
		Entity.NetworkComponent.RegisterVar(ExplosionKnockback);
		Entity.NetworkComponent.RegisterVar(MaterialId);
		Entity.NetworkComponent.RegisterVar(IsRandomExplosion);
		Entity.NetworkComponent.RegisterVar(ExplosionPosition);
	}

	public void OnStart()
	{
		if (!Entity.NetworkComponent.HasAuthority() && ExplosionPosition.Value != Vector3.Zero)
		{
			GetEntity<Node3D>().GlobalPosition = ExplosionPosition.Value;
		}
		ExplosionVisuals.Scale = Vector3.One * ExplosionRadius.Value;
		ParticleProcessMaterial mat = (ParticleProcessMaterial)Particles.ProcessMaterial.Duplicate();
		mat.EmissionSphereRadius = ExplosionRadius.Value;
		Particles.ProcessMaterial = mat;
		Explode();
	}

	protected virtual void Explode()
	{
		Node3D root = GetEntity<Node3D>();
		Particles.Emitting = true;
		if (ExplosionVisuals.IsValid())
		{
			ExplosionVisuals.Visible = true;
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					ExplosionVisuals.Visible = false;
				}
			}, 0.20000000298023224);
		}
		ExplosionLight.Visible = true;
		float initialEnergy = ExplosionLight.LightEnergy;
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				ExplosionLight.LightEnergy = LightCurve.Sample(p) * initialEnergy;
			}
		}, null, 5.0);
		ExplosionSound.Play(root.GlobalPosition);
		VibrationHelper.VibrateAt(root.GlobalPosition, Mathf.Max((float)ExplosionRadius * 4f, 15f), 0.6f, 1f, 0.25f);
		if ((float)ExplosionRadius > 0f && ProceduralCaveComponent.Instance.IsValid() && ExplosionManager.Instance.IsValid())
		{
			MaterialConfig mat = ProceduralCaveComponent.Instance.GetMaterialForId(MaterialId.Value);
			ExplosionManager.Instance.DoExplosionDamage(root.GlobalPosition, ExplosionRadius, ExplosionDamage, ExplosionKnockback, mat, IsRandomExplosion.Value);
		}
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Entity.NetworkComponent.CanChangeOwner = false;
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				root.QueueFree();
			}
		}, 6.0);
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
		return ComponentType.ExplosionInstanceComponent;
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
