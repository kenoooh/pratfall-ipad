using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class LightBlinkComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public OmniLight3D Light;

	[Export(PropertyHint.None, "")]
	public float BlinkInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public Curve BlinkCurve;

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public float IntervalDecreasePerSecond;

	[Export(PropertyHint.None, "")]
	public float MaxBeepSpeed = 10f;

	[Export(PropertyHint.None, "")]
	public AudioClip BeepSound;

	private float _currentTime;

	private float _startingEnergy;

	private int _beepCounter;

	private float _currentSpeed = 1f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_startingEnergy = Light.LightEnergy;
		if (Entity.ExplosionComponent.IsValid())
		{
			ExplosionComponent explosionComponent = Entity.ExplosionComponent;
			explosionComponent.OnStartDetonation = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnStartDetonation, new Action<ExplosionComponent>(EnableBlinking));
			ExplosionComponent explosionComponent2 = Entity.ExplosionComponent;
			explosionComponent2.OnStopDetonation = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent2.OnStopDetonation, new Action<ExplosionComponent>(DisableBlinking));
			ExplosionComponent explosionComponent3 = Entity.ExplosionComponent;
			explosionComponent3.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent3.OnExplosion, new Action<ExplosionComponent>(DisableBlinking));
		}
	}

	public void OnDestroy()
	{
		if (Entity.ExplosionComponent.IsValid())
		{
			ExplosionComponent explosionComponent = Entity.ExplosionComponent;
			explosionComponent.OnStartDetonation = (Action<ExplosionComponent>)Delegate.Remove(explosionComponent.OnStartDetonation, new Action<ExplosionComponent>(EnableBlinking));
			ExplosionComponent explosionComponent2 = Entity.ExplosionComponent;
			explosionComponent2.OnStopDetonation = (Action<ExplosionComponent>)Delegate.Remove(explosionComponent2.OnStopDetonation, new Action<ExplosionComponent>(DisableBlinking));
			ExplosionComponent explosionComponent3 = Entity.ExplosionComponent;
			explosionComponent3.OnExplosion = (Action<ExplosionComponent>)Delegate.Remove(explosionComponent3.OnExplosion, new Action<ExplosionComponent>(DisableBlinking));
		}
	}

	public override void _Process(double delta)
	{
		Light.Visible = Enabled;
		if (Enabled)
		{
			_currentSpeed += (float)delta * IntervalDecreasePerSecond;
			_currentSpeed = Mathf.Clamp(_currentSpeed, 0f, MaxBeepSpeed);
			_currentTime += (float)delta * _currentSpeed;
			if (_currentTime > BlinkInterval)
			{
				_currentTime -= BlinkInterval;
				_beepCounter++;
				Node3D root = GetEntity<Node3D>();
				BeepSound.Play(root.GlobalPosition);
			}
			Light.LightEnergy = Mathf.Lerp(0f, _startingEnergy, BlinkCurve.Sample(_currentTime % BlinkInterval / BlinkInterval));
		}
		else
		{
			SetProcess(enable: false);
		}
	}

	public void StartBlinking()
	{
		Enabled = true;
		SetProcess(enable: true);
	}

	public void StopBlinking()
	{
		Enabled = false;
		Light.Visible = false;
		SetProcess(enable: false);
	}

	private void EnableBlinking(ExplosionComponent obj)
	{
		_currentSpeed = 1f;
		Enabled = true;
		SetProcess(enable: true);
	}

	private void DisableBlinking(ExplosionComponent obj)
	{
		Enabled = false;
		Light.Visible = false;
		SetProcess(enable: false);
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
		return ComponentType.LightBlinkComponent;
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
