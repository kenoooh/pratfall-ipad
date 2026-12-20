using System;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerCameraComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public float HubCameraFar = 400f;

	private IEntity __internalEntity;

	public float DefaultFar { get; private set; }

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		OnSettingsChanged();
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
	}

	public override void _Ready()
	{
		base._Ready();
		if (Camera.IsValid())
		{
			DefaultFar = Camera.Far;
		}
		UpdateCameraFar();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
	}

	private void OnSettingsChanged()
	{
		if (Camera.IsValid())
		{
			Camera.Fov = SettingsManager.Current.General.CameraFov;
		}
	}

	public void UpdateCameraFar()
	{
		if (Camera.IsValid() && WorldEntity.Instance.IsValid())
		{
			Camera.Far = (WorldEntity.Instance.IsHub ? HubCameraFar : DefaultFar);
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerCameraComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
