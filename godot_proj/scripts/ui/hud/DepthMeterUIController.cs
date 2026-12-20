using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class DepthMeterUIController : Node, ILifecycleHandler
{
	public static DepthMeterUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control Parent;

	[Export(PropertyHint.None, "")]
	public Control Bar;

	[Export(PropertyHint.None, "")]
	public Control HeightReference;

	[Export(PropertyHint.None, "")]
	public Control BiomeMarker;

	[Export(PropertyHint.None, "")]
	public Control BiomeSpacer;

	[Export(PropertyHint.None, "")]
	public Control Indicator;

	[Export(PropertyHint.None, "")]
	public int IndicatorSizeY = 50;

	[Export(PropertyHint.None, "")]
	public Label DepthLabel;

	[Export(PropertyHint.None, "")]
	public int IndicatorOffset = 7;

	private readonly List<Control> _spawnedControls = new List<Control>();

	private int _lastDepth = int.MaxValue;

	private int _framesUntilDirty = -1;

	public void OnReady()
	{
		Instance = this;
		MarkDirty();
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(MarkDirty));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(MarkDirty));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
	}

	private void MarkDirty()
	{
		_framesUntilDirty = 3;
	}

	private void OnSettingsSaved()
	{
		_lastDepth = int.MaxValue;
	}

	private void UpdateBiomes()
	{
		_framesUntilDirty = -1;
		if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub)
		{
			Parent.Visible = false;
		}
		else
		{
			Parent.Visible = true;
		}
		foreach (Control spawnedControl in _spawnedControls)
		{
			spawnedControl.QueueFree();
		}
		_spawnedControls.Clear();
		BiomeMarker.Visible = false;
		if (!ProceduralCaveComponent.Instance.IsValid())
		{
			return;
		}
		BiomeDepthMapping[] biomeDepths = ProceduralCaveComponent.Instance.GetBiomeConfigDepths();
		float lastDepth = 0f;
		int markers = 1;
		for (int i = 0; i < biomeDepths.Length - 1; i++)
		{
			BiomeDepthMapping biome = biomeDepths[i];
			if (i == 0)
			{
				BiomeSpacer.CustomMinimumSize = new Vector2(BiomeSpacer.CustomMinimumSize.X, GetDepthInPixels((float)biome.MaxWorldDepth - lastDepth + 4f));
				lastDepth = biome.MaxWorldDepth;
				if (GameModeManager.Instance.GetCurrentMode().IsValid() && !GameModeManager.Instance.GetCurrentMode().GetIsSingleBiomeRun())
				{
					BiomeMarker.Visible = true;
				}
			}
			else if (biome.IsMarkedAsBiome)
			{
				Control spacerCopy = (Control)BiomeSpacer.Duplicate();
				BiomeSpacer.GetParent().AddChild(spacerCopy, forceReadableName: false, InternalMode.Disabled);
				spacerCopy.CustomMinimumSize = new Vector2(spacerCopy.CustomMinimumSize.X, GetDepthInPixels((float)biome.MaxWorldDepth - lastDepth + (float)markers));
				_spawnedControls.Add(spacerCopy);
				markers++;
				Control biomeMarkerCopy = (Control)BiomeMarker.Duplicate();
				BiomeMarker.GetParent().AddChild(biomeMarkerCopy, forceReadableName: false, InternalMode.Disabled);
				_spawnedControls.Add(biomeMarkerCopy);
				lastDepth = biome.MaxWorldDepth;
			}
		}
	}

	private float GetDepthInPixels(float depth)
	{
		if (!ProceduralCaveComponent.Instance.IsValid())
		{
			return 0f;
		}
		float bottom = ProceduralCaveComponent.Instance.GetBottomDepth();
		return Mathf.Clamp(HeightReference.Size.Y / bottom * depth, 0f, HeightReference.Size.Y);
	}

	private float GetCurrentIndicatedDepth()
	{
		if (Player.LocalPlayer.IsValid())
		{
			PlayerSpectateOnDeathComponent spectatorCmp = Player.LocalPlayer.PlayerSpectateOnDeathComponent;
			if (spectatorCmp.SpectatorCamera.IsValid())
			{
				return 0f - spectatorCmp.SpectatorCamera.GlobalPosition.Y;
			}
			return 0f - Player.LocalPlayer.GlobalPosition.Y;
		}
		return 0f;
	}

	public override void _Process(double delta)
	{
		if (_framesUntilDirty > 0 && ProceduralCaveComponent.Instance.IsValid() && HeightReference.Size.Y > 20f)
		{
			_framesUntilDirty--;
			if (_framesUntilDirty == 0)
			{
				UpdateBiomes();
			}
		}
		float reachedDepth = 0f;
		if (Player.LocalPlayer.IsValid())
		{
			reachedDepth = Player.LocalPlayer.DepthScoreComponent.MaxDepth;
		}
		Bar.CustomMinimumSize = new Vector2(Bar.CustomMinimumSize.X, GetDepthInPixels(reachedDepth));
		float indicatedDepth = GetCurrentIndicatedDepth();
		int roundedDepth = Helper.ConvertMetersToUserUnits(indicatedDepth);
		if (roundedDepth != _lastDepth)
		{
			_lastDepth = roundedDepth;
			Indicator.Position = new Vector2(0f, GetDepthInPixels(indicatedDepth) - Indicator.PivotOffset.Y + (float)IndicatorOffset);
			Indicator.Size = new Vector2(Indicator.Size.X, IndicatorSizeY);
			if (SettingsManager.Current.General.UseMetricUnits)
			{
				DepthLabel.Text = $"{roundedDepth}m";
			}
			else
			{
				DepthLabel.Text = $"{roundedDepth}ft";
			}
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
