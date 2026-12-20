using Godot;

[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayAudioOnStartComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public AudioClip AudioClip;

	[Export(PropertyHint.None, "")]
	public Node3D PlayTarget;

	[Export(PropertyHint.None, "")]
	public float Delay;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		if (Delay != 0f)
		{
			WaitJob.Create(delegate
			{
				PlayAudio();
			}, Delay);
		}
		else
		{
			PlayAudio();
		}
	}

	private void PlayAudio()
	{
		if (AudioClip.IsValid() && PlayTarget.IsValid())
		{
			AudioClip.Play(PlayTarget.GlobalPosition);
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayAudioOnStartComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
