using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class DisableVisibilityOnCompatibilityRendererComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D Node;

	[Export(PropertyHint.None, "")]
	public bool SetTo;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
		{
			Node.Visible = SetTo;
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
		return ComponentType.DisableVisibilityOnCompatibilityRendererComponent;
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
