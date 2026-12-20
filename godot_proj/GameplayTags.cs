using Godot;

public class GameplayTags
{
	public static readonly GameplayTag Challenge_Win = GD.Load<GameplayTag>("res://data/gameplay_tags/challenge_win.tres");

	public static readonly GameplayTag Collision_Ignore_Player = GD.Load<GameplayTag>("res://data/gameplay_tags/collision_ignore_player.tres");

	public static readonly GameplayTag Curse_Lollypop = GD.Load<GameplayTag>("res://data/gameplay_tags/curse_lollypop.tres");

	public static readonly GameplayTag Debug_Godmode = GD.Load<GameplayTag>("res://data/gameplay_tags/debug_godmode_tag.tres");

	public static readonly GameplayTag Demo_Win = GD.Load<GameplayTag>("res://data/gameplay_tags/demo_win.tres");

	public static readonly GameplayTag Game_Restart = GD.Load<GameplayTag>("res://data/gameplay_tags/game_restart.tres");

	public static readonly GameplayTag Harvestable_Health = GD.Load<GameplayTag>("res://data/gameplay_tags/harvestable_health.tres");

	public static readonly GameplayTag Harvestable_Revive = GD.Load<GameplayTag>("res://data/gameplay_tags/harvestable_revive.tres");

	public static readonly GameplayTag Harvestable_Stone = GD.Load<GameplayTag>("res://data/gameplay_tags/harvestable_stone.tres");

	public static readonly GameplayTag Harvestable_Wood = GD.Load<GameplayTag>("res://data/gameplay_tags/harvestable_wood.tres");

	public static readonly GameplayTag Material_Glass = GD.Load<GameplayTag>("res://data/gameplay_tags/material_glass.tres");

	public static readonly GameplayTag Material_Metal = GD.Load<GameplayTag>("res://data/gameplay_tags/material_metal.tres");

	public static readonly GameplayTag Material_None = GD.Load<GameplayTag>("res://data/gameplay_tags/material_none.tres");

	public static readonly GameplayTag Material_Organic = GD.Load<GameplayTag>("res://data/gameplay_tags/material_organic.tres");

	public static readonly GameplayTag Material_Sand = GD.Load<GameplayTag>("res://data/gameplay_tags/material_sand.tres");

	public static readonly GameplayTag Material_Stone = GD.Load<GameplayTag>("res://data/gameplay_tags/material_stone.tres");

	public static readonly GameplayTag Material_Wood = GD.Load<GameplayTag>("res://data/gameplay_tags/material_wood.tres");

	public static readonly GameplayTag Stats_Gameplay_Ate = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_ate.tres");

	public static readonly GameplayTag Stats_Gameplay_Ate_Freeze_Pop = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_ate_freeze_pop.tres");

	public static readonly GameplayTag Stats_Gameplay_Ate_Grape_Juice = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_ate_grape_juice.tres");

	public static readonly GameplayTag Stats_Gameplay_Ball_For_Dog = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_ball_for_dog.tres");

	public static readonly GameplayTag Stats_Gameplay_Bat_Hit = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_bat_hit.tres");

	public static readonly GameplayTag Stats_Gameplay_Caught_Player = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_caught_player.tres");

	public static readonly GameplayTag Stats_Gameplay_Collected_Gold = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_collected_gold.tres");

	public static readonly GameplayTag Stats_Gameplay_Depth_Reached = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_depth_reached.tres");

	public static readonly GameplayTag Stats_Gameplay_Died_By_Explosion = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_died_by_explosion.tres");

	public static readonly GameplayTag Stats_Gameplay_Fall_Damage = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_fall_damage.tres");

	public static readonly GameplayTag Stats_Gameplay_Finish_Game = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_finish_game.tres");

	public static readonly GameplayTag Stats_Gameplay_Heal = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_heal.tres");

	public static readonly GameplayTag Stats_Gameplay_New_Depth = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_new_depth.tres");

	public static readonly GameplayTag Stats_Gameplay_Open_Package = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_open_package.tres");

	public static readonly GameplayTag Stats_Gameplay_Player_Damage = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_player_damage.tres");

	public static readonly GameplayTag Stats_Gameplay_Player_Death = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_player_death.tres");

	public static readonly GameplayTag Stats_Gameplay_Revived_Player_Direct = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_revived_player_direct.tres");

	public static readonly GameplayTag Stats_Gameplay_Revived_Player_Statue = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_revived_player_statue.tres");

	public static readonly GameplayTag Stats_Gameplay_Stick_Chameleon_Grenade = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_stick_chameleon_grenade.tres");

	public static readonly GameplayTag Stats_Gameplay_Stuck_Sticky_Bomb = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_stuck_sticky_bomb.tres");

	public static readonly GameplayTag Stats_Gameplay_Threw_Flare = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_threw_flare.tres");

	public static readonly GameplayTag Stats_Gameplay_Unconscious = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_unconscious.tres");

	public static readonly GameplayTag Stats_Gameplay_Win = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_win.tres");

	public static readonly GameplayTag Stats_Gameplay_Win_Treasure = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_win_treasure.tres");

	public static readonly GameplayTag Stats_Gameplay_Worm_Hit = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_gameplay_worm_hit.tres");

	public static readonly GameplayTag Stats_Unlocked = GD.Load<GameplayTag>("res://data/gameplay_tags/stats_unlocked.tres");

	static GameplayTags()
	{
	}

	public static void PreloadAll()
	{
		_ = Challenge_Win;
		_ = Collision_Ignore_Player;
		_ = Curse_Lollypop;
		_ = Debug_Godmode;
		_ = Demo_Win;
		_ = Game_Restart;
		_ = Harvestable_Health;
		_ = Harvestable_Revive;
		_ = Harvestable_Stone;
		_ = Harvestable_Wood;
		_ = Material_Glass;
		_ = Material_Metal;
		_ = Material_None;
		_ = Material_Organic;
		_ = Material_Sand;
		_ = Material_Stone;
		_ = Material_Wood;
		_ = Stats_Gameplay_Ate;
		_ = Stats_Gameplay_Ate_Freeze_Pop;
		_ = Stats_Gameplay_Ate_Grape_Juice;
		_ = Stats_Gameplay_Ball_For_Dog;
		_ = Stats_Gameplay_Bat_Hit;
		_ = Stats_Gameplay_Caught_Player;
		_ = Stats_Gameplay_Collected_Gold;
		_ = Stats_Gameplay_Depth_Reached;
		_ = Stats_Gameplay_Died_By_Explosion;
		_ = Stats_Gameplay_Fall_Damage;
		_ = Stats_Gameplay_Finish_Game;
		_ = Stats_Gameplay_Heal;
		_ = Stats_Gameplay_New_Depth;
		_ = Stats_Gameplay_Open_Package;
		_ = Stats_Gameplay_Player_Damage;
		_ = Stats_Gameplay_Player_Death;
		_ = Stats_Gameplay_Revived_Player_Direct;
		_ = Stats_Gameplay_Revived_Player_Statue;
		_ = Stats_Gameplay_Stick_Chameleon_Grenade;
		_ = Stats_Gameplay_Stuck_Sticky_Bomb;
		_ = Stats_Gameplay_Threw_Flare;
		_ = Stats_Gameplay_Unconscious;
		_ = Stats_Gameplay_Win;
		_ = Stats_Gameplay_Win_Treasure;
		_ = Stats_Gameplay_Worm_Hit;
		_ = Stats_Unlocked;
	}
}
