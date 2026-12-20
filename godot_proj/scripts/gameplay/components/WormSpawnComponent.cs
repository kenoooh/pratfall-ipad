using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class WormSpawnComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene WormScene;

	[Export(PropertyHint.None, "")]
	public bool Spawn = true;

	[Export(PropertyHint.None, "")]
	public float SpawnRadius = 50f;

	[Export(PropertyHint.None, "")]
	public Vector2 SpawnCheckInterval = new Vector2(180f, 480f);

	[Export(PropertyHint.None, "")]
	public float WormSpawnChance = 30f;

	[Export(PropertyHint.None, "")]
	public float WormCooldown = 900f;

	[Export(PropertyHint.None, "")]
	public float WormDeathDelay = 1800f;

	[Export(PropertyHint.None, "")]
	public Vector2 WormAppearRange = new Vector2(1f, 3f);

	[Export(PropertyHint.None, "")]
	public Vector2 WormAppearInterval = new Vector2(20f, 60f);

	[Export(PropertyHint.None, "")]
	public float WormSpawnAwayRadius = 10f;

	[Export(PropertyHint.None, "")]
	public Vector2 EarthquakeDuration = new Vector2(20f, 30f);

	[Export(PropertyHint.None, "")]
	public float FakeShakeLowerIntensityChance = 75f;

	[Export(PropertyHint.None, "")]
	public Vector2 LowerIntensityRange = new Vector2(0.1f, 0.4f);

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem ParticleSystem;

	[Export(PropertyHint.None, "")]
	public float ParticleSpawnDistance = 20f;

	[Export(PropertyHint.None, "")]
	public float ParticleSpawnRadius = 3f;

	[Export(PropertyHint.None, "")]
	public float ParticleSpawnInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public float ParticleAmountBase = 10f;

	[Export(PropertyHint.None, "")]
	public float ParticleAmountByDistance = -0.1f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D QuakeSoundPlayer;

	private StaticBody3DEntity _worm;

	private Pcg32 _random;

	private float _timeUntilNextCheck = -1f;

	private int _wormAppearCount;

	private float _wormAppearDelay;

	private float particleSpawnTime;

	private float _vibrationTime;

	private bool _wormWasValid;

	private int _wormCounter;

	private NetworkVarBool _isEarthquakeTriggered = new NetworkVarBool();

	private NetworkVarVector3 _quakePosition = new NetworkVarVector3();

	private CustomGameSettingsOffLowDefaultHigh _wormFrequency;

	private IEntity __internalEntity;

	public bool IsQuakeRunning => _isEarthquakeTriggered;

	public StaticBody3DEntity WormEntity => _worm;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_wormFrequency = CustomGameManager.GetGameSettings(CustomGameSettings.WormSpawnFrequency, CustomGameSettingsOffLowDefaultHigh.Default);
		Entity.NetworkComponent.RegisterVar(_isEarthquakeTriggered);
		Entity.NetworkComponent.RegisterVar(_quakePosition);
		_quakePosition.OnValueChanged += delegate(Vector3 pos)
		{
			QuakeSoundPlayer.GlobalPosition = pos;
		};
		_isEarthquakeTriggered.OnValueChanged += delegate(bool b)
		{
			if (b && !QuakeSoundPlayer.IsPlaying())
			{
				QuakeSoundPlayer.Play();
			}
			else if (!b && QuakeSoundPlayer.IsPlaying())
			{
				QuakeSoundPlayer.Stop();
			}
			if (!b && Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.CameraShakeComponent.StopShake();
			}
		};
	}

	public void OnStart()
	{
		_random = new Pcg32((ulong)ProceduralCaveComponent.Instance.WorldSeed);
		_timeUntilNextCheck = GetRandomNextSpawnCheckInterval();
	}

	[DebugAction("Worm")]
	private void PrintCurrentSeedHowLongToWorm()
	{
		PrintHowLongToWorm((ulong)ProceduralCaveComponent.Instance.WorldSeed);
	}

	[DebugAction("Worm")]
	private void PrintRandomSeedHowLongToWorm()
	{
		PrintHowLongToWorm((ulong)GD.RandRange(-10000, 10000));
	}

	public void MarkWormDead()
	{
		_wormAppearCount = 0;
		_timeUntilNextCheck = WormDeathDelay + GetRandomNextSpawnCheckInterval();
	}

	private void PrintHowLongToWorm(ulong seed)
	{
		Pcg32 random = new Pcg32(seed);
		float totaltime = random.Next(SpawnCheckInterval.X, SpawnCheckInterval.Y);
		int fakeSpawns = 0;
		while (!((float)random.Next(0, 100) < GetWormChance()))
		{
			fakeSpawns++;
			random.Next(SpawnCheckInterval.X, SpawnCheckInterval.Y);
			totaltime += totaltime;
			random.Next(EarthquakeDuration.X, EarthquakeDuration.Y);
			Vector3 randomPos = Vector3.Zero;
			randomPos.X = random.Next(-1f, 1f);
			randomPos.Y = random.Next(-0.2f, 0.2f);
			randomPos.Z = random.Next(-1f, 1f);
			randomPos = randomPos.Normalized();
			_ = Vector3.Zero;
			if ((float)random.Next(0, 100) < FakeShakeLowerIntensityChance)
			{
				float intensity = random.Next(LowerIntensityRange.X, LowerIntensityRange.Y);
				_ = Vector3.Down * 30f * (1f - intensity);
			}
			random.Next(0, PlayerManager.Instance.GetAllPlayer().Count);
		}
		_ = WormCooldown;
		random.Next(SpawnCheckInterval.X, SpawnCheckInterval.Y);
		for (float wormAppearCount = random.Next((int)WormAppearRange.X, (int)WormAppearRange.Y + 1); wormAppearCount > 0f; wormAppearCount--)
		{
			random.Next((int)WormAppearInterval.X, (int)WormAppearInterval.Y);
			random.Next(0, PlayerManager.Instance.GetAllPlayer().Count);
		}
	}

	public void OnDestroy()
	{
		if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.CameraShakeComponent.IsValid())
		{
			Player.LocalPlayer.CameraShakeComponent.StopShake();
		}
	}

	public override void _Process(double delta)
	{
		if ((WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub) || !Player.LocalPlayer.IsValid() || _wormFrequency == CustomGameSettingsOffLowDefaultHigh.Off)
		{
			return;
		}
		if (Entity.NetworkComponent.HasAuthority() && !PlayerManager.Instance.AreAllPlayersPaused)
		{
			_timeUntilNextCheck -= (float)delta;
			if (_timeUntilNextCheck < 0f)
			{
				RollWormCheck();
			}
			if (!_worm.IsValid())
			{
				if (_wormWasValid)
				{
					_wormWasValid = false;
					if ((bool)_isEarthquakeTriggered)
					{
						_isEarthquakeTriggered.Value = false;
					}
				}
				if (_wormAppearCount > 0)
				{
					_wormAppearDelay -= (float)delta;
					if (_wormAppearDelay < 0f)
					{
						_wormAppearDelay = _random.Next((int)WormAppearInterval.X, (int)WormAppearInterval.Y);
						if (GetRandomPositionAroundPlayers(out var pos, out var player))
						{
							SpawnWorm(pos, player);
							_wormAppearCount--;
						}
					}
				}
			}
			else
			{
				_quakePosition.Value = _worm.WormMovementComponent.GetClosestPointOnWorm(Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition());
			}
		}
		if (!_isEarthquakeTriggered || !Player.LocalPlayer.IsValid())
		{
			return;
		}
		particleSpawnTime += (float)delta;
		Vector3 quakePos = _quakePosition;
		Player.LocalPlayer.CameraShakeComponent.Shake(quakePos, 1f);
		_vibrationTime -= (float)delta;
		if (_vibrationTime <= 0f)
		{
			_vibrationTime = 0.1f;
			VibrationHelper.VibrateAt(quakePos, 40f, 0.2f, 0.5f, 0.15f);
		}
		if (!(particleSpawnTime >= ParticleSpawnInterval))
		{
			return;
		}
		particleSpawnTime -= ParticleSpawnInterval;
		float distance = Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition().DistanceTo(quakePos);
		if (distance < ParticleSpawnDistance)
		{
			Vector3 pos2 = Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition();
			pos2.X += (float)GD.RandRange(0f - ParticleSpawnRadius, ParticleSpawnRadius);
			pos2.Y += (float)GD.RandRange(0f - ParticleSpawnRadius, ParticleSpawnRadius);
			pos2.Z += (float)GD.RandRange(0f - ParticleSpawnRadius, ParticleSpawnRadius);
			float num = ParticleAmountBase + distance * ParticleAmountByDistance;
			if ((int)num > 0)
			{
				ParticleSystem.NumParticles = (int)num;
				SpawnRandomParticle(pos2);
			}
		}
	}

	private void RollWormCheck()
	{
		if (!((float)_random.Next(0, 1000) < GetWormChance() * 10f))
		{
			_timeUntilNextCheck = GetRandomNextSpawnCheckInterval();
			TriggerRandomEarthquake();
		}
		else
		{
			_timeUntilNextCheck = WormCooldown + GetRandomNextSpawnCheckInterval();
			_wormAppearCount = _random.Next((int)WormAppearRange.X, (int)WormAppearRange.Y + 1);
			_wormAppearDelay = 0f;
		}
	}

	private float GetRandomNextSpawnCheckInterval()
	{
		Vector2 interval = SpawnCheckInterval;
		if (_wormFrequency == CustomGameSettingsOffLowDefaultHigh.Low)
		{
			interval *= CustomGameManager.WormFrequencySpawnIntervalLowMultiplier;
		}
		if (_wormFrequency == CustomGameSettingsOffLowDefaultHigh.High)
		{
			interval *= CustomGameManager.WormFrequencySpawnIntervalHighMultiplier;
		}
		return _random.Next(interval.X, interval.Y);
	}

	private float GetWormChance()
	{
		float chance = WormSpawnChance;
		if (_wormFrequency == CustomGameSettingsOffLowDefaultHigh.Low)
		{
			chance *= CustomGameManager.WormFrequencyChanceLowMultiplier;
		}
		if (_wormFrequency == CustomGameSettingsOffLowDefaultHigh.High)
		{
			chance *= CustomGameManager.WormFrequencyChanceHighMultiplier;
		}
		return chance;
	}

	[DebugAction("Worm")]
	private void TriggerRandomEarthquake()
	{
		float duration = _random.Next(EarthquakeDuration.X, EarthquakeDuration.Y);
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Vector3 randomPos = Vector3.Zero;
		randomPos.X = _random.Next(-1f, 1f);
		randomPos.Y = _random.Next(-0.2f, 0.2f);
		randomPos.Z = _random.Next(-1f, 1f);
		randomPos = randomPos.Normalized();
		Vector3 wormIntensityOffset = Vector3.Zero;
		if ((float)_random.Next(0, 100) < FakeShakeLowerIntensityChance)
		{
			float intensity = _random.Next(LowerIntensityRange.X, LowerIntensityRange.Y);
			wormIntensityOffset = Vector3.Down * 30f * (1f - intensity);
		}
		float distanceBlend = 40f;
		Vector3 quakeOrigin = -randomPos * distanceBlend + wormIntensityOffset;
		Vector3 quakeTarget = randomPos * distanceBlend + wormIntensityOffset;
		Player randomPlayer = GetRandomPlayer();
		if (!randomPlayer.IsValid())
		{
			randomPlayer = Player.LocalPlayer;
		}
		if (!randomPlayer.IsValid())
		{
			return;
		}
		_isEarthquakeTriggered.Value = true;
		Vector3 originalPlayerPos = randomPlayer.GlobalPosition;
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				Vector3 value = quakeOrigin.Lerp(quakeTarget, p);
				if (randomPlayer.IsValid())
				{
					value += randomPlayer.GlobalPosition;
				}
				else
				{
					value += originalPlayerPos;
				}
				_quakePosition.Value = value;
			}
		}, delegate
		{
			if (this.IsValid())
			{
				_isEarthquakeTriggered.Value = false;
			}
		}, duration);
	}

	private void SpawnRandomParticle(Vector3 pos)
	{
		MaterialConfig material = GetBiomeMaterialAt(pos);
		DynamicParticleManager.Instance.SpawnParticleSystem(ParticleSystem, pos, material.ParticleColor);
	}

	private MaterialConfig GetBiomeMaterialAt(Vector3 pos)
	{
		int index = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(pos.RoundToVector3I());
		BiomeDepthMapping biome = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(index);
		if (biome.IsValid())
		{
			return biome.Biome.DefaultBiomeMaterial;
		}
		return ProceduralCaveComponent.Instance.GetMaterialForId(0);
	}

	[DebugAction("Worm")]
	public void TriggerWorm()
	{
		if (!_worm.IsValid() && GetRandomPositionAroundPlayers(out var pos, out var player))
		{
			SpawnWorm(pos, player);
		}
	}

	[DebugAction("Worm")]
	private void SkipToNextCheck()
	{
		if (_wormAppearCount > 0)
		{
			_wormAppearDelay = 0f;
		}
		else
		{
			_timeUntilNextCheck = 0f;
		}
	}

	[DebugAction("Worm")]
	private void KillWorm()
	{
		if (_worm.IsValid())
		{
			_worm.QueueFree();
		}
	}

	private void SpawnWorm(Vector3 pos, Player target)
	{
		_isEarthquakeTriggered.Value = true;
		_wormWasValid = true;
		StaticBody3DEntity root = (_worm = Network.ComponentManager.SpawnNetworkPrefab(WormScene).RootNode as StaticBody3DEntity);
		if (_worm.IsValid())
		{
			root.GlobalPosition = pos;
			_worm.WormMovementComponent.Target = target;
			_worm.WormMovementComponent.SpawnId.Value = _wormCounter++;
		}
	}

	private bool GetRandomPositionAroundPlayers(out Vector3 pos, out Player player)
	{
		pos = Vector3.Zero;
		player = GetRandomPlayer();
		if (player == null)
		{
			return false;
		}
		ulong seed = ProceduralCaveComponent.Instance.GetPositionSeed(pos.RoundToVector3I());
		Pcg32 random = new Pcg32(seed);
		for (int i = 0; i < 30; i++)
		{
			pos = player.GlobalPosition;
			pos += Basis.FromEuler(new Vector3(random.Next(0, 360), random.Next(0, 360), random.Next(0, 360)), EulerOrder.Yxz) * new Vector3(SpawnRadius, 0f, 0f);
			if (ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).density < 0f && !IsPositionCloseToPlayer(pos, WormSpawnAwayRadius) && IsPositionAllowedToSpawnWorm(pos))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsPositionAllowedToSpawnWorm(Vector3 pos)
	{
		int biomeIndex = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(pos.RoundToVector3I());
		BiomeDepthMapping biome = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(biomeIndex);
		if (biome.IsValid() && biome.Biome.AllowWormSpawn)
		{
			return true;
		}
		return false;
	}

	private bool IsPositionCloseToPlayer(Vector3 pos, float radius)
	{
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid() && player.GlobalPosition.DistanceTo(pos) < radius)
			{
				return true;
			}
		}
		return false;
	}

	private Player GetRandomPlayer()
	{
		List<Player> players = PlayerManager.Instance.GetAllPlayer();
		int offset = _random.Next(0, players.Count);
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[(i + offset) % players.Count];
			if (player.IsValid() && !player.DeathComponent.IsDead() && IsPositionAllowedToSpawnWorm(player.GlobalPosition))
			{
				return player;
			}
		}
		return null;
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
		return ComponentType.WormSpawnComponent;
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
