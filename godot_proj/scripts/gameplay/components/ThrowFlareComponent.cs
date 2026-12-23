using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ThrowFlareComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene FlareScene;

	[Export(PropertyHint.None, "")]
	public PackedScene HugeFlareScene;

	[Export(PropertyHint.None, "")]
	public int MaxFlares = 3;

	[Export(PropertyHint.None, "")]
	public float FlareRecoverySeconds = 3f;

	[Export(PropertyHint.None, "")]
	public float ThrowStrength = 10f;

	[Export(PropertyHint.None, "")]
	public float TorqueStrength = 0.1f;

	[Export(PropertyHint.None, "")]
	public AudioClip NoFlareSound;

	[Export(PropertyHint.None, "")]
	public AudioClip ThrowSound;

	[Export(PropertyHint.None, "")]
	public Material FlareMaterial;

	private int _currentFlares;

	private float _flareRecoveryTimer;

	private BaseMaterial3D _instantiatedFlareMaterial;

	private IEntity __internalEntity;

	public int CurrentFlares => _currentFlares;

	public float CurrentFlareRecoveryTime => _flareRecoveryTimer;

	public Material CurrentFlareMaterial => _instantiatedFlareMaterial;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_currentFlares = MaxFlares;
		_instantiatedFlareMaterial = FlareMaterial.IsValid() ? FlareMaterial.Duplicate() as BaseMaterial3D : null;
		Player player = GetEntity<Player>();
		player.OnPlayerColorChanged = (Action<Color>)Delegate.Combine(player.OnPlayerColorChanged, (Action<Color>)delegate(Color color)
		{
			UpdateFlareColor(color);
		});
		UpdateFlareColor(player.GetColor());
	}

	private void UpdateFlareColor(Color color)
	{
		if (!_instantiatedFlareMaterial.IsValid())
		{
			return;
		}
		_instantiatedFlareMaterial.AlbedoColor = color;
		_instantiatedFlareMaterial.Emission = color;
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (_currentFlares < MaxFlares)
		{
			_flareRecoveryTimer += (float)delta;
			if (_flareRecoveryTimer >= FlareRecoverySeconds)
			{
				_currentFlares++;
				_flareRecoveryTimer -= FlareRecoverySeconds;
			}
		}
		if (!InputManager.IsCursorVisible && InputHelper.IsThrowFlareActionPressed())
		{
			DoThrowFlare();
		}
	}

	public void DoThrowFlare()
	{
		if (!CustomGameManager.GetGameSettings(CustomGameSettings.DisableGlowsticks, defaultValue: false))
		{
			Entity.PlayerHandSlotComponent.SetCurrentSlot(Entity.PlayerHandSlotComponent.EmptySlot);
			ThrowFlare();
		}
	}

	private void ThrowFlare()
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!root.IsValid() || Entity.DeathComponent.IsDead())
		{
			return;
		}
		if (_currentFlares <= 0)
		{
			if (NoFlareSound.IsValid()) NoFlareSound.Play(root.GlobalPosition);
			return;
		}
		if (ThrowSound.IsValid())
		{
			ThrowSound.Play(root.GlobalPosition);
		}
		PackedScene scene = FlareScene;
		float power = 1f;
		if (Entity.PlayerBuffComponent_HugeFlares.IsEnabled)
		{
			scene = HugeFlareScene;
			power = 8f;
		}
		if (!scene.IsValid() || !Entity.InteractionComponent.IsValid() || !Entity.InteractionComponent.InteractableHolder.IsValid() || !Entity.InteractionComponent.InteractableHolder.HoldTransform.IsValid()) return;
		RigidBody3DEntity flare = Network.ComponentManager.SpawnNetworkPrefab(scene).RootNode as RigidBody3DEntity;
		if (!flare.IsValid()) return;
		flare.GlobalPosition = Entity.InteractionComponent.InteractableHolder.HoldTransform.GlobalPosition;
		flare.LinearVelocity = root.LinearVelocity;
		flare.AddCollisionExceptionWith(root);
		if (Entity.PlayerBuffComponent_HugeFlares.IsEnabled)
		{
			WaitJob.Create(delegate
			{
				if (flare.IsValid() && root.IsValid())
				{
					flare.RemoveCollisionExceptionWith(root);
				}
			}, 0.20000000298023224);
		}
		flare.InteractableFlareComponent.OwnerId.Value = GetEntity<Player>().GetPlayerId();
		float force = ThrowStrength;
		flare.ApplyCentralImpulseSafe(Entity.InteractionComponent.InteractableHolder.HoldTransform.GlobalBasis.Z * force);
		flare.ApplyTorqueImpulseSafe(Entity.InteractionComponent.InteractableHolder.HoldTransform.GlobalBasis.X * TorqueStrength * power);
		_currentFlares--;
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Threw_Flare, new GameEvent<IEntity>(Entity));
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
		return ComponentType.ThrowFlareComponent;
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
