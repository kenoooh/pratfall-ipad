using Godot;

public partial class GameEventBus : Node
{
	public static GameEventBus Instance { get; private set; }

	public static event GameEventReceived OnGameEventReceived;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public void SendEvent<T>(GameplayTag tag, T gameEvent) where T : struct, IGameEvent
	{
		OnGameEventReceived?.Invoke(tag, gameEvent);
	}
}
