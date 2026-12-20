using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableEmissionEnergyCurveComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D TargetMesh;

	[Export(PropertyHint.None, "")]
	public Curve EmissionCurve;

	[Export(PropertyHint.None, "")]
	public float Duration = 1f;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StartActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy CancelActivation;

	private StandardMaterial3D _material;

	private JobHandle _job;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_material = (StandardMaterial3D)TargetMesh.GetActiveMaterial(0).Duplicate();
		TargetMesh.SetSurfaceOverrideMaterial(0, _material);
		StartActivation = StartActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			StartAnimation();
		});
		CancelActivation = CancelActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			Job.Cancel(ref _job);
			_material.EmissionEnergyMultiplier = 0f;
		});
	}

	public void OnDestroy()
	{
		StartActivation.CleanupIfNotNull();
		CancelActivation.CleanupIfNotNull();
	}

	private void StartAnimation()
	{
		if (_job.IsValid())
		{
			return;
		}
		_job = LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid() && TargetMesh.IsValid())
			{
				ApplyEmission(p);
			}
		}, delegate
		{
		}, Duration);
	}

	private void ApplyEmission(float p)
	{
		float energy = EmissionCurve.Sample(p);
		_material.EmissionEnergyMultiplier = energy;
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
		return ComponentType.InteractableEmissionEnergyCurveComponent;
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
