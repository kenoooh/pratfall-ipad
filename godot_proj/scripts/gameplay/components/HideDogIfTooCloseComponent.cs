using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class HideDogIfTooCloseComponent : Node3D, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Area3D Area;

	[Export(PropertyHint.None, "")]
	public Node3D DogVisuals;

	[Export(PropertyHint.None, "")]
	public AudioClip DisappearClip;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D DogCollider;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D StuckParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D DisappearParticles;

	[Export(PropertyHint.None, "")]
	public AnimationPlayer DogAnimationPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D StruggleAudioPlayer;

	[Export(PropertyHint.None, "")]
	public float HideDogDelay = 1f;

	private static StringName StuckAnimationName = new StringName("stuck_in_hole");

	private static StringName DisappearAnimationName = new StringName("disappear_into_hole");

	public void OnStart()
	{
		DogAnimationPlayer.Play(StuckAnimationName);
		Area.BodyEntered += delegate(Node3D body)
		{
			if ((body as Player).IsValid() && DogVisuals.Visible)
			{
				DogCollider.Disabled = true;
				DisappearClip.Play(base.GlobalPosition);
				StruggleAudioPlayer.Stop();
				StuckParticles.Emitting = false;
				DisappearParticles.Emitting = true;
				DogAnimationPlayer.Play(DisappearAnimationName);
				WaitJob.Create(delegate
				{
					if (this.IsValid() && DogVisuals.IsValid())
					{
						DogVisuals.Visible = false;
					}
				}, HideDogDelay);
			}
		};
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
