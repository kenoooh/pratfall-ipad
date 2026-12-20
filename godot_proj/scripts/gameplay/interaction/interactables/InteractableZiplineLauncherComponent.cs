using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableZiplineLauncherComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Ammo = 1;

	[Export(PropertyHint.None, "")]
	public Label3D AmmoLabel;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip NoTargetAudio;

	[Export(PropertyHint.None, "")]
	public PackedScene ZiplineScene;

	[Export(PropertyHint.None, "")]
	public Node3D LineOrigin;

	[Export(PropertyHint.None, "")]
	public Node3D AmmoVisuals;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D AmmoCollider;

	[Export(PropertyHint.None, "")]
	public float InfiniteAmmoCooldown = 0.5f;

	private NetworkVarInt _currentAmmo = new NetworkVarInt();

	private double _lastShootTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentAmmo);
		_currentAmmo.OnValueChanged += delegate(int newValue)
		{
			AmmoLabel.Text = $"{newValue}";
			AmmoVisuals.Visible = newValue > 0;
			AmmoCollider.Disabled = newValue <= 0;
		};
	}

	public void OnStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentAmmo.Value = Ammo;
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			bool infiniteAmmo = CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false);
			if (!infiniteAmmo || !((double)Time.GetTicksMsec() - _lastShootTime < (double)(InfiniteAmmoCooldown * 1000f)))
			{
				RigidBody3D root = GetEntity<RigidBody3D>();
				if (_currentAmmo.Value > 0)
				{
					MainThreadDispatcher.Instance.EnqueuePhysics(delegate
					{
						if (this.IsValid())
						{
							if (RaycastTarget(out var _))
							{
								ShootAudio.Play(root.GlobalPosition);
								if (Entity.NetworkComponent.HasAuthority() && Shoot())
								{
									_lastShootTime = Time.GetTicksMsec();
									if (!infiniteAmmo)
									{
										_currentAmmo.Value--;
									}
								}
							}
							else if (Entity.NetworkComponent.HasAuthority())
							{
								NoTargetAudio.Play(root.GlobalPosition);
							}
						}
					});
				}
				else
				{
					EmptyAudio.Play(root.GlobalPosition);
				}
			}
		});
	}

	private bool RaycastTarget(out Vector3 pos)
	{
		pos = Vector3.Zero;
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!root.IsValid() || !Interactable.IsValid() || !Interactable.CurrentInteractableHolder.IsValid())
		{
			return false;
		}
		Interactable.CurrentInteractableHolder.GetEntity<RigidBody3DEntity>();
		Node3D holdTransform = Interactable.CurrentInteractableHolder.HoldTransform;
		Vector3 from = holdTransform.GlobalPosition;
		Vector3 dir = holdTransform.GlobalBasis.Z;
		Vector3 to = from + dir * 100f;
		if (PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, from, to, out var hitPoint, out var _, out var _))
		{
			pos = hitPoint;
			return true;
		}
		return false;
	}

	private bool Shoot()
	{
		if (RaycastTarget(out var hitPoint))
		{
			IEntity obj = Network.ComponentManager.SpawnNetworkPrefab(ZiplineScene).RootNode as IEntity;
			obj.ZiplineComponent.StartPosition.Value = LineOrigin.GlobalPosition;
			obj.ZiplineComponent.EndPosition.Value = hitPoint;
			return true;
		}
		return false;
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
		return ComponentType.InteractableZiplineLauncherComponent;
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
