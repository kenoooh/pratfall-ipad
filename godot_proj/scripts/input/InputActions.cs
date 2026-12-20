using System.Collections.Generic;
using Godot;

public static class InputActions
{
	public static readonly string[] IgnoreActionNamesStartWith = new string[3] { "ui_", "debug_", "_" };

	public static readonly List<InputSettingsAction> CachedActionNames = new List<InputSettingsAction>(32);

	private static readonly List<InputEvent> TempMouseEvents = new List<InputEvent>(8);

	private static readonly Dictionary<string, string> InputActionNameOverrides = new Dictionary<string, string>
	{
		{ "primary_action", "Use / Eat (hold)" },
		{ "drop_item", "Drop / Throw (hold)" },
		{ "spectator_previous", "Spectate Previous Player" },
		{ "spectator_next", "Spectate Next Player" },
		{ "catch", "Catch (hold)" },
		{ "ping", "Ping A Point" },
		{ "honk", "Squeeze Dog Toy" },
		{ "throw_flare", "Throw Glowstick" }
	};

	public static (string, string)[] AllActions = new(string, string)[55]
	{
		("ui_accept", "Ui Accept"),
		("ui_cancel", "Ui Cancel"),
		("ui_focus_next", "Ui Focus Next"),
		("ui_focus_prev", "Ui Focus Prev"),
		("ui_left", "Ui Left"),
		("ui_right", "Ui Right"),
		("ui_up", "Ui Up"),
		("ui_down", "Ui Down"),
		("move_left", "Move Left"),
		("move_right", "Move Right"),
		("move_forward", "Move Forward"),
		("move_backward", "Move Backward"),
		("primary_action", "Primary Action"),
		("sprint", "Sprint"),
		("sprint_toggle", "Sprint Toggle"),
		("jump", "Jump"),
		("interact", "Interact"),
		("drop_item", "Drop Item"),
		("emote", "Emote"),
		("spectator_previous", "Spectator Previous"),
		("spectator_next", "Spectator Next"),
		("_rotate", " Rotate"),
		("_toggle_pause_menu", " Toggle Pause Menu"),
		("look_left", "Look Left"),
		("look_right", "Look Right"),
		("look_up", "Look Up"),
		("look_down", "Look Down"),
		("catch", "Catch"),
		("catch_toggle", "Catch Toggle"),
		("throw_flare", "Throw Flare"),
		("debug_toggle_freeflycam", "Debug Toggle Freeflycam"),
		("ui_listen_cancel", "Ui Listen Cancel"),
		("item_select_next", "Item Select Next"),
		("item_select_previous", "Item Select Previous"),
		("item_select_1", "Item Select 1"),
		("item_select_2", "Item Select 2"),
		("item_select_3", "Item Select 3"),
		("item_stash", "Item Stash"),
		("use_pickaxe", "Use Pickaxe"),
		("ping", "Ping"),
		("ui_reset_option", "Ui Reset Option"),
		("honk", "Honk"),
		("debug_toggle_hud", "Debug Toggle Hud"),
		("ui_reset_category_option", "Ui Reset Category Option"),
		("spectate_zoom_in", "Spectate Zoom In"),
		("spectate_zoom_out", "Spectate Zoom Out"),
		("debug_reload_level", "Debug Reload Level"),
		("ui_tab_next", "Ui Tab Next"),
		("ui_tab_prev", "Ui Tab Prev"),
		("ui_scroll_up", "Ui Scroll Up"),
		("ui_scroll_down", "Ui Scroll Down"),
		("push_to_talk", "Push To Talk"),
		("ui_accept_late_join", "Ui Accept Late Join"),
		("ui_decline_late_join", "Ui Decline Late Join"),
		("hide_hud", "Hide Hud")
	};

	public static readonly StringName UiAccept = new StringName("ui_accept");

	public static readonly StringName UiCancel = new StringName("ui_cancel");

	public static readonly StringName UiFocusNext = new StringName("ui_focus_next");

	public static readonly StringName UiFocusPrev = new StringName("ui_focus_prev");

	public static readonly StringName UiLeft = new StringName("ui_left");

	public static readonly StringName UiRight = new StringName("ui_right");

	public static readonly StringName UiUp = new StringName("ui_up");

	public static readonly StringName UiDown = new StringName("ui_down");

	public static readonly StringName MoveLeft = new StringName("move_left");

	public static readonly StringName MoveRight = new StringName("move_right");

	public static readonly StringName MoveForward = new StringName("move_forward");

	public static readonly StringName MoveBackward = new StringName("move_backward");

	public static readonly StringName PrimaryAction = new StringName("primary_action");

	public static readonly StringName Sprint = new StringName("sprint");

	public static readonly StringName SprintToggle = new StringName("sprint_toggle");

	public static readonly StringName Jump = new StringName("jump");

	public static readonly StringName Interact = new StringName("interact");

	public static readonly StringName DropItem = new StringName("drop_item");

	public static readonly StringName Emote = new StringName("emote");

	public static readonly StringName SpectatorPrevious = new StringName("spectator_previous");

	public static readonly StringName SpectatorNext = new StringName("spectator_next");

	public static readonly StringName Rotate = new StringName("_rotate");

