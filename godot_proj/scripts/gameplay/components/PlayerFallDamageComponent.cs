using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerFallDamageComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float VelocityThreshold = 10f;

	[Export(PropertyHint.None, "")]
	public float AboveBounceThreshold = 2f;

	[Export(PropertyHint.None, "")]
	public float DamagePerVelocity = 15f;

	[Export(PropertyHint.None, "")]
	public float UnconsciousDamageThreshold = 40f;

	[Export(PropertyHint.None, "")]
	public AudioClip DamageSound;

	[Export(PropertyHint.None, "")]
	public float FoamExplosionDistance = 1.2f;

	public Func<IEntity, Vector3, float, float> OnBeforeDamage;

	private Vector3 _lastLinearVelocity;

	private Vector3 _previousLastLinearVelocity;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		ResetFallDamage();
	}

	public void CheckFoamExplosionAt(Vector3 position)
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (position.DistanceSquaredTo(root.GlobalPosition) < FoamExplosionDistance * FoamExplosionDistance)
		{
			ResetFallDamage();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || !WorldEntity.Instance.IsValid())
		{
			return;
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!root.Freeze)
		{
			Vector3 velocity = root.LinearVelocity;
			_previousLastLinearVelocity = _lastLinearVelocity;
			_lastLinearVelocity = velocity;
			ResolveFallDamage();
			float windVolume = 0f - velocity.Y;
			if (PlayerHudController.Instance.CanSpectateOtherPlayer())
			{
				windVolume = 0f;
			}
			windVolume = Mathf.Clamp(Mathf.Remap(windVolume, 4f, 10f, -50f, -10f), -50f, -10f);
			if (!float.IsNaN(windVolume))
			{
				WorldEntity.Instance.WindAudio.VolumeDb = windVolume;
			}
		}
	}

	public void ResetFallDamage()
	{
		GetEntity<RigidBody3D>().LinearVelocity = Vector3.Zero;
		_previousLastLinearVelocity = Vector3.Zero;
		_lastLinearVelocity = Vector3.Zero;
	}

	public void ClearFallDamage()
	{
		_previousLastLinearVelocity = Vector3.Zero;
		_lastLinearVelocity = Vector3.Zero;
	}

	public bool IsFalling(float multiplier = 1f)
	{
		return _previousLastLinearVelocity.Y <= (0f - VelocityThreshold) * multiplier;
	}

	private void ResolveFallDamage()
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!root.IsValid() || !ProceduralCaveComponent.Instance.IsValid())
		{
			return;
		}
		Vector3 linearVelocity = root.LinearVelocity;
		bool aboveDamageThreshold = false;
		bool aboveBounceThreshold = false;
		if (_previousLastLinearVelocity.Y <= 0f - VelocityThreshold && linearVelocity.Y > 0f - VelocityThreshold)
		{
			aboveDamageThreshold = true;
		}
		if (_previousLastLinearVelocity.Y <= 0f - AboveBounceThreshold && linearVelocity.Y > 0f - AboveBounceThreshold)
		{
			aboveBounceThreshold = true;
		}
		if (!aboveDamageThreshold && !aboveBounceThreshold)
		{
			return;
		}
		float velocity = 0f - _previousLastLinearVelocity.Y;
		float damage = 0f;
		if (aboveDamageThreshold)
		{
			damage = (velocity - VelocityThreshold) * DamagePerVelocity;
			CustomGameSettingsOffLowDefaultHigh gameSettings = CustomGameManager.GetGameSettings(CustomGameSettings.FallDamage, CustomGameSettingsOffLowDefaultHigh.Default);
			if (gameSettings == CustomGameSettingsOffLowDefaultHigh.Off)
			{
				damage = 0f;
			}
			if (gameSettings == CustomGameSettingsOffLowDefaultHigh.Low)
			{
				damage *= CustomGameManager.FallDamageLowMultiplier;
			}
			if (gameSettings == CustomGameSettingsOffLowDefaultHigh.High)
			{
				damage *= CustomGameManager.FallDamageHighMultiplier;
			}
		}
		MaterialConfig material = null;
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			bool num = ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(root.GlobalPosition + Vector3.Up * 0.05f, Vector3.Down * 0.1f, out var materialId);
			if (num)
			{
				material = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
			}
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Fall_Damage, new GameEvent<IEntity, float, MaterialConfig>(Entity, damage, material));
			if (num)
			{
				if ((material.Bounce > 0f) & aboveBounceThreshold)
				{
					Vector3 impulse = -_previousLastLinearVelocity.Reflect(Vector3.Up) * material.Bounce * root.Mass;
					root.ApplyCentralImpulseSafe(impulse);
				}
				if (material.Damage > 0)
				{
					Entity.PlayerContactDamageComponent.ApplyDamageFrom(material);
				}
				if (aboveDamageThreshold && !material.FallDamage)
				{
					VibrateHardLanding(velocity);
					material.LandingSound.Play(root.GlobalPosition);
					_previousLastLinearVelocity = Vector3.Zero;
					_lastLinearVelocity = Vector3.Zero;
					return;
				}
			}
		}
		if (OnBeforeDamage != null)
		{
			damage = OnBeforeDamage(Entity, _previousLastLinearVelocity, damage);
		}
		if (aboveDamageThreshold && (ushort)damage > 0)
		{
			Entity.HitPointsComponent.TakeDamage((ushort)damage);
			if (damage >= UnconsciousDamageThreshold && CustomGameManager.GetGameSettings(CustomGameSettings.FallRagdoll, defaultValue: true) && !Entity.PlayerBuffComponent_KnockbackResistance.IsEnabled)
			{
				Entity.PlayerUnconsciousComponent.SetUnconsciousFor(3f);
			}
			DamageSound.Play(root.GlobalPosition);
			_previousLastLinearVelocity = Vector3.Zero;
			_lastLinearVelocity = Vector3.Zero;
			PlayerHudController.Instance.ShowDamageVignette();
		}
		else if (aboveDamageThreshold)
		{
			VibrateHardLanding(velocity);
		}
	}

	private void VibrateHardLanding(float velocity)
	{
		float strength = Mathf.Clamp(Mathf.Remap(velocity, VelocityThreshold, VelocityThreshold * 2f, 0.3f, 0.6f), 0.3f, 0.6f);
		VibrationHelper.Vibrate(strength * 0.3f, strength, 0.12f);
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
		return ComponentType.PlayerFallDamageComponent;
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
