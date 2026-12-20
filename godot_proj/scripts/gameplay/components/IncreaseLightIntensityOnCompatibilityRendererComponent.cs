using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class IncreaseLightIntensityOnCompatibilityRendererComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public DirectionalLight3D Light;

	[Export(PropertyHint.None, "")]
	public float Multiplier = 1f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
		{
			Light.LightEnergy *= Multiplier;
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
		return ComponentType.IncreaseLightIntensityOnCompatibilityRendererComponent;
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
