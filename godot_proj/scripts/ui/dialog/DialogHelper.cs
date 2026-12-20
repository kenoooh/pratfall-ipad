using System;

public static class DialogHelper
{
	public static void ShowQuitGameDialog()
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.DialogQuitTitleText,
			Message = Localization.DialogQuitText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogNoText,
			StayOpenOnOk = true
		};
		DialogUIViewController.Instance.Show(options, delegate(bool result)
		{
			if (result)
			{
				Network.Instance.Shutdown(NetworkShutdownReason.LeavingGame);
				Game.Quit();
			}
		});
	}

	public static void ShowBackToMainMenuDialog()
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.DialogBackToMainMenuTitleText,
			Message = Localization.DialogBackToMainMenuText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogNoText,
			StayOpenOnOk = true
		};
		DialogUIViewController.Instance.Show(options, delegate(bool result)
		{
			if (result)
			{
				Network.Instance.Shutdown(NetworkShutdownReason.LeavingLobby);
			}
		});
	}

	public static void ShowBackToParkDialog(Action onGoBack = null)
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.DialogBackToParkTitleText,
			Message = Localization.DialogBackToParkDescriptionText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogNoText,
			StayOpenOnOk = false
		};
		DialogUIViewController.Instance.Show(options, delegate(bool result)
		{
			if (result)
			{
				onGoBack?.Invoke();
				GameEventBus.Instance.SendEvent(GameplayTags.Game_Restart, new GameEvent<bool>(value: false));
				Network.EventManager.SendEvent(117, new NetworkEventBool(value: false), NetworkMessageSendOption.Reliable, "Constants.EventIdGameRestart");
				LoadingScreenManager.Instance.ShowLoadingScreen(animated: true, delegate
				{
					if (LevelManager.Instance.IsValid())
					{
						LevelManager.Instance.RequestLevelLoad(0);
					}
				});
			}
		});
	}
}
