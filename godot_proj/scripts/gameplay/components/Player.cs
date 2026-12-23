#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

public partial class Player : RigidBody3DEntity, ILifecycleHandler
{
	private static bool IsMobileRuntime => Game.IsRunningOnMobile || OS.GetName() == "Android" || OS.GetName() == "iOS";

	public static Player LocalPlayer;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D BodyMesh;

	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public Node3D CameraForward;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] OverlayInstances;

	[Export(PropertyHint.None, "")]
	public Label3D Nameplate;

	[Export(PropertyHint.None, "")]
	public Label3D SpectatorNameplate;

	[Export(PropertyHint.None, "")]
	public Sprite3D PlatformSprite;

	[Export(PropertyHint.None, "")]
	public Sprite3D SpectatorPlatformSprite;

	[Export(PropertyHint.None, "")]
	public float BillboardOffsetMultiplier = -1300f;

	[Export(PropertyHint.None, "")]
	public double PlatformSpriteBasePixelSize = 2000.0;

	private const string PlatformIconMaterialPath = "res://assets/materials/platform_icon_material.tres";

	private static readonly StringName PlatformIconTextureParam = new StringName("icon_texture");

	private static readonly StringName PlatformIconBrightnessParam = new StringName("brightness_compensation");

	private ShaderMaterial _platformIconMaterial;

	private ShaderMaterial _spectatorPlatformIconMaterial;

	private float _platformIconBrightness = 1f;

	[Export(PropertyHint.None, "")]
	public float PlatformSpriteReferenceFontSize = 32f;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesHiddenLocally;

	[Export(PropertyHint.None, "")]
	public Node3D HelmetLightSocket;

	[Export(PropertyHint.None, "")]
	public SpotLight3D HelmetLight;

	[Export(PropertyHint.None, "")]
	public float PlayerHeight = 1.8f;

	[Export(PropertyHint.None, "")]
	public int NameplateSizeMultiplier = 5;

	[Export(PropertyHint.None, "")]
	public OmniLight3D AmbientLight;

	[Export(PropertyHint.None, "")]
	public Node3D HatSlot;

	[Export(PropertyHint.None, "")]
	public FlagCosmeticConfig FlagCosmeticConfig;

	public Action<Color> OnPlayerColorChanged;

	public Action<bool> OnNodesHiddenLocally;

	private readonly NetworkVarVector3 _position = new NetworkVarVector3();

	private readonly NetworkVarVector3 _velocity = new NetworkVarVector3();

	private readonly NetworkVarVector3 _rotation = new NetworkVarVector3();

	private readonly NetworkVarByte _color = new NetworkVarByte(0);

	private readonly NetworkVarString _name = new NetworkVarString();

	private readonly NetworkVarBool _isPaused = new NetworkVarBool();

	private readonly NetworkVarBool _isUsingMods = new NetworkVarBool();

	private readonly NetworkVarString _flagRegion = new NetworkVarString();

	private readonly NetworkVarInt _platformType = new NetworkVarInt();

	private Color _currentColor;

	private Node3D _originalLightParent;

	private Transform3D _originalLightTransform;

	private bool _helmetShadowDefault;

	private bool _nodesHiddenLocally;

	private HashSet<GeometryInstance3D> _shadowlessHiddenNodes;

	private Vector3 _lastFinitePlayerPosition;

	private Vector3 _lastFinitePlayerVelocity;

	private string _profanityFilteredName = "";

	private int _profanityFilterRequest;

	public int RagdollCorrections;

	public float RagdollMaxCorrection;

	private bool _isJoyLightOwner;

	private const float AmbientLightStepSq = 4f;

	private const bool AmbientLightStepDefault = false;

	private static int _ambientLightStepEnabled = -1;

	private Vector3 _ambientLightOffset;

	public NetworkLobbyMember LobbyMember { get; private set; }

	public bool NodesHiddenLocallyVisiblity => _nodesHiddenLocally;

	public string GetFlagRegion()
	{
		return _flagRegion.Value;
	}

	public void SetFlagRegion(string region)
	{
		if (base.NetworkComponent.HasAuthority())
		{
			_flagRegion.Value = region;
			base.NetworkComponent.SendEvent(174, new NetworkEventString(region), NetworkMessageSendOption.Reliable, "Constants.EventIdFlagUpdate");
		}
	}

	public override void _EnterTree()
	{
		HideMobileAvatarForFirstPersonView();
		base._EnterTree();
		if (HelmetLight.IsValid())
		{
			_originalLightParent = HelmetLight.GetParentNode3D();
			_originalLightTransform = HelmetLight.Transform;
		}
		if (!base.NetworkComponent.HasAuthority() && Camera.IsValid())
		{
			Camera.ClearCurrent(enableNext: false);
		}
	}

	public override void _Ready()
	{
		base._Ready();
		// Hide the local avatar before network/cosmetic initialization. Mobile
		// exports may omit cosmetic NodePath arrays, and a cosmetic error must
		// never leave the first-person camera inside the character mesh.
		HideBodyPartsForLocalPlayer();
		if (GodotHelper.GetRenderer() != GodotRenderer.ForwardPlus)
		{
			HelmetLight.ShadowEnabled = false;
		}
		_helmetShadowDefault = GodotHelper.GetRenderer() == GodotRenderer.ForwardPlus;
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
		RagdollComponent ragdollComponent = base.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Combine(ragdollComponent.OnRagdollChanged, new Action<bool>(OnRagdollChanged));
		SetupNetwork();
		ApplyHelmetShadow();
		SetupPlatformIconMaterials();
		if (base.NetworkComponent.HasAuthority())
		{
			LocalPlayer = this;
			PlatformSprite.Visible = false;
			SpectatorPlatformSprite.Visible = false;
			_name.Value = Game.Platform.GetUser().Name;
			_isUsingMods.Value = ModManager.EnabledModCount > 0;
			_platformType.Value = (int)Game.Platform.GetPlatform();
			UpdateInputJoyLight();
			Input.JoyConnectionChanged += OnJoyConnectionChanged;
			_isJoyLightOwner = true;
		}
		if (SavegameManager.CurrentSavegame != null && IsLocalPlayer())
		{
			SetColor(SavegameManager.CurrentSavegame.PlayerColorIndex, save: false);
			if (SavegameManager.CurrentSavegame.FlagRegion.IsNotNullOrEmpty())
			{
				_flagRegion.Value = SavegameManager.CurrentSavegame.FlagRegion;
			}
			else
			{
				_flagRegion.Value = Game.Platform.GetCurrentRegionISOCode().ToUpperInvariant();
			}
		}
		PlayerManager.Instance.RegisterPlayer(this);
		HitPointsComponent hitPointsComponent = base.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, new Action<ushort, NetworkComponent>(OnHitPointsChange));
		Nameplate.PixelSize /= NameplateSizeMultiplier;
		SpectatorNameplate.PixelSize /= NameplateSizeMultiplier;
		HideBodyPartsForLocalPlayer();
		UpdateNameplateVisibility();
	}

	public void OnStart()
	{
		if (!base.NetworkComponent.HasAuthority())
		{
			HelmetLight.Reparent(HelmetLightSocket);
			HelmetLight.Transform = Transform3D.Identity;
		}
		NetworkComponent networkComponent = base.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		OnPostLevelLoad();
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 142)
		{
			Teleport(eventData.GetEvent<NetworkEventVector3>().Value);
		}
		if (eventId == 152)
		{
			ResetRagdoll();
		}
		if (eventId == 174)
		{
			base.PlayerCosmeticsComponent.ApplyCosmeticConfig(FlagCosmeticConfig);
		}
	}

	private void OnPostLevelLoad()
	{
		AmbientLight.Visible = false;
		if (WorldEntity.Instance.IsValid())
		{
			HelmetLight.Visible = !WorldEntity.Instance.IsHub;
			AmbientLight.Visible = IsLocalPlayer() && !WorldEntity.Instance.IsHub;
		}
	}

	private void SetupNetwork()
	{
		LobbyMember = Network.LobbyManager.GetMemberByIndex(base.NetworkComponent.OwnerIndex.Value);
		NetworkComponent networkComponent = base.NetworkComponent;
		networkComponent.OnAuthorityChanged = (NetworkComponent.AuthorityChangedCallback)Delegate.Combine(networkComponent.OnAuthorityChanged, (NetworkComponent.AuthorityChangedCallback)delegate
		{
			LobbyMember = Network.LobbyManager.GetMemberByIndex(base.NetworkComponent.OwnerIndex.Value);
		});
		base.NetworkComponent.RegisterVar(_position, NetworkMessageSendOption.Unreliable);
		base.NetworkComponent.RegisterVar(_velocity, NetworkMessageSendOption.Unreliable);
		base.NetworkComponent.RegisterVar(_rotation, NetworkMessageSendOption.Unreliable);
		base.NetworkComponent.RegisterVar(_color);
		base.NetworkComponent.RegisterVar(_name);
		base.NetworkComponent.RegisterVar(_isPaused);
		base.NetworkComponent.RegisterVar(_isUsingMods);
		base.NetworkComponent.RegisterVar(_flagRegion);
		base.NetworkComponent.RegisterVar(_platformType);
		_position.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (!newValue.IsFinite())
			{
				Log.Error($"player network position is not finite\n:{newValue}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\Player.cs", 248);
			}
			else if (base.GlobalPosition.DistanceSquaredTo(newValue) > 0.040000003f)
			{
				SetRemotePosition(newValue);
				base.LinearVelocity = _velocity.Value;
			}
		};
		_velocity.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (!newValue.IsFinite())
			{
				Log.Error($"player network velocity is not finite\n: {newValue}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\Player.cs", 262);
			}
			else if (base.LinearVelocity.DistanceSquaredTo(newValue) > 0.010000001f)
			{
				SetRemotePosition(_position.Value);
				base.LinearVelocity = newValue;
			}
		};
		_rotation.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			base.GlobalRotation = newValue;
		};
		_color.OnRemoteValueChanged += delegate(byte newValue)
		{
			SetColor(newValue, save: false);
		};
		_platformType.OnValueChanged += delegate
		{
			UpdateNameplatePlatformIcon();
		};
		_name.OnValueChanged += delegate(string s)
		{
			if (IsLocalPlayer())
			{
				_profanityFilteredName = s;
			}
			else
			{
				int request = ++_profanityFilterRequest;
				Game.Platform.ProfanityFilterString(s, delegate(bool success, string filteredText)
				{
					if (GodotObject.IsInstanceValid(this) && request == _profanityFilterRequest && success)
					{
						_profanityFilteredName = filteredText;
						Nameplate.Text = filteredText;
						SpectatorNameplate.Text = filteredText;
						UpdateNameplatePlatformIcon();
					}
				});
			}
		};
		_isPaused.OnValueChanged += delegate
		{
			if (PlayerManager.Instance.IsValid())
			{
				PlayerManager.Instance.ProcessPlayerPausedChange();
			}
		};
		SetColor((byte)_color);
	}

	public void OnDestroy()
	{
		if (LocalPlayer == this)
		{
			LocalPlayer = null;
		}
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
		RagdollComponent ragdollComponent = base.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Remove(ragdollComponent.OnRagdollChanged, new Action<bool>(OnRagdollChanged));
		PlayerManager.Instance.UnregisterPlayer(this);
		HitPointsComponent hitPointsComponent = base.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Remove(hitPointsComponent.OnHitPointsChange, new Action<ushort, NetworkComponent>(OnHitPointsChange));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		if (_isJoyLightOwner)
		{
			_isJoyLightOwner = false;
			Input.JoyConnectionChanged -= OnJoyConnectionChanged;
			SetJoyLight(HealthToJoyColor(1f));
		}
		NetworkComponent networkComponent = base.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	private void SetRemotePosition(Vector3 position)
	{
		if (base.RagdollComponent.IsRagdollEnabled)
		{
			Vector3 offset = position - base.GlobalPosition;
			base.RagdollComponent.MoveRagdoll(offset);
			RagdollCorrections++;
			RagdollMaxCorrection = Mathf.Max(RagdollMaxCorrection, offset.Length());
		}
		base.GlobalPosition = position;
	}

	public void ApplyHelmetShadow()
	{
		HelmetLight.ShadowEnabled = _helmetShadowDefault && SettingsManager.Current.Video.AllowsHelmetShadow(LocalPlayer == this);
		GraphicsProfile.ApplyToHelmetLight(HelmetLight);
	}

	private void OnRagdollChanged(bool enabled)
	{
		if (enabled)
		{
			RagdollCorrections = 0;
			RagdollMaxCorrection = 0f;
		}
	}

	private void OnSettingsSaved()
	{
		UpdateNameplateVisibility();
	}

	private void OnHitPointsChange(ushort value, NetworkComponent networkComponent)
	{
		UpdateInputJoyLight();
	}

	public override void _Process(double delta)
	{
		UpdatePlatformIconBrightness();
		UpdateAmbientLightPosition();
		if (base.NetworkComponent.HasAuthority() && !InputManager.IsCursorVisible && InputHelper.IsPauseActionPressed() && !PauseMenuUIViewController.Instance.IsVisible())
		{
			PauseMenuUIViewController.Instance.Show();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (base.GlobalPosition.IsFinite())
		{
			_lastFinitePlayerPosition = base.GlobalPosition;
		}
		if (!base.GlobalPosition.IsFinite())
		{
			base.GlobalPosition = _lastFinitePlayerPosition;
			if (base.RagdollComponent.IsRagdollEnabled)
			{
				base.RagdollComponent.SetRagdollEnabled(enabled: false, force: true);
				base.LinearVelocity = Vector3.Zero;
				base.AngularVelocity = Vector3.Zero;
				Node parent = GetParent();
				parent.RemoveChild(this);
				parent.AddChild(this, forceReadableName: false, InternalMode.Disabled);
				base.RagdollComponent.ReplaceRagdollScene();
			}
			else
			{
				base.LinearVelocity = Vector3.Zero;
				base.AngularVelocity = Vector3.Zero;
				Node parent2 = GetParent();
				parent2.RemoveChild(this);
				parent2.AddChild(this, forceReadableName: false, InternalMode.Disabled);
			}
		}
		if (base.LinearVelocity.IsFinite())
		{
			_lastFinitePlayerVelocity = base.LinearVelocity;
		}
		if (!base.LinearVelocity.IsFinite())
		{
			base.LinearVelocity = _lastFinitePlayerVelocity;
		}
		if (base.NetworkComponent.HasAuthority())
		{
			_position.Value = base.GlobalPosition;
			_velocity.Value = base.LinearVelocity;
			_rotation.Value = base.GlobalRotation;
		}
	}

	private void UpdateInputJoyLight()
	{
		if (IsLocalPlayer() && base.HitPointsComponent.IsValid())
		{
			SetJoyLight(HealthToJoyColor(base.HitPointsComponent.GetNormalizedHitPoints()));
		}
	}

	private static void SetJoyLight(Color color)
	{
		foreach (int connectedJoypad in Input.GetConnectedJoypads())
		{
			Input.SetJoyLight(connectedJoypad, color);
		}
	}

	private void OnJoyConnectionChanged(long device, bool connected)
	{
		if (!connected)
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				UpdateInputJoyLight();
			}
		}, 1uL);
	}

	public void SetPauseMode(bool isPaused)
	{
		if (base.NetworkComponent.HasAuthority() && IsLocalPlayer())
		{
			_isPaused.Value = isPaused;
		}
	}

	public bool IsPaused()
	{
		return _isPaused.Value;
	}

	public void UpdateNameplateVisibility(bool useSettings = true, NameTagSize overrideSize = NameTagSize.None)
	{
		if (Nameplate.IsValid() && SpectatorNameplate.IsValid())
		{
			NameTagSize tagSize = SettingsManager.Current.General.NameTagSize;
			if (!useSettings)
			{
				tagSize = overrideSize;
			}
			switch (tagSize)
			{
			case NameTagSize.Small:
				Nameplate.Visible = true;
				Nameplate.FontSize = 12 * NameplateSizeMultiplier;
				SpectatorNameplate.Visible = true;
				SpectatorNameplate.FontSize = 12 * NameplateSizeMultiplier;
				break;
			case NameTagSize.Medium:
				Nameplate.Visible = true;
				Nameplate.FontSize = 22 * NameplateSizeMultiplier;
				SpectatorNameplate.Visible = true;
				SpectatorNameplate.FontSize = 22 * NameplateSizeMultiplier;
				break;
			case NameTagSize.Large:
				Nameplate.Visible = true;
				Nameplate.FontSize = 32 * NameplateSizeMultiplier;
				SpectatorNameplate.Visible = true;
				SpectatorNameplate.FontSize = 32 * NameplateSizeMultiplier;
				break;
			default:
				Nameplate.Visible = false;
				SpectatorNameplate.Visible = false;
				break;
			}
			UpdateNameplatePlatformIcon();
		}
	}

	private void UpdateNameplatePlatformIcon()
	{
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid() && Nameplate.IsValid() && SpectatorNameplate.IsValid())
			{
				Aabb aabb = Nameplate.GetAabb();
				double num = (float)Nameplate.FontSize / (PlatformSpriteReferenceFontSize * (float)NameplateSizeMultiplier);
				PlatformSprite.PixelSize = (float)(1.0 / PlatformSpriteBasePixelSize * num);
				PlatformSprite.Offset = new Vector2(BillboardOffsetMultiplier * aabb.Size.X / 2f * (1f / PlatformSprite.PixelSize), 0f);
				SpectatorPlatformSprite.PixelSize = PlatformSprite.PixelSize;
				SpectatorPlatformSprite.Offset = PlatformSprite.Offset;
				PlatformSprite.Texture = PlatformIconManager.Instance.GetIconForPlatform((GamePlatformType)_platformType.Value);
				SpectatorPlatformSprite.Texture = PlatformSprite.Texture;
				_platformIconMaterial?.SetShaderParameter(PlatformIconTextureParam, PlatformSprite.Texture);
				_spectatorPlatformIconMaterial?.SetShaderParameter(PlatformIconTextureParam, PlatformSprite.Texture);
			}
		}, 1uL);
	}

	private void SetupPlatformIconMaterials()
	{
		ShaderMaterial material = GD.Load<ShaderMaterial>("res://assets/materials/platform_icon_material.tres");
		if (material.IsValid())
		{
			_platformIconMaterial = SetupPlatformIconMaterial(PlatformSprite, material);
			_spectatorPlatformIconMaterial = SetupPlatformIconMaterial(SpectatorPlatformSprite, material);
		}
	}

	private static ShaderMaterial SetupPlatformIconMaterial(Sprite3D sprite, ShaderMaterial material)
	{
		if (!sprite.IsValid())
		{
			return null;
		}
		ShaderMaterial instance = (ShaderMaterial)material.Duplicate();
		instance.SetShaderParameter(PlatformIconTextureParam, sprite.Texture);
		sprite.MaterialOverride = instance;
		sprite.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
		return instance;
	}

	private void UpdateAmbientLightPosition()
	{
		if (!AmbientLight.Visible)
		{
			return;
		}
		if (_ambientLightStepEnabled < 0)
		{
			_ambientLightStepEnabled = 0;
		}
		if (_ambientLightStepEnabled != 0)
		{
			if (!AmbientLight.TopLevel)
			{
				_ambientLightOffset = AmbientLight.Position;
				AmbientLight.TopLevel = true;
			}
			Vector3 target = base.GlobalPosition + _ambientLightOffset;
			if (!(AmbientLight.GlobalPosition.DistanceSquaredTo(target) < 4f))
			{
				AmbientLight.GlobalPosition = target;
				AmbientLight.ResetPhysicsInterpolation();
			}
		}
	}

	private void UpdatePlatformIconBrightness()
	{
		if (_platformIconMaterial != null && (PlatformSprite.IsVisibleInTree() || SpectatorPlatformSprite.IsVisibleInTree()))
		{
			Godot.Environment environment = EnvironmentBrightness.GetDisplayedEnvironment(GetViewport());
			float brightness = 1f;
			if (environment != null && environment.AdjustmentEnabled && environment.AdjustmentBrightness > 0.01f)
			{
				brightness = Mathf.Max(1f, 1f / environment.AdjustmentBrightness);
			}
			if (!Mathf.IsEqualApprox(brightness, _platformIconBrightness))
			{
				_platformIconBrightness = brightness;
				_platformIconMaterial.SetShaderParameter(PlatformIconBrightnessParam, brightness);
				_spectatorPlatformIconMaterial?.SetShaderParameter(PlatformIconBrightnessParam, brightness);
			}
		}
	}

	public string GetPlayerName()
	{
		return _profanityFilteredName;
	}

	public GamePlatformType GetGamePlatformType()
	{
		return (GamePlatformType)_platformType.Value;
	}

	public bool IsUsingMods()
	{
		if (_isUsingMods != null)
		{
			return _isUsingMods.Value;
		}
		return false;
	}

	public void Teleport(Vector3 position)
	{
		_ = position - base.GlobalPosition;
		base.GlobalPosition = position;
		base.LinearVelocity = Vector3.Zero;
		base.AngularVelocity = Vector3.Zero;
		if (base.RagdollComponent.IsRagdollEnabled)
		{
			if (base.NetworkComponent.HasAuthority())
			{
				base.NetworkComponent.SendEvent(152, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdResetRagdoll");
			}
			ResetRagdoll();
		}
		ResetPhysicsInterpolation();
	}

	private void ResetRagdoll()
	{
		if (!base.RagdollComponent.IsRagdollEnabled || !base.PlayerUnconsciousComponent.IsUnconscious)
		{
			return;
		}
		base.RagdollComponent.SetRagdollEnabled(enabled: false, force: true);
		WaitJob.Create(delegate
		{
			if (this.IsValid() && !base.RagdollComponent.IsRagdollEnabled && base.PlayerUnconsciousComponent.IsUnconscious)
			{
				base.RagdollComponent.SetRagdollEnabled(enabled: true, force: false, applyTorque: false);
			}
		}, 1.0);
	}

	public void ResetRotation(Vector3 rotation)
	{
		base.GlobalRotation = rotation;
		ResetPhysicsInterpolation();
	}

	public void RequestTeleport(Vector3 position)
	{
		Teleport(position);
		if (!base.NetworkComponent.HasAuthority())
		{
			base.NetworkComponent.SendEvent(142, new NetworkEventVector3(position), NetworkMessageSendOption.Reliable, "Constants.EventIdTeleport");
		}
	}

	public void UpdateHatVisibility()
	{
		Helper.IterateChildrenRecursively(HatSlot, (Node node) => true, delegate(GeometryInstance3D node)
		{
			node.CastShadow = (GeometryInstance3D.ShadowCastingSetting)(_nodesHiddenLocally ? 3 : 1);
		});
	}

	public void SetNodesHiddenLocally(bool hidden)
	{
		bool hasAuthority = base.NetworkComponent.IsValid() && base.NetworkComponent.HasAuthority();
		if (IsMobileRuntime && hasAuthority)
		{
			// The mobile camera is first-person. Never reveal its owning avatar,
			// even if a desktop-only camera transition requests it later.
			hidden = true;
		}
		_nodesHiddenLocally = hidden;
		OnNodesHiddenLocally?.Invoke(hidden);
		if (!hasAuthority)
		{
			return;
		}
		HideMobileAvatarForFirstPersonView();
		Node3D[] nodesHiddenLocally = NodesHiddenLocally ?? Array.Empty<Node3D>();
		for (int i = 0; i < nodesHiddenLocally.Length; i++)
		{
			if (!(nodesHiddenLocally[i] is GeometryInstance3D geom))
			{
				continue;
			}
			// Forward Mobile may not render SHADOWS_ONLY consistently. Hide local body geometry directly on mobile.
			if (IsMobileRuntime)
			{
				geom.Visible = !hidden;
				continue;
			}
			if (_shadowlessHiddenNodes == null)
			{
				_shadowlessHiddenNodes = new HashSet<GeometryInstance3D>();
				Node3D[] nodesHiddenLocally2 = NodesHiddenLocally ?? Array.Empty<Node3D>();
				for (int j = 0; j < nodesHiddenLocally2.Length; j++)
				{
					if (nodesHiddenLocally2[j] is GeometryInstance3D { CastShadow: GeometryInstance3D.ShadowCastingSetting.Off } g)
					{
						_shadowlessHiddenNodes.Add(g);
					}
				}
			}
			if (_shadowlessHiddenNodes.Contains(geom))
			{
				geom.Visible = !hidden;
			}
			else
			{
				geom.CastShadow = (GeometryInstance3D.ShadowCastingSetting)(hidden ? 3 : 1);
			}
		}
		if (HatSlot.IsValid())
		{
			UpdateHatVisibility();
		}
		if (!HelmetLight.IsValid())
		{
			return;
		}
		if (hidden && _originalLightParent.IsValid())
		{
			HelmetLight.Reparent(_originalLightParent);
			HelmetLight.Transform = _originalLightTransform;
		}
		else if (!hidden && HelmetLightSocket.IsValid())
		{
			HelmetLight.Reparent(HelmetLightSocket);
			HelmetLight.Transform = Transform3D.Identity;
		}
	}

	private void HideBodyPartsForLocalPlayer()
	{
		bool hasAuthority = base.NetworkComponent.IsValid() && base.NetworkComponent.HasAuthority();
		HideMobileAvatarForFirstPersonView();
		if (hasAuthority)
		{
			SetNodesHiddenLocally(hidden: true);
			return;
		}
		if (Camera.IsValid())
		{
			Camera.QueueFree();
		}
		Camera = null;
	}

	private void HideMobileAvatarForFirstPersonView()
	{
		if (!IsMobileRuntime)
		{
			return;
		}
		// The Android build is offline-only. Hide at EnterTree so even an error in
		// the network/cosmetic lifecycle cannot render the face around the camera.
		Node3D model = GetNodeOrNull<Node3D>("diggahChar02");
		if (model.IsValid())
		{
			model.Visible = false;
		}
	}

	public byte GetPlayerId()
	{
		if (!base.NetworkComponent.IsValid())
		{
			return 0;
		}
		return base.NetworkComponent.OwnerIndex;
	}

	public bool IsLocalPlayer()
	{
		if (this.IsValid())
		{
			return LocalPlayer == this;
		}
		return false;
	}

	public Color GetColor()
	{
		return _currentColor;
	}

	public void SetColor(int colorIndex, bool save = true)
	{
		if (IsLocalPlayer() && SavegameManager.CurrentSavegame != null)
		{
			SavegameManager.CurrentSavegame.PlayerColorIndex = colorIndex;
			if (_color != null)
			{
				_color.Value = (byte)colorIndex;
			}
		}
		_currentColor = GameController.Instance.PlayerColorsConfig.GetColor(colorIndex);
		OnPlayerColorChanged?.Invoke(_currentColor);
		if (base.PlayerCosmeticsComponent.IsValid())
		{
			base.PlayerCosmeticsComponent.UpdateColors();
		}
	}

	private static Color HealthToJoyColor(float normalizedHealth)
	{
		normalizedHealth = Mathf.Clamp(normalizedHealth, 0f, 1f);
		Color red = Colors.Red;
		Color yellow = Colors.Yellow;
		Color green = Colors.Green;
		if (normalizedHealth <= 0.5f)
		{
			float t = normalizedHealth / 0.5f;
			return red.Lerp(yellow, t);
		}
		float t2 = (normalizedHealth - 0.5f) / 0.5f;
		return yellow.Lerp(green, t2);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
