using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerBuffComponent_LowGravity : PlayerBuffComponentBase, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float GravityScale = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D LowGravitySound;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		RegisterNetworkVars(Entity);
	}

	public void OnStart()
	{
		RegisterEvents();
	}

	public void OnDestroy()
	{
		UnregisterEvents();
	}

	protected override void OnEffectStart()
	{
		GetEntity<RigidBody3DEntity>().GravityScale = GravityScale;
		LowGravitySound.SetPlaying(enable: true);
	}

	protected override void OnEffectEnd()
	{
		GetEntity<RigidBody3DEntity>().GravityScale = 1f;
		LowGravitySound.SetPlaying(enable: false);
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
		return ComponentType.PlayerBuffComponent_LowGravity;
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
