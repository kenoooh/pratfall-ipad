using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableDrillLauncherComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public PackedScene DrillScene;

	[Export(PropertyHint.None, "")]
	public Node3D DrillHead;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D DrillHeadCollider;

	[Export(PropertyHint.None, "")]
	public float InfiniteAmmoCooldown = 0.5f;

	private NetworkVarBool _isFired = new NetworkVarBool();

	private double _lastShootTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isFired);
		_isFired.OnValueChanged += delegate(bool b)
		{
			DrillHead.Visible = !b;
			DrillHeadCollider.Disabled = b;
		};
	}

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (!CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false) || !((double)Time.GetTicksMsec() - _lastShootTime < (double)(InfiniteAmmoCooldown * 1000f)))
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (!_isFired)
				{
					ShootAudio.Play(entity.GlobalPosition);
					if (Entity.NetworkComponent.HasAuthority())
					{
						_lastShootTime = Time.GetTicksMsec();
						Shoot();
					}
				}
				else
				{
					EmptyAudio.Play(entity.GlobalPosition);
				}
			}
		});
	}

	private void Shoot()
	{
		if (!CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false))
		{
			_isFired.Value = true;
		}
		Node3D holdTransform = Interactable.CurrentInteractableHolder.HoldTransform;
		Vector3 from = holdTransform.GlobalPosition;
		Vector3 dir = holdTransform.GlobalBasis.Z;
		Node3D node = Network.ComponentManager.SpawnNetworkPrefab(DrillScene).RootNode as Node3D;
		node.GlobalPosition = from;
		node.LookAtSafe(from - dir, Vector3.Up);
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
		return ComponentType.InteractableDrillLauncherComponent;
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
