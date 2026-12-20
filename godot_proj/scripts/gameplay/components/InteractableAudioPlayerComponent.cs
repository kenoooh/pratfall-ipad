using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableAudioPlayerComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StartAudioPlayerActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StopAudioPlayerActivation;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		StartAudioPlayerActivation = StartAudioPlayerActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			AudioPlayer.Play();
		});
		StopAudioPlayerActivation = StopAudioPlayerActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			AudioPlayer.Stop();
		});
	}

	public void OnDestroy()
	{
		StopAudioPlayerActivation.CleanupIfNotNull();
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
		return ComponentType.InteractableAudioPlayerComponent;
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