	public static readonly StringName TogglePauseMenu = new StringName("_toggle_pause_menu");

	public static readonly StringName LookLeft = new StringName("look_left");

	public static readonly StringName LookRight = new StringName("look_right");

	public static readonly StringName LookUp = new StringName("look_up");

	public static readonly StringName LookDown = new StringName("look_down");

	public static readonly StringName Catch = new StringName("catch");

	public static readonly StringName CatchToggle = new StringName("catch_toggle");

	public static readonly StringName ThrowFlare = new StringName("throw_flare");

	public static readonly StringName DebugToggleFreeflycam = new StringName("debug_toggle_freeflycam");

	public static readonly StringName UiListenCancel = new StringName("ui_listen_cancel");

	public static readonly StringName ItemSelectNext = new StringName("item_select_next");

	public static readonly StringName ItemSelectPrevious = new StringName("item_select_previous");

	public static readonly StringName ItemSelect1 = new StringName("item_select_1");

	public static readonly StringName ItemSelect2 = new StringName("item_select_2");

	public static readonly StringName ItemSelect3 = new StringName("item_select_3");

	public static readonly StringName ItemStash = new StringName("item_stash");

	public static readonly StringName UsePickaxe = new StringName("use_pickaxe");

	public static readonly StringName Ping = new StringName("ping");

	public static readonly StringName UiResetOption = new StringName("ui_reset_option");

	public static readonly StringName Honk = new StringName("honk");

	public static readonly StringName DebugToggleHud = new StringName("debug_toggle_hud");

	public static readonly StringName UiResetCategoryOption = new StringName("ui_reset_category_option");

	public static readonly StringName SpectateZoomIn = new StringName("spectate_zoom_in");

	public static readonly StringName SpectateZoomOut = new StringName("spectate_zoom_out");

	public static readonly StringName DebugReloadLevel = new StringName("debug_reload_level");

	public static readonly StringName UiTabNext = new StringName("ui_tab_next");

	public static readonly StringName UiTabPrev = new StringName("ui_tab_prev");

	public static readonly StringName UiScrollUp = new StringName("ui_scroll_up");

	public static readonly StringName UiScrollDown = new StringName("ui_scroll_down");

	public static readonly StringName PushToTalk = new StringName("push_to_talk");

	public static readonly StringName UiAcceptLateJoin = new StringName("ui_accept_late_join");

	public static readonly StringName UiDeclineLateJoin = new StringName("ui_decline_late_join");

	public static readonly StringName HideHud = new StringName("hide_hud");

	public static void Setup()
	{
		CachedActionNames.Clear();
		for (int i = 0; i < AllActions.Length; i++)
		{
			string actionName = AllActions[i].Item1;
			StringName godotActioName = new StringName(actionName);
			StringName displayName = GetInputActionName(actionName);
			bool ignore = false;
			string[] ignoreActionNamesStartWith = IgnoreActionNamesStartWith;
			foreach (string ignoredPrefix in ignoreActionNamesStartWith)
			{
				if (actionName.StartsWith(ignoredPrefix))
				{
					ignore = true;
					break;
				}
			}
			if (!ignore)
			{
				CachedActionNames.Add(new InputSettingsAction(godotActioName, displayName));
			}
		}
	}

	public static StringName GetInputActionName(string inputActionName)
	{
		if (InputActionNameOverrides.TryGetValue(inputActionName, out var overrideName))
		{
			return new StringName(overrideName);
		}
		return new StringName(Helper.SnakeToTitle(inputActionName));
	}

	public static void RemoveAllMouseBindings()
	{
		(string, string)[] allActions = AllActions;
		for (int i = 0; i < allActions.Length; i++)
		{
			RemoveMouseBindings(new StringName(allActions[i].Item1));
		}
	}

	public static void SwapUiConfirmCancelJoypadButtons()
	{
		SwapJoypadButtonsAB(UiAccept);
		SwapJoypadButtonsAB(UiCancel);
	}

	private static void SwapJoypadButtonsAB(StringName actionName)
	{
		foreach (InputEvent item in InputMap.ActionGetEvents(actionName))
		{
			if (item is InputEventJoypadButton joypadButton && (joypadButton.ButtonIndex == JoyButton.A || joypadButton.ButtonIndex == JoyButton.B))
			{
				InputMap.ActionEraseEvent(actionName, joypadButton);
				InputMap.ActionAddEvent(actionName, new InputEventJoypadButton
				{
					Device = joypadButton.Device,
					Pressed = joypadButton.Pressed,
					ButtonIndex = (JoyButton)((joypadButton.ButtonIndex == JoyButton.A) ? 1 : 0)
				});
			}
		}
	}

	private static void RemoveMouseBindings(StringName actionName)
	{
		foreach (InputEvent inputEvent in InputMap.ActionGetEvents(actionName))
		{
			if (inputEvent is InputEventMouseButton)
			{
				TempMouseEvents.Add(inputEvent);
			}
		}
		foreach (InputEvent inputEvent2 in TempMouseEvents)
		{
			InputMap.ActionEraseEvent(actionName, inputEvent2);
		}
		TempMouseEvents.Clear();
	}
}
