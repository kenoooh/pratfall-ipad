using Godot;

[RequireComponent<PlayerAnimationComponent>]
[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class EmoteComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public string[] EmoteAnimations;

	private NetworkEmoteEvent _emoteEvent;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		Network.EventManager.OnNetworkEventReceived += OnNetworkEventReceived;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Network.EventManager.OnNetworkEventReceived -= OnNetworkEventReceived;
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 101)
		{
			NetworkEmoteEvent emoteEvent = eventData.GetEvent<NetworkEmoteEvent>();
			emoteEvent.NetPath.GetNode<EmoteComponent>().PlayEmote(emoteEvent.Emote);
		}
	}

	public void PlayEmote(string emote)
	{
		Entity.PlayerAnimationComponent.PlayEmoteAnimationOneShot(emote);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (Entity.NetworkComponent.HasAuthority() && Input.IsActionJustPressed(InputActions.Emote) && !InputHelper.IsTrailerCameraActive())
		{
			string randomEmoteAnimation = EmoteAnimations[GD.Randi() % EmoteAnimations.Length];
			_emoteEvent.NetPath = new NetworkPath(this, Entity.NetworkComponent);
			_emoteEvent.Emote = randomEmoteAnimation;
			Network.EventManager.SendEvent(101, _emoteEvent, NetworkMessageSendOption.Reliable, "Constants.EventIdEmote");
			PlayEmote(randomEmoteAnimation);
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.EmoteComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
