using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class CameraShakeComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D CameraNode;

	[Export(PropertyHint.None, "")]
	public float ShakeStrength = 10f;

	[Export(PropertyHint.None, "")]
	public float ShakeIntensityDecayByDistance = 0.01f;

	private Vector3 _shakeOriginPosition = Vector3.Zero;

	private float _shakeIntensity;

	private Vector3 _cameraOriginalPosition;

	private IEntity __internalEntity;

	public bool IsShaking => _shakeIntensity > 0.01f;

	public float ShakeIntensity => _shakeIntensity;

	public Vector3 ShakeOriginPosition => _shakeOriginPosition;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (CameraNode.IsValid())
		{
			_cameraOriginalPosition = CameraNode.Position;
		}
	}

	public Vector3 GetCurrentCameraPosition()
	{
		if (Entity.PlayerSpectateOnDeathComponent.SpectatorCamera.IsValid())
		{
			return Entity.PlayerSpectateOnDeathComponent.SpectatorCamera.GlobalPosition;
		}
		return CameraNode.GlobalPosition;
	}

	public override void _Process(double delta)
	{
		if (CameraNode.IsValid())
		{
			if (_shakeIntensity > 0.01f)
			{
				CameraNode.Position = GetCameraShakePosition(_cameraOriginalPosition);
				return;
			}
			CameraNode.Position = _cameraOriginalPosition;
			_shakeIntensity = 0f;
		}
	}

	public Vector3 GetCameraShakePosition(Vector3 originalCamPos)
	{
		float distanceToOrigin = CameraNode.GlobalPosition.DistanceTo(_shakeOriginPosition);
		float strength = _shakeIntensity * ShakeStrength - distanceToOrigin * ShakeIntensityDecayByDistance;
		strength = Mathf.Max(strength, 0f);
		strength *= SettingsManager.Current.General.ScreenshakeIntensity;
		Vector3 offset = (_shakeOriginPosition - CameraNode.GlobalPosition).Normalized() * strength * (float)GD.RandRange(-1.0, 1.0);
		return originalCamPos + offset;
	}

	public void Shake(Vector3 position, float intensity)
	{
		_shakeOriginPosition = position;
		_shakeIntensity = intensity;
	}

	public void StopShake()
	{
		_shakeIntensity = 0f;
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
		return ComponentType.CameraShakeComponent;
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
