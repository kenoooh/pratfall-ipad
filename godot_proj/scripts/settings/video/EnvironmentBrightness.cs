using System.Collections.Generic;
using Godot;

public static class EnvironmentBrightness
{
	private static readonly Dictionary<ulong, float> _baseBrightness = new Dictionary<ulong, float>();

	public static float Factor => SettingsManager.Current.Video.Brightness;

	public static float GetFactor(float strength)
	{
		return 1f + (Factor - 1f) * strength;
	}

	public static Environment GetDisplayedEnvironment(Viewport viewport)
	{
		if (viewport == null)
		{
			return null;
		}
		Camera3D camera = viewport.GetCamera3D();
		if (camera != null && camera.Environment != null)
		{
			return camera.Environment;
		}
		return viewport.FindWorld3D()?.Environment;
	}

	public static void Apply(Environment environment)
	{
		Apply(environment, Factor);
	}

	public static void Apply(Environment environment, float factor)
	{
		if (environment == null)
		{
			return;
		}
		string path = environment.ResourcePath;
		if (string.IsNullOrEmpty(path) || path.Contains("::"))
		{
			ulong id = environment.GetInstanceId();
			if (!_baseBrightness.TryGetValue(id, out var baseBrightness))
			{
				baseBrightness = environment.AdjustmentBrightness;
				_baseBrightness[id] = baseBrightness;
			}
			environment.AdjustmentBrightness = baseBrightness * factor;
		}
	}

	public static void SetBase(Environment environment, float baseBrightness)
	{
		if (environment != null)
		{
			_baseBrightness[environment.GetInstanceId()] = baseBrightness;
			environment.AdjustmentBrightness = baseBrightness * Factor;
		}
	}
}
