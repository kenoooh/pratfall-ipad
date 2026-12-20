using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class WaterBubbleComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public Area3D Area;

	[Export(PropertyHint.None, "")]
	public AudioClip PlayerEnteredSound;

	[Export(PropertyHint.None, "")]
	public AudioClip PlayerExitedSound;

	[Export(PropertyHint.None, "")]
	public AudioClip SomethingEnteredSound;

	[Export(PropertyHint.None, "")]
	public AudioClip SomethingExitedSound;

	private bool _localPlayerInBubble;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		RegisterComponent();
		Area.BodyEntered += AreaOnBodyEntered;
		Area.BodyExited += AreaOnBodyExited;
	}

	public override void _ExitTree()
	{
		Area.BodyEntered -= AreaOnBodyEntered;
		Area.BodyExited -= AreaOnBodyExited;
		if (_localPlayerInBubble)
		{
			WaterAudioManager.Instance.UnregisterWaterArea(GetEntity<Node3D>());
			_localPlayerInBubble = false;
		}
	}

	private void AreaOnBodyEntered(Node3D body)
	{
		if (!(body is RigidBody3D))
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		if (body is Player player)
		{
			PlayerExitedSound.Play(root.GlobalPosition);
			if (player == Player.LocalPlayer)
			{
				WaterAudioManager.Instance.RegisterWaterArea(GetEntity<Node3D>());
				_localPlayerInBubble = true;
			}
		}
		else
		{
			SomethingExitedSound.Play(root.GlobalPosition);
		}
	}

	private void AreaOnBodyExited(Node3D body)
	{
		if (!(body is RigidBody3D))
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		if (body is Player player)
		{
			PlayerEnteredSound.Play(root.GlobalPosition);
			if (player == Player.LocalPlayer)
			{
				WaterAudioManager.Instance.UnregisterWaterArea(GetEntity<Node3D>());
				_localPlayerInBubble = false;
			}
		}
		else
		{
			SomethingEnteredSound.Play(root.GlobalPosition);
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.WaterBubbleComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
