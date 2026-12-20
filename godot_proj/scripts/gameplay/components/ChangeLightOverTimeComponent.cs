using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ChangeLightOverTimeComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public Light3D Light;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StartLightChangeActivation;

	[ExportCategory("Light Settings")]
	[Export(PropertyHint.None, "")]
	public float TotalTime = 1f;

	[Export(PropertyHint.None, "")]
	public Curve EnergyMultiCurve;

	[Export(PropertyHint.None, "")]
	public Gradient ColorGradient;

	[ExportCategory("OmniLight Settings")]
	[Export(PropertyHint.None, "")]
	public Curve OmniRangeMultiCurve;

	private float _startEnergy;

	private float _startOmniRange;

	private OmniLight3D _omniLight;

	private JobHandle _changeJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_startEnergy = Light.LightEnergy;
		if (Light is OmniLight3D omniLight)
		{
			_omniLight = omniLight;
			_startOmniRange = _omniLight.OmniRange;
		}
		StartLightChangeActivation = StartLightChangeActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			StartChange();
		});
	}

	public void OnDestroy()
	{
		StartLightChangeActivation.CleanupIfNotNull();
	}

	private void StartChange()
	{
		if (_changeJob.IsValid())
		{
			return;
		}
		_changeJob = LerpJob.Create(delegate(LerpJob job, float p)
		{
			if (this.IsValid())
			{
				if (Light.IsValid() && EnergyMultiCurve != null)
				{
					Light.LightEnergy = _startEnergy * EnergyMultiCurve.Sample(p);
				}
				if (Light.IsValid() && ColorGradient != null)
				{
					Light.LightColor = ColorGradient.Sample(p);
				}
				if (_omniLight.IsValid() && OmniRangeMultiCurve != null)
				{
					_omniLight.OmniRange = _startOmniRange * OmniRangeMultiCurve.Sample(p);
				}
			}
		}, delegate
		{
		}, TotalTime);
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
		return ComponentType.ChangeLightOverTimeComponent;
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
