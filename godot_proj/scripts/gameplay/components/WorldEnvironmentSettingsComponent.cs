using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class WorldEnvironmentSettingsComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public WorldEnvironment WorldEnvironment;

	[Export(PropertyHint.None, "")]
	public bool DuplicateEnvironment;

	[Export(PropertyHint.None, "")]
	public float BrightnessStrength = 1f;

	[Export(PropertyHint.None, "")]
	public float HubBrightnessStrength = 0.3f;

	private Environment _appliedEnvironment;

	private float _appliedBrightness = -1f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		base.ProcessMode = ProcessModeEnum.Always;
		if (DuplicateEnvironment && WorldEnvironment.IsValid() && WorldEnvironment.Environment.IsValid())
		{
			WorldEnvironment.Environment = (Environment)WorldEnvironment.Environment.Duplicate();
		}
		UpdateBrightness();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public override void _Process(double delta)
	{
		UpdateBrightness();
	}

	private void UpdateBrightness()
	{
		Environment environment = EnvironmentBrightness.GetDisplayedEnvironment(GetViewport());
		float brightness = EnvironmentBrightness.GetFactor((WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub) ? HubBrightnessStrength : BrightnessStrength);
		if (environment != _appliedEnvironment || brightness != _appliedBrightness)
		{
			_appliedEnvironment = environment;
			_appliedBrightness = brightness;
			EnvironmentBrightness.Apply(environment, brightness);
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.WorldEnvironmentSettingsComponent;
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
