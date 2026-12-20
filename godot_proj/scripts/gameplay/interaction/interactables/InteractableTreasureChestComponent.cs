using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableTreasureChestComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent OpenChestInteractable;

	[Export(PropertyHint.None, "")]
	public RandomWeightedDropPool DropPool;

	[Export(PropertyHint.None, "")]
	public float SpawnPushForce = 2f;

	[Export(PropertyHint.None, "")]
	public float SpawnPushSpread = 0.6f;

	[Export(PropertyHint.None, "")]
	public float SpawnSpinForce = 2f;

	[Export(PropertyHint.None, "")]
	public bool RandomSeed;

	[Export(PropertyHint.None, "")]
	public bool RegisterAsHubItem;

	[Export(PropertyHint.None, "")]
	public bool SpawnOnHost;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D OpenParticles;

	[Export(PropertyHint.None, "")]
	public float OpenParticlesDuration = 3f;

	[Export(PropertyHint.None, "")]
	public CustomGameSettings DisableSettings;

	public NetworkVarInt SeedOffset = new NetworkVarInt();

	public NetworkVarBool MakeInteractableImmediately = new NetworkVarBool();

	private ulong _seed;

	private readonly NetworkVarULong _syncedSeed = new NetworkVarULong(0uL);

	public ulong SpawnTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		SpawnTime = Time.GetTicksMsec();
		Entity.NetworkComponent.RegisterVar(MakeInteractableImmediately);
		Entity.NetworkComponent.RegisterVar(SeedOffset);
		Entity.NetworkComponent.RegisterVar(_syncedSeed);
		_syncedSeed.OnRemoteValueChanged += delegate(ulong seed)
		{
			_seed = seed;
		};
		MakeInteractableImmediately.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				if (Entity.ChunkEntityComponent.IsValid())
				{
					Entity.ChunkEntityComponent.SkipChunkCheck = true;
				}
				if (Entity.InteractableComponent.IsValid())
				{
					Entity.InteractableComponent.IsInteractable = true;
				}
			}
		};
	}

	private DropType GetCurrentDropType(IEntity toEntity)
	{
		if (toEntity.PlayerDropAdvantageComponent.IsValid())
		{
			return toEntity.PlayerDropAdvantageComponent.DropType;
		}
		return DropType.Normal;
	}

	public void OnStart()
	{
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			Node3D root = GetEntity<Node3D>();
			_seed = ProceduralCaveComponent.Instance.GetPositionSeed(root.GlobalPosition.RoundToVector3I()) + (ulong)SeedOffset.Value;
		}
		if (RandomSeed)
		{
			_seed = (ulong)GD.RandRange(100000, 1000000);
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			_syncedSeed.Value = _seed;
		}
		else if (_syncedSeed.Value != 0L)
		{
			_seed = _syncedSeed.Value;
		}
		InteractableComponent openChestInteractable = OpenChestInteractable;
		openChestInteractable.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(openChestInteractable.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Open_Package, new GameEvent<IEntity>(component.Entity));
			OpenChestInteractable.IsInteractable = false;
			if (LevelManager.GetActiveWorldRoot(out var worldRoot) && OpenParticles.IsValid())
			{
				GpuParticles3D particles = OpenParticles;
				particles.Reparent(worldRoot);
				particles.Restart();
				WaitJob.Create(delegate
				{
					if (particles.IsValid())
					{
						particles.QueueFree();
					}
				}, OpenParticlesDuration);
			}
			bool flag = component.Entity.NetworkComponent.HasAuthority();
			if (SpawnOnHost)
			{
				flag = LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority();
			}
			if (DisableSettings != CustomGameSettings.None && CustomGameManager.GetGameSettings(DisableSettings, CustomGameSettingsOffLowDefaultHigh.Default) == CustomGameSettingsOffLowDefaultHigh.Off)
			{
				flag = false;
			}
			if (flag)
			{
				PackedScene randomScene = DropPool.GetRandomScene(_seed, GetCurrentDropType(component.Entity));
				if (randomScene.IsValid())
				{
					IEntity entityInParent = Helper.GetEntityInParent(GetEntity<Node3D>());
					RigidBody3DEntity rigidBody3DEntity = Network.ComponentManager.SpawnNetworkPrefab(randomScene, entityInParent as Node3D).RootNode as RigidBody3DEntity;
					rigidBody3DEntity.GlobalPosition = GetEntity<RigidBody3DEntity>().GlobalPosition + Vector3.Up * 0.5f;
					if (RegisterAsHubItem)
					{
						HubItemManager.Instance.RegisterHubItem(rigidBody3DEntity, randomScene);
					}
					Vector3 up = Vector3.Up;
					up.X += (float)GD.RandRange(0f - SpawnPushSpread, SpawnPushSpread);
					up.Z += (float)GD.RandRange(0f - SpawnPushSpread, SpawnPushSpread);
					up = up.Normalized();
					rigidBody3DEntity.LinearVelocity = up * SpawnPushForce;
					rigidBody3DEntity.AngularVelocity = new Vector3((float)GD.RandRange(0f - SpawnSpinForce, SpawnSpinForce), (float)GD.RandRange(0f - SpawnSpinForce, SpawnSpinForce), (float)GD.RandRange(0f - SpawnSpinForce, SpawnSpinForce));
				}
			}
			WaitFrameJob.Create(delegate
			{
				if (Entity.IsEntityValid() && Entity.NetworkComponent.HasAuthority())
				{
					RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
					if (entity.IsValid())
					{
						entity.QueueFree();
					}
				}
			}, 1uL);
		});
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
		return ComponentType.InteractableTreasureChestComponent;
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
