using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableWinComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float EndPanelDuration = 3f;

	[Export(PropertyHint.None, "")]
	public ResourceGroup StoryPanelsGroup;

	private bool _gameOverShown;

	private bool _isShowingPopup;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			DialogUIShowOptions options = new DialogUIShowOptions
			{
				Title = Localization.DialogRescueDogPopupTitleText,
				Message = Localization.DialogRescueDogPopupText,
				OkButtonText = Localization.DialogYesText,
				CancelButtonText = Localization.DialogNoText
			};
			_isShowingPopup = true;
			DialogUIViewController.Instance.Show(options, delegate(bool result)
			{
				if (this.IsValid())
				{
					_isShowingPopup = false;
					if (result)
					{
						TriggerGameEnd();
						Entity.NetworkComponent.SendEvent(145, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdTriggerGameEnd");
					}
				}
			});
		});
		InteractableComponent interactable2 = Interactable;
		interactable2.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable2.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			CheckForBallInInventories();
		});
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void CheckForBallInInventories()
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return;
		}
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (!player.IsValid() || !player.InventoryComponent.IsValid())
			{
				continue;
			}
			InventoryComponent inventory = player.InventoryComponent;
			for (int i = 0; i < inventory.SlotCount; i++)
			{
				IEntity interactable = inventory.GetInteractable(i) as IEntity;
				if (interactable.IsEntityValid() && interactable.InteractableUnlockDogBallAchievementComponent.IsValid())
				{
					interactable.InteractableUnlockDogBallAchievementComponent.TriggerUnlock();
				}
			}
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 115)
		{
			ShowGameOver();
		}
		if (eventId == 145)
		{
			TriggerGameEnd();
		}
	}

	private void TriggerGameEnd()
	{
		if (_gameOverShown)
		{
			return;
		}
		_gameOverShown = true;
		if (_isShowingPopup)
		{
			DialogUIViewController.Instance.OnCancelButtonClicked();
		}
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Win, new GameEvent());
		GameModeManager.Instance.OnGameModeEnd(success: true);
		Texture2D[] panels = StoryPanelsGroup.LoadAll<Texture2D>();
		StoryPanelUIController.Instance.ShowStoryPanels(panels, showControls: false);
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				StoryPanelUIController.Instance.Hide();
				if (Entity.NetworkComponent.HasAuthority())
				{
					ShowGameOver();
					Entity.NetworkComponent.SendEvent(115, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdGameOver");
				}
			}
		}, EndPanelDuration);
	}

	private void ShowGameOver()
	{
		WorldEntity.Instance.GameHasEnded = true;
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Finish_Game, new GameEvent());
		GameOverUIController.Instance.Show(success: true);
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
		return ComponentType.InteractableWinComponent;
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
