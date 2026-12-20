using System;
using System.Collections.Generic;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ReviveOnKillComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public Node3D RespawnPoint;

	[Export(PropertyHint.None, "")]
	public int NewHealth = 50;

	[Export(PropertyHint.None, "")]
	public AudioClip NoBodyDeadSound;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		RegisterComponent();
		InteractableComponent interactable = Interactable;
		interactable.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			Node3D entity = GetEntity<Node3D>();
			if (Entity.NetworkComponent.HasAuthority())
			{
				if (GetRandomDeadPlayer() != null)
				{
					Entity.DeathComponent.Kill();
				}
				else
				{
					NoBodyDeadSound.Play(entity.GlobalPosition);
				}
			}
			else if (GetRandomDeadPlayer() == null)
			{
				NoBodyDeadSound.Play(entity.GlobalPosition);
			}
		});
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, (Action<ushort, NetworkComponent>)delegate(ushort health, NetworkComponent component)
		{
			if (health == 0)
			{
				Node3D entity = GetEntity<Node3D>();
				if (GetRandomDeadPlayer() == null)
				{
					NoBodyDeadSound.Play(entity.GlobalPosition);
				}
			}
		});
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				Vector3 pos = RespawnPoint.GlobalPosition;
				int health = NewHealth;
				WaitFrameJob.Create(delegate
				{
					if (this.IsValid())
					{
						ReviveRandomPlayer(pos, health);
					}
				}, 1uL);
			}
		});
	}

	private Player GetRandomDeadPlayer()
	{
		List<Player> deadPlayers = new List<Player>();
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.DeathComponent.IsDead())
			{
				deadPlayers.Add(player);
			}
		}
		if (deadPlayers.Count > 0)
		{
			return deadPlayers[GD.RandRange(0, deadPlayers.Count - 1)];
		}
		return null;
	}

	private bool ReviveRandomPlayer(Vector3 pos, int newHealth)
	{
		Player randomDeadPlayer = GetRandomDeadPlayer();
		if (randomDeadPlayer != null)
		{
			randomDeadPlayer.PlayerReviveComponent.RequestRevive(pos, newHealth, freeze: true, directRevive: false, playEffects: true, byStatue: true);
			return true;
		}
		return false;
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ReviveOnKillComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
