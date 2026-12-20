using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableGravityModifierComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float Duration = 5f;

	[Export(PropertyHint.None, "")]
	public float Gravity = -0.3f;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesToScale;

	[Export(PropertyHint.None, "")]
	public Vector3 Scale;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D SoundPlayer;

	private NetworkVarFloat _currentDuration = new NetworkVarFloat();

	private NetworkVarBool _isActive = new NetworkVarBool();

	private Player _lastAffectedPlayer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentDuration);
		Entity.NetworkComponent.RegisterVar(_isActive);
		_currentDuration.OnValueChanged += delegate(float f)
		{
			if (this.IsValid())
			{
				Node3D[] nodesToScale = NodesToScale;
				foreach (Node3D node3D in nodesToScale)
				{
					if (node3D.IsValid())
					{
						Vector3 scale = Scale * Mathf.Lerp(1f, 0f, Mathf.Clamp(f / Duration, 0f, 1f));
						scale.X = Mathf.Max(scale.X, 0.01f);
						scale.Y = Mathf.Max(scale.X, 0.01f);
						scale.Z = Mathf.Max(scale.X, 0.01f);
						node3D.Scale = scale;
					}
				}
			}
		};
		_isActive.OnValueChanged += delegate(bool b)
		{
			if (this.IsValid())
			{
				if (SoundPlayer.IsValid())
				{
					if (b)
					{
						if (!SoundPlayer.IsPlaying())
						{
							SoundPlayer.Play();
						}
					}
					else if (SoundPlayer.IsPlaying())
					{
						SoundPlayer.Stop();
					}
				}
				if (Entity.NetworkComponent.HasAuthority() && Interactable.IsValid() && Interactable.CurrentInteractableHolder.IsValid())
				{
					Player entity = Interactable.CurrentInteractableHolder.GetEntity<Player>();
					if (entity.IsValid() && entity.NetworkComponent.HasAuthority())
					{
						if (b)
						{
							entity.GravityScale = Gravity;
							_lastAffectedPlayer = entity;
						}
						else
						{
							entity.GravityScale = 1f;
							_lastAffectedPlayer = null;
						}
					}
				}
			}
		};
		InteractableComponent interactable = Interactable;
		interactable.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable.OnPickedUp, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = true;
			}
		});
		InteractableComponent interactable2 = Interactable;
		interactable2.OnEnabled = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable2.OnEnabled, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = true;
			}
		});
		InteractableComponent interactable3 = Interactable;
		interactable3.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable3.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate
		{
			if (this.IsValid())
			{
				if (Entity.NetworkComponent.HasAuthority())
				{
					_isActive.Value = false;
				}
				ClearGravity();
			}
		});
		InteractableComponent interactable4 = Interactable;
		interactable4.OnDisabled = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable4.OnDisabled, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = false;
			}
		});
	}

	public override void _Process(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && _isActive.Value)
		{
			_currentDuration.Value += (float)delta;
			if (_currentDuration.Value >= Duration)
			{
				_isActive.Value = false;
				GetEntity<RigidBody3D>().QueueFree();
			}
		}
	}

	private void ClearGravity()
	{
		if (_lastAffectedPlayer.IsValid())
		{
			if (_lastAffectedPlayer.NetworkComponent.HasAuthority())
			{
				_lastAffectedPlayer.GravityScale = 1f;
			}
			_lastAffectedPlayer = null;
		}
	}

	public void OnDestroy()
	{
		ClearGravity();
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
		return ComponentType.InteractableGravityModifierComponent;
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
