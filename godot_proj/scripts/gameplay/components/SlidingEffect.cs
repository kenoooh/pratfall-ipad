using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class SlidingEffect : Node3D, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	public void SetEnabled(bool enabled)
	{
		Particles.Emitting = enabled;
		if (enabled)
		{
			if (!AudioPlayer.IsPlaying())
			{
				AudioPlayer.Play();
			}
		}
		else if (AudioPlayer.IsPlaying())
		{
			AudioPlayer.Stop();
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
