using System;
using Godot;
using Godot.Collections;

public class PhysicsHelper
{
	private static readonly PhysicsRayQueryParameters3D RayQuery = new PhysicsRayQueryParameters3D();

	public static Player GetClosestPlayer(Vector3 target, float minDistance, out float distance, Func<Player, bool> predicate = null)
	{
		Player targetPlayer = null;
		float minDistanceToPlayer = float.MaxValue;
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (predicate == null || predicate(player))
			{
				float dist = (player.GlobalPosition + Vector3.Up * player.PlayerHeight * 0.5f).DistanceSquaredTo(target);
				if (dist < minDistanceToPlayer)
				{
					targetPlayer = player;
					minDistanceToPlayer = dist;
				}
			}
		}
		if (minDistanceToPlayer <= minDistance * minDistance)
		{
			distance = minDistanceToPlayer;
			return targetPlayer;
		}
		distance = -1f;
		return null;
	}

	public static bool IsProperPhysicsCollision(PhysicsContact contact, float velocityThreshold = 0.9f)
	{
		if (!(contact.Velocity.LengthSquared() > velocityThreshold * velocityThreshold))
		{
			return false;
		}
		if (!(contact.Normal.Dot(contact.Velocity.Normalized()) < 0f))
		{
			return false;
		}
		return true;
	}

	public static Basis BasisWithUpVector(Vector3 normal)
	{
		normal = normal.Normalized();
		Vector3 forward = Vector3.Forward;
		if (Mathf.Abs(normal.Dot(forward)) > 0.99f)
		{
			forward = Vector3.Right;
		}
		Vector3 right = normal.Cross(forward).Normalized();
		Vector3 newForward = right.Cross(normal).Normalized();
		return new Basis(right, normal, newForward).Orthonormalized();
	}

	public static bool RaycastGround(PhysicsDirectSpaceState3D spaceState, Vector3 from, Vector3 to, out Vector3 pos, out Vector3 normal, out Node obj, bool collideEverything = false, bool collidePlayers = false)
	{
		RayQuery.From = from;
		RayQuery.To = to;
		RayQuery.CollisionMask = 5u;
		if (collidePlayers)
		{
			RayQuery.CollisionMask |= 32u;
		}
		if (collideEverything)
		{
			RayQuery.CollisionMask = 557u;
		}
		Dictionary result = spaceState.IntersectRay(RayQuery);
		if (result.Count > 0)
		{
			pos = (Vector3)result[Constants.PositionVariant];
			normal = (Vector3)result[Constants.NormalVariant];
			obj = (Node)(GodotObject)result[Constants.ColliderVariant];
			return true;
		}
		pos = Vector3.Zero;
		normal = Vector3.Zero;
		obj = null;
		return false;
	}
}
