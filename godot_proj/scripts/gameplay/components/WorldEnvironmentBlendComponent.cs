#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class WorldEnvironmentBlendComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public WorldEnvironment WorldEnvironment;

	[Export(PropertyHint.None, "")]
	public int BlendDepth = 5;

	[Export(PropertyHint.None, "")]
	public float BlendSpeed = 1f;

	[Export(PropertyHint.None, "")]
	public Color DefaultFlareColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[ExportGroup("Spectator Fog", "")]
	[Export(PropertyHint.None, "")]
	public Color SpectatorFogLightColor = Colors.Black;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogLightEnergy = 1f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogSunScatter;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogDensity = 1f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogSkyAffect = 1f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogHeight;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogHeightDensity;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogDepthCurve = 2.73f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogDepthBegin = 10f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogDepthEnd = 30f;

	private Godot.Environment targetEnvironment;

	private float _blendAmount;

	private float _targetBlendAmount;

	private float _lastBlendAmount;

	private bool _alwaysUpdateEnvironment;

	private Godot.Environment _fromEnvironment;

	private Godot.Environment _toEnvironment;

	private float _lastBlend;

	private float _lastDistance;

	private bool _wasSpectating;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		targetEnvironment = (Godot.Environment)WorldEnvironment.Environment.Duplicate();
		WorldEnvironment.Environment = targetEnvironment;
		GraphicsProfile.ApplyToEnvironment(targetEnvironment);
	}

	[DebugAction("Environment")]
	private void SetAlwaysUpdate()
	{
		_alwaysUpdateEnvironment = true;
	}

	public override void _Process(double delta)
	{
		try
		{
			if (Enabled && Player.LocalPlayer.IsValid())
			{
				Vector3I position = Player.LocalPlayer.GlobalPosition.RoundToVector3I();
				if (FreeFlyCamera.Instance.IsValid() && FreeFlyCamera.Instance.Camera.IsValid())
				{
					position = FreeFlyCamera.Instance.Camera.GlobalPosition.RoundToVector3I();
				}
				int currentBiomeIndex = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(position + Vector3I.Up * BlendDepth);
				BiomeDepthMapping biomeFrom = GetValidEnvironmentInDirection(currentBiomeIndex, -1);
				int nextBiomeIndex = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(position + Vector3I.Down * BlendDepth);
				BiomeDepthMapping biomeToMapping = GetValidEnvironmentInDirection(nextBiomeIndex, 1);
				float distance = Mathf.Abs((float)position.Y) - (float)ProceduralCaveComponent.Instance.GetTotalDepth(biomeToMapping);
				distance = 1f + distance / (float)BlendDepth;
				_targetBlendAmount = Mathf.Clamp(distance, 0f, 1f);
				if (Mathf.Abs(_lastDistance - distance) > (float)BlendDepth)
				{
					_blendAmount = _targetBlendAmount;
				}
				_lastDistance = distance;
				_blendAmount = Mathf.Lerp(_blendAmount, _targetBlendAmount, BlendSpeed * (float)delta);
				BlendEnvironments(biomeFrom.Biome.Environment, biomeToMapping.Biome.Environment, _blendAmount, PlayerHudController.Instance.IsSpectating);
				if ((Mathf.IsEqualApprox(_targetBlendAmount, 1f) || Mathf.IsEqualApprox(_targetBlendAmount, 0f)) && !GameOverUIController.Instance.IsVisible() && WorldEntity.Instance.IsValid() && !WorldEntity.Instance.GameHasEnded && IsAnyPlayerAlive() && (!YarnBallEntity.Instance.IsValid() || !YarnBallEntity.Instance.DeathComponent.IsDead()) && biomeFrom.Biome.MusicType != MusicType.None)
				{
					MusicManager.Instance.FadeToMusic(biomeFrom.Biome.MusicType);
				}
				if (Player.LocalPlayer.IsValid())
				{
					Player.LocalPlayer.AmbientLight.LightColor = biomeFrom.Biome.AmbientLight.Lerp(biomeToMapping.Biome.AmbientLight, _blendAmount);
				}
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private bool IsAnyPlayerAlive()
	{
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid() && !player.DeathComponent.IsDead())
			{
				return true;
			}
		}
		return false;
	}

	public Color GetFlareColor()
	{
		if (!Enabled)
		{
			return DefaultFlareColor;
		}
		Vector3I position = Player.LocalPlayer.GlobalPosition.RoundToVector3I();
		int currentBiomeIndex = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(position + Vector3I.Up * BlendDepth);
		BiomeDepthMapping validEnvironmentInDirection = GetValidEnvironmentInDirection(currentBiomeIndex, -1);
		int nextBiomeIndex = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(position + Vector3I.Down * BlendDepth);
		BiomeDepthMapping biomeToMapping = GetValidEnvironmentInDirection(nextBiomeIndex, 1);
		return validEnvironmentInDirection.Biome.FlareLightColor.Lerp(biomeToMapping.Biome.FlareLightColor, _blendAmount);
	}

	private BiomeDepthMapping GetValidEnvironmentInDirection(int index, int dir)
	{
		BiomeDepthMapping biome = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(index);
		if (biome.Biome.Environment.IsValid())
		{
			return biome;
		}
		return GetValidEnvironmentInDirection(index + dir, dir);
	}

	private void BlendEnvironments(Godot.Environment from, Godot.Environment to, float blend, bool isSpectating)
	{
		if (!_alwaysUpdateEnvironment && from == _fromEnvironment && to == _toEnvironment && blend.ApproximatelyEqual(_lastBlend) && isSpectating == _wasSpectating)
		{
			return;
		}
		_wasSpectating = isSpectating;
		_fromEnvironment = from;
		_toEnvironment = to;
		_lastBlend = blend;
		if (blend.ApproximatelyEqual(0f))
		{
			if (targetEnvironment.BackgroundMode != from.BackgroundMode)
			{
				targetEnvironment.BackgroundMode = from.BackgroundMode;
			}
			if (targetEnvironment.AmbientLightSource != from.AmbientLightSource)
			{
				targetEnvironment.AmbientLightSource = from.AmbientLightSource;
			}
			if (targetEnvironment.FogMode != from.FogMode)
			{
				targetEnvironment.FogMode = from.FogMode;
			}
			if (targetEnvironment.GlowBlendMode != from.GlowBlendMode)
			{
				targetEnvironment.GlowBlendMode = from.GlowBlendMode;
			}
			if (targetEnvironment.GlowMap != from.GlowMap)
			{
				targetEnvironment.GlowMap = from.GlowMap;
			}
		}
		if (blend.ApproximatelyEqual(1f))
		{
			if (targetEnvironment.BackgroundMode != to.BackgroundMode)
			{
				targetEnvironment.BackgroundMode = to.BackgroundMode;
			}
			if (targetEnvironment.AmbientLightSource != to.AmbientLightSource)
			{
				targetEnvironment.AmbientLightSource = to.AmbientLightSource;
			}
			if (targetEnvironment.FogMode != to.FogMode)
			{
				targetEnvironment.FogMode = to.FogMode;
			}
			if (targetEnvironment.GlowBlendMode != to.GlowBlendMode)
			{
				targetEnvironment.GlowBlendMode = to.GlowBlendMode;
			}
			if (targetEnvironment.GlowMap != to.GlowMap)
			{
				targetEnvironment.GlowMap = to.GlowMap;
			}
		}
		targetEnvironment.BackgroundColor = from.BackgroundColor.Lerp(to.BackgroundColor, blend);
		targetEnvironment.BackgroundEnergyMultiplier = Mathf.Lerp(from.BackgroundEnergyMultiplier, to.BackgroundEnergyMultiplier, blend);
		targetEnvironment.AmbientLightColor = from.AmbientLightColor.Lerp(to.AmbientLightColor, blend);
		targetEnvironment.AmbientLightEnergy = Mathf.Lerp(from.AmbientLightEnergy, to.AmbientLightEnergy, blend);
		targetEnvironment.TonemapExposure = Mathf.Lerp(from.TonemapExposure, to.TonemapExposure, blend);
		targetEnvironment.SsaoRadius = Mathf.Lerp(from.SsaoRadius, to.SsaoRadius, blend);
		targetEnvironment.SsaoIntensity = Mathf.Lerp(from.SsaoIntensity, to.SsaoIntensity, blend);
		targetEnvironment.SsaoDetail = Mathf.Lerp(from.SsaoDetail, to.SsaoDetail, blend);
		targetEnvironment.SsaoSharpness = Mathf.Lerp(from.SsaoSharpness, to.SsaoSharpness, blend);
		targetEnvironment.SsaoHorizon = Mathf.Lerp(from.SsaoHorizon, to.SsaoHorizon, blend);
		targetEnvironment.SsaoLightAffect = Mathf.Lerp(from.SsaoLightAffect, to.SsaoLightAffect, blend);
		targetEnvironment.SsaoAOChannelAffect = Mathf.Lerp(from.SsaoAOChannelAffect, to.SsaoAOChannelAffect, blend);
		for (int i = 0; i < 7; i++)
		{
			targetEnvironment.SetGlowLevel(i, Mathf.Lerp(from.GetGlowLevel(i), to.GetGlowLevel(i), blend));
		}
		targetEnvironment.GlowIntensity = Mathf.Lerp(from.GlowIntensity, to.GlowIntensity, blend);
		targetEnvironment.GlowStrength = Mathf.Lerp(from.GlowStrength, to.GlowStrength, blend);
		targetEnvironment.GlowBloom = Mathf.Lerp(from.GlowBloom, to.GlowBloom, blend);
		targetEnvironment.GlowHdrThreshold = Mathf.Lerp(from.GlowHdrThreshold, to.GlowHdrThreshold, blend);
		targetEnvironment.GlowHdrScale = Mathf.Lerp(from.GlowHdrScale, to.GlowHdrScale, blend);
		targetEnvironment.GlowHdrLuminanceCap = Mathf.Lerp(from.GlowHdrLuminanceCap, to.GlowHdrLuminanceCap, blend);
		targetEnvironment.GlowMapStrength = Mathf.Lerp(from.GlowMapStrength, to.GlowMapStrength, blend);
		if (isSpectating)
		{
			targetEnvironment.FogEnabled = true;
			targetEnvironment.FogLightColor = SpectatorFogLightColor;
			targetEnvironment.FogLightEnergy = SpectatorFogLightEnergy;
			targetEnvironment.FogSunScatter = SpectatorFogSunScatter;
			targetEnvironment.FogDensity = SpectatorFogDensity;
			targetEnvironment.FogSkyAffect = SpectatorFogSkyAffect;
			if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
			{
				targetEnvironment.FogSkyAffect = 1f;
			}
			targetEnvironment.FogHeight = SpectatorFogHeight;
			targetEnvironment.FogHeightDensity = SpectatorFogHeightDensity;
			targetEnvironment.FogDepthCurve = SpectatorFogDepthCurve;
			targetEnvironment.FogDepthBegin = SpectatorFogDepthBegin;
			targetEnvironment.FogDepthEnd = SpectatorFogDepthEnd;
		}
		else
		{
			targetEnvironment.FogEnabled = to.FogEnabled;
			targetEnvironment.FogLightColor = from.FogLightColor.Lerp(to.FogLightColor, blend);
			targetEnvironment.FogLightEnergy = Mathf.Lerp(from.FogLightEnergy, to.FogLightEnergy, blend);
			targetEnvironment.FogSunScatter = Mathf.Lerp(from.FogSunScatter, to.FogSunScatter, blend);
			targetEnvironment.FogDensity = Mathf.Lerp(from.FogDensity, to.FogDensity, blend);
			targetEnvironment.FogSkyAffect = Mathf.Lerp(from.FogSkyAffect, to.FogSkyAffect, blend);
			if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
			{
				targetEnvironment.FogSkyAffect = 1f;
			}
			targetEnvironment.FogHeight = Mathf.Lerp(from.FogHeight, to.FogHeight, blend);
			targetEnvironment.FogHeightDensity = Mathf.Lerp(from.FogHeightDensity, to.FogHeightDensity, blend);
			targetEnvironment.FogDepthCurve = Mathf.Lerp(from.FogDepthCurve, to.FogDepthCurve, blend);
			targetEnvironment.FogDepthBegin = Mathf.Lerp(from.FogDepthBegin, to.FogDepthBegin, blend);
			targetEnvironment.FogDepthEnd = Mathf.Lerp(from.FogDepthEnd, to.FogDepthEnd, blend);
		}
		targetEnvironment.VolumetricFogEnabled = to.VolumetricFogEnabled;
		GraphicsProfile.SetSceneVolumetricFog(targetEnvironment, to.VolumetricFogEnabled);
		targetEnvironment.VolumetricFogDensity = Mathf.Lerp(from.VolumetricFogDensity, to.VolumetricFogDensity, blend);
		targetEnvironment.VolumetricFogAlbedo = from.VolumetricFogAlbedo.Lerp(to.VolumetricFogAlbedo, blend);
		targetEnvironment.VolumetricFogEmission = from.VolumetricFogEmission.Lerp(to.VolumetricFogEmission, blend);
		targetEnvironment.VolumetricFogEmissionEnergy = Mathf.Lerp(from.VolumetricFogEmissionEnergy, to.VolumetricFogEmissionEnergy, blend);
		targetEnvironment.VolumetricFogLength = Mathf.Lerp(from.VolumetricFogLength, to.VolumetricFogLength, blend);
		EnvironmentBrightness.SetBase(targetEnvironment, Mathf.Lerp(from.AdjustmentBrightness, to.AdjustmentBrightness, blend));
		targetEnvironment.AdjustmentContrast = Mathf.Lerp(from.AdjustmentContrast, to.AdjustmentContrast, blend);
		targetEnvironment.AdjustmentSaturation = Mathf.Lerp(from.AdjustmentSaturation, to.AdjustmentSaturation, blend);
		GraphicsProfile.ApplyToEnvironment(targetEnvironment);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.WorldEnvironmentBlendComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
