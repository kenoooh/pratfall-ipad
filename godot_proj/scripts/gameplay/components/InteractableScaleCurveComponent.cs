using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableScaleCurveComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public Node3D TargetNode3D;

	[Export(PropertyHint.None, "")]
	public Curve ScaleCurveX;

	[Export(PropertyHint.None, "")]
	public Curve ScaleCurveY;

	[Export(PropertyHint.None, "")]
	public Curve ScaleCurveZ;

	[Export(PropertyHint.None, "")]
	public float Duration = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip Sound;

	[Export(PropertyHint.None, "")]
	public bool ResetScaleOnCancel;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public ActivationStrategy StartScaleActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy CancelScaleActivation;

	private JobHandle _job;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		StartScaleActivation = StartScaleActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			StartAnimation();
		});
		CancelScaleActivation = CancelScaleActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			Job.Cancel(ref _job);
			if (ResetScaleOnCancel)
			{
				ApplyScale(0f);
			}
		});
	}

	public void OnDestroy()
	{
		StartScaleActivation.CleanupIfNotNull();
		CancelScaleActivation.CleanupIfNotNull();
	}

	private void StartAnimation()
	{
		if (_job.IsValid())
		{
			return;
		}
		if (TargetNode3D.IsValid())
		{
			Sound.Play(TargetNode3D.GlobalPosition);
		}
		_job = LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid() && TargetNode3D.IsValid())
			{
				ApplyScale(p);
			}
		}, delegate
		{
		}, Duration);
	}

	private void ApplyScale(float p)
	{
		Vector3 scale = default(Vector3);
		scale.X = ScaleCurveX.Sample(p);
		if (ScaleCurveY.IsValid())
		{
			scale.Y = ScaleCurveY.Sample(p);
		}
		else
		{
			scale.Y = scale.X;
		}
		if (ScaleCurveZ.IsValid())
		{
			scale.Z = ScaleCurveZ.Sample(p);
		}
		else
		{
			scale.Z = scale.X;
		}
		scale.X = Mathf.Max(1E-05f, scale.X);
		scale.Y = Mathf.Max(1E-05f, scale.Y);
		scale.Z = Mathf.Max(1E-05f, scale.Z);
		if (scale.IsFinite())
		{
			TargetNode3D.Scale = scale;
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
		return ComponentType.InteractableScaleCurveComponent;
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
