using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Godot;

[JsonSourceGenerationOptions(WriteIndented = true, AllowTrailingCommas = true, ReadCommentHandling = JsonCommentHandling.Skip, PropertyNameCaseInsensitive = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(SettingsFile))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.15.2217")]
internal class SettingsFileSourceGenerationContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<float>? _Single;

	private JsonTypeInfo<AnisotropicFiltering>? _AnisotropicFiltering;

	private JsonTypeInfo<Antialiasing>? _Antialiasing;

	private JsonTypeInfo<AudioSettings>? _AudioSettings;

	private JsonTypeInfo<ButtonPromptStyle>? _ButtonPromptStyle;

	private JsonTypeInfo<CameraResponseCurve>? _CameraResponseCurve;

	private JsonTypeInfo<DoubleTapMode>? _DoubleTapMode;

	private JsonTypeInfo<EffectQuality>? _EffectQuality;

	private JsonTypeInfo<FoliageDensity>? _FoliageDensity;

	private JsonTypeInfo<GeneralSettings>? _GeneralSettings;

	private JsonTypeInfo<GlowQuality>? _GlowQuality;

	private JsonTypeInfo<JoyAxis>? _JoyAxis;

	private JsonTypeInfo<JoyButton>? _JoyButton;

	private JsonTypeInfo<Key>? _Key;

	private JsonTypeInfo<KeyLocation>? _KeyLocation;

	private JsonTypeInfo<MouseButton>? _MouseButton;

	private JsonTypeInfo<MouseButtonMask>? _MouseButtonMask;

	private JsonTypeInfo<InputSettings>? _InputSettings;

	private JsonTypeInfo<InputSettingsKeyRemapping>? _InputSettingsKeyRemapping;

	private JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton>? _InputSettingsKeyRemapping_JoypadButton;

	private JsonTypeInfo<InputSettingsKeyRemapping_Key>? _InputSettingsKeyRemapping_Key;

	private JsonTypeInfo<JoyConMouseMode>? _JoyConMouseMode;

	private JsonTypeInfo<LobbyVisibilityMode>? _LobbyVisibilityMode;

	private JsonTypeInfo<MeshDetail>? _MeshDetail;

	private JsonTypeInfo<NameTagSize>? _NameTagSize;

	private JsonTypeInfo<NetworkVoiceActivationMode>? _NetworkVoiceActivationMode;

	private JsonTypeInfo<PlayerLightShadows>? _PlayerLightShadows;

	private JsonTypeInfo<SettingsFile>? _SettingsFile;

	private JsonTypeInfo<ShadowQuality>? _ShadowQuality;

	private JsonTypeInfo<List<InputSettingsKeyRemapping>>? _ListInputSettingsKeyRemapping;

	private JsonTypeInfo<VideoSettings>? _VideoSettings;

	private JsonTypeInfo<WindowMode>? _WindowMode;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<long>? _Int64;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<uint>? _UInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		AllowTrailingCommas = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		NumberHandling = JsonNumberHandling.AllowReadingFromString,
		PropertyNameCaseInsensitive = true,
		ReadCommentHandling = JsonCommentHandling.Skip,
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_OutputDeviceName = JsonEncodedText.Encode("OutputDeviceName");

	private static readonly JsonEncodedText PropName_MasterVolumeLinear = JsonEncodedText.Encode("MasterVolumeLinear");

	private static readonly JsonEncodedText PropName_MusicVolumeLinear = JsonEncodedText.Encode("MusicVolumeLinear");

	private static readonly JsonEncodedText PropName_EnvironmentVolumeLinear = JsonEncodedText.Encode("EnvironmentVolumeLinear");

	private static readonly JsonEncodedText PropName_VoiceVolumeLinear = JsonEncodedText.Encode("VoiceVolumeLinear");

	private static readonly JsonEncodedText PropName_EffectsVolumeLinear = JsonEncodedText.Encode("EffectsVolumeLinear");

	private static readonly JsonEncodedText PropName_UiVolumeLinear = JsonEncodedText.Encode("UiVolumeLinear");

	private static readonly JsonEncodedText PropName_IsVoiceChatEnabled = JsonEncodedText.Encode("IsVoiceChatEnabled");

	private static readonly JsonEncodedText PropName_IsDenoiserEnabled = JsonEncodedText.Encode("IsDenoiserEnabled");

	private static readonly JsonEncodedText PropName_VoiceActivationMode = JsonEncodedText.Encode("VoiceActivationMode");

	private static readonly JsonEncodedText PropName_VoiceDeviceName = JsonEncodedText.Encode("VoiceDeviceName");

	private static readonly JsonEncodedText PropName_LobbyVisibility = JsonEncodedText.Encode("LobbyVisibility");

	private static readonly JsonEncodedText PropName_AllowCrossplay = JsonEncodedText.Encode("AllowCrossplay");

	private static readonly JsonEncodedText PropName_EosForceRelay = JsonEncodedText.Encode("EosForceRelay");

	private static readonly JsonEncodedText PropName_Locale = JsonEncodedText.Encode("Locale");

	private static readonly JsonEncodedText PropName_UseMetricUnits = JsonEncodedText.Encode("UseMetricUnits");

	private static readonly JsonEncodedText PropName_CameraFov = JsonEncodedText.Encode("CameraFov");

	private static readonly JsonEncodedText PropName_ScreenshakeIntensity = JsonEncodedText.Encode("ScreenshakeIntensity");

	private static readonly JsonEncodedText PropName_VibrationIntensity = JsonEncodedText.Encode("VibrationIntensity");

	private static readonly JsonEncodedText PropName_NameTagSize = JsonEncodedText.Encode("NameTagSize");

	private static readonly JsonEncodedText PropName_ButtonPromptStyle = JsonEncodedText.Encode("ButtonPromptStyle");

	private static readonly JsonEncodedText PropName_IsAnalyticsEnabled = JsonEncodedText.Encode("IsAnalyticsEnabled");

	private static readonly JsonEncodedText PropName_InputActions = JsonEncodedText.Encode("InputActions");

	private static readonly JsonEncodedText PropName_MouseSensitivity = JsonEncodedText.Encode("MouseSensitivity");

	private static readonly JsonEncodedText PropName_GamepadCameraSensitivity = JsonEncodedText.Encode("GamepadCameraSensitivity");

	private static readonly JsonEncodedText PropName_VerticalCameraSensitivity = JsonEncodedText.Encode("VerticalCameraSensitivity");

	private static readonly JsonEncodedText PropName_CameraResponse = JsonEncodedText.Encode("CameraResponse");

	private static readonly JsonEncodedText PropName_CameraAcceleration = JsonEncodedText.Encode("CameraAcceleration");

	private static readonly JsonEncodedText PropName_StickDeadzone = JsonEncodedText.Encode("StickDeadzone");

	private static readonly JsonEncodedText PropName_TouchCameraSensitivity = JsonEncodedText.Encode("TouchCameraSensitivity");

	private static readonly JsonEncodedText PropName_InvertXAxis = JsonEncodedText.Encode("InvertXAxis");

	private static readonly JsonEncodedText PropName_InvertYAxis = JsonEncodedText.Encode("InvertYAxis");

	private static readonly JsonEncodedText PropName_AutoOpenChest = JsonEncodedText.Encode("AutoOpenChest");

	private static readonly JsonEncodedText PropName_DoubleTapMode = JsonEncodedText.Encode("DoubleTapMode");

	private static readonly JsonEncodedText PropName_TouchLayout = JsonEncodedText.Encode("TouchLayout");

	private static readonly JsonEncodedText PropName_JoyConMouse = JsonEncodedText.Encode("JoyConMouse");

	private static readonly JsonEncodedText PropName_JoyConMouseSensitivity = JsonEncodedText.Encode("JoyConMouseSensitivity");

	private static readonly JsonEncodedText PropName_ActionName = JsonEncodedText.Encode("ActionName");

	private static readonly JsonEncodedText PropName_Key = JsonEncodedText.Encode("Key");

	private static readonly JsonEncodedText PropName_HasKeyOverride = JsonEncodedText.Encode("HasKeyOverride");

	private static readonly JsonEncodedText PropName_GamepadButton = JsonEncodedText.Encode("GamepadButton");

	private static readonly JsonEncodedText PropName_HasGamepadButtonOverride = JsonEncodedText.Encode("HasGamepadButtonOverride");

	private static readonly JsonEncodedText PropName_ButtonIndex = JsonEncodedText.Encode("ButtonIndex");

	private static readonly JsonEncodedText PropName_Axis = JsonEncodedText.Encode("Axis");

	private static readonly JsonEncodedText PropName_MouseButton = JsonEncodedText.Encode("MouseButton");

	private static readonly JsonEncodedText PropName_MouseButtonMask = JsonEncodedText.Encode("MouseButtonMask");

	private static readonly JsonEncodedText PropName_Keycode = JsonEncodedText.Encode("Keycode");

	private static readonly JsonEncodedText PropName_PhysicalKeycode = JsonEncodedText.Encode("PhysicalKeycode");

	private static readonly JsonEncodedText PropName_KeyLabel = JsonEncodedText.Encode("KeyLabel");

	private static readonly JsonEncodedText PropName_Unicode = JsonEncodedText.Encode("Unicode");

	private static readonly JsonEncodedText PropName_Location = JsonEncodedText.Encode("Location");

	private static readonly JsonEncodedText PropName_CommandOrControlAutoremap = JsonEncodedText.Encode("CommandOrControlAutoremap");

	private static readonly JsonEncodedText PropName_AltPressed = JsonEncodedText.Encode("AltPressed");

	private static readonly JsonEncodedText PropName_ShiftPressed = JsonEncodedText.Encode("ShiftPressed");

	private static readonly JsonEncodedText PropName_CtrlPressed = JsonEncodedText.Encode("CtrlPressed");

	private static readonly JsonEncodedText PropName_MetaPressed = JsonEncodedText.Encode("MetaPressed");

	private static readonly JsonEncodedText PropName_Version = JsonEncodedText.Encode("Version");

	private static readonly JsonEncodedText PropName_GameVersion = JsonEncodedText.Encode("GameVersion");

	private static readonly JsonEncodedText PropName_General = JsonEncodedText.Encode("General");

	private static readonly JsonEncodedText PropName_Video = JsonEncodedText.Encode("Video");

	private static readonly JsonEncodedText PropName_Audio = JsonEncodedText.Encode("Audio");

	private static readonly JsonEncodedText PropName_Input = JsonEncodedText.Encode("Input");

	private static readonly JsonEncodedText PropName_WindowMode = JsonEncodedText.Encode("WindowMode");

	private static readonly JsonEncodedText PropName_VSync = JsonEncodedText.Encode("VSync");

	private static readonly JsonEncodedText PropName_MaxFps = JsonEncodedText.Encode("MaxFps");

	private static readonly JsonEncodedText PropName_VSyncInterval = JsonEncodedText.Encode("VSyncInterval");

	private static readonly JsonEncodedText PropName_ResolutionScaleFactor = JsonEncodedText.Encode("ResolutionScaleFactor");

	private static readonly JsonEncodedText PropName_DynamicResolution = JsonEncodedText.Encode("DynamicResolution");

	private static readonly JsonEncodedText PropName_UIScale = JsonEncodedText.Encode("UIScale");

	private static readonly JsonEncodedText PropName_Brightness = JsonEncodedText.Encode("Brightness");

	private static readonly JsonEncodedText PropName_ShadowQuality = JsonEncodedText.Encode("ShadowQuality");

	private static readonly JsonEncodedText PropName_Antialiasing = JsonEncodedText.Encode("Antialiasing");

	private static readonly JsonEncodedText PropName_FoliageDensity = JsonEncodedText.Encode("FoliageDensity");

	private static readonly JsonEncodedText PropName_EnableLightForPackages = JsonEncodedText.Encode("EnableLightForPackages");

	private static readonly JsonEncodedText PropName_AnimationLod = JsonEncodedText.Encode("AnimationLod");

	private static readonly JsonEncodedText PropName_HighFrameRate = JsonEncodedText.Encode("HighFrameRate");

	private static readonly JsonEncodedText PropName_PerformanceOverlayLevel = JsonEncodedText.Encode("PerformanceOverlayLevel");

	private static readonly JsonEncodedText PropName_Glow = JsonEncodedText.Encode("Glow");

	private static readonly JsonEncodedText PropName_AmbientOcclusion = JsonEncodedText.Encode("AmbientOcclusion");

	private static readonly JsonEncodedText PropName_VolumetricFog = JsonEncodedText.Encode("VolumetricFog");

	private static readonly JsonEncodedText PropName_PlayerLightShadows = JsonEncodedText.Encode("PlayerLightShadows");

	private static readonly JsonEncodedText PropName_MeshDetail = JsonEncodedText.Encode("MeshDetail");

	private static readonly JsonEncodedText PropName_AnisotropicFiltering = JsonEncodedText.Encode("AnisotropicFiltering");

	private static readonly JsonEncodedText PropName_ItemLightBudget = JsonEncodedText.Encode("ItemLightBudget");

	private static readonly JsonEncodedText PropName_MobileMenuGpuMs = JsonEncodedText.Encode("MobileMenuGpuMs");

	private static readonly JsonEncodedText PropName_IsHighFrameRateActive = JsonEncodedText.Encode("IsHighFrameRateActive");

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)base.Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<float> Single => _Single ?? (_Single = (JsonTypeInfo<float>)base.Options.GetTypeInfo(typeof(float)));

	public JsonTypeInfo<AnisotropicFiltering> AnisotropicFiltering => _AnisotropicFiltering ?? (_AnisotropicFiltering = (JsonTypeInfo<AnisotropicFiltering>)base.Options.GetTypeInfo(typeof(AnisotropicFiltering)));

	public JsonTypeInfo<Antialiasing> Antialiasing => _Antialiasing ?? (_Antialiasing = (JsonTypeInfo<Antialiasing>)base.Options.GetTypeInfo(typeof(Antialiasing)));

	public JsonTypeInfo<AudioSettings> AudioSettings => _AudioSettings ?? (_AudioSettings = (JsonTypeInfo<AudioSettings>)base.Options.GetTypeInfo(typeof(AudioSettings)));

	public JsonTypeInfo<ButtonPromptStyle> ButtonPromptStyle => _ButtonPromptStyle ?? (_ButtonPromptStyle = (JsonTypeInfo<ButtonPromptStyle>)base.Options.GetTypeInfo(typeof(ButtonPromptStyle)));

	public JsonTypeInfo<CameraResponseCurve> CameraResponseCurve => _CameraResponseCurve ?? (_CameraResponseCurve = (JsonTypeInfo<CameraResponseCurve>)base.Options.GetTypeInfo(typeof(CameraResponseCurve)));

	public JsonTypeInfo<DoubleTapMode> DoubleTapMode => _DoubleTapMode ?? (_DoubleTapMode = (JsonTypeInfo<DoubleTapMode>)base.Options.GetTypeInfo(typeof(DoubleTapMode)));

	public JsonTypeInfo<EffectQuality> EffectQuality => _EffectQuality ?? (_EffectQuality = (JsonTypeInfo<EffectQuality>)base.Options.GetTypeInfo(typeof(EffectQuality)));

	public JsonTypeInfo<FoliageDensity> FoliageDensity => _FoliageDensity ?? (_FoliageDensity = (JsonTypeInfo<FoliageDensity>)base.Options.GetTypeInfo(typeof(FoliageDensity)));

	public JsonTypeInfo<GeneralSettings> GeneralSettings => _GeneralSettings ?? (_GeneralSettings = (JsonTypeInfo<GeneralSettings>)base.Options.GetTypeInfo(typeof(GeneralSettings)));

	public JsonTypeInfo<GlowQuality> GlowQuality => _GlowQuality ?? (_GlowQuality = (JsonTypeInfo<GlowQuality>)base.Options.GetTypeInfo(typeof(GlowQuality)));

	public JsonTypeInfo<JoyAxis> JoyAxis => _JoyAxis ?? (_JoyAxis = (JsonTypeInfo<JoyAxis>)base.Options.GetTypeInfo(typeof(JoyAxis)));

	public JsonTypeInfo<JoyButton> JoyButton => _JoyButton ?? (_JoyButton = (JsonTypeInfo<JoyButton>)base.Options.GetTypeInfo(typeof(JoyButton)));

	public JsonTypeInfo<Key> Key => _Key ?? (_Key = (JsonTypeInfo<Key>)base.Options.GetTypeInfo(typeof(Key)));

	public JsonTypeInfo<KeyLocation> KeyLocation => _KeyLocation ?? (_KeyLocation = (JsonTypeInfo<KeyLocation>)base.Options.GetTypeInfo(typeof(KeyLocation)));

	public JsonTypeInfo<MouseButton> MouseButton => _MouseButton ?? (_MouseButton = (JsonTypeInfo<MouseButton>)base.Options.GetTypeInfo(typeof(MouseButton)));

	public JsonTypeInfo<MouseButtonMask> MouseButtonMask => _MouseButtonMask ?? (_MouseButtonMask = (JsonTypeInfo<MouseButtonMask>)base.Options.GetTypeInfo(typeof(MouseButtonMask)));

	public JsonTypeInfo<InputSettings> InputSettings => _InputSettings ?? (_InputSettings = (JsonTypeInfo<InputSettings>)base.Options.GetTypeInfo(typeof(InputSettings)));

	public JsonTypeInfo<InputSettingsKeyRemapping> InputSettingsKeyRemapping => _InputSettingsKeyRemapping ?? (_InputSettingsKeyRemapping = (JsonTypeInfo<InputSettingsKeyRemapping>)base.Options.GetTypeInfo(typeof(InputSettingsKeyRemapping)));

	public JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton> InputSettingsKeyRemapping_JoypadButton => _InputSettingsKeyRemapping_JoypadButton ?? (_InputSettingsKeyRemapping_JoypadButton = (JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton>)base.Options.GetTypeInfo(typeof(InputSettingsKeyRemapping_JoypadButton)));

	public JsonTypeInfo<InputSettingsKeyRemapping_Key> InputSettingsKeyRemapping_Key => _InputSettingsKeyRemapping_Key ?? (_InputSettingsKeyRemapping_Key = (JsonTypeInfo<InputSettingsKeyRemapping_Key>)base.Options.GetTypeInfo(typeof(InputSettingsKeyRemapping_Key)));

	public JsonTypeInfo<JoyConMouseMode> JoyConMouseMode => _JoyConMouseMode ?? (_JoyConMouseMode = (JsonTypeInfo<JoyConMouseMode>)base.Options.GetTypeInfo(typeof(JoyConMouseMode)));

	public JsonTypeInfo<LobbyVisibilityMode> LobbyVisibilityMode => _LobbyVisibilityMode ?? (_LobbyVisibilityMode = (JsonTypeInfo<LobbyVisibilityMode>)base.Options.GetTypeInfo(typeof(LobbyVisibilityMode)));

	public JsonTypeInfo<MeshDetail> MeshDetail => _MeshDetail ?? (_MeshDetail = (JsonTypeInfo<MeshDetail>)base.Options.GetTypeInfo(typeof(MeshDetail)));

	public JsonTypeInfo<NameTagSize> NameTagSize => _NameTagSize ?? (_NameTagSize = (JsonTypeInfo<NameTagSize>)base.Options.GetTypeInfo(typeof(NameTagSize)));

	public JsonTypeInfo<NetworkVoiceActivationMode> NetworkVoiceActivationMode => _NetworkVoiceActivationMode ?? (_NetworkVoiceActivationMode = (JsonTypeInfo<NetworkVoiceActivationMode>)base.Options.GetTypeInfo(typeof(NetworkVoiceActivationMode)));

	public JsonTypeInfo<PlayerLightShadows> PlayerLightShadows => _PlayerLightShadows ?? (_PlayerLightShadows = (JsonTypeInfo<PlayerLightShadows>)base.Options.GetTypeInfo(typeof(PlayerLightShadows)));

	public JsonTypeInfo<SettingsFile> SettingsFile => _SettingsFile ?? (_SettingsFile = (JsonTypeInfo<SettingsFile>)base.Options.GetTypeInfo(typeof(SettingsFile)));

	public JsonTypeInfo<ShadowQuality> ShadowQuality => _ShadowQuality ?? (_ShadowQuality = (JsonTypeInfo<ShadowQuality>)base.Options.GetTypeInfo(typeof(ShadowQuality)));

	public JsonTypeInfo<List<InputSettingsKeyRemapping>> ListInputSettingsKeyRemapping => _ListInputSettingsKeyRemapping ?? (_ListInputSettingsKeyRemapping = (JsonTypeInfo<List<InputSettingsKeyRemapping>>)base.Options.GetTypeInfo(typeof(List<InputSettingsKeyRemapping>)));

	public JsonTypeInfo<VideoSettings> VideoSettings => _VideoSettings ?? (_VideoSettings = (JsonTypeInfo<VideoSettings>)base.Options.GetTypeInfo(typeof(VideoSettings)));

	public JsonTypeInfo<WindowMode> WindowMode => _WindowMode ?? (_WindowMode = (JsonTypeInfo<WindowMode>)base.Options.GetTypeInfo(typeof(WindowMode)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)base.Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<long> Int64 => _Int64 ?? (_Int64 = (JsonTypeInfo<long>)base.Options.GetTypeInfo(typeof(long)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)base.Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<uint> UInt32 => _UInt32 ?? (_UInt32 = (JsonTypeInfo<uint>)base.Options.GetTypeInfo(typeof(uint)));

	public static SettingsFileSourceGenerationContext Default { get; } = new SettingsFileSourceGenerationContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float> Create_Single(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<float> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<float>(options, JsonMetadataServices.SingleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<AnisotropicFiltering> Create_AnisotropicFiltering(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<AnisotropicFiltering> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<AnisotropicFiltering>(options, JsonMetadataServices.GetEnumConverter<AnisotropicFiltering>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Antialiasing> Create_Antialiasing(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Antialiasing> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Antialiasing>(options, JsonMetadataServices.GetEnumConverter<Antialiasing>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<AudioSettings> Create_AudioSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<AudioSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<AudioSettings> objectInfo = new JsonObjectInfoValues<AudioSettings>
			{
				ObjectCreator = () => new AudioSettings(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => AudioSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = AudioSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] AudioSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[11];
		JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).OutputDeviceName,
			Setter = delegate(object obj, string? value)
			{
				((AudioSettings)obj).OutputDeviceName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OutputDeviceName",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<float> info1 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).MasterVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).MasterVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MasterVolumeLinear",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		JsonPropertyInfoValues<float> info2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).MusicVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).MusicVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MusicVolumeLinear",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, info2);
		JsonPropertyInfoValues<float> info3 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).EnvironmentVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).EnvironmentVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EnvironmentVolumeLinear",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, info3);
		JsonPropertyInfoValues<float> info4 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).VoiceVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).VoiceVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VoiceVolumeLinear",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, info4);
		JsonPropertyInfoValues<float> info5 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).EffectsVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).EffectsVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EffectsVolumeLinear",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, info5);
		JsonPropertyInfoValues<float> info6 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).UiVolumeLinear,
			Setter = delegate(object obj, float value)
			{
				((AudioSettings)obj).UiVolumeLinear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UiVolumeLinear",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, info6);
		JsonPropertyInfoValues<bool> info7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).IsVoiceChatEnabled,
			Setter = delegate(object obj, bool value)
			{
				((AudioSettings)obj).IsVoiceChatEnabled = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsVoiceChatEnabled",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, info7);
		JsonPropertyInfoValues<bool> info8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).IsDenoiserEnabled,
			Setter = delegate(object obj, bool value)
			{
				((AudioSettings)obj).IsDenoiserEnabled = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsDenoiserEnabled",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, info8);
		JsonPropertyInfoValues<NetworkVoiceActivationMode> info9 = new JsonPropertyInfoValues<NetworkVoiceActivationMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).VoiceActivationMode,
			Setter = delegate(object obj, NetworkVoiceActivationMode value)
			{
				((AudioSettings)obj).VoiceActivationMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VoiceActivationMode",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, info9);
		JsonPropertyInfoValues<string> info10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AudioSettings),
			Converter = null,
			Getter = (object obj) => ((AudioSettings)obj).VoiceDeviceName,
			Setter = delegate(object obj, string? value)
			{
				((AudioSettings)obj).VoiceDeviceName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VoiceDeviceName",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, info10);
		return array;
	}

	private void AudioSettingsSerializeHandler(Utf8JsonWriter writer, AudioSettings? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string __value_OutputDeviceName = value.OutputDeviceName;
		if (__value_OutputDeviceName != null)
		{
			writer.WriteString(PropName_OutputDeviceName, __value_OutputDeviceName);
		}
		writer.WriteNumber(PropName_MasterVolumeLinear, value.MasterVolumeLinear);
		writer.WriteNumber(PropName_MusicVolumeLinear, value.MusicVolumeLinear);
		writer.WriteNumber(PropName_EnvironmentVolumeLinear, value.EnvironmentVolumeLinear);
		writer.WriteNumber(PropName_VoiceVolumeLinear, value.VoiceVolumeLinear);
		writer.WriteNumber(PropName_EffectsVolumeLinear, value.EffectsVolumeLinear);
		writer.WriteNumber(PropName_UiVolumeLinear, value.UiVolumeLinear);
		writer.WriteBoolean(PropName_IsVoiceChatEnabled, value.IsVoiceChatEnabled);
		writer.WriteBoolean(PropName_IsDenoiserEnabled, value.IsDenoiserEnabled);
		writer.WritePropertyName(PropName_VoiceActivationMode);
		JsonSerializer.Serialize(writer, value.VoiceActivationMode, NetworkVoiceActivationMode);
		string __value_VoiceDeviceName = value.VoiceDeviceName;
		if (__value_VoiceDeviceName != null)
		{
			writer.WriteString(PropName_VoiceDeviceName, __value_VoiceDeviceName);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<ButtonPromptStyle> Create_ButtonPromptStyle(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ButtonPromptStyle> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ButtonPromptStyle>(options, JsonMetadataServices.GetEnumConverter<ButtonPromptStyle>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<CameraResponseCurve> Create_CameraResponseCurve(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<CameraResponseCurve> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<CameraResponseCurve>(options, JsonMetadataServices.GetEnumConverter<CameraResponseCurve>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<DoubleTapMode> Create_DoubleTapMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<DoubleTapMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DoubleTapMode>(options, JsonMetadataServices.GetEnumConverter<DoubleTapMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EffectQuality> Create_EffectQuality(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EffectQuality> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EffectQuality>(options, JsonMetadataServices.GetEnumConverter<EffectQuality>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<FoliageDensity> Create_FoliageDensity(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<FoliageDensity> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<FoliageDensity>(options, JsonMetadataServices.GetEnumConverter<FoliageDensity>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<GeneralSettings> Create_GeneralSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<GeneralSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<GeneralSettings> objectInfo = new JsonObjectInfoValues<GeneralSettings>
			{
				ObjectCreator = () => new GeneralSettings(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => GeneralSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = GeneralSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] GeneralSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[11];
		JsonPropertyInfoValues<LobbyVisibilityMode> info0 = new JsonPropertyInfoValues<LobbyVisibilityMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).LobbyVisibility,
			Setter = delegate(object obj, LobbyVisibilityMode value)
			{
				((GeneralSettings)obj).LobbyVisibility = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LobbyVisibility",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<bool> info1 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).AllowCrossplay,
			Setter = delegate(object obj, bool value)
			{
				((GeneralSettings)obj).AllowCrossplay = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AllowCrossplay",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		JsonPropertyInfoValues<bool> info2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).EosForceRelay,
			Setter = delegate(object obj, bool value)
			{
				((GeneralSettings)obj).EosForceRelay = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EosForceRelay",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, info2);
		JsonPropertyInfoValues<string> info3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).Locale,
			Setter = delegate(object obj, string? value)
			{
				((GeneralSettings)obj).Locale = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Locale",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, info3);
		JsonPropertyInfoValues<bool> info4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).UseMetricUnits,
			Setter = delegate(object obj, bool value)
			{
				((GeneralSettings)obj).UseMetricUnits = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UseMetricUnits",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, info4);
		JsonPropertyInfoValues<float> info5 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).CameraFov,
			Setter = delegate(object obj, float value)
			{
				((GeneralSettings)obj).CameraFov = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CameraFov",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, info5);
		JsonPropertyInfoValues<float> info6 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).ScreenshakeIntensity,
			Setter = delegate(object obj, float value)
			{
				((GeneralSettings)obj).ScreenshakeIntensity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ScreenshakeIntensity",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, info6);
		JsonPropertyInfoValues<float> info7 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).VibrationIntensity,
			Setter = delegate(object obj, float value)
			{
				((GeneralSettings)obj).VibrationIntensity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VibrationIntensity",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, info7);
		JsonPropertyInfoValues<NameTagSize> info8 = new JsonPropertyInfoValues<NameTagSize>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).NameTagSize,
			Setter = delegate(object obj, NameTagSize value)
			{
				((GeneralSettings)obj).NameTagSize = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NameTagSize",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, info8);
		JsonPropertyInfoValues<ButtonPromptStyle> info9 = new JsonPropertyInfoValues<ButtonPromptStyle>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).ButtonPromptStyle,
			Setter = delegate(object obj, ButtonPromptStyle value)
			{
				((GeneralSettings)obj).ButtonPromptStyle = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ButtonPromptStyle",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, info9);
		JsonPropertyInfoValues<bool> info10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GeneralSettings),
			Converter = null,
			Getter = (object obj) => ((GeneralSettings)obj).IsAnalyticsEnabled,
			Setter = delegate(object obj, bool value)
			{
				((GeneralSettings)obj).IsAnalyticsEnabled = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsAnalyticsEnabled",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, info10);
		return array;
	}

	private void GeneralSettingsSerializeHandler(Utf8JsonWriter writer, GeneralSettings? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_LobbyVisibility);
		JsonSerializer.Serialize(writer, value.LobbyVisibility, LobbyVisibilityMode);
		writer.WriteBoolean(PropName_AllowCrossplay, value.AllowCrossplay);
		writer.WriteBoolean(PropName_EosForceRelay, value.EosForceRelay);
		string __value_Locale = value.Locale;
		if (__value_Locale != null)
		{
			writer.WriteString(PropName_Locale, __value_Locale);
		}
		writer.WriteBoolean(PropName_UseMetricUnits, value.UseMetricUnits);
		writer.WriteNumber(PropName_CameraFov, value.CameraFov);
		writer.WriteNumber(PropName_ScreenshakeIntensity, value.ScreenshakeIntensity);
		writer.WriteNumber(PropName_VibrationIntensity, value.VibrationIntensity);
		writer.WritePropertyName(PropName_NameTagSize);
		JsonSerializer.Serialize(writer, value.NameTagSize, NameTagSize);
		writer.WritePropertyName(PropName_ButtonPromptStyle);
		JsonSerializer.Serialize(writer, value.ButtonPromptStyle, ButtonPromptStyle);
		writer.WriteBoolean(PropName_IsAnalyticsEnabled, value.IsAnalyticsEnabled);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<GlowQuality> Create_GlowQuality(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<GlowQuality> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<GlowQuality>(options, JsonMetadataServices.GetEnumConverter<GlowQuality>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<JoyAxis> Create_JoyAxis(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<JoyAxis> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<JoyAxis>(options, JsonMetadataServices.GetEnumConverter<JoyAxis>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<JoyButton> Create_JoyButton(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<JoyButton> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<JoyButton>(options, JsonMetadataServices.GetEnumConverter<JoyButton>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Key> Create_Key(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Key> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Key>(options, JsonMetadataServices.GetEnumConverter<Key>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<KeyLocation> Create_KeyLocation(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<KeyLocation> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<KeyLocation>(options, JsonMetadataServices.GetEnumConverter<KeyLocation>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MouseButton> Create_MouseButton(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MouseButton> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<MouseButton>(options, JsonMetadataServices.GetEnumConverter<MouseButton>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MouseButtonMask> Create_MouseButtonMask(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MouseButtonMask> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<MouseButtonMask>(options, JsonMetadataServices.GetEnumConverter<MouseButtonMask>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<InputSettings> Create_InputSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InputSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<InputSettings> objectInfo = new JsonObjectInfoValues<InputSettings>
			{
				ObjectCreator = () => new InputSettings(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => InputSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = InputSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InputSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<List<InputSettingsKeyRemapping>> info0 = new JsonPropertyInfoValues<List<InputSettingsKeyRemapping>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).InputActions,
			Setter = delegate(object obj, List<InputSettingsKeyRemapping>? value)
			{
				((InputSettings)obj).InputActions = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "InputActions",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<float> info1 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).MouseSensitivity,
			Setter = delegate(object obj, float value)
			{
				((InputSettings)obj).MouseSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MouseSensitivity",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		JsonPropertyInfoValues<float> info2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).GamepadCameraSensitivity,
			Setter = delegate(object obj, float value)
			{
				((InputSettings)obj).GamepadCameraSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GamepadCameraSensitivity",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, info2);
		JsonPropertyInfoValues<float> info3 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).VerticalCameraSensitivity,
			Setter = delegate(object obj, float value)
			{
				((InputSettings)obj).VerticalCameraSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VerticalCameraSensitivity",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, info3);
		JsonPropertyInfoValues<CameraResponseCurve> info4 = new JsonPropertyInfoValues<CameraResponseCurve>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).CameraResponse,
			Setter = delegate(object obj, CameraResponseCurve value)
			{
				((InputSettings)obj).CameraResponse = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CameraResponse",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, info4);
		JsonPropertyInfoValues<bool> info5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).CameraAcceleration,
			Setter = delegate(object obj, bool value)
			{
				((InputSettings)obj).CameraAcceleration = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CameraAcceleration",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, info5);
		JsonPropertyInfoValues<float> info6 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).StickDeadzone,
			Setter = delegate(object obj, float value)
			{
				((InputSettings)obj).StickDeadzone = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StickDeadzone",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, info6);
		JsonPropertyInfoValues<float> info7 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).TouchCameraSensitivity,
			Setter = delegate(object obj, float value)
			{
				((InputSettings)obj).TouchCameraSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TouchCameraSensitivity",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, info7);
		JsonPropertyInfoValues<bool> info8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).InvertXAxis,
			Setter = delegate(object obj, bool value)
			{
				((InputSettings)obj).InvertXAxis = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "InvertXAxis",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, info8);
		JsonPropertyInfoValues<bool> info9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).InvertYAxis,
			Setter = delegate(object obj, bool value)
			{
				((InputSettings)obj).InvertYAxis = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "InvertYAxis",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, info9);
		JsonPropertyInfoValues<bool> info10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).AutoOpenChest,
			Setter = delegate(object obj, bool value)
			{
				((InputSettings)obj).AutoOpenChest = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AutoOpenChest",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, info10);
		JsonPropertyInfoValues<DoubleTapMode> info11 = new JsonPropertyInfoValues<DoubleTapMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).DoubleTapMode,
			Setter = delegate(object obj, DoubleTapMode value)
			{
				((InputSettings)obj).DoubleTapMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DoubleTapMode",
			JsonPropertyName = null
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, info11);
		JsonPropertyInfoValues<string> info12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).TouchLayout,
			Setter = delegate(object obj, string? value)
			{
				((InputSettings)obj).TouchLayout = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TouchLayout",
			JsonPropertyName = null
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, info12);
		JsonPropertyInfoValues<JoyConMouseMode> info13 = new JsonPropertyInfoValues<JoyConMouseMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).JoyConMouse,
			Setter = delegate(object obj, JoyConMouseMode value)
			{
				((InputSettings)obj).JoyConMouse = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "JoyConMouse",
			JsonPropertyName = null
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, info13);
		JsonPropertyInfoValues<float> info14 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettings),
			Converter = null,
			Getter = (object obj) => ((InputSettings)obj).JoyConMouseSensitivity,
			Setter = delegate(object obj, float value)
			{
				((InputSettings)obj).JoyConMouseSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "JoyConMouseSensitivity",
			JsonPropertyName = null
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, info14);
		return array;
	}

	private void InputSettingsSerializeHandler(Utf8JsonWriter writer, InputSettings? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		List<InputSettingsKeyRemapping> __value_InputActions = value.InputActions;
		if (__value_InputActions != null)
		{
			writer.WritePropertyName(PropName_InputActions);
			ListInputSettingsKeyRemappingSerializeHandler(writer, __value_InputActions);
		}
		writer.WriteNumber(PropName_MouseSensitivity, value.MouseSensitivity);
		writer.WriteNumber(PropName_GamepadCameraSensitivity, value.GamepadCameraSensitivity);
		writer.WriteNumber(PropName_VerticalCameraSensitivity, value.VerticalCameraSensitivity);
		writer.WritePropertyName(PropName_CameraResponse);
		JsonSerializer.Serialize(writer, value.CameraResponse, CameraResponseCurve);
		writer.WriteBoolean(PropName_CameraAcceleration, value.CameraAcceleration);
		writer.WriteNumber(PropName_StickDeadzone, value.StickDeadzone);
		writer.WriteNumber(PropName_TouchCameraSensitivity, value.TouchCameraSensitivity);
		writer.WriteBoolean(PropName_InvertXAxis, value.InvertXAxis);
		writer.WriteBoolean(PropName_InvertYAxis, value.InvertYAxis);
		writer.WriteBoolean(PropName_AutoOpenChest, value.AutoOpenChest);
		writer.WritePropertyName(PropName_DoubleTapMode);
		JsonSerializer.Serialize(writer, value.DoubleTapMode, DoubleTapMode);
		string __value_TouchLayout = value.TouchLayout;
		if (__value_TouchLayout != null)
		{
			writer.WriteString(PropName_TouchLayout, __value_TouchLayout);
		}
		writer.WritePropertyName(PropName_JoyConMouse);
		JsonSerializer.Serialize(writer, value.JoyConMouse, JoyConMouseMode);
		writer.WriteNumber(PropName_JoyConMouseSensitivity, value.JoyConMouseSensitivity);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<InputSettingsKeyRemapping> Create_InputSettingsKeyRemapping(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InputSettingsKeyRemapping> jsonTypeInfo))
		{
			JsonObjectInfoValues<InputSettingsKeyRemapping> objectInfo = new JsonObjectInfoValues<InputSettingsKeyRemapping>
			{
				ObjectCreator = () => new InputSettingsKeyRemapping(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => InputSettingsKeyRemappingPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = InputSettingsKeyRemappingSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InputSettingsKeyRemappingPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).ActionName,
			Setter = delegate(object obj, string? value)
			{
				((InputSettingsKeyRemapping)obj).ActionName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ActionName",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<InputSettingsKeyRemapping_Key> info1 = new JsonPropertyInfoValues<InputSettingsKeyRemapping_Key>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).Key,
			Setter = delegate(object obj, InputSettingsKeyRemapping_Key? value)
			{
				((InputSettingsKeyRemapping)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		JsonPropertyInfoValues<bool> info2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).HasKeyOverride,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping)obj).HasKeyOverride = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HasKeyOverride",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, info2);
		JsonPropertyInfoValues<InputSettingsKeyRemapping_JoypadButton> info3 = new JsonPropertyInfoValues<InputSettingsKeyRemapping_JoypadButton>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).GamepadButton,
			Setter = delegate(object obj, InputSettingsKeyRemapping_JoypadButton? value)
			{
				((InputSettingsKeyRemapping)obj).GamepadButton = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GamepadButton",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, info3);
		JsonPropertyInfoValues<bool> info4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping)obj).HasGamepadButtonOverride,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping)obj).HasGamepadButtonOverride = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HasGamepadButtonOverride",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, info4);
		return array;
	}

	private void InputSettingsKeyRemappingSerializeHandler(Utf8JsonWriter writer, InputSettingsKeyRemapping? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string __value_ActionName = value.ActionName;
		if (__value_ActionName != null)
		{
			writer.WriteString(PropName_ActionName, __value_ActionName);
		}
		InputSettingsKeyRemapping_Key __value_Key = value.Key;
		if (__value_Key != null)
		{
			writer.WritePropertyName(PropName_Key);
			InputSettingsKeyRemapping_KeySerializeHandler(writer, __value_Key);
		}
		writer.WriteBoolean(PropName_HasKeyOverride, value.HasKeyOverride);
		InputSettingsKeyRemapping_JoypadButton __value_GamepadButton = value.GamepadButton;
		if (__value_GamepadButton != null)
		{
			writer.WritePropertyName(PropName_GamepadButton);
			InputSettingsKeyRemapping_JoypadButtonSerializeHandler(writer, __value_GamepadButton);
		}
		writer.WriteBoolean(PropName_HasGamepadButtonOverride, value.HasGamepadButtonOverride);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton> Create_InputSettingsKeyRemapping_JoypadButton(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InputSettingsKeyRemapping_JoypadButton> jsonTypeInfo))
		{
			JsonObjectInfoValues<InputSettingsKeyRemapping_JoypadButton> objectInfo = new JsonObjectInfoValues<InputSettingsKeyRemapping_JoypadButton>
			{
				ObjectCreator = () => new InputSettingsKeyRemapping_JoypadButton(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => InputSettingsKeyRemapping_JoypadButtonPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = InputSettingsKeyRemapping_JoypadButtonSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InputSettingsKeyRemapping_JoypadButtonPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<JoyButton> info0 = new JsonPropertyInfoValues<JoyButton>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_JoypadButton),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_JoypadButton)obj).ButtonIndex,
			Setter = delegate(object obj, JoyButton value)
			{
				((InputSettingsKeyRemapping_JoypadButton)obj).ButtonIndex = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ButtonIndex",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<JoyAxis> info1 = new JsonPropertyInfoValues<JoyAxis>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_JoypadButton),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_JoypadButton)obj).Axis,
			Setter = delegate(object obj, JoyAxis value)
			{
				((InputSettingsKeyRemapping_JoypadButton)obj).Axis = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Axis",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		return array;
	}

	private void InputSettingsKeyRemapping_JoypadButtonSerializeHandler(Utf8JsonWriter writer, InputSettingsKeyRemapping_JoypadButton? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_ButtonIndex);
		JsonSerializer.Serialize(writer, value.ButtonIndex, JoyButton);
		writer.WritePropertyName(PropName_Axis);
		JsonSerializer.Serialize(writer, value.Axis, JoyAxis);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<InputSettingsKeyRemapping_Key> Create_InputSettingsKeyRemapping_Key(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InputSettingsKeyRemapping_Key> jsonTypeInfo))
		{
			JsonObjectInfoValues<InputSettingsKeyRemapping_Key> objectInfo = new JsonObjectInfoValues<InputSettingsKeyRemapping_Key>
			{
				ObjectCreator = () => new InputSettingsKeyRemapping_Key(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => InputSettingsKeyRemapping_KeyPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = InputSettingsKeyRemapping_KeySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InputSettingsKeyRemapping_KeyPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[12];
		JsonPropertyInfoValues<MouseButton> info0 = new JsonPropertyInfoValues<MouseButton>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).MouseButton,
			Setter = delegate(object obj, MouseButton value)
			{
				((InputSettingsKeyRemapping_Key)obj).MouseButton = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MouseButton",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<MouseButtonMask> info1 = new JsonPropertyInfoValues<MouseButtonMask>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).MouseButtonMask,
			Setter = delegate(object obj, MouseButtonMask value)
			{
				((InputSettingsKeyRemapping_Key)obj).MouseButtonMask = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MouseButtonMask",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		JsonPropertyInfoValues<Key> info2 = new JsonPropertyInfoValues<Key>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).Keycode,
			Setter = delegate(object obj, Key value)
			{
				((InputSettingsKeyRemapping_Key)obj).Keycode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Keycode",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, info2);
		JsonPropertyInfoValues<Key> info3 = new JsonPropertyInfoValues<Key>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).PhysicalKeycode,
			Setter = delegate(object obj, Key value)
			{
				((InputSettingsKeyRemapping_Key)obj).PhysicalKeycode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PhysicalKeycode",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, info3);
		JsonPropertyInfoValues<Key> info4 = new JsonPropertyInfoValues<Key>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).KeyLabel,
			Setter = delegate(object obj, Key value)
			{
				((InputSettingsKeyRemapping_Key)obj).KeyLabel = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyLabel",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, info4);
		JsonPropertyInfoValues<long> info5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).Unicode,
			Setter = delegate(object obj, long value)
			{
				((InputSettingsKeyRemapping_Key)obj).Unicode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Unicode",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, info5);
		JsonPropertyInfoValues<KeyLocation> info6 = new JsonPropertyInfoValues<KeyLocation>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).Location,
			Setter = delegate(object obj, KeyLocation value)
			{
				((InputSettingsKeyRemapping_Key)obj).Location = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Location",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, info6);
		JsonPropertyInfoValues<bool> info7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).CommandOrControlAutoremap,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).CommandOrControlAutoremap = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CommandOrControlAutoremap",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, info7);
		JsonPropertyInfoValues<bool> info8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).AltPressed,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).AltPressed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AltPressed",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, info8);
		JsonPropertyInfoValues<bool> info9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).ShiftPressed,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).ShiftPressed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShiftPressed",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, info9);
		JsonPropertyInfoValues<bool> info10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).CtrlPressed,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).CtrlPressed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CtrlPressed",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, info10);
		JsonPropertyInfoValues<bool> info11 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InputSettingsKeyRemapping_Key),
			Converter = null,
			Getter = (object obj) => ((InputSettingsKeyRemapping_Key)obj).MetaPressed,
			Setter = delegate(object obj, bool value)
			{
				((InputSettingsKeyRemapping_Key)obj).MetaPressed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MetaPressed",
			JsonPropertyName = null
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, info11);
		return array;
	}

	private void InputSettingsKeyRemapping_KeySerializeHandler(Utf8JsonWriter writer, InputSettingsKeyRemapping_Key? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_MouseButton);
		JsonSerializer.Serialize(writer, value.MouseButton, MouseButton);
		writer.WritePropertyName(PropName_MouseButtonMask);
		JsonSerializer.Serialize(writer, value.MouseButtonMask, MouseButtonMask);
		writer.WritePropertyName(PropName_Keycode);
		JsonSerializer.Serialize(writer, value.Keycode, Key);
		writer.WritePropertyName(PropName_PhysicalKeycode);
		JsonSerializer.Serialize(writer, value.PhysicalKeycode, Key);
		writer.WritePropertyName(PropName_KeyLabel);
		JsonSerializer.Serialize(writer, value.KeyLabel, Key);
		writer.WriteNumber(PropName_Unicode, value.Unicode);
		writer.WritePropertyName(PropName_Location);
		JsonSerializer.Serialize(writer, value.Location, KeyLocation);
		writer.WriteBoolean(PropName_CommandOrControlAutoremap, value.CommandOrControlAutoremap);
		writer.WriteBoolean(PropName_AltPressed, value.AltPressed);
		writer.WriteBoolean(PropName_ShiftPressed, value.ShiftPressed);
		writer.WriteBoolean(PropName_CtrlPressed, value.CtrlPressed);
		writer.WriteBoolean(PropName_MetaPressed, value.MetaPressed);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<JoyConMouseMode> Create_JoyConMouseMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<JoyConMouseMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<JoyConMouseMode>(options, JsonMetadataServices.GetEnumConverter<JoyConMouseMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<LobbyVisibilityMode> Create_LobbyVisibilityMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LobbyVisibilityMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LobbyVisibilityMode>(options, JsonMetadataServices.GetEnumConverter<LobbyVisibilityMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MeshDetail> Create_MeshDetail(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MeshDetail> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<MeshDetail>(options, JsonMetadataServices.GetEnumConverter<MeshDetail>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<NameTagSize> Create_NameTagSize(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NameTagSize> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<NameTagSize>(options, JsonMetadataServices.GetEnumConverter<NameTagSize>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<NetworkVoiceActivationMode> Create_NetworkVoiceActivationMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NetworkVoiceActivationMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<NetworkVoiceActivationMode>(options, JsonMetadataServices.GetEnumConverter<NetworkVoiceActivationMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<PlayerLightShadows> Create_PlayerLightShadows(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PlayerLightShadows> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<PlayerLightShadows>(options, JsonMetadataServices.GetEnumConverter<PlayerLightShadows>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<SettingsFile> Create_SettingsFile(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SettingsFile> jsonTypeInfo))
		{
			JsonObjectInfoValues<SettingsFile> objectInfo = new JsonObjectInfoValues<SettingsFile>
			{
				ObjectCreator = () => new SettingsFile(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SettingsFilePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = SettingsFileSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SettingsFilePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<int> info0 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).Version,
			Setter = delegate(object obj, int value)
			{
				((SettingsFile)obj).Version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<uint> info1 = new JsonPropertyInfoValues<uint>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).GameVersion,
			Setter = delegate(object obj, uint value)
			{
				((SettingsFile)obj).GameVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GameVersion",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		JsonPropertyInfoValues<GeneralSettings> info2 = new JsonPropertyInfoValues<GeneralSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).General,
			Setter = delegate(object obj, GeneralSettings? value)
			{
				((SettingsFile)obj).General = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "General",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, info2);
		JsonPropertyInfoValues<VideoSettings> info3 = new JsonPropertyInfoValues<VideoSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).Video,
			Setter = delegate(object obj, VideoSettings? value)
			{
				((SettingsFile)obj).Video = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Video",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, info3);
		JsonPropertyInfoValues<AudioSettings> info4 = new JsonPropertyInfoValues<AudioSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).Audio,
			Setter = delegate(object obj, AudioSettings? value)
			{
				((SettingsFile)obj).Audio = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Audio",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, info4);
		JsonPropertyInfoValues<InputSettings> info5 = new JsonPropertyInfoValues<InputSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SettingsFile),
			Converter = null,
			Getter = (object obj) => ((SettingsFile)obj).Input,
			Setter = delegate(object obj, InputSettings? value)
			{
				((SettingsFile)obj).Input = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Input",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, info5);
		return array;
	}

	private void SettingsFileSerializeHandler(Utf8JsonWriter writer, SettingsFile? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_Version, value.Version);
		writer.WriteNumber(PropName_GameVersion, value.GameVersion);
		GeneralSettings __value_General = value.General;
		if (__value_General != null)
		{
			writer.WritePropertyName(PropName_General);
			GeneralSettingsSerializeHandler(writer, __value_General);
		}
		VideoSettings __value_Video = value.Video;
		if (__value_Video != null)
		{
			writer.WritePropertyName(PropName_Video);
			VideoSettingsSerializeHandler(writer, __value_Video);
		}
		AudioSettings __value_Audio = value.Audio;
		if (__value_Audio != null)
		{
			writer.WritePropertyName(PropName_Audio);
			AudioSettingsSerializeHandler(writer, __value_Audio);
		}
		InputSettings __value_Input = value.Input;
		if (__value_Input != null)
		{
			writer.WritePropertyName(PropName_Input);
			InputSettingsSerializeHandler(writer, __value_Input);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<ShadowQuality> Create_ShadowQuality(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ShadowQuality> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ShadowQuality>(options, JsonMetadataServices.GetEnumConverter<ShadowQuality>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<InputSettingsKeyRemapping>> Create_ListInputSettingsKeyRemapping(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<InputSettingsKeyRemapping>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<InputSettingsKeyRemapping>> info = new JsonCollectionInfoValues<List<InputSettingsKeyRemapping>>
			{
				ObjectCreator = () => new List<InputSettingsKeyRemapping>(),
				SerializeHandler = ListInputSettingsKeyRemappingSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<InputSettingsKeyRemapping>, InputSettingsKeyRemapping>(options, info);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListInputSettingsKeyRemappingSerializeHandler(Utf8JsonWriter writer, List<InputSettingsKeyRemapping>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			InputSettingsKeyRemappingSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<VideoSettings> Create_VideoSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<VideoSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<VideoSettings> objectInfo = new JsonObjectInfoValues<VideoSettings>
			{
				ObjectCreator = () => new VideoSettings(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => VideoSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = VideoSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] VideoSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[24];
		JsonPropertyInfoValues<WindowMode> info0 = new JsonPropertyInfoValues<WindowMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).WindowMode,
			Setter = delegate(object obj, WindowMode value)
			{
				((VideoSettings)obj).WindowMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WindowMode",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<bool> info1 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).VSync,
			Setter = delegate(object obj, bool value)
			{
				((VideoSettings)obj).VSync = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VSync",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		JsonPropertyInfoValues<int> info2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).MaxFps,
			Setter = delegate(object obj, int value)
			{
				((VideoSettings)obj).MaxFps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MaxFps",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, info2);
		JsonPropertyInfoValues<int> info3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).VSyncInterval,
			Setter = delegate(object obj, int value)
			{
				((VideoSettings)obj).VSyncInterval = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VSyncInterval",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, info3);
		JsonPropertyInfoValues<float> info4 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).ResolutionScaleFactor,
			Setter = delegate(object obj, float value)
			{
				((VideoSettings)obj).ResolutionScaleFactor = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResolutionScaleFactor",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, info4);
		JsonPropertyInfoValues<bool> info5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).DynamicResolution,
			Setter = delegate(object obj, bool value)
			{
				((VideoSettings)obj).DynamicResolution = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DynamicResolution",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, info5);
		JsonPropertyInfoValues<float> info6 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).UIScale,
			Setter = delegate(object obj, float value)
			{
				((VideoSettings)obj).UIScale = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UIScale",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, info6);
		JsonPropertyInfoValues<float> info7 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).Brightness,
			Setter = delegate(object obj, float value)
			{
				((VideoSettings)obj).Brightness = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Brightness",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, info7);
		JsonPropertyInfoValues<ShadowQuality> info8 = new JsonPropertyInfoValues<ShadowQuality>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).ShadowQuality,
			Setter = delegate(object obj, ShadowQuality value)
			{
				((VideoSettings)obj).ShadowQuality = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShadowQuality",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, info8);
		JsonPropertyInfoValues<Antialiasing> info9 = new JsonPropertyInfoValues<Antialiasing>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).Antialiasing,
			Setter = delegate(object obj, Antialiasing value)
			{
				((VideoSettings)obj).Antialiasing = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Antialiasing",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, info9);
		JsonPropertyInfoValues<FoliageDensity> info10 = new JsonPropertyInfoValues<FoliageDensity>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).FoliageDensity,
			Setter = delegate(object obj, FoliageDensity value)
			{
				((VideoSettings)obj).FoliageDensity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FoliageDensity",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, info10);
		JsonPropertyInfoValues<bool> info11 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).EnableLightForPackages,
			Setter = delegate(object obj, bool value)
			{
				((VideoSettings)obj).EnableLightForPackages = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EnableLightForPackages",
			JsonPropertyName = null
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, info11);
		JsonPropertyInfoValues<bool> info12 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).AnimationLod,
			Setter = delegate(object obj, bool value)
			{
				((VideoSettings)obj).AnimationLod = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AnimationLod",
			JsonPropertyName = null
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, info12);
		JsonPropertyInfoValues<bool> info13 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).HighFrameRate,
			Setter = delegate(object obj, bool value)
			{
				((VideoSettings)obj).HighFrameRate = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HighFrameRate",
			JsonPropertyName = null
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, info13);
		JsonPropertyInfoValues<int> info14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).PerformanceOverlayLevel,
			Setter = delegate(object obj, int value)
			{
				((VideoSettings)obj).PerformanceOverlayLevel = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PerformanceOverlayLevel",
			JsonPropertyName = null
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, info14);
		JsonPropertyInfoValues<GlowQuality> info15 = new JsonPropertyInfoValues<GlowQuality>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).Glow,
			Setter = delegate(object obj, GlowQuality value)
			{
				((VideoSettings)obj).Glow = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Glow",
			JsonPropertyName = null
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, info15);
		JsonPropertyInfoValues<EffectQuality> info16 = new JsonPropertyInfoValues<EffectQuality>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).AmbientOcclusion,
			Setter = delegate(object obj, EffectQuality value)
			{
				((VideoSettings)obj).AmbientOcclusion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AmbientOcclusion",
			JsonPropertyName = null
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, info16);
		JsonPropertyInfoValues<EffectQuality> info17 = new JsonPropertyInfoValues<EffectQuality>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).VolumetricFog,
			Setter = delegate(object obj, EffectQuality value)
			{
				((VideoSettings)obj).VolumetricFog = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VolumetricFog",
			JsonPropertyName = null
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, info17);
		JsonPropertyInfoValues<PlayerLightShadows> info18 = new JsonPropertyInfoValues<PlayerLightShadows>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).PlayerLightShadows,
			Setter = delegate(object obj, PlayerLightShadows value)
			{
				((VideoSettings)obj).PlayerLightShadows = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PlayerLightShadows",
			JsonPropertyName = null
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, info18);
		JsonPropertyInfoValues<MeshDetail> info19 = new JsonPropertyInfoValues<MeshDetail>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).MeshDetail,
			Setter = delegate(object obj, MeshDetail value)
			{
				((VideoSettings)obj).MeshDetail = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MeshDetail",
			JsonPropertyName = null
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, info19);
		JsonPropertyInfoValues<AnisotropicFiltering> info20 = new JsonPropertyInfoValues<AnisotropicFiltering>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).AnisotropicFiltering,
			Setter = delegate(object obj, AnisotropicFiltering value)
			{
				((VideoSettings)obj).AnisotropicFiltering = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AnisotropicFiltering",
			JsonPropertyName = null
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, info20);
		JsonPropertyInfoValues<int> info21 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).ItemLightBudget,
			Setter = delegate(object obj, int value)
			{
				((VideoSettings)obj).ItemLightBudget = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ItemLightBudget",
			JsonPropertyName = null
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, info21);
		JsonPropertyInfoValues<float> info22 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).MobileMenuGpuMs,
			Setter = delegate(object obj, float value)
			{
				((VideoSettings)obj).MobileMenuGpuMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MobileMenuGpuMs",
			JsonPropertyName = null
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, info22);
		JsonPropertyInfoValues<bool> info23 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoSettings),
			Converter = null,
			Getter = (object obj) => ((VideoSettings)obj).IsHighFrameRateActive,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsHighFrameRateActive",
			JsonPropertyName = null
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, info23);
		return array;
	}

	private void VideoSettingsSerializeHandler(Utf8JsonWriter writer, VideoSettings? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_WindowMode);
		JsonSerializer.Serialize(writer, value.WindowMode, WindowMode);
		writer.WriteBoolean(PropName_VSync, value.VSync);
		writer.WriteNumber(PropName_MaxFps, value.MaxFps);
		writer.WriteNumber(PropName_VSyncInterval, value.VSyncInterval);
		writer.WriteNumber(PropName_ResolutionScaleFactor, value.ResolutionScaleFactor);
		writer.WriteBoolean(PropName_DynamicResolution, value.DynamicResolution);
		writer.WriteNumber(PropName_UIScale, value.UIScale);
		writer.WriteNumber(PropName_Brightness, value.Brightness);
		writer.WritePropertyName(PropName_ShadowQuality);
		JsonSerializer.Serialize(writer, value.ShadowQuality, ShadowQuality);
		writer.WritePropertyName(PropName_Antialiasing);
		JsonSerializer.Serialize(writer, value.Antialiasing, Antialiasing);
		writer.WritePropertyName(PropName_FoliageDensity);
		JsonSerializer.Serialize(writer, value.FoliageDensity, FoliageDensity);
		writer.WriteBoolean(PropName_EnableLightForPackages, value.EnableLightForPackages);
		writer.WriteBoolean(PropName_AnimationLod, value.AnimationLod);
		writer.WriteBoolean(PropName_HighFrameRate, value.HighFrameRate);
		writer.WriteNumber(PropName_PerformanceOverlayLevel, value.PerformanceOverlayLevel);
		writer.WritePropertyName(PropName_Glow);
		JsonSerializer.Serialize(writer, value.Glow, GlowQuality);
		writer.WritePropertyName(PropName_AmbientOcclusion);
		JsonSerializer.Serialize(writer, value.AmbientOcclusion, EffectQuality);
		writer.WritePropertyName(PropName_VolumetricFog);
		JsonSerializer.Serialize(writer, value.VolumetricFog, EffectQuality);
		writer.WritePropertyName(PropName_PlayerLightShadows);
		JsonSerializer.Serialize(writer, value.PlayerLightShadows, PlayerLightShadows);
		writer.WritePropertyName(PropName_MeshDetail);
		JsonSerializer.Serialize(writer, value.MeshDetail, MeshDetail);
		writer.WritePropertyName(PropName_AnisotropicFiltering);
		JsonSerializer.Serialize(writer, value.AnisotropicFiltering, AnisotropicFiltering);
		writer.WriteNumber(PropName_ItemLightBudget, value.ItemLightBudget);
		writer.WriteNumber(PropName_MobileMenuGpuMs, value.MobileMenuGpuMs);
		writer.WriteBoolean(PropName_IsHighFrameRateActive, value.IsHighFrameRateActive);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<WindowMode> Create_WindowMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<WindowMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<WindowMode>(options, JsonMetadataServices.GetEnumConverter<WindowMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long> Create_Int64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(options, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<uint> Create_UInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<uint> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<uint>(options, JsonMetadataServices.UInt32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public SettingsFileSourceGenerationContext()
		: base(null)
	{
	}

	public SettingsFileSourceGenerationContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter converter = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (converter != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, converter);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter converter = options.Converters[i];
			if (converter != null && converter.CanConvert(type))
			{
				return ExpandConverter(type, converter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory factory)
		{
			converter = factory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{factory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		base.Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(float))
		{
			return Create_Single(options);
		}
		if (type == typeof(AnisotropicFiltering))
		{
			return Create_AnisotropicFiltering(options);
		}
		if (type == typeof(Antialiasing))
		{
			return Create_Antialiasing(options);
		}
		if (type == typeof(AudioSettings))
		{
			return Create_AudioSettings(options);
		}
		if (type == typeof(ButtonPromptStyle))
		{
			return Create_ButtonPromptStyle(options);
		}
		if (type == typeof(CameraResponseCurve))
		{
			return Create_CameraResponseCurve(options);
		}
		if (type == typeof(DoubleTapMode))
		{
			return Create_DoubleTapMode(options);
		}
		if (type == typeof(EffectQuality))
		{
			return Create_EffectQuality(options);
		}
		if (type == typeof(FoliageDensity))
		{
			return Create_FoliageDensity(options);
		}
		if (type == typeof(GeneralSettings))
		{
			return Create_GeneralSettings(options);
		}
		if (type == typeof(GlowQuality))
		{
			return Create_GlowQuality(options);
		}
		if (type == typeof(JoyAxis))
		{
			return Create_JoyAxis(options);
		}
		if (type == typeof(JoyButton))
		{
			return Create_JoyButton(options);
		}
		if (type == typeof(Key))
		{
			return Create_Key(options);
		}
		if (type == typeof(KeyLocation))
		{
			return Create_KeyLocation(options);
		}
		if (type == typeof(MouseButton))
		{
			return Create_MouseButton(options);
		}
		if (type == typeof(MouseButtonMask))
		{
			return Create_MouseButtonMask(options);
		}
		if (type == typeof(InputSettings))
		{
			return Create_InputSettings(options);
		}
		if (type == typeof(InputSettingsKeyRemapping))
		{
			return Create_InputSettingsKeyRemapping(options);
		}
		if (type == typeof(InputSettingsKeyRemapping_JoypadButton))
		{
			return Create_InputSettingsKeyRemapping_JoypadButton(options);
		}
		if (type == typeof(InputSettingsKeyRemapping_Key))
		{
			return Create_InputSettingsKeyRemapping_Key(options);
		}
		if (type == typeof(JoyConMouseMode))
		{
			return Create_JoyConMouseMode(options);
		}
		if (type == typeof(LobbyVisibilityMode))
		{
			return Create_LobbyVisibilityMode(options);
		}
		if (type == typeof(MeshDetail))
		{
			return Create_MeshDetail(options);
		}
		if (type == typeof(NameTagSize))
		{
			return Create_NameTagSize(options);
		}
		if (type == typeof(NetworkVoiceActivationMode))
		{
			return Create_NetworkVoiceActivationMode(options);
		}
		if (type == typeof(PlayerLightShadows))
		{
			return Create_PlayerLightShadows(options);
		}
		if (type == typeof(SettingsFile))
		{
			return Create_SettingsFile(options);
		}
		if (type == typeof(ShadowQuality))
		{
			return Create_ShadowQuality(options);
		}
		if (type == typeof(List<InputSettingsKeyRemapping>))
		{
			return Create_ListInputSettingsKeyRemapping(options);
		}
		if (type == typeof(VideoSettings))
		{
			return Create_VideoSettings(options);
		}
		if (type == typeof(WindowMode))
		{
			return Create_WindowMode(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(long))
		{
			return Create_Int64(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(uint))
		{
			return Create_UInt32(options);
		}
		return null;
	}
}
