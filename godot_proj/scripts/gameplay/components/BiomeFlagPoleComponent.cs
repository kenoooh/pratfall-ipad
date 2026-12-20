using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class BiomeFlagPoleComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Texture2D FlagPoleIcon;

	[Export(PropertyHint.None, "")]
	public Area3D PlayerEnterArea;

	[Export(PropertyHint.None, "")]
	public Node3D DogVisuals;

	[Export(PropertyHint.None, "")]
	public AudioClip DogDisappearClip;

	[Export(PropertyHint.None, "")]
	public HudMarkerComponent FlagPoleMarker;

	[Export(PropertyHint.None, "")]
	public HudMarkerComponent DogMarker;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D StuckParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D DisappearParticles;

	[Export(PropertyHint.None, "")]
	public AnimationPlayer DogAnimationPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D StruggleAudioPlayer;

	[Export(PropertyHint.None, "")]
	public float HideDogDelay = 1f;

	private static StringName StuckAnimationName = new StringName("stuck_in_hole");

	private static StringName DisappearAnimationName = new StringName("disappear_into_hole");

	private BiomeDepthMapping _biomeMapping;

	private float _currentCheckDelay;

	private JobHandle _wallCooldownJob;

	private NetworkVarBool _isActivated = new NetworkVarBool();

	private IEntity __internalEntity;

	public BiomeDepthMapping BiomeDepthMapping => _biomeMapping;

	public bool IsActivated => _isActivated.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isActivated);
		_isActivated.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				ActivateFlagPole();
			}
		};
	}

	public void OnStart()
	{
		_biomeMapping = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(ProceduralCaveComponent.Instance.GetIndexForDepthPosition(base.GlobalPosition.RoundToVector3I() + Vector3I.Up * 5));
		NodeInstanceRegistry.Instance.RegisterNode(this);
		if (PlayerEnterArea.IsValid())
		{
			PlayerEnterArea.BodyEntered += OnPlayerEnteredArea;
		}
		if (DogAnimationPlayer.IsValid())
		{
			DogAnimationPlayer.Play(StuckAnimationName);
		}
	}

	public void OnDestroy()
	{
		NodeInstanceRegistry.Instance.UnregisterNode(this);
	}

	private void OnPlayerEnteredArea(Node3D body)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isActivated.Value = true;
		}
	}

	private void ActivateFlagPole()
	{
		SetVisibleThroughWall(visible: true);
		Job.Cancel(ref _wallCooldownJob);
		if (StruggleAudioPlayer.IsValid())
		{
			StruggleAudioPlayer.Stop();
		}
		DogDisappearClip.Play(DogVisuals.GlobalPosition);
		DogMarker.Enabled = false;
		FlagPoleMarker.Enabled = true;
		if (StuckParticles.IsValid())
		{
			StuckParticles.Emitting = false;
		}
		if (DisappearParticles.IsValid())
		{
			DisappearParticles.Emitting = true;
		}
		if (DogAnimationPlayer.IsValid())
		{
			DogAnimationPlayer.Play(DisappearAnimationName);
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid() && DogVisuals.IsValid())
			{
				DogVisuals.Visible = false;
			}
		}, HideDogDelay);
	}

	public void ShowThroughWallFor(float seconds)
	{
		if ((bool)_isActivated)
		{
			return;
		}
		SetVisibleThroughWall(visible: true);
		Job.Cancel(ref _wallCooldownJob);
		_wallCooldownJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				SetVisibleThroughWall(visible: false);
			}
		}, seconds);
	}

	private void SetVisibleThroughWall(bool visible)
	{
		DogMarker.Enabled = visible;
	}

	public override void _Process(double delta)
	{
		_currentCheckDelay += (float)delta;
		if (_currentCheckDelay > 5f && ProceduralCaveComponent.Instance.IsValid() && Player.LocalPlayer.IsValid())
		{
			_currentCheckDelay = 0f;
			BiomeDepthMapping playerBiome = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(ProceduralCaveComponent.Instance.GetIndexForDepthPosition(Player.LocalPlayer.GlobalPosition.RoundToVector3I() + Vector3I.Up * 5));
			SetFlagPoleVisible(playerBiome == _biomeMapping);
		}
	}

	private void SetFlagPoleVisible(bool visible)
	{
		if (!visible)
		{
			FlagPoleMarker.Enabled = false;
		}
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
		return ComponentType.BiomeFlagPoleComponent;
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
