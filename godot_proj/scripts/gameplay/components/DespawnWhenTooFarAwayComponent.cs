using System.Collections.Generic;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class DespawnWhenTooFarAwayComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public float Distance = 1000f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		RegisterComponent();
		NodeInstanceRegistry.Instance.RegisterNode(this);
	}

	public override void _ExitTree()
	{
		NodeInstanceRegistry.Instance.UnregisterNode(this);
	}

	public void CheckForDespawn()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		if (networkComponent.IsValid() && networkComponent.HasAuthority() && IsTooFarAwayFromPlayers())
		{
			GetEntity<RigidBody3DEntity>().QueueFree();
		}
	}

	private bool IsTooFarAwayFromPlayers()
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (!root.IsValid())
		{
			return false;
		}
		if (!PlayerManager.Instance.IsValid())
		{
			return false;
		}
		List<Player> players = PlayerManager.Instance.GetAllPlayer();
		if (players.Count == 0)
		{
			return false;
		}
		foreach (Player player in players)
		{
			if (player.IsValid() && player.GlobalPosition.DistanceSquaredTo(root.GlobalPosition) <= Distance * Distance)
			{
				return false;
			}
		}
		return true;
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.DespawnWhenTooFarAwayComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
