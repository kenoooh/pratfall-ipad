using Godot;
using Godot.Collections;

[Tool]
[GlobalClass]
public partial class SteamVoiceSettingsHelper : Node
{
	public static SteamVoiceSettingsHelper Instance;

	[Export(PropertyHint.None, "")]
	public Dictionary<string, string> SettingsTexturesPaths;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	[DebugAction("Steam")]
	public void OpenSteamVoiceSettings()
	{
		string texturePath = SettingsTexturesPaths["en"];
		if (SettingsTexturesPaths.TryGetValue(SettingsManager.Current.General.Locale, out var settingsTexturePath))
		{
			texturePath = settingsTexturePath;
		}
		Texture2D texture = ResourceLoader.Load<Texture2D>(texturePath, null, ResourceLoader.CacheMode.Reuse);
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.ShowAudioSettingsPopupTitleText,
			Message = Localization.ShowAudioSettingsPopupText,
			OkButtonText = Localization.DialogOkText,
			HideCancelButton = true,
			ShowTexture = true,
			Texture = texture
		};
		DialogUIViewController.Instance.Show(options, delegate
		{
			Steam.OpenSteamSettingsOverlay();
		});
	}

	[DebugAction("Steam")]
	public void OpenSteamVoiceGuide()
	{
		Steam.OpenSteamWebOverlay("https://steamcommunity.com/sharedfiles/filedetails/?id=3704517669");
	}
}
