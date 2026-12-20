using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class CameraShakeReceiverComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D CameraNode;

	private Vector3 _cameraOriginalPosition;

	private bool _isShaking;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || !CameraNode.IsValid())
		{
			return;
		}
		CameraShakeComponent cameraShake = Player.LocalPlayer.CameraShakeComponent;
		if (_isShaking != cameraShake.IsShaking)
		{
			_isShaking = cameraShake.IsShaking;
			if (_isShaking)
			{
				_cameraOriginalPosition = CameraNode.Position;
			}
			else
			{
				CameraNode.Position = _cameraOriginalPosition;
			}
		}
		if (_isShaking)
		{
			CameraNode.Position = cameraShake.GetCameraShakePosition(_cameraOriginalPosition);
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
		return ComponentType.CameraShakeReceiverComponent;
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
