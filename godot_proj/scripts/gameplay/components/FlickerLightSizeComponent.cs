using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class FlickerLightSizeComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public Light3D Light;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public float FlickerAmount = 0.5f;

	[Export(PropertyHint.None, "")]
	public float FlickerSpeed = 5f;

	[Export(PropertyHint.None, "")]
	public float RandomFlicker = 0.5f;

	private float _startSize;

	private float _timer;

	private float _flickerMulti;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		_startSize = Light.LightSize;
	}

	public override void _Process(double delta)
	{
		Light.LightSize = _startSize + ((1f + Mathf.Sin(_timer) * 0.5f) * FlickerAmount + GD.Randf() * RandomFlicker) * _startSize;
		_timer += (float)delta * FlickerSpeed;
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
		return ComponentType.FlickerLightSizeComponent;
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
