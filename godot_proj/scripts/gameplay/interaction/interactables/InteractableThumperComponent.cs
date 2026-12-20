using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableThumperComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float Duration = 30f;

	[Export(PropertyHint.None, "")]
	public AnimationPlayer AnimationPlayer;

	private readonly StringName _animation = new StringName("thumping");

	private NetworkVarBool _isActive = new NetworkVarBool();

	private bool _hasTriggeredWorm;

	private float _duration;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isActive);
		_isActive.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				AnimationPlayer.Play(_animation);
			}
		};
	}

	public void OnDestroy()
	{
		NodeInstanceRegistry.Instance.UnregisterNode(this);
	}

	public void OnStart()
	{
		StickyComponent stickyComponent = Entity.StickyComponent;
		stickyComponent.OnStuck = (Action<StickyComponent, PhysicsContact>)Delegate.Combine(stickyComponent.OnStuck, (Action<StickyComponent, PhysicsContact>)delegate
		{
			if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				Entity.NetworkComponent.RequestAuthority(delegate
				{
					if (Entity.NetworkComponent.HasAuthority())
					{
						Entity.NetworkComponent.CanChangeOwner = false;
						_isActive.Value = true;
						NodeInstanceRegistry.Instance.RegisterNode(this);
					}
				});
			}
			Interactable.IsInteractable = false;
		});
	}

	public void WormReached()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			GetEntity<Node3D>().QueueFree();
		}
	}

	public override void _Process(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority() && _isActive.Value)
		{
			_duration += (float)delta;
			if (_duration >= Duration)
			{
				GetEntity<Node3D>().QueueFree();
			}
			else if (!_hasTriggeredWorm && !WorldEntity.Instance.WormSpawnComponent.IsQuakeRunning)
			{
				WorldEntity.Instance.WormSpawnComponent.TriggerWorm();
				_hasTriggeredWorm = true;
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
		return ComponentType.InteractableThumperComponent;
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
