using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerPickaxeComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public int Range = 2;

	[Export(PropertyHint.None, "")]
	public GameplayTagFilter GameplayTag;

	[Export(PropertyHint.None, "")]
	public ushort DamagePerHit = 20;

	[Export(PropertyHint.None, "")]
	public PackedScene DecalScene;

	[Export(PropertyHint.None, "")]
	public float DecalDuration = 5f;

	[Export(PropertyHint.None, "")]
	public float HitToDecalDistance = 0.5f;

	[Export(PropertyHint.None, "")]
	public float DiggableRadius = 1f;

	[Export(PropertyHint.None, "")]
	public int NumParticlesOnDecal = 5;

	[Export(PropertyHint.None, "")]
	public int NumParticlesOnDig = 20;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem ParticleSystem;

	[Export(PropertyHint.None, "")]
	public PackedScene HitParticleScene;

	[Export(PropertyHint.None, "")]
	public float HoldDuration = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	[Export(PropertyHint.None, "")]
	public AudioClip SwingSound;

	public bool ForcePickaxeUse;

	public Action OnPickaxeUsed;

	private List<(Vector3, Node3D)> _decalPositions = new List<(Vector3, Node3D)>();

	private ulong _lastPriamryActionTicks;

	private float _holdDuration;

	private bool _wasRightClicking;

	private JobHandle _swingJob;

	private NetworkVarBool _isSwingingPickaxe = new NetworkVarBool();

	private int _schedulePrimaryAction;

	private static readonly StringName HitBoxObjectLayer = new StringName("hitbox_object");

	private IEntity __internalEntity;

	public bool IsSwingingPickaxe => _isSwingingPickaxe.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isSwingingPickaxe);
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(NetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		ForcePickaxeUse = false;
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(NetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void NetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 125)
		{
			_schedulePrimaryAction++;
		}
	}

	private bool IsCloseToDecal(Vector3 pos, int neededAmount)
	{
		int decalsNear = 0;
		foreach (var decalPosition2 in _decalPositions)
		{
			if (decalPosition2.Item1.DistanceSquaredTo(pos) < HitToDecalDistance * HitToDecalDistance)
			{
				decalsNear++;
			}
		}
		return decalsNear >= neededAmount - 1;
	}

	private void ClearDecalsCloseTo(Vector3 pos)
	{
		foreach (var decalPosition in _decalPositions)
		{
			if (decalPosition.Item1.DistanceSquaredTo(pos) < HitToDecalDistance * HitToDecalDistance && decalPosition.Item2.IsValid())
			{
				decalPosition.Item2.QueueFree();
			}
		}
	}

	private void SpawnParticles(int num, Vector3 pos, byte materialId)
	{
		MaterialConfig material = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
		ParticleSystem.NumParticles = num;
		DynamicParticleManager.Instance.SpawnParticleSystem(ParticleSystem, pos, material.ParticleColor);
	}

	private void SpawnHitParticles(Vector3 pos, Vector3 normal)
	{
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			Node3D particles = (Node3D)HitParticleScene.Instantiate(PackedScene.GenEditState.Disabled);
			worldRoot.AddChild(particles, forceReadableName: false, InternalMode.Disabled);
			particles.GlobalPosition = pos;
			particles.LookAtSafe(pos + normal.Cross(Vector3.Up), normal);
		}
	}

	private void SpawnDecal(Vector3 pos, Vector3 normal, bool spawnParticles, byte materialId)
	{
		GodotHelper.GetRenderer();
		_ = 2;
		if (!LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			return;
		}
		Node3D decal = DecalScene.Instantiate(PackedScene.GenEditState.Disabled) as Node3D;
		worldRoot.AddChild(decal, forceReadableName: false, InternalMode.Disabled);
		decal.GlobalPosition = pos;
		decal.LookAtSafe(pos + normal, Vector3.Up);
		_decalPositions.Add((pos, decal));
		if (spawnParticles)
		{
			SpawnParticles(NumParticlesOnDecal, pos, materialId);
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				for (int i = 0; i < _decalPositions.Count; i++)
				{
					if (_decalPositions[i].Item1 == pos)
					{
						_decalPositions.RemoveAt(i--);
					}
				}
			}
			if (decal.IsValid())
			{
				decal.QueueFree();
			}
		}, DecalDuration);
	}

	private Node3D RaycastForTarget(out Vector3 hitPoint, out Vector3 hitNormal, out Rid rid)
	{
		Player player = GetEntity<Player>();
		PhysicsDirectSpaceState3D directSpaceState = GetEntity<Node3D>().GetWorld3D().DirectSpaceState;
		PhysicsRayQueryParameters3D rayQuery = new PhysicsRayQueryParameters3D
		{
			From = player.CameraForward.GlobalPosition,
			To = player.CameraForward.GlobalPosition + player.CameraForward.GlobalBasis.Z * Range,
			CollisionMask = 8197u
		};
		Dictionary result = directSpaceState.IntersectRay(rayQuery);
		if (result.Count > 0)
		{
			hitPoint = (Vector3)result[Constants.PositionKey];
			hitNormal = (Vector3)result[Constants.NormalKey];
			rid = (Rid)result[Constants.RidKey];
			return result[Constants.ColliderKey].Obj as Node3D;
		}
		hitPoint = Vector3.Zero;
		hitNormal = Vector3.Zero;
		rid = default(Rid);
		return null;
	}

	private void TriggerPrimaryAction()
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		OnPickaxeUsed?.Invoke();
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(125, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdPickaxeAction");
		}
		Entity.PlayerAnimationComponent.SetSwingingPickaxe(isSwinging: true);
		Job.Cancel(ref _swingJob);
		bool isHighSpeed = CustomGameManager.GetGameSettings(CustomGameSettings.HighSpeedPickaxe, defaultValue: false);
		if (Entity.PlayerBuffComponent_Pickaxe_HighSpeed.IsEnabled)
		{
			isHighSpeed = true;
		}
		float resetSwingDelay = 0.33f;
		resetSwingDelay *= (isHighSpeed ? CustomGameManager.HighSpeedPickaxeCooldownMultiplier : 1f);
		_swingJob = WaitJob.Create(delegate
		{
			if (Entity.IsEntityValid() && Entity.PlayerAnimationComponent.IsValid())
			{
				Entity.PlayerAnimationComponent.SetSwingingPickaxe(isSwinging: false);
			}
		}, resetSwingDelay);
		Node3D root = GetEntity<Node3D>();
		SwingSound.Play(root.GlobalPosition);
		if (Entity.PlayerBuffComponent_Pickaxe_HighSpeed.IsEnabled)
		{
			Entity.PlayerBuffComponent_Pickaxe_HighSpeed.HighSpeedSound.Play(root.GlobalPosition);
		}
		Node3D hitObject = RaycastForTarget(out var point, out var normal, out var rid);
		if (hitObject.IsValid() && hitObject.IsInGroup(HitBoxObjectLayer))
		{
			hitObject = hitObject.GetParentNode3D();
		}
		bool wasPumpkin = false;
		if (!hitObject.IsValid())
		{
			return;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			VibrationHelper.Vibrate(0.5f, 0.2f, 0.07f);
		}
		bool alreadyPlayedSound = false;
		bool skipDecal = false;
		bool overrideCannotBreak = false;
		if (hitObject == InstancedObjectManager.Instance)
		{
			alreadyPlayedSound = true;
			InstancedObjectManager.Instance.DigOut(rid.Id);
		}
		bool foundMaterial = ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(point + normal * 0.05f, -normal * 0.05f, out var materialId);
		if (hitObject is IEntity entity)
		{
			if (entity.PickaxeHittableComponent.IsValid())
			{
				entity.PickaxeHittableComponent.HitSound.Play(point);
				overrideCannotBreak = !entity.PickaxeHittableComponent.CanBreak;
				alreadyPlayedSound = true;
				entity.PickaxeHittableComponent.TriggerHit(point, Entity);
				skipDecal = entity.PickaxeHittableComponent.SkipDecalOnHit;
				if (entity.PickaxeHittableComponent.UseOverrideMaterial)
				{
					materialId = entity.PickaxeHittableComponent.OverrideMaterial.MaterialId;
				}
				if (entity.PickaxeHittableComponent.ApplyForceOnHit && entity.NetworkComponent.HasAuthority())
				{
					Vector3 forceDirection = GetEntity<Player>().CameraForward.GlobalBasis.Z - normal;
					entity.PickaxeHittableComponent.ApplyForce(point, forceDirection);
				}
			}
			if (HalloweenManager.Instance.IsValid() && HalloweenManager.Instance.IsEventInProgress && Entity.NetworkComponent.HasAuthority() && entity.HalloweenPumpkinHitComponent.IsValid())
			{
				HalloweenManager.Instance.RegisterPumpkinHit(entity.HalloweenPumpkinHitComponent.Id);
				wasPumpkin = true;
			}
		}
		if (HalloweenManager.Instance.IsValid() && HalloweenManager.Instance.IsEventInProgress && !wasPumpkin && Entity.NetworkComponent.HasAuthority())
		{
			HalloweenManager.Instance.ClearPumpkinHits();
		}
		MaterialConfig material = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
		if (!alreadyPlayedSound)
		{
			material.HitClip.Play(point);
		}
		if (Entity.PlayerBuffComponent_Pickaxe_OneHit.IsEnabled)
		{
			Entity.PlayerBuffComponent_Pickaxe_OneHit.OneHitSound.Play(point);
		}
		bool hitBreaks = material.HitsNeededToBreak <= 1;
		bool canBreak = material.DestructibleByPickaxe;
		if (Entity.PlayerBuffComponent_Pickaxe_OneHit.IsEnabled)
		{
			hitBreaks = true;
			canBreak = true;
		}
		if ((Helper.GetParentOfType<ProceduralCaveComponent>(hitObject) == null || ProceduralCaveComponent.Instance == null) | overrideCannotBreak)
		{
			canBreak = false;
		}
		if (!hitBreaks && IsCloseToDecal(point, material.HitsNeededToBreak))
		{
			hitBreaks = true;
		}
		if (hitObject is IEntity hitEntity && GameplayTag.IsMatch(hitEntity.GameplayTagComponent) && !overrideCannotBreak)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				hitEntity.HitPointsComponent.RequestDamage(DamagePerHit, Entity.NetworkComponent);
			}
			if (!skipDecal)
			{
				SpawnDecal(point, -normal, spawnParticles: true, materialId);
			}
		}
		else if (hitBreaks & canBreak)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				float diggingRadius = DiggableRadius;
				diggingRadius *= CustomGameManager.GetGameSettings(CustomGameSettings.DiggingStrength, 1f);
				ExplosionManager.Instance.DoShovel(point, normal, materialId, diggingRadius, spawnChunk: true);
				if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
				{
					ClearDecalsCloseTo(point);
				}
			}
		}
		else if (!skipDecal)
		{
			if (foundMaterial & canBreak)
			{
				SpawnDecal(point, -normal, canBreak, materialId);
			}
			else
			{
				SpawnHitParticles(point, normal);
			}
		}
	}

	private float GetHoldDuration()
	{
		float holdDuration = HoldDuration;
		bool isHighSpeed = CustomGameManager.GetGameSettings(CustomGameSettings.HighSpeedPickaxe, defaultValue: false);
		if (Entity.PlayerBuffComponent_Pickaxe_HighSpeed.IsEnabled)
		{
			isHighSpeed = true;
		}
		return holdDuration * (isHighSpeed ? CustomGameManager.HighSpeedPickaxeCooldownMultiplier : 1f);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_schedulePrimaryAction > 0)
		{
			_schedulePrimaryAction--;
			TriggerPrimaryAction();
		}
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || InputManager.IsCursorVisible || Entity.PlayerUnconsciousComponent.IsUnconscious || Entity.PlayerCatchComponent.IsCatching || CustomGameManager.GetGameSettings(CustomGameSettings.DisablePickaxe, defaultValue: false))
		{
			return;
		}
		if (InputHelper.IsUsePickaxeActionPressed() || ForcePickaxeUse)
		{
			Entity.PlayerHandSlotComponent.SetCurrentSlot(Entity.PlayerHandSlotComponent.PickaxeSlot);
			bool firstClick = !_wasRightClicking;
			_wasRightClicking = true;
			_isSwingingPickaxe.Value = true;
			float holdDuration = GetHoldDuration();
			if (_holdDuration < holdDuration)
			{
				if (firstClick)
				{
					_schedulePrimaryAction++;
				}
				_holdDuration += (float)delta;
				PlayerHudController.Instance.PrimaryActionProgressBar.Value = _holdDuration / holdDuration;
				if (_holdDuration >= holdDuration)
				{
					_schedulePrimaryAction++;
					_holdDuration -= holdDuration;
				}
			}
		}
		else if (_holdDuration > 0f)
		{
			float holdDuration2 = GetHoldDuration();
			_holdDuration += (float)delta;
			if (_holdDuration >= holdDuration2)
			{
				_wasRightClicking = false;
				_isSwingingPickaxe.Value = false;
				_holdDuration = 0f;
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
		return ComponentType.PlayerPickaxeComponent;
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
