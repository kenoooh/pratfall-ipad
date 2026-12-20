#define QH_CRASH_REPORTER_ENABLED
using System;
using Godot;

[Tool]
[GlobalClass]
public partial class CosmeticConfig : Resource, IPersistentId
{
	[Export(PropertyHint.None, "")]
	public int ForceDisplayId = -1;

	[Export(PropertyHint.None, "")]
	public bool Disabled;

	[Export(PropertyHint.None, "")]
	public CosmeticSlotType SlotType;

	[Export(PropertyHint.None, "")]
	public StatsConfig Requirement;

	[Export(PropertyHint.None, "")]
	public bool IsDefault;

	[Export(PropertyHint.None, "")]
	public bool HasMesh = true;

	[Export(PropertyHint.None, "")]
	public PackedScene MeshScene;

	[Export(PropertyHint.None, "")]
	public Texture2D Texture;

	[Export(PropertyHint.None, "")]
	public Texture2D Icon;

	[Export(PropertyHint.None, "")]
	public Texture2D Mask;

	[Export(PropertyHint.None, "")]
	public Texture2D Emission;

	[Export(PropertyHint.None, "")]
	public Texture2D Normal;

	[Export(PropertyHint.None, "")]
	public string Name;

	[Export(PropertyHint.None, "")]
	public bool LockedInDemo = true;

	[Export(PropertyHint.None, "")]
	public bool HideInNonDemoIfNotUnlocked;

	[Export(PropertyHint.None, "")]
	public string CreatorCode = "";

	[Export(PropertyHint.None, "")]
	public bool IsSupporterPack;

	[Export(PropertyHint.None, "")]
	public PreorderPlatform PreorderBonusPlatform;

	[Export(PropertyHint.None, "")]
	public bool IsSpecialCosmetic;

	[Export(PropertyHint.None, "")]
	public Texture2D SpecialCosmeticIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D ButtonIcon;

	[Export(PropertyHint.None, "")]
	public bool IsVendingMachineCosmetic;

	[Export(PropertyHint.None, "")]
	public bool IsSeasonalEventCosmetic;

	[Export(PropertyHint.None, "")]
	public SeasonalEvent SeasonalEvent;

	[Export(PropertyHint.None, "")]
	public string PersistentId { get; set; }

	public virtual void GetTextures(IEntity entity, Action<Texture2D, Texture2D, Texture2D, Texture2D> callback)
	{
		callback(Texture, Mask, Emission, Normal);
	}

	public string GetDisplayName()
	{
		try
		{
			if (string.IsNullOrEmpty(Name))
			{
				return Name;
			}
			if (Name.Contains("{0}"))
			{
				string id = PersistentId.Right(PersistentId.Length - 2);
				if (ForceDisplayId != -1)
				{
					id = ForceDisplayId.ToString();
				}
				return string.Format(TranslationServer.Translate(new StringName(Name)), id);
			}
			return Name;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return Name;
		}
	}

	public virtual bool IsVisible()
	{
		if (Disabled)
		{
			return false;
		}
		if (IsSupporterPack && !DlcHelper.IsSupporterPackInstalled)
		{
			return false;
		}
		if (PreorderBonusPlatform != PreorderPlatform.None && !DlcHelper.IsPreorderBonusUnlocked(PreorderBonusPlatform))
		{
			return false;
		}
		if (HideInNonDemoIfNotUnlocked && !IsLocallyUnlocked())
		{
			return false;
		}
		if (!CreatorCode.IsNullOrEmpty())
		{
			if (SavegameManager.CurrentSavegame.UnlockedCreatorCodes.Contains(CreatorCode))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public bool IsLocallyUnlocked()
	{
		try
		{
			if (IsSupporterPack && !DlcHelper.IsSupporterPackInstalled)
			{
				return false;
			}
			if (PreorderBonusPlatform != PreorderPlatform.None)
			{
				return DlcHelper.IsPreorderBonusUnlocked(PreorderBonusPlatform);
			}
			if (IsVendingMachineCosmetic)
			{
				return SavegameManager.CurrentSavegame.UnlockedVendingMachineCosmetics.Contains(PersistentId);
			}
			if (Requirement == null)
			{
				return true;
			}
			if (Player.LocalPlayer.IsValid())
			{
				return Player.LocalPlayer.StatsRuntimeComponent.IsUnlocked(Requirement);
			}
			return false;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return false;
		}
	}
}
