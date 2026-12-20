using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class AudioPlayerComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStream[] Tracks;

	[Export(PropertyHint.None, "")]
	public int TargetTrackIndex;

	[Export(PropertyHint.None, "")]
	public bool Networked;

	private NetworkVarInt _targetTrack = new NetworkVarInt();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (Networked)
		{
			Entity.NetworkComponent.RegisterVar(_targetTrack);
		}
		else
		{
			_targetTrack.EmitNetworkComponentError = false;
		}
	}

	public void OnStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_targetTrack.Value = TargetTrackIndex;
		}
		if (Networked)
		{
			AudioPlayer.Stream = Tracks[TargetTrackIndex];
		}
		else
		{
			AudioPlayer.Stream = Tracks[(int)_targetTrack];
		}
		AudioPlayer.Play();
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
		return ComponentType.AudioPlayerComponent;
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
