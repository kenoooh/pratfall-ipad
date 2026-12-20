#define QH_CRASH_REPORTER_ENABLED
#define INCLUDE_LOGGING
using System;
using System.Text.Json;
using Godot;

public static class SettingsManager
{
	public static Action OnSettingsSaved;

	private const int CurrentVersion = 2;

	private const string SettingsFilePath = "user://game_settings.json";

	private const string OldSettingsFilePath = "user://save_data/settings.json";

	public static readonly bool ShowTestSettings;

	public static SettingsFile Current;

	public static Window RootWindow;

	private static bool _isSaving;

	public static bool IsReady { get; private set; }

	public static void Setup(Window rootWindow)
	{
		IsReady = true;
		RootWindow = rootWindow;
		MigrateOldSettingsFileToNewPath();
	}

	public static void Shutdown()
	{
		IsReady = false;
	}

	public static void LoadSettings(bool applySettings = true, Action<SettingsFile, SettingsFileType> onComplete = null)
	{
		bool isFirstLoad = Current == null;
		SettingsFileType settingsFileType = SettingsFileType.LoadedSettings;
		if (BenchmarkMode.IsRequested())
		{
			Current = new SettingsFile();
			if (applySettings)
			{
				Current.Apply(isFirstLoad);
			}
			onComplete?.Invoke(Current, settingsFileType);
			return;
		}
		if (FileAccess.FileExists("user://game_settings.json"))
		{
			try
			{
				using FileAccess file = FileAccess.Open("user://game_settings.json", FileAccess.ModeFlags.Read);
				if (file != null)
				{
					Current = JsonSerializer.Deserialize(file.GetAsText(), SettingsFileSourceGenerationContext.Default.SettingsFile);
				}
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
				Current = new SettingsFile();
				SaveSettings();
				settingsFileType = SettingsFileType.CreatedSettings;
			}
		}
		if (settingsFileType == SettingsFileType.LoadedSettings && Current != null)
		{
			MigrateSettings(Current);
		}
		if (Current == null)
		{
			Current = new SettingsFile();
			QualityPresets.ApplyRecommendedOnFirstStart(Current.Video);
			SaveSettings();
			settingsFileType = SettingsFileType.CreatedSettings;
		}
		QualityPresets.RestoreMobileMeasurement(Current.Video);
		ResetTestSettings(Current);
		if (applySettings)
		{
			Current.Apply(isFirstLoad);
		}
		onComplete?.Invoke(Current, settingsFileType);
	}

	public static void SaveSettings(float saveWaitTime = 3f)
	{
		if (Current == null)
		{
			Current = new SettingsFile();
		}
		if (_isSaving || BenchmarkMode.IsRequested())
		{
			return;
		}
		_isSaving = true;
		WaitJob.Create(delegate
		{
			_isSaving = false;
			Current.Version = 2;
			Current.GameVersion = Game.Version.GetVersionNumber();
			try
			{
				string text = JsonSerializer.Serialize(Current, SettingsFileSourceGenerationContext.Default.SettingsFile);
				using FileAccess fileAccess = FileAccess.Open("user://game_settings.json", FileAccess.ModeFlags.Write);
				fileAccess?.StoreString(text);
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			OnSettingsSaved?.Invoke();
		}, saveWaitTime);
	}

	public static bool PeekIsAnalyticsEnabled()
	{
		try
		{
			if (!FileAccess.FileExists("user://game_settings.json"))
			{
				return false;
			}
			using FileAccess file = FileAccess.Open("user://game_settings.json", FileAccess.ModeFlags.Read);
			if (file == null)
			{
				return false;
			}
			using JsonDocument document = JsonDocument.Parse(file.GetAsText(), new JsonDocumentOptions
			{
				AllowTrailingCommas = true,
				CommentHandling = JsonCommentHandling.Skip
			});
			if (!TryGetPropertyIgnoreCase(document.RootElement, "General", out var general))
			{
				return false;
			}
			if (!TryGetPropertyIgnoreCase(general, "IsAnalyticsEnabled", out var isEnabled))
			{
				return false;
			}
			return isEnabled.ValueKind == JsonValueKind.True;
		}
		catch
		{
			return false;
		}
	}

	private static bool TryGetPropertyIgnoreCase(JsonElement element, string name, out JsonElement value)
	{
		value = default(JsonElement);
		if (element.ValueKind != JsonValueKind.Object)
		{
			return false;
		}
		foreach (JsonProperty property in element.EnumerateObject())
		{
			if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				value = property.Value;
				return true;
			}
		}
		return false;
	}

	private static void ResetTestSettings(SettingsFile settings)
	{
		if (!ShowTestSettings && (Game.Platform.IsConsole() || Game.Platform.IsMobile()))
		{
			InputSettings input = settings.Input;
			InputSettings defaults = InputSettings.Defaults;
			input.CameraResponse = defaults.CameraResponse;
			input.CameraAcceleration = defaults.CameraAcceleration;
		}
	}

	private static void MigrateSettings(SettingsFile settings)
	{
		if (settings.Version < 2)
		{
			if (settings.Version < 2)
			{
				MigrateToVersion2(settings);
			}
			settings.Version = 2;
			SaveSettings();
			Log.Always($"Migrated settings to version {2}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\settings\\SettingsManager.cs", 320);
		}
	}

	private static void MigrateToVersion2(SettingsFile settings)
	{
		PinGamepadButton(settings.Input, "catch", JoyButton.LeftShoulder);
		PinGamepadButton(settings.Input, "catch_toggle", JoyButton.Invalid);
		PinGamepadButton(settings.Input, "throw_flare", JoyButton.B);
		PinGamepadButton(settings.Input, "ping", JoyButton.RightStick);
	}

	private static void PinGamepadButton(InputSettings input, string actionName, JoyButton button)
	{
		InputSettingsKeyRemapping target = null;
		foreach (InputSettingsKeyRemapping remapping in input.InputActions)
		{
			if (remapping.ActionName == actionName)
			{
				target = remapping;
				break;
			}
		}
		if (target == null)
		{
			target = new InputSettingsKeyRemapping
			{
				ActionName = actionName
			};
			input.InputActions.Add(target);
		}
		if (!target.HasGamepadButtonOverride)
		{
			target.HasGamepadButtonOverride = true;
			target.GamepadButton = ((button != JoyButton.Invalid) ? new InputSettingsKeyRemapping_JoypadButton
			{
				ButtonIndex = button
			} : null);
		}
	}

	private static void MigrateOldSettingsFileToNewPath()
	{
		if (!FileAccess.FileExists("user://save_data/settings.json"))
		{
			return;
		}
		try
		{
			Error error = DirAccess.RenameAbsolute("user://save_data/settings.json", "user://game_settings.json");
			if (error == Error.Ok)
			{
				Log.Always("Migrated old settings file to new path", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\settings\\SettingsManager.cs", 371);
				return;
			}
			Log.Error($"Failed to migrate old settings file to new path: {error}", null, "C:\\Dev\\pratfall\\Project\\scripts\\settings\\SettingsManager.cs", 375);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}
}
