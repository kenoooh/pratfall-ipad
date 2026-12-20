using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GamemodeSignComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Label3D ModeText;

	[Export(PropertyHint.None, "")]
	public Sprite3D ModeIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D StandardIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D CustomIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D ChallengeIcon;

	[Export(PropertyHint.None, "")]
	public Node3D[] Nodes;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D[] Colliders;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Combine(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
		if (GameModeManager.Instance.IsValid())
		{
			OnGameModeChanged((byte)GameModeManager.Instance.GetCurrentModeIndex());
		}
	}

	public void OnDestroy()
	{
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Remove(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
	}

	private void OnGameModeChanged(byte index)
	{
		GameModeBaseConfig mode = GameModeManager.Instance.GetMode(index);
		if (mode.IsValid())
		{
			ModeText.Text = mode.GetLocalizedName();
			if (mode.ModeType == GameModeType.Speedrun)
			{
				ModeIcon.Texture = ChallengeIcon;
			}
			else if (mode.ModeType == GameModeType.Custom)
			{
				ModeIcon.Texture = CustomIcon;
			}
			else
			{
				ModeIcon.Texture = StandardIcon;
			}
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
		return ComponentType.GamemodeSignComponent;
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
