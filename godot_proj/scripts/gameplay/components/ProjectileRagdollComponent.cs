using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ProjectileRagdollComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public bool EnabledOnReady;

	[Export(PropertyHint.None, "")]
	public float ForceMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ActivationStrategy;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ResetStrategy;

	[Export(PropertyHint.None, "")]
	public float LinearVelocityRestingThreshold = 0.1f;

	private Vector3 _lastLinearVelocity;

	private Vector3 _previousLastLinearVelocity;

	private float _lifetime;

	private bool _ignoreNextRestFrame;

	private bool _isEnabled;

	private NetworkVarBool _isRested = new NetworkVarBool();

	private IEntity __internalEntity;

	public bool IsEnabled => _isEnabled;

	public bool IsRested => _isRested.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isRested);
		_isEnabled = EnabledOnReady;
		ActivationStrategy = ActivationStrategy.Instantiate(Entity, InteractableComponent, delegate
		{
			_isEnabled = true;
			ResetRested();
		});
		ResetStrategy = ResetStrategy.Instantiate(Entity, InteractableComponent, delegate
		{
			_isEnabled = false;
		});
	}

	public void OnDestroy()
	{
		ActivationStrategy.CleanupIfNotNull();
		ResetStrategy.CleanupIfNotNull();
	}

	public void ResetRested()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isRested.Value = false;
			_ignoreNextRestFrame = true;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && _isEnabled)
		{
			_previousLastLinearVelocity = _lastLinearVelocity;
			_lastLinearVelocity = GetEntity<RigidBody3DEntity>().LinearVelocity;
			if (_lifetime < 1f)
			{
				_lifetime += (float)delta;
			}
			else if (!_ignoreNextRestFrame && !IsRested && !GetEntity<RigidBody3D>().Freeze && _lastLinearVelocity.LengthSquared() < LinearVelocityRestingThreshold * LinearVelocityRestingThreshold)
			{
				_isRested.Value = true;
			}
			_ignoreNextRestFrame = false;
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
		return ComponentType.ProjectileRagdollComponent;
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
