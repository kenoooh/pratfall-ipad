using Godot;
using Godot.Collections;

public static class ShaderCache
{
	private const string ShaderCachePath = "user://shader_cache";

	private const string ShaderCacheVersionFile = "user://shader_cache/qh_version.json";

	public static bool NeedsPrecompile()
	{
		if (GodotHelper.GetRenderer() != GodotRenderer.Compatibility)
		{
			return false;
		}
		if (!FileAccess.FileExists("user://shader_cache/qh_version.json"))
		{
			return true;
		}
		using FileAccess file = FileAccess.Open("user://shader_cache/qh_version.json", FileAccess.ModeFlags.Read);
		if (file == null)
		{
			return true;
		}
		string asText = file.GetAsText();
		string currentJson = Json.Stringify(GetShaderFingerprint());
		return asText != currentJson;
	}

	public static void MarkCompiled()
	{
		using FileAccess file = FileAccess.Open("user://shader_cache/qh_version.json", FileAccess.ModeFlags.Write);
		file?.StoreString(Json.Stringify(GetShaderFingerprint()));
	}

	public static Dictionary GetShaderFingerprint()
	{
		return new Dictionary
		{
			["godot"] = Game.Version.GetEngineVersion(),
			["renderer"] = ProjectSettings.GetSetting("rendering/renderer/rendering_method").AsString(),
			["gpu_name"] = RenderingServer.GetVideoAdapterName(),
			["gpu_vendor"] = RenderingServer.GetVideoAdapterVendor(),
			["gpu_api_version"] = RenderingServer.GetVideoAdapterApiVersion()
		};
	}

	public static void ClearShaderCache()
	{
		string shaderCachePath = GetShaderCachePath();
		if (DirAccess.DirExistsAbsolute(shaderCachePath))
		{
			FileHelper.DeleteDirectoryRecursive(shaderCachePath);
			if (!DirAccess.DirExistsAbsolute(shaderCachePath))
			{
				DirAccess.MakeDirAbsolute(shaderCachePath);
			}
		}
	}

	public static string GetShaderCachePath()
	{
		return "user://shader_cache";
	}

	public static string GetShaderCachePathGlobalized()
	{
		return ProjectSettings.GlobalizePath(GetShaderCachePath());
	}
}
