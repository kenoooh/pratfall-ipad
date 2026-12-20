public struct SceneLoadSettings
{
	public static readonly SceneLoadSettings Instant = new SceneLoadSettings
	{
		LoadMode = SceneLoadMode.Single,
		ShowLoadingScreen = false,
		AutoHideLoadingScreen = false,
		LoadAsync = false
	};

	public static readonly SceneLoadSettings Default = new SceneLoadSettings
	{
		LoadMode = SceneLoadMode.Single,
		ShowLoadingScreen = true,
		HideLoadingScreenText = false,
		AutoHideLoadingScreen = true,
		LoadAsync = false
	};

	public SceneLoadMode LoadMode;

	public bool ShowLoadingScreen;

	public bool HideLoadingScreenText;

	public bool AutoHideLoadingScreen;

	public bool LoadAsync;
}
