using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerDropAdvantageComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float AdvantageDistance = 70f;

	[Export(PropertyHint.None, "")]
	public float DisadvantageDistance = 70f;

	private NetworkVarInt _currentAdvantage = new NetworkVarInt();

	private double _currentTimer;

	private IEntity __internalEntity;

	public DropType DropType => (DropType)_currentAdvantage.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentAdvantage);
		_currentAdvantage.OnValueChanged += delegate
		{
			Entity.NetworkComponent.HasAuthority();
		};
	}

	public override void _Process(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentTimer += delta;
			if (_currentTimer > 5.0)
			{
				_currentTimer = 0.0;
				_currentAdvantage.Value = (int)GetCurrentAdvantage();
			}
		}
	}

	private DropType GetCurrentAdvantage()
	{
		if (GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig gamemode = GameModeManager.Instance.GetCurrentMode();
			if (gamemode.IsValid() && gamemode.ModeType == GameModeType.Speedrun)
			{
				return DropType.Normal;
			}
		}
		List<Player> players = PlayerManager.Instance.GetAllPlayer();
		if (players.Count == 1)
		{
			return DropType.Normal;
		}
		int validPlayerCount = 0;
		foreach (Player player in players)
		{
			if (player != Player.LocalPlayer && !player.DeathComponent.IsDead())
			{
				validPlayerCount++;
			}
		}
		if (validPlayerCount == 0)
		{
			return DropType.Normal;
		}
		bool isLowestPlayer = true;
		bool isHighestPlayer = true;
		foreach (Player player2 in players)
		{
			if (player2 != Player.LocalPlayer && !player2.DeathComponent.IsDead())
			{
				if (player2.GlobalPosition.Y < Player.LocalPlayer.GlobalPosition.Y)
				{
					isLowestPlayer = false;
				}
				if (player2.GlobalPosition.Y > Player.LocalPlayer.GlobalPosition.Y)
				{
					isHighestPlayer = false;
				}
			}
		}
		float distanceToNearestPlayer = float.MaxValue;
		foreach (Player player3 in players)
		{
			if (player3 != Player.LocalPlayer && !player3.DeathComponent.IsDead())
			{
				float dist = Mathf.Abs(player3.GlobalPosition.Y - Player.LocalPlayer.GlobalPosition.Y);
				if (dist < distanceToNearestPlayer)
				{
					distanceToNearestPlayer = dist;
				}
			}
		}
		if (isLowestPlayer && distanceToNearestPlayer > DisadvantageDistance)
		{
			return DropType.Disadvantage;
		}
		if (isHighestPlayer && distanceToNearestPlayer > AdvantageDistance)
		{
			return DropType.Advantage;
		}
		return DropType.Normal;
	}

	public static float GetLowestNonDeadPlayerY()
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return 0f;
		}
		List<Player> allPlayer = PlayerManager.Instance.GetAllPlayer();
		float lowestY = 0f;
		foreach (Player player in allPlayer)
		{
			if (player.IsValid() && !player.DeathComponent.IsDead())
			{
				lowestY = Mathf.Min(lowestY, player.GlobalPosition.Y);
			}
		}
		return lowestY;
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
		return ComponentType.PlayerDropAdvantageComponent;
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
