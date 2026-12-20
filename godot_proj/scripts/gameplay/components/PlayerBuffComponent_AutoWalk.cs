using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerBuffComponent_AutoWalk : PlayerBuffComponentBase, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D Shoes;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AutoWalkLoopSound;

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
		GetEntity<Player>().FirstPersonMovementComponent.AutoWalk = true;
		Shoes.SetVisible(visible: true);
		AutoWalkLoopSound.SetPlaying(enable: true);
	}

	protected override void OnEffectEnd()
	{
		GetEntity<Player>().FirstPersonMovementComponent.AutoWalk = false;
		Shoes.SetVisible(visible: false);
		AutoWalkLoopSound.SetPlaying(enable: false);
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
		return ComponentType.PlayerBuffComponent_AutoWalk;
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
