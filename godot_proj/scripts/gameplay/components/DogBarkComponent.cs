using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class DogBarkComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioStream[] Barks;

	[Export(PropertyHint.None, "")]
	public float Cooldown = 5f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	private ulong _lastBarkTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void PlayBarkAt(Vector3 position, bool ignoreCooldown = false)
	{
		if (position.IsFinite() && (ignoreCooldown || !((float)(Time.GetTicksMsec() - _lastBarkTime) < Cooldown * 1000f)))
		{
			_lastBarkTime = Time.GetTicksMsec();
			AudioPlayer.Stream = Barks[GD.RandRange(0, Barks.Length - 1)];
			AudioPlayer.GlobalPosition = position;
			AudioPlayer.Play();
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
		return ComponentType.DogBarkComponent;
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
