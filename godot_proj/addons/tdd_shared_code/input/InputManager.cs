using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class InputManager : Node
{
	public static InputManager Instance;

	public static Action<bool> OnCurrentControllerConnectionChanged;

	public static Action<InputSource> OnLastInputSourceChanged;

	private static readonly List<object> CursorShowRequests = new List<object>(8);

	private static InputSource _lastInputSource;

	private static InputType _lastInputType;

	private static string _lastDeviceName;

	private static readonly (string[] Keywords, InputSource Source)[] GamepadProfiles = new(string[], InputSource)[4]
	{
		(new string[3] { "xbox", "xinput", "x-input" }, InputSource.Xbox),
		(new string[2] { "dualsense", "ps5" }, InputSource.DualSense),
		(new string[2] { "dualshock", "ps4" }, InputSource.DualShock),
		(new string[3] { "switch", "joy-con", "pro controller" }, InputSource.Switch)
	};

	public static float JoypadDeadzone { get; set; } = 0.15f;

	public static bool CheckGamepadType { get; set; } = true;

	public static InputSource OverrideInputSource { get; set; } = InputSource.None;

	public static InputSource FallbackGamepadInputSource { get; set; } = InputSource.Xbox;

	public static InputSource LastInputSource
	{
		get
		{
			if (OverrideInputSource == InputSource.None)
			{
				return _lastInputSource;
			}
			return OverrideInputSource;
		}
	}

	public static InputType OverrideInputType { get; set; } = InputType.None;

	public static InputType LastInputType
	{
		get
		{
			if (OverrideInputType == InputType.None)
			{
				return _lastInputType;
			}
			return OverrideInputType;
		}
	}

	public static int LastDeviceId { get; private set; } = -1;

	public static string LastDeviceName => _lastDeviceName;

	public static bool IsCursorVisible { get; private set; } = true;

	public static int CursorShowRequestsCount => CursorShowRequests.Count;

	public override void _EnterTree()
	{
		base._EnterTree();
		Input.JoyConnectionChanged += InputOnJoyConnectionChanged;
	}

	public override void _Ready()
	{
		Instance = this;
		base.ProcessMode = ProcessModeEnum.Always;
		if (Game.Platform.IsConsole())
		{
			SetLastInputSource(FallbackGamepadInputSource);
			_lastInputType = InputType.Gamepad;
		}
		else if (Game.Platform.IsMobile())
		{
			SetLastInputSource(InputSource.Touch);
			_lastInputType = InputType.Touch;
		}
		else if (Game.Platform.IsHandheld())
		{
			SetLastInputSource(InputSource.SteamDeck);
			_lastInputType = InputType.Gamepad;
		}
		else
		{
			SetLastInputSource(InputSource.Keyboard);
			_lastInputType = InputType.KeyboardAndMouse;
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Input.JoyConnectionChanged -= InputOnJoyConnectionChanged;
	}

	private void InputOnJoyConnectionChanged(long device, bool connected)
	{
		if (LastDeviceId == device)
		{
			_lastDeviceName = null;
			OnCurrentControllerConnectionChanged?.Invoke(connected);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (CursorShowRequests.Count > 0)
		{
			CheckIfCursorShowRequestsAreValid();
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (inputEvent is InputEventKey keyEvent)
		{
			if (keyEvent.Pressed && !keyEvent.Echo)
			{
				_lastInputType = InputType.KeyboardAndMouse;
				SetLastInputSource(InputSource.Keyboard);
			}
			return;
		}
		if (!Game.IsRunningOnMobile && (long)inputEvent.Device != -1)
		{
			if (inputEvent is InputEventMouseButton mouseButton)
			{
				if (mouseButton.Pressed)
				{
					_lastInputType = InputType.KeyboardAndMouse;
					SetLastInputSource(InputSource.Mouse);
				}
				return;
			}
			if (inputEvent is InputEventMouseMotion { Relative: var relative })
			{
				if (relative.LengthSquared() > 0.0001f)
				{
					_lastInputType = InputType.KeyboardAndMouse;
					SetLastInputSource(InputSource.Mouse);
				}
				return;
			}
		}
		if (inputEvent is InputEventJoypadButton joyButton)
		{
			if (joyButton.Pressed)
			{
				_lastInputType = InputType.Gamepad;
				SetLastInputSourceToGamepad();
				SetDeviceId(joyButton.Device);
			}
		}
		else if (inputEvent is InputEventJoypadMotion joyMotion)
		{
			if (Mathf.Abs(joyMotion.AxisValue) >= JoypadDeadzone)
			{
				_lastInputType = InputType.Gamepad;
				SetLastInputSourceToGamepad();
				SetDeviceId(joyMotion.Device);
			}
		}
		else if (inputEvent is InputEventScreenTouch || inputEvent is InputEventScreenDrag)
		{
			if (Game.Platform.IsSupportingTouchInput())
			{
				_lastInputType = InputType.Touch;
				SetLastInputSource(InputSource.Touch);
			}
			else if (!Game.Platform.IsConsole())
			{
				_lastInputType = InputType.KeyboardAndMouse;
				SetLastInputSource(InputSource.Mouse);
			}
		}
	}

	private void SetLastInputSource(InputSource source)
	{
		if (_lastInputSource != source)
		{
			_lastInputSource = source;
			UpdateCursorMode();
			OnLastInputSourceChanged?.Invoke(source);
		}
	}

	private void SetLastInputSourceToGamepad()
	{
		if (CheckGamepadType)
		{
			if (_lastDeviceName == null)
			{
				_lastDeviceName = Input.GetJoyName(LastDeviceId);
			}
			InputSource inputSource = GetGamepadType(_lastDeviceName);
			SetLastInputSource(inputSource);
		}
		else
		{
			SetLastInputSource(FallbackGamepadInputSource);
		}
	}

	private void SetDeviceId(int deviceId)
	{
		if (LastDeviceId != deviceId)
		{
			LastDeviceId = deviceId;
			_lastDeviceName = null;
			SetLastInputSourceToGamepad();
		}
	}

	private static InputSource GetGamepadType(string deviceName)
	{
		if (Game.Platform.IsHandheld())
		{
			return InputSource.SteamDeck;
		}
		if (!string.IsNullOrEmpty(deviceName))
		{
			(string[], InputSource)[] gamepadProfiles = GamepadProfiles;
			for (int i = 0; i < gamepadProfiles.Length; i++)
			{
				(string[], InputSource) profile = gamepadProfiles[i];
				string[] item = profile.Item1;
				foreach (string keyword in item)
				{
					if (deviceName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
					{
						return profile.Item2;
					}
				}
			}
		}
		return FallbackGamepadInputSource;
	}

	public void RequestShowCursor(object requester)
	{
		if (!CursorShowRequests.Contains(requester))
		{
			CursorShowRequests.Add(requester);
			UpdateCursorMode();
		}
	}

	public void ReleaseShowCursor(object requester)
	{
		if (CursorShowRequests.Remove(requester))
		{
			UpdateCursorMode();
		}
	}

	public void RefreshCursorMode()
	{
		UpdateCursorMode();
	}

	private void CheckIfCursorShowRequestsAreValid()
	{
		bool changed = false;
		for (int i = CursorShowRequests.Count - 1; i >= 0; i--)
		{
			if (!(CursorShowRequests[i] is GodotObject godotObject) || !godotObject.IsValid())
			{
				CursorShowRequests.RemoveAt(i);
				changed = true;
			}
		}
		if (changed)
		{
			UpdateCursorMode();
		}
	}

	private void UpdateCursorMode()
	{
		if (!DisplayServer.HasFeature(DisplayServer.Feature.Mouse))
		{
			IsCursorVisible = CursorShowRequests.Count > 0;
			return;
		}
		if (LastInputType != InputType.Gamepad)
		{
			if (CursorShowRequests.Count > 0)
			{
				Input.SetMouseMode(Input.MouseModeEnum.Visible);
			}
			else
			{
				Input.SetMouseMode(Input.MouseModeEnum.Captured);
			}
		}
		else
		{
			Input.SetMouseMode(Input.MouseModeEnum.Hidden);
		}
		IsCursorVisible = CursorShowRequests.Count > 0;
	}

	public static bool IsLastInputSourceKeyboardOrMouse()
	{
		return IsInputSourceKeyboardOrMouse(LastInputSource);
	}

	public static bool IsLastInputSourceGamepad()
	{
		return IsInputSourceGamepad(LastInputSource);
	}

	public static bool IsLastInputSourceTouch()
	{
		return IsInputSourceTouch(LastInputSource);
	}

	public static bool IsInputSourceKeyboardOrMouse(InputSource source)
	{
		if (source != InputSource.Keyboard)
		{
			return source == InputSource.Mouse;
		}
		return true;
	}

	public static bool IsInputSourceGamepad(InputSource source)
	{
		if ((uint)(source - 3) <= 4u)
		{
			return true;
		}
		return false;
	}

	public static bool IsInputSourceTouch(InputSource source)
	{
		if (!Game.Platform.IsSupportingTouchInput())
		{
			return false;
		}
		return source == InputSource.Touch;
	}
}
