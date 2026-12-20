using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;

public static class GraphicsProfile
{
	private static Dictionary<string, string> _values;

	private static bool _loaded;

	private static readonly StringName SceneGlowMeta = new StringName("qh_scene_glow");

	private static readonly StringName SceneSsaoMeta = new StringName("qh_scene_ssao");

	private static readonly StringName SceneVolumetricFogMeta = new StringName("qh_scene_vol_fog");

	private static readonly string[] EnvironmentKeys = new string[5] { "glow", "ssao", "fog", "vol_fog", "vol_fog_length" };

	private static bool _watchingEnvironments;

	private static bool _watchingItemLights;

	private static ItemLightBudget _itemLightBudget;

	private static Dictionary<string, string> Values
	{
		get
		{
			if (!_loaded)
			{
				_values = Load();
				_loaded = true;
			}
			return _values;
		}
	}

	private static Dictionary<string, string> Load()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		_ = dictionary.Count;
		_ = 0;
		return dictionary;
	}

	public static string Describe()
	{
		return Describe(Values);
	}

	private static string Describe(Dictionary<string, string> values)
	{
		return string.Join(",", from e in values
			orderby e.Key
			select e.Key + "=" + e.Value);
	}

	public static void ApplyToEnvironment(Godot.Environment environment)
	{
		if (environment == null)
		{
			return;
		}
		if (VideoSettings.EffectSettingsAvailable && SettingsManager.Current != null)
		{
			VideoSettings video = SettingsManager.Current.Video;
			environment.GlowEnabled = GetSceneValue(environment, SceneGlowMeta, environment.GlowEnabled) && video.Glow != GlowQuality.Off;
			environment.SsaoEnabled = GetSceneValue(environment, SceneSsaoMeta, environment.SsaoEnabled) && video.AmbientOcclusion != EffectQuality.Off;
			environment.VolumetricFogEnabled = GetSceneValue(environment, SceneVolumetricFogMeta, environment.VolumetricFogEnabled) && video.VolumetricFog != EffectQuality.Off;
		}
		if (Values.Count != 0)
		{
			if (TryGetBool("glow", out var glow))
			{
				environment.GlowEnabled = glow;
			}
			if (TryGetBool("ssao", out var ssao))
			{
				environment.SsaoEnabled = ssao;
			}
			if (TryGetBool("fog", out var fog))
			{
				environment.FogEnabled = fog;
			}
			if (TryGetFloat("fog_sky_affect", out var fogSkyAffect))
			{
				environment.FogSkyAffect = fogSkyAffect;
			}
			if (TryGetBool("vol_fog", out var volFog))
			{
				environment.VolumetricFogEnabled = volFog;
			}
			if (TryGetFloat("vol_fog_length", out var length))
			{
				environment.VolumetricFogLength = length;
			}
		}
	}

	public static void SetSceneVolumetricFog(Godot.Environment environment, bool enabled)
	{
		environment?.SetMeta(SceneVolumetricFogMeta, Variant.From(in enabled));
	}

	private static bool GetSceneValue(Godot.Environment environment, StringName meta, bool current)
	{
		if (!environment.HasMeta(meta))
		{
			environment.SetMeta(meta, Variant.From(in current));
		}
		return environment.GetMeta(meta).AsBool();
	}

	public static void ApplyHelmetShadows()
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return;
		}
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid())
			{
				player.ApplyHelmetShadow();
			}
		}
	}

	public static void ApplyGlobal(Viewport viewport)
	{
		WatchEnvironments(viewport?.GetTree());
		WatchItemLights(viewport?.GetTree());
		if (Values.Count == 0)
		{
			return;
		}
		ApplySsaoQualityAndSunShadowSize();
		if (TryGetInt("vol_fog_size", out var value) || TryGetInt("vol_fog_depth", out value))
		{
			int size = (TryGetInt("vol_fog_size", out var s) ? s : ((int)ProjectSettings.GetSetting("rendering/environment/volumetric_fog/volume_size")));
			int depth = (TryGetInt("vol_fog_depth", out var d) ? d : ((int)ProjectSettings.GetSetting("rendering/environment/volumetric_fog/volume_depth")));
			RenderingServer.EnvironmentSetVolumetricFogVolumeSize(size, depth);
		}
		if (TryGetBool("vsync", out var vsync))
		{
			DisplayServer.WindowSetVsyncMode((DisplayServer.VSyncMode)(vsync ? 1 : 0));
			Engine.MaxFps = 0;
		}
		if (TryGetBool("vol_fog_filter", out var filter))
		{
			RenderingServer.EnvironmentSetVolumetricFogFilterActive(filter);
		}
		if (TryGetBool("glow_bicubic", out var bicubic))
		{
			RenderingServer.EnvironmentGlowSetUseBicubicUpscale(bicubic);
		}
		if (TryGetBool("glow_downsample", out var glowDownsample))
		{
			ProjectSettings.SetSetting("rendering/environment/glow/downsample_unused_levels", glowDownsample);
		}
		if (TryGetInt("shadow_filter", out var shadowFilter))
		{
			RenderingServer.DirectionalSoftShadowFilterSetQuality((RenderingServer.ShadowQuality)shadowFilter);
			RenderingServer.PositionalSoftShadowFilterSetQuality((RenderingServer.ShadowQuality)shadowFilter);
		}
		if (TryGetInt("shadow_quality", out var shadowQuality))
		{
			SettingsManager.Current.Video.ShadowQuality = (ShadowQuality)shadowQuality;
			SettingsManager.Current.Video.ApplyShadowQuality();
		}
		DynamicResolutionManager dynamicResolution = DynamicResolutionManager.Instance;
		if (dynamicResolution.IsValid())
		{
			if (TryGetFloat("dynres_min", out var dynresMin))
			{
				dynamicResolution.MinScale = dynresMin;
			}
			if (TryGetFloat("dynres_up_cooldown", out var upCooldown))
			{
				dynamicResolution.UpCooldown = upCooldown;
			}
			if (TryGetInt("dynres_down_samples", out var downSamples))
			{
				dynamicResolution.DownSamples = downSamples;
			}
			if (TryGetFloat("dynres_rise", out var rise))
			{
				dynamicResolution.RiseThreshold = rise;
			}
			if (TryGetFloat("dynres_headroom", out var headroom))
			{
				dynamicResolution.Headroom = headroom;
			}
		}
		if (viewport != null)
		{
			if (TryGetBool("fxaa", out var fxaa))
			{
				viewport.ScreenSpaceAA = (Viewport.ScreenSpaceAAEnum)(fxaa ? 1 : 0);
			}
			if (TryGetFloat("scale", out var scale))
			{
				viewport.Scaling3DScale = scale;
			}
			if (TryGetFloat("lod_threshold", out var lod))
			{
				viewport.MeshLodThreshold = lod;
			}
			if (TryGetInt("shadow_atlas", out var atlas))
			{
				viewport.PositionalShadowAtlasSize = atlas;
			}
		}
	}

	private static void ApplySsaoQualityAndSunShadowSize()
	{
		bool hasQuality = TryGetInt("ssao_quality", out var quality);
		bool hasHalf = TryGetBool("ssao_half", out var half);
		bool num = TryGetInt("dir_shadow_size", out var dirSize);
		if (hasQuality | hasHalf)
		{
			if (!hasQuality)
			{
				quality = (int)ProjectSettings.GetSetting("rendering/environment/ssao/quality");
			}
			if (!hasHalf)
			{
				half = (bool)ProjectSettings.GetSetting("rendering/environment/ssao/half_size");
			}
			RenderingServer.EnvironmentSetSsaoQuality((RenderingServer.EnvironmentSsaoQuality)quality, half, (float)ProjectSettings.GetSetting("rendering/environment/ssao/adaptive_target"), (int)ProjectSettings.GetSetting("rendering/environment/ssao/blur_passes"), (float)ProjectSettings.GetSetting("rendering/environment/ssao/fadeout_from"), (float)ProjectSettings.GetSetting("rendering/environment/ssao/fadeout_to"));
		}
		if (num)
		{
			RenderingServer.DirectionalShadowAtlasSetSize(dirSize, is16Bits: true);
		}
	}

	public static void ApplyToEnvironments(Node root)
	{
		if (root == null || (Values.Count == 0 && !VideoSettings.EffectSettingsAvailable))
		{
			return;
		}
		foreach (Node item in root.FindChildren("*", "WorldEnvironment", recursive: true, owned: false))
		{
			if (item is WorldEnvironment worldEnvironment)
			{
				ApplyToEnvironment(worldEnvironment.Environment);
			}
		}
	}

	public static void SetItemLightBudget(int budget)
	{
		if (_itemLightBudget.IsValid() && !Values.ContainsKey("item_light_budget"))
		{
			_itemLightBudget.Budget = budget;
		}
	}

	private static void WatchItemLights(SceneTree tree)
	{
		if (_watchingItemLights || tree == null)
		{
			return;
		}
		bool hasRange = TryGetFloat("item_light_range", out var maxRange);
		bool hasFade = TryGetFloat("item_light_fade", out var fadeBegin);
		bool hasBudget = TryGetFloat("item_light_budget", out var budget);
		bool isMobile = Game.Platform.IsMobile();
		if (!hasRange && !hasFade && !hasBudget && !isMobile)
		{
			return;
		}
		_watchingItemLights = true;
		ItemLightBudget lightBudget = null;
		if (hasBudget | isMobile)
		{
			int initialBudget = (hasBudget ? Mathf.RoundToInt(budget) : (SettingsManager.Current?.Video.ItemLightBudget ?? 0));
			lightBudget = new ItemLightBudget
			{
				Name = new StringName("ItemLightBudget"),
				Budget = initialBudget
			};
			_itemLightBudget = lightBudget;
			tree.Root.CallDeferred(Node.MethodName.AddChild, lightBudget);
		}
		tree.NodeAdded += delegate(Node node)
		{
			if (node is Light3D light3D && !(node is DirectionalLight3D) && IsItemLight(light3D))
			{
				if (hasRange && light3D is OmniLight3D omniLight3D && omniLight3D.OmniRange > maxRange)
				{
					omniLight3D.OmniRange = maxRange;
				}
				if (hasRange && light3D is SpotLight3D spotLight3D && spotLight3D.SpotRange > maxRange)
				{
					spotLight3D.SpotRange = maxRange;
				}
				if (hasFade)
				{
					light3D.DistanceFadeEnabled = true;
					light3D.DistanceFadeBegin = fadeBegin;
					light3D.DistanceFadeLength = 5f;
				}
				lightBudget?.Add(light3D);
			}
		};
	}

	private static bool IsItemLight(Node light)
	{
		for (Node node = light.Owner; node != null; node = node.Owner)
		{
			string path = node.SceneFilePath;
			if (!string.IsNullOrEmpty(path))
			{
				if (!path.Contains("/interactable_"))
				{
					return path.Contains("explosion");
				}
				return true;
			}
		}
		return false;
	}

	private static void WatchEnvironments(SceneTree tree)
	{
		if (_watchingEnvironments || tree == null || (!VideoSettings.EffectSettingsAvailable && !EnvironmentKeys.Any(Values.ContainsKey)))
		{
			return;
		}
		_watchingEnvironments = true;
		tree.NodeAdded += delegate(Node node)
		{
			if (node is WorldEnvironment worldEnvironment)
			{
				ApplyToEnvironment(worldEnvironment.Environment);
			}
		};
		ApplyToEnvironments(tree.Root);
	}

	public static void ApplyToMainMenu(Light3D sun1, Light3D sun2)
	{
		if (sun1 != null && TryGetBool("menu_sun1_shadow", out var shadow1))
		{
			sun1.ShadowEnabled = shadow1;
		}
		if (sun2 != null && TryGetBool("menu_sun2_shadow", out var shadow2))
		{
			sun2.ShadowEnabled = shadow2;
		}
		if (sun2 != null && TryGetBool("menu_sun2", out var visible2))
		{
			sun2.Visible = visible2;
		}
	}

	public static void ApplyToHalloweenScene(Node root)
	{
		if (root == null)
		{
			return;
		}
		bool hasLights = TryGetBool("halloween_lights", out var lightsVisible);
		bool hasSun2 = TryGetBool("halloween_sun2", out var sun2Visible);
		if (!hasLights && !hasSun2)
		{
			return;
		}
		bool isFirstSun = true;
		foreach (Node node in root.FindChildren("*", "Light3D", recursive: true, owned: false))
		{
			if (node is DirectionalLight3D sun)
			{
				if (!isFirstSun & hasSun2)
				{
					sun.Visible = sun2Visible;
				}
				isFirstSun = false;
			}
			else if (hasLights && node is Light3D light)
			{
				light.Visible = lightsVisible;
			}
		}
	}

	public static void ApplyToHelmetLight(Light3D light)
	{
		if (light != null && TryGetBool("helmet_shadow", out var shadow))
		{
			light.ShadowEnabled = shadow;
		}
	}

	public static bool GetBool(string key, bool defaultValue)
	{
		if (!TryGetBool(key, out var value))
		{
			return defaultValue;
		}
		return value;
	}

	public static int GetInt(string key, int defaultValue)
	{
		if (!TryGetInt(key, out var value))
		{
			return defaultValue;
		}
		return value;
	}

	public static float GetFloat(string key, float defaultValue)
	{
		if (!TryGetFloat(key, out var value))
		{
			return defaultValue;
		}
		return value;
	}

	public static string GetString(string key)
	{
		if (!Values.TryGetValue(key, out var text))
		{
			return null;
		}
		return text;
	}

	private static bool TryGetBool(string key, out bool value)
	{
		value = false;
		if (!Values.TryGetValue(key, out var text))
		{
			return false;
		}
		value = text == "1" || text.Equals("true", StringComparison.OrdinalIgnoreCase) || text == "on";
		return true;
	}

	private static bool TryGetInt(string key, out int value)
	{
		value = 0;
		if (Values.TryGetValue(key, out var text))
		{
			return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		}
		return false;
	}

	private static bool TryGetFloat(string key, out float value)
	{
		value = 0f;
		if (Values.TryGetValue(key, out var text))
		{
			return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
		}
		return false;
	}
}
