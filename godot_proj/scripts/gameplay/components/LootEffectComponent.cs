using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class LootEffectComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public OmniLight3D Light;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ParticlesLightOn;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ParticlesLightOff;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (Enabled)
		{
			NodeInstanceRegistry.Instance.RegisterNode(this);
			UpdateEffects();
		}
	}

	public void OnDestroy()
	{
		if (Enabled)
		{
			NodeInstanceRegistry.Instance.UnregisterNode(this);
		}
	}

	public void UpdateEffects()
	{
		if (Enabled)
		{
			bool lightOn = SettingsManager.Current.Video.EnableLightForPackages;
			Light.Visible = lightOn;
			if (ParticlesLightOn.IsValid())
			{
				ParticlesLightOn.Emitting = lightOn;
				ParticlesLightOn.Visible = lightOn;
			}
			if (ParticlesLightOn.IsValid())
			{
				ParticlesLightOff.Emitting = !lightOn;
				ParticlesLightOff.Visible = !lightOn;
			}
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
		return ComponentType.LootEffectComponent;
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
