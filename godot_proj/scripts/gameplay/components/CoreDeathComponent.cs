using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class CoreDeathComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioClip DeathSound;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesToShow;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesToHide;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D[] CollisionsToDisable;

	[Export(PropertyHint.None, "")]
	public PackedScene DogRescuedScene;

	[Export(PropertyHint.None, "")]
	public int DogAmount = 50;

	[Export(PropertyHint.None, "")]
	public float SpawnRadius = 3f;

	[Export(PropertyHint.None, "")]
	public Vector2 DogExplosionPowerRange = new Vector2(20f, 50f);

	[Export(PropertyHint.None, "")]
	public Node3D DogSpawnPosition;

	[Export(PropertyHint.None, "")]
	public Node3D DamagedModel;

	[Export(PropertyHint.None, "")]
	public Node3D NonDamagedModel;

	[Export(PropertyHint.None, "")]
	public float DamageVisualPercentage = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip DamageBreakSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D DeathParticles;

	[Export(PropertyHint.None, "")]
	public int YarnPieceAmount = 50;

	[Export(PropertyHint.None, "")]
	public Vector2 YarnExplosionPowerRange = new Vector2(20f, 50f);

	[Export(PropertyHint.None, "")]
	public PackedScene[] YarnPieceScenes;

	[Export(PropertyHint.None, "")]
	public Node3D YarnSpawnPosition;

	[Export(PropertyHint.None, "")]
	public float YarnSpawnRadius = 3f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(OnDeath));
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, new Action<ushort, NetworkComponent>(OnHitPointsChange));
	}

	public void OnDestroy()
	{
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Remove(deathComponent.OnDeath, new Action(OnDeath));
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Remove(hitPointsComponent.OnHitPointsChange, new Action<ushort, NetworkComponent>(OnHitPointsChange));
	}

	private void OnHitPointsChange(ushort hitpoints, NetworkComponent origin)
	{
		float percentage = (float)(int)hitpoints / (float)(int)Entity.HitPointsComponent.MaxHitPoints;
		if (!DamagedModel.Visible && percentage <= DamageVisualPercentage)
		{
			Node3D root = GetEntity<Node3D>();
			DamageBreakSound.Play(root.GlobalPosition);
		}
		DamagedModel.Visible = percentage <= DamageVisualPercentage && hitpoints > 0;
		NonDamagedModel.Visible = percentage > DamageVisualPercentage && hitpoints > 0;
	}

	private void OnDeath()
	{
		MusicManager.Instance.FadeToMusic(MusicType.EndScreen);
		Node3D root = GetEntity<Node3D>();
		DeathSound.Play(root.GlobalPosition);
		Node3D[] nodesToShow = NodesToShow;
		for (int i = 0; i < nodesToShow.Length; i++)
		{
			nodesToShow[i].Visible = true;
		}
		nodesToShow = NodesToHide;
		for (int i = 0; i < nodesToShow.Length; i++)
		{
			nodesToShow[i].Visible = false;
		}
		CollisionShape3D[] collisionsToDisable = CollisionsToDisable;
		for (int i = 0; i < collisionsToDisable.Length; i++)
		{
			collisionsToDisable[i].Disabled = true;
		}
		DeathParticles.Emitting = true;
		SpawnDogs();
		SpawnYarnPieces();
	}

	private void SpawnDogs()
	{
		for (int i = 0; i < DogAmount; i++)
		{
			RigidBody3DEntity dog = (RigidBody3DEntity)DogRescuedScene.Instantiate(PackedScene.GenEditState.Disabled);
			LevelManager.GetActiveWorldRoot(out var worldRoot);
			worldRoot.AddChild(dog, forceReadableName: false, InternalMode.Disabled);
			Vector3 randomDir = Vector3.Zero;
			randomDir.X = (float)GD.RandRange(-1.0, 1.0);
			randomDir.Y = (float)GD.RandRange(0.1, 1.0);
			randomDir.Z = (float)GD.RandRange(-1.0, 1.0);
			randomDir = randomDir.Normalized();
			dog.GlobalPosition = DogSpawnPosition.GlobalPosition + randomDir * SpawnRadius;
			dog.ApplyCentralImpulseSafe(randomDir * (float)GD.RandRange(DogExplosionPowerRange.X, DogExplosionPowerRange.Y));
		}
	}

	private void SpawnYarnPieces()
	{
		for (int i = 0; i < YarnPieceAmount; i++)
		{
			RigidBody3DEntity piece = (RigidBody3DEntity)YarnPieceScenes[GD.RandRange(0, YarnPieceScenes.Length - 1)].Instantiate(PackedScene.GenEditState.Disabled);
			LevelManager.GetActiveWorldRoot(out var worldRoot);
			worldRoot.AddChild(piece, forceReadableName: false, InternalMode.Disabled);
			Vector3 randomDir = Vector3.Zero;
			randomDir.X = (float)GD.RandRange(-1.0, 1.0);
			randomDir.Y = (float)GD.RandRange(0.1, 1.0);
			randomDir.Z = (float)GD.RandRange(-1.0, 1.0);
			randomDir = randomDir.Normalized();
			piece.GlobalPosition = YarnSpawnPosition.GlobalPosition + randomDir * YarnSpawnRadius;
			piece.ApplyCentralImpulseSafe(randomDir * (float)GD.RandRange(YarnExplosionPowerRange.X, YarnExplosionPowerRange.Y));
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
		return ComponentType.CoreDeathComponent;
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
