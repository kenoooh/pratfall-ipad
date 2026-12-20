using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class SetShaderParamOnCompatibilityRendererComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public MeshInstance3D Mesh;

	[Export(PropertyHint.None, "")]
	public StringName ShaderParamBool;

	[Export(PropertyHint.None, "")]
	public bool Value;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility && Mesh.GetActiveMaterial(0) is ShaderMaterial mat)
		{
			mat.SetShaderParameter(ShaderParamBool, Value);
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
		return ComponentType.SetShaderParamOnCompatibilityRendererComponent;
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
