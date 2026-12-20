using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class CrowdControlEffects : Node
{
	public static CCEffectResult OnEffectTriggered(string id, string username, string eventName)
	{
		CCEffectResult result = CCEffectResult.FAILURE;
		switch (id)
		{
		case "jump":
			if (!Player.LocalPlayer.FirstPersonMovementComponent.IsGrounded)
			{
				return CCEffectResult.RETRY;
			}
			Player.LocalPlayer.FirstPersonMovementComponent.Jump();
			result = CCEffectResult.SUCCESS;
			break;
		case "bonk":
			if (!Player.LocalPlayer.PlayerBuffComponent_KnockbackResistance.IsEnabled)
			{
				return CCEffectResult.RETRY;
			}
			Player.LocalPlayer.PlayerUnconsciousComponent.SetUnconsciousFor(3f);
			result = CCEffectResult.SUCCESS;
			break;
		case "bonk_random":
		{
			Player randomPlayer3 = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead() && !player.PlayerUnconsciousComponent.IsUnconscious && !player.PlayerBuffComponent_KnockbackResistance.IsEnabled);
			if (randomPlayer3 == null)
			{
				return CCEffectResult.FAILURE;
			}
			randomPlayer3.PlayerUnconsciousComponent.RequestSetUnconsciousFor(3f);
			ShowToastForNonLocalPlayer(randomPlayer3, username, eventName);
			result = CCEffectResult.SUCCESS;
			break;
		}
		case "dig_down":
		{
			Vector3 pos2 = Player.LocalPlayer.GlobalPosition;
			if (!ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(pos2 + Vector3.Up * 0.01f, Vector3.Down, out var materialId2))
			{
				return CCEffectResult.RETRY;
			}
			ExplosionManager.Instance.DoShovel(pos2, Vector3.Up, materialId2, 1f, spawnChunk: false);
			result = CCEffectResult.SUCCESS;
			break;
		}
		case "dig_down_random":
		{
			Player randomPlayer2 = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead() && !player.PlayerUnconsciousComponent.IsUnconscious);
			if (randomPlayer2 == null)
			{
				return CCEffectResult.FAILURE;
			}
			Vector3 pos = randomPlayer2.GlobalPosition;
			if (!ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(pos + Vector3.Up * 0.01f, Vector3.Down, out var materialId))
			{
				return CCEffectResult.RETRY;
			}
			ExplosionManager.Instance.DoShovel(pos, Vector3.Up, materialId, 1f, spawnChunk: false);
			ShowToastForNonLocalPlayer(randomPlayer2, username, eventName);
			result = CCEffectResult.SUCCESS;
			break;
		}
		case "drop_all":
			if (Player.LocalPlayer.InventoryComponent.GetItemCountInInventory() == 0)
			{
				return CCEffectResult.RETRY;
			}
			Player.LocalPlayer.InventoryComponent.DropInventory();
			result = CCEffectResult.SUCCESS;
			break;
		case "drop_all_random":
		{
			Player randomPlayer4 = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead());
			if (randomPlayer4 == null)
			{
				return CCEffectResult.FAILURE;
			}
			if (randomPlayer4.InventoryComponent.GetItemCountInInventory() == 0)
			{
				return CCEffectResult.RETRY;
			}
			randomPlayer4.InventoryComponent.RequestDropInventory();
			ShowToastForNonLocalPlayer(randomPlayer4, username, eventName);
			result = CCEffectResult.SUCCESS;
			break;
		}
		case "floor_cheese":
		case "floor_cloud":
		case "floor_foam":
		case "floor_ice":
		case "floor_lava":
			result = HandleEffectFloorMaterial(id);
			break;
		case "freeze_pop":
		{
			PlayerMaterialBootComponent target = null;
			Helper.IterateChildrenRecursively(Player.LocalPlayer, (Node node) => false, delegate(PlayerMaterialBootComponent cmp)
			{
				if (cmp.GameplayTag == GameplayTags.Curse_Lollypop)
				{
					target = cmp;
				}
			});
			if (target == null || target.Enabled)
			{
				return CCEffectResult.RETRY;
			}
			target.EnableForSeconds(60f);
			result = CCEffectResult.SUCCESS;
			break;
		}
		case "freeze_pop_random":
		{
			Player randomPlayer6 = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead());
			if (randomPlayer6 == null)
			{
				return CCEffectResult.FAILURE;
			}
			PlayerMaterialBootComponent target2 = null;
			Helper.IterateChildrenRecursively(randomPlayer6, (Node node) => false, delegate(PlayerMaterialBootComponent cmp)
			{
				if (cmp.GameplayTag == GameplayTags.Curse_Lollypop)
				{
					target2 = cmp;
				}
			});
			if (target2 == null || target2.IsEnabled)
			{
				return CCEffectResult.RETRY;
			}
			target2.RequestEnableForSeconds(60f);
			ShowToastForNonLocalPlayer(randomPlayer6, username, eventName);
			result = CCEffectResult.SUCCESS;
			break;
		}
		case "give_food":
			result = GiveItemToPlayer(DebugMappingManager.Instance.FoodDropPool.GetRandomScene(GD.Randi()));
			break;
		case "heal":
			if (Player.LocalPlayer.PlayerHealthComponent.CurrentTotalHealth >= 140)
			{
				return CCEffectResult.FAILURE;
			}
			Player.LocalPlayer.HitPointsComponent.Heal(150);
			result = CCEffectResult.SUCCESS;
			break;
		case "honk":
			Player.LocalPlayer.PlayerHonkComponent.DoHonk(5f);
			result = CCEffectResult.SUCCESS;
			break;
		case "kill":
			Player.LocalPlayer.HitPointsComponent.TakeDamage(150);
			result = CCEffectResult.SUCCESS;
			break;
		case "kill_random":
		{
			Player randomPlayer = GetRandomPlayer((Player player) => !player.DeathComponent.IsDead());
			if (randomPlayer == null)
			{
				return CCEffectResult.FAILURE;
			}
			randomPlayer.HitPointsComponent.RequestDamage(150);
			ShowToastForNonLocalPlayer(randomPlayer, username, eventName);
			result = CCEffectResult.SUCCESS;
			break;
		}
		case "revive":
			if (!Player.LocalPlayer.DeathComponent.IsDead())
			{
				return CCEffectResult.FAILURE;
			}
			Player.LocalPlayer.PlayerReviveComponent.RequestRevive(Player.LocalPlayer.GlobalPosition, 150, freeze: false);
			result = CCEffectResult.SUCCESS;
			break;
		case "revive_random":
		{
			Player randomPlayer5 = GetRandomPlayer((Player player) => player.DeathComponent.IsDead());
			if (randomPlayer5 == null)
			{
				return CCEffectResult.FAILURE;
			}
			randomPlayer5.PlayerReviveComponent.RequestRevive(randomPlayer5.GlobalPosition, 150, freeze: false);
			ShowToastForNonLocalPlayer(randomPlayer5, username, eventName);
			result = CCEffectResult.SUCCESS;
			break;
		}
		case "spawn_bomb":
			result = SpawnSceneInFront(DebugMappingManager.Instance.SceneGrenade, randomPlayer: false, username, eventName);
			break;
		case "spawn_bomb_random":
			result = SpawnSceneInFront(DebugMappingManager.Instance.SceneGrenade, randomPlayer: true, username, eventName);
			break;
		case "spawn_digging_mine":
			result = SpawnSceneInFront(DebugMappingManager.Instance.SceneDiggingMine, randomPlayer: false, username, eventName);
			break;
		case "spawn_digging_mine_random":
			result = SpawnSceneInFront(DebugMappingManager.Instance.SceneDiggingMine, randomPlayer: true, username, eventName);
			break;
		case "spawn_package":
			result = SpawnSceneInFront(DebugMappingManager.Instance.ScenePackage, randomPlayer: false, username, eventName);
			break;
		case "spawn_rare_package":
			result = SpawnSceneInFront(DebugMappingManager.Instance.ScenePackageRare, randomPlayer: false, username, eventName);
			break;
		case "step_backwards":
			Player.LocalPlayer.FirstPersonMovementComponent.DoOneStep(-1f);
			result = CCEffectResult.SUCCESS;
			break;
		case "step_forwards":
			Player.LocalPlayer.FirstPersonMovementComponent.DoOneStep(1f);
			result = CCEffectResult.SUCCESS;
			break;
		case "throw_current":
			if (!Player.LocalPlayer.InteractableHolderComponent.CurrentlyHeldInteractable.IsValid())
			{
				return CCEffectResult.RETRY;
			}
			Player.LocalPlayer.InteractableHolderComponent.DropCurrentlyHeldInteractable(20f);
			result = CCEffectResult.SUCCESS;
			break;
		case "throw_flare":
			if (Player.LocalPlayer.ThrowFlareComponent.CurrentFlares == 0)
			{
				return CCEffectResult.RETRY;
			}
			Player.LocalPlayer.ThrowFlareComponent.DoThrowFlare();
			result = CCEffectResult.SUCCESS;
			break;
		case "throw_random":
		{
			int offset = GD.RandRange(0, 2);
			for (int i4 = 0; i4 <= 2; i4++)
			{
				int index = (offset + i4) % 3;
				if (Player.LocalPlayer.InventoryComponent.GetInteractable(index).IsValid())
				{
					Player.LocalPlayer.InventoryComponent.SelectSlot(index);
					Player.LocalPlayer.InteractableHolderComponent.DropCurrentlyHeldInteractable(20f);
					result = CCEffectResult.SUCCESS;
					break;
				}
			}
			break;
		}
		case "trigger_worm":
			if (WorldEntity.Instance.IsValid())
			{
				if (WorldEntity.Instance.WormSpawnComponent.IsQuakeRunning)
				{
					return CCEffectResult.RETRY;
				}
				WorldEntity.Instance.WormSpawnComponent.TriggerWorm();
				result = CCEffectResult.SUCCESS;
			}
			break;
		case "spawn_bats_kick":
		{
			for (int i3 = 0; i3 < 3; i3++)
			{
				result = SpawnSceneInFront(DebugMappingManager.Instance.SceneBatKick, randomPlayer: false, username, eventName);
			}
			break;
		}
		case "spawn_bats_bomb":
		{
			for (int i2 = 0; i2 < 3; i2++)
			{
				result = SpawnSceneInFront(DebugMappingManager.Instance.SceneBatExplode, randomPlayer: false, username, eventName);
			}
			break;
		}
		case "spawn_bats_eat":
		{
			for (int i = 0; i < 3; i++)
			{
				result = SpawnSceneInFront(DebugMappingManager.Instance.SceneBatEat, randomPlayer: false, username, eventName);
			}
			break;
		}
		}
		if (result == CCEffectResult.SUCCESS)
		{
			ShowToast(username, eventName);
		}
		return result;
	}

	public static CCEffectResult OnEffectTriggeredGiveItem(string id, PackedScene scene, string username, string eventName)
	{
		CCEffectResult num = GiveItemToPlayer(scene);
		if (num == CCEffectResult.SUCCESS)
		{
			ShowToast(username, eventName);
		}
		return num;
	}

	public static CCEffectResult OnParameterEffectTriggered(string id, Variant parameter, string username, string eventName)
	{
		return CCEffectResult.SUCCESS;
	}

	public static CCEffectResult OnBidWarEffectTriggered(string id, string bid, string username, string eventName)
	{
		return CCEffectResult.SUCCESS;
	}

	public static CCEffectResult OnTimedEffectChanged(string id, TimedEffectType type, string username, string eventName)
	{
		CCEffectResult result = CCEffectResult.FAILURE;
		if (id == "use_pickaxe")
		{
			switch (type)
			{
			case TimedEffectType.Start:
				Player.LocalPlayer.PlayerPickaxeComponent.ForcePickaxeUse = true;
				break;
			case TimedEffectType.Stop:
				Player.LocalPlayer.PlayerPickaxeComponent.ForcePickaxeUse = false;
				break;
			case TimedEffectType.Pause:
				Player.LocalPlayer.PlayerPickaxeComponent.ForcePickaxeUse = false;
				break;
			case TimedEffectType.Resume:
				Player.LocalPlayer.PlayerPickaxeComponent.ForcePickaxeUse = true;
				break;
			}
			result = CCEffectResult.SUCCESS;
		}
		if (result == CCEffectResult.SUCCESS)
		{
			ShowToast(username, eventName);
		}
		return result;
	}

	private static void ShowToast(string username, string eventName)
	{
		ToastUIController.Instance.Show(string.Format(Localization.ToastCrowdControlEffectText, username, eventName));
		CrowdControlManager.Instance.EffectTriggeredSound.Play(Player.LocalPlayer.GlobalPosition);
	}

	private static void ShowToastForNonLocalPlayer(Player player, string username, string eventName)
	{
		if (player != Player.LocalPlayer)
		{
			player.PlayerToastComponent.ShowToast(allPlayers: false, string.Format(Localization.ToastCrowdControlEffectText, username, eventName));
		}
	}

	public static bool CanEffectBeRun(string id, bool allowedInHub, bool allowedWhileUnconscious)
	{
		if (!WorldEntity.Instance.IsValid())
		{
			return false;
		}
		if (LoadingScreenManager.Instance.IsValid() && LoadingScreenManager.Instance.IsVisible)
		{
			return false;
		}
		if (WorldEntity.Instance.IsHub && !allowedInHub)
		{
			return false;
		}
		if (!Player.LocalPlayer.IsValid())
		{
			return false;
		}
		if (Player.LocalPlayer.PlayerUnconsciousComponent.IsUnconscious && !allowedWhileUnconscious)
		{
			return false;
		}
		if (GameModeManager.Instance.IsValid() && GameModeManager.Instance.GetCurrentMode().IsValid() && !GameModeManager.Instance.GetCurrentMode().GetAllowCrowdControl())
		{
			return false;
		}
		return true;
	}

	private static CCEffectResult HandleEffectFloorMaterial(string id)
	{
		if (!Player.LocalPlayer.FirstPersonMovementComponent.IsGrounded)
		{
			return CCEffectResult.RETRY;
		}
		MaterialConfig mat = null;
		if (id == "floor_cheese")
		{
			mat = ProceduralCaveComponent.Instance.GetMaterialForId(10);
		}
		if (id == "floor_cloud")
		{
			mat = ProceduralCaveComponent.Instance.GetMaterialForId(13);
		}
		if (id == "floor_foam")
		{
			mat = ProceduralCaveComponent.Instance.GetMaterialForId(5);
		}
		if (id == "floor_ice")
		{
			mat = ProceduralCaveComponent.Instance.GetMaterialForId(4);
		}
		if (id == "floor_lava")
		{
			mat = ProceduralCaveComponent.Instance.GetMaterialForId(8);
		}
		ExplosionManager.Instance.ChangeMaterialInRadius(Player.LocalPlayer.GlobalPosition, 4f, mat);
		return CCEffectResult.SUCCESS;
	}

	private static CCEffectResult GiveItemToPlayer(PackedScene scene)
	{
		IEntity entity = Network.ComponentManager.SpawnNetworkPrefab(scene).RootNode as IEntity;
		Player.LocalPlayer.InteractableHolderComponent.PickupInteractable(entity.InteractableComponent);
		return CCEffectResult.SUCCESS;
	}

	private static Player GetRandomPlayer(Func<Player, bool> filter)
	{
		List<Player> players = PlayerManager.Instance.GetAllPlayer();
		int offset = GD.RandRange(0, players.Count - 1);
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[(i + offset) % players.Count];
			if (player.IsValid() && filter(player))
			{
				return player;
			}
		}
		return null;
	}

	private static CCEffectResult SpawnSceneInFront(PackedScene scene, bool randomPlayer, string username, string eventName)
	{
		Player player = Player.LocalPlayer;
		if (randomPlayer)
		{
			player = GetRandomPlayer((Player p) => !p.DeathComponent.IsDead());
			if (player == null)
			{
				return CCEffectResult.FAILURE;
			}
		}
		Node3D transform = player.InteractableHolderComponent.HoldTransform;
		Vector3 pos = transform.GlobalPosition + transform.GlobalBasis.Z * 1f;
		ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(pos, transform.GlobalBasis.Z, out var materialId);
		ExplosionManager.Instance.DoShovel(pos, transform.GlobalBasis.Z, materialId, 2f, spawnChunk: false);
		NetworkSpawnResult networkSpawnResult = Network.ComponentManager.SpawnNetworkPrefab(scene);
		Node3D itemNode = networkSpawnResult.RootNode as Node3D;
		IEntity entity = networkSpawnResult.RootNode as IEntity;
		itemNode.GlobalPosition = pos;
		if (entity.InteractableTreasureChestComponent.IsValid())
		{
			entity.InteractableTreasureChestComponent.MakeInteractableImmediately.Value = true;
		}
		if (entity.ChunkEntityComponent.IsValid())
		{
			entity.ChunkEntityComponent.SkipChunkCheckOnStart.Value = true;
		}
		ShowToastForNonLocalPlayer(player, username, eventName);
		return CCEffectResult.SUCCESS;
	}
}
