using Godot;

[Tool]
[GlobalClass]
public partial class StatsConfig : Resource, IPersistentId
{
	[Export(PropertyHint.None, "")]
	public string Name;

	[Export(PropertyHint.None, "")]
	public string Description;

	[Export(PropertyHint.None, "")]
	public Texture2D Icon;

	[Export(PropertyHint.None, "")]
	public StatsRuntimeBehavior BehaviorType;

	[Export(PropertyHint.None, "")]
	public bool CanUnlockInHub;

	[Export(PropertyHint.None, "")]
	public bool CanUnlockInDemo;

	[Export(PropertyHint.None, "")]
	public bool CanUnlockInStoryMode = true;

	[Export(PropertyHint.None, "")]
	public bool CanUnlockInChallengeMode = true;

	[Export(PropertyHint.None, "")]
	public bool CanUnlockInProgressionMode = true;

	[Export(PropertyHint.None, "")]
	public bool LoadFromSavegame = true;

	[Export(PropertyHint.None, "")]
	public bool ShowToastOnUnlock = true;

	[Export(PropertyHint.None, "")]
	public bool ShowProgressbarIfAvailable = true;

	[Export(PropertyHint.None, "")]
	public bool AllowProgressInCustomMode;

	[Export(PropertyHint.None, "")]
	public Achievement Achievement;

	[Export(PropertyHint.None, "")]
	public string PersistentId { get; set; }
}
