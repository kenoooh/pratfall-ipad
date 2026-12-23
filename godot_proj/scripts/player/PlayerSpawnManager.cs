#define INCLUDE_LOGGING
using System;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class PlayerSpawnManager : Node3D, ILifecycleHandler
{
	public static PlayerSpawnManager Instance;

	public static bool DebugIgnorePlayerSpawn;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene PlayerPrefab;

	[Export(PropertyHint.None, "")]
	public Array<PlayerSpawn> PlayerSpawns;

	private JobHandle _spawnJob;

	public override void _EnterTree()
	{
		Instance = this;
		base._EnterTree();
	}

	public override void _Ready()
	{
		base._Ready();
		_spawnJob = WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				SpawnLocalPlayer();
			}
		}, 1uL);
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(SpawnLocalPlayer));
	}

	public void OnDestroy()
	{
		Job.Cancel(ref _spawnJob);
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(SpawnLocalPlayer));
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	private void SpawnLocalPlayer()
	{
		if (!this.IsValid() || DebugIgnorePlayerSpawn)
		{
			return;
		}
		byte index = 1;
		if (Network.IsReady)
		{
			NetworkLobbyMember member = Network.LobbyManager.LocalLobbyMember;
			if (member != null)
			{
				index = member.Index;
			}
			else
			{
				Log.Error("No local member found", null, "C:\\Dev\\pratfall\\Project\\scripts\\player\\PlayerSpawnManager.cs", 73);
			}
		}
		Player existingPlayer = PlayerManager.Instance.GetPlayer(index);
		if (existingPlayer.IsValid())
		{
			MovePlayerToSpawn(index, existingPlayer);
			return;
		}
		NetworkSpawnResult spawn = Network.ComponentManager.SpawnNetworkPrefab(PlayerPrefab, LevelManager.Instance.PersistentWorldRoot);
		if (spawn.IsValid())
		{
			Player localPlayer = spawn.RootNode as Player;
			if (localPlayer.IsValid())
			{
				MovePlayerToSpawn(index, localPlayer);
			}
		}
	}

	private void MovePlayerToSpawn(byte index, Player localPlayer)
	{
		if (WorldEntity.Instance.IsValid() && (bool)WorldEntity.Instance.IsLateJoining)
		{
			localPlayer.Teleport(WorldEntity.Instance.LateJoinPosition);
			return;
		}
		PlayerSpawn playerSpawn = GetPlayerSpawn(index - 1);
		if (!playerSpawn.IsValid())
		{
			playerSpawn = GetPlayerSpawn();
		}
		if (playerSpawn.IsValid())
		{
			localPlayer.Teleport(playerSpawn.GetSpawnPosition());
			localPlayer.ResetRotation(playerSpawn.GetSpawnRotation());
			if (localPlayer.FirstPersonMovementComponent.IsValid())
			{
				localPlayer.FirstPersonMovementComponent.ResetRotation(playerSpawn.GetSpawnRotation());
			}
		}
		else
		{
			localPlayer.Teleport(GetFallbackSpawnPosition());
		}
	}

	private PlayerSpawn GetPlayerSpawn()
	{
		if (PlayerSpawns == null)
		{
			return null;
		}
		foreach (PlayerSpawn playerSpawn in PlayerSpawns)
		{
			if (playerSpawn.IsValid())
			{
				return playerSpawn;
			}
		}
		return null;
	}

	private PlayerSpawn GetPlayerSpawn(int index)
	{
		if (PlayerSpawns != null && index >= 0 && index < PlayerSpawns.Count)
		{
			return PlayerSpawns[index];
		}
		return null;
	}

	private Vector3 GetFallbackSpawnPosition()
	{
		Vector3 position = base.Position;
		position.Y++;
		return position;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
