using Godot;
using Godot.Collections;

public static class DancingPlayerSpawner
{
	private static readonly StringName DanceActiveParameter = new StringName("parameters/EmoteDance/active");

	private static readonly StringName DanceRequestParameter = new StringName("parameters/EmoteDance/request");

	private static int _counter;

	public static Player Spawn(Node parent, Vector3 position, Vector3 lookAt, bool helmetLight = true)
	{
		Player localPlayer = Player.LocalPlayer;
		Player player = GD.Load<PackedScene>("res://prefabs/player.tscn").Instantiate<Player>(PackedScene.GenEditState.Disabled);
		player.Name = new StringName($"DancingPlayer{++_counter}");
		parent.AddChild(player, forceReadableName: false, Node.InternalMode.Disabled);
		player.Freeze = true;
		player.ProcessMode = Node.ProcessModeEnum.Disabled;
		player.ChunkLoaderComponent.VisuallyLoadMeshes = false;
		player.HitPointsComponent.HasInfiniteHitPoints = true;
		player.SetNodesHiddenLocally(hidden: false);
		if (player.Camera.IsValid())
		{
			player.Camera.ClearCurrent(enableNext: false);
		}
		player.AmbientLight.Visible = false;
		bool isHub = WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub;
		player.HelmetLight.Visible = helmetLight && !isHub;
		GraphicsProfile.ApplyToHelmetLight(player.HelmetLight);
		player.GlobalPosition = position;
		Vector3 target = new Vector3(lookAt.X, position.Y, lookAt.Z);
		if (target.DistanceSquaredTo(position) > 0.01f)
		{
			player.LookAt(target, Vector3.Up, useModelFront: true);
		}
		if (localPlayer.IsValid())
		{
			Player.LocalPlayer = localPlayer;
			if (localPlayer.Camera.IsValid())
			{
				localPlayer.Camera.MakeCurrent();
			}
		}
		StartDancing(player);
		return player;
	}

	public static Vector3 SnapToGround(Node3D worldNode, Vector3 position, Array<Rid> exclude)
	{
		PhysicsDirectSpaceState3D spaceState = worldNode.GetWorld3D().DirectSpaceState;
		if (spaceState == null)
		{
			return position;
		}
		PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(position + Vector3.Up * 1.5f, position + Vector3.Down * 4f);
		query.Exclude = exclude;
		Dictionary hit = spaceState.IntersectRay(query);
		if (hit.Count <= 0)
		{
			return position;
		}
		return (Vector3)hit["position"];
	}

	private static void StartDancing(Player player)
	{
		AnimationTree tree = player.PlayerAnimationComponent.AnimationTree;
		tree.ProcessMode = Node.ProcessModeEnum.Pausable;
		tree.Active = true;
		player.PlayerAnimationComponent.PlayEmote(AnimationStateEmoteType.Dance);
		Job.Create(delegate(JobHandle j, double d)
		{
			if (!player.IsValid() || !tree.IsValid())
			{
				Job.Complete(ref j);
			}
			else if (!(bool)tree.Get(DanceActiveParameter))
			{
				tree.Set(DanceRequestParameter, 1);
			}
		});
	}
}
