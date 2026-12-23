using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerCosmeticsComponent : Node3D, IComponent, ILifecycleHandler
{
	public static Action OnPlayerCosmeticsRegistered;

	[Export(PropertyHint.None, "")]
	public Node3D HatSlot;

	[Export(PropertyHint.None, "")]
	public Node3D PickaxeSlot;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotEars;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotEyebrows;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotEyes;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotEyelids;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotTeeth;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotNose;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotShirt;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] MeshesToInstantiate;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] SkinColoredMeshes;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] PantsColoredMeshes;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] ShoeColoredMeshes;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] SkinColoredMeshesEmission;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D SkinColoredParticles;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] NoseColoredMeshes;

	[Export(PropertyHint.None, "")]
	public Material SiluetteMaterial;

	[Export(PropertyHint.None, "")]
	public Material SiluetteOutlineMaterial;

	[Export(PropertyHint.None, "")]
	public Texture2D DefaultShirtEmissionTexture;

	[Export(PropertyHint.None, "")]
	public Texture2D DefaultShirtNormalTexture;

	[Export(PropertyHint.None, "")]
	public Skeleton3D Skeleton;

	[Export(PropertyHint.None, "")]
	public Node3D[] Bones;

	private static readonly StringName TexPictureName = new StringName("tex_picture");

	private static readonly StringName TexAlbedoName = new StringName("tex_albedo");

	private static readonly StringName TexMaskName = new StringName("tex_mask");

	private static readonly StringName TexNormalName = new StringName("tex_normal");

	private static readonly StringName HasNormalName = new StringName("has_normal");

	private Dictionary<CosmeticSlotType, MeshInstance3D> _meshInstances = new Dictionary<CosmeticSlotType, MeshInstance3D>();

	private Dictionary<CosmeticSlotType, Mesh> _defaultMeshInstances = new Dictionary<CosmeticSlotType, Mesh>();

	private Dictionary<CosmeticSlotType, Material> _defaultMaterials = new Dictionary<CosmeticSlotType, Material>();

	private NetworkVarByte _noseColor = new NetworkVarByte(0);

	private NetworkVarByte _shirtColor = new NetworkVarByte(0);

	private NetworkVarByte _pantsColor = new NetworkVarByte(0);

	private NetworkVarByte _shoeColor = new NetworkVarByte(0);

	private Node3D _hatInstance;

	private Node3D _pickaxeInstance;

	private IEntity __internalEntity;

	public string CurrentHatId { get; private set; }

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		ResolveSceneReferences();
		Entity.NetworkComponent.RegisterVar(_noseColor);
		Entity.NetworkComponent.RegisterVar(_shirtColor);
		Entity.NetworkComponent.RegisterVar(_pantsColor);
		Entity.NetworkComponent.RegisterVar(_shoeColor);
		_noseColor.OnValueChanged += delegate
		{
			UpdateColors();
		};
		_shirtColor.OnValueChanged += delegate
		{
			UpdateColors();
		};
		_pantsColor.OnValueChanged += delegate
		{
			UpdateColors();
		};
		_shoeColor.OnValueChanged += delegate
		{
			UpdateColors();
		};
	}

	public void SetOutlineEnabled(bool enabled)
	{
		ResolveSceneReferences();
		MeshInstance3D[] meshesToInstantiate = MeshesToInstantiate;
		for (int i = 0; i < meshesToInstantiate.Length; i++)
		{
			if (meshesToInstantiate[i].MaterialOverlay is StandardMaterial3D { NextPass: StandardMaterial3D nextPass })
			{
				if (enabled)
				{
					nextPass.NextPass = SiluetteOutlineMaterial;
				}
				else
				{
					nextPass.NextPass = null;
				}
			}
		}
	}

	public void OnStart()
	{
		ResolveSceneReferences();
		if (!MeshSlotShirt.IsValid())
		{
			GD.PushWarning("Player cosmetics could not resolve the shirt mesh; cosmetic setup was skipped.");
			return;
		}
		_meshInstances.Add(CosmeticSlotType.Shirt, MeshSlotShirt);
		_meshInstances.Add(CosmeticSlotType.Ears, MeshSlotEars);
		_meshInstances.Add(CosmeticSlotType.Eyes, MeshSlotEyes);
		_meshInstances.Add(CosmeticSlotType.Eyebrows, MeshSlotEyebrows);
		_meshInstances.Add(CosmeticSlotType.Eyelids, MeshSlotEyelids);
		_meshInstances.Add(CosmeticSlotType.Teeth, MeshSlotTeeth);
		_meshInstances.Add(CosmeticSlotType.Nose, MeshSlotNose);
		SetupMeshMaterials(MeshesToInstantiate);
		SetupDefaultMeshes();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		OnPlayerCosmeticsRegistered?.Invoke();
		if (Entity.NetworkComponent.HasAuthority())
		{
			CheckCosmeticsForUnlocked();
			foreach (string config in SavegameManager.CurrentSavegame.EquippedCosmeticConfigs)
			{
				ApplyCosmeticConfig(PersistentIds.GetPersistentId<CosmeticConfig>(config));
			}
			WaitJob.Create(delegate
			{
				UpdateOtherClientsWithOwnSavegame();
			}, 1.0);
			OnPlayerCosmeticsRegistered = (Action)Delegate.Combine(OnPlayerCosmeticsRegistered, new Action(UpdateOtherClientsWithOwnSavegame));
		}
		ApplyLocalColorsToNetwork();
		UpdateColors();
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		OnPlayerCosmeticsRegistered = (Action)Delegate.Remove(OnPlayerCosmeticsRegistered, new Action(UpdateOtherClientsWithOwnSavegame));
	}

	public void CheckCosmeticsForUnlocked(CosmeticSlotType exceptType = CosmeticSlotType.None)
	{
		foreach (string item in new List<string>(SavegameManager.CurrentSavegame.EquippedCosmeticConfigs))
		{
			CosmeticConfig cosmetic = PersistentIds.GetPersistentId<CosmeticConfig>(item);
			if ((!cosmetic.IsValid() || DlcHelper.HasCheckedDlcs || (!cosmetic.IsSupporterPack && cosmetic.PreorderBonusPlatform == PreorderPlatform.None)) && cosmetic.IsValid() && !cosmetic.IsLocallyUnlocked() && (exceptType == CosmeticSlotType.None || cosmetic.SlotType != exceptType))
			{
				ClearSaveGameOfEquippedCosmeticType(cosmetic.SlotType);
				CosmeticConfig defaultConfig = GetDefaultCosmeticConfig(cosmetic.SlotType);
				if (defaultConfig != null)
				{
					ApplyCosmeticConfig(defaultConfig);
				}
			}
		}
	}

	public CosmeticConfig GetDefaultCosmeticConfig(CosmeticSlotType slotType)
	{
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		for (int i = 0; i < allPersistendIds.Length; i++)
		{
			if (allPersistendIds[i] is CosmeticConfig { IsDefault: not false } cosmeticConfig && cosmeticConfig.SlotType == slotType)
			{
				return cosmeticConfig;
			}
		}
		return null;
	}

	private void UpdateOtherClientsWithOwnSavegame()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		foreach (string config in SavegameManager.CurrentSavegame.EquippedCosmeticConfigs)
		{
			Entity.NetworkComponent.SendEvent(122, new NetworkEventString(config), NetworkMessageSendOption.Reliable, "Constants.EventIdEquipCosmetic");
		}
	}

	public void ApplyLocalColorsToNetwork()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_noseColor.Value = (byte)SavegameManager.CurrentSavegame.NoseColorIndex;
			_shirtColor.Value = (byte)SavegameManager.CurrentSavegame.ShirtColorIndex;
			_pantsColor.Value = (byte)SavegameManager.CurrentSavegame.PantsColorIndex;
			_shoeColor.Value = (byte)SavegameManager.CurrentSavegame.ShoeColorIndex;
		}
	}

	private void SetupMeshMaterials(MeshInstance3D[] meshes)
	{
		if (meshes == null)
		{
			return;
		}
		foreach (MeshInstance3D meshInstance in meshes)
		{
			if (!meshInstance.IsValid())
			{
				continue;
			}
			Material material = meshInstance.GetActiveMaterial(0);
			meshInstance.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)material.Duplicate());
			if (meshInstance.MaterialOverlay is StandardMaterial3D standardMat)
			{
				meshInstance.MaterialOverlay = (StandardMaterial3D)standardMat.Duplicate();
				if (standardMat.NextPass != null)
				{
					meshInstance.MaterialOverlay.NextPass = (StandardMaterial3D)standardMat.NextPass.Duplicate();
				}
			}
		}
	}

	private void SetupDefaultMeshes()
	{
		if (!MeshSlotShirt.IsValid() || !SkinColoredParticles.IsValid())
		{
			return;
		}
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		for (int i = 0; i < allPersistendIds.Length; i++)
		{
			if (allPersistendIds[i] is CosmeticConfig { IsDefault: not false, HasMesh: not false } cosmeticConfig)
			{
				if (_meshInstances.TryGetValue(cosmeticConfig.SlotType, out var mesh))
				{
					_defaultMeshInstances.Add(cosmeticConfig.SlotType, mesh.Mesh);
					_defaultMaterials.Add(cosmeticConfig.SlotType, (Material)mesh.GetActiveMaterial(0).Duplicate());
				}
				if (cosmeticConfig.SlotType == CosmeticSlotType.Hat)
				{
					SetHat(cosmeticConfig);
				}
				if (cosmeticConfig.SlotType == CosmeticSlotType.Pickaxe)
				{
					SetPickaxe(cosmeticConfig);
				}
			}
		}
		Material shirtMaterial = MeshSlotShirt.GetActiveMaterial(0);
		MeshSlotShirt.SetSurfaceOverrideMaterial(0, (ShaderMaterial)shirtMaterial.Duplicate());
		SkinColoredParticles.DrawPass1 = (Mesh)SkinColoredParticles.DrawPass1.Duplicate();
		SkinColoredParticles.DrawPass1.SurfaceSetMaterial(0, (StandardMaterial3D)SkinColoredParticles.DrawPass1.SurfaceGetMaterial(0).Duplicate());
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 122)
		{
			ApplyCosmeticConfig(PersistentIds.GetPersistentId<CosmeticConfig>(eventData.GetEvent<NetworkEventString>().Value));
		}
	}

	private void SetHat(CosmeticConfig config)
	{
		CurrentHatId = config.PersistentId;
		if (_hatInstance.IsValid())
		{
			_hatInstance.QueueFree();
		}
		if (config.MeshScene.IsValid())
		{
			_hatInstance = (Node3D)config.MeshScene.Instantiate(PackedScene.GenEditState.Disabled);
			HatSlot.AddChild(_hatInstance, forceReadableName: false, InternalMode.Disabled);
			Helper.IterateChildrenRecursively(_hatInstance, (Node n) => true, delegate(MeshInstance3D node)
			{
				node.MaterialOverlay = SiluetteMaterial;
			});
		}
		GetEntity<Player>().UpdateHatVisibility();
	}

	private void SetPickaxe(CosmeticConfig config)
	{
		if (_pickaxeInstance.IsValid())
		{
			_pickaxeInstance.QueueFree();
		}
		if (config.MeshScene.IsValid())
		{
			_pickaxeInstance = (Node3D)config.MeshScene.Instantiate(PackedScene.GenEditState.Disabled);
			PickaxeSlot.AddChild(_pickaxeInstance, forceReadableName: false, InternalMode.Disabled);
			Helper.IterateChildrenRecursively(_pickaxeInstance, (Node n) => true, delegate(MeshInstance3D node)
			{
				node.MaterialOverlay = SiluetteMaterial;
			});
		}
	}

	public void ApplyCosmeticConfig(CosmeticConfig config)
	{
		if (!config.IsValid())
		{
			return;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(122, new NetworkEventString(config.PersistentId), NetworkMessageSendOption.Reliable, "Constants.EventIdEquipCosmetic");
			if (!SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Contains(config.PersistentId))
			{
				ClearSaveGameOfEquippedCosmeticType(config.SlotType);
				SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Add(config.PersistentId);
			}
		}
		if (config.SlotType == CosmeticSlotType.Hat)
		{
			SetHat(config);
			return;
		}
		if (config.SlotType == CosmeticSlotType.Pickaxe)
		{
			SetPickaxe(config);
			return;
		}
		_meshInstances.TryGetValue(config.SlotType, out var mesh);
		if (mesh.IsValid())
		{
			if (config.HasMesh)
			{
				if (config.MeshScene.IsValid())
				{
					Node node = config.MeshScene.Instantiate(PackedScene.GenEditState.Disabled);
					MeshInstance3D meshInstance = Helper.GetChildOfTypeRecursive<MeshInstance3D>(node);
					mesh.Mesh = meshInstance.Mesh;
					Material material = meshInstance.GetActiveMaterial(0);
					mesh.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)material.Duplicate());
					node.Free();
				}
				else if (config.IsDefault)
				{
					mesh.Mesh = _defaultMeshInstances[config.SlotType];
					mesh.SetSurfaceOverrideMaterial(0, _defaultMaterials[config.SlotType]);
				}
				else
				{
					mesh.Mesh = null;
				}
			}
			if (config.SlotType == CosmeticSlotType.Shirt)
			{
				Material activeMaterial = mesh.GetActiveMaterial(0);
				ShaderMaterial shaderMaterial = activeMaterial as ShaderMaterial;
				if (shaderMaterial != null)
				{
					config.GetTextures(Entity, delegate(Texture2D texture, Texture2D mask, Texture2D emission, Texture2D normal)
					{
						shaderMaterial.SetShaderParameter(TexPictureName, texture);
						shaderMaterial.SetShaderParameter(TexMaskName, mask);
						shaderMaterial.SetShaderParameter(HasNormalName, normal.IsValid() || DefaultShirtNormalTexture.IsValid());
						shaderMaterial.SetShaderParameter(TexNormalName, normal.IsValid() ? normal : DefaultShirtNormalTexture);
					});
				}
			}
			else
			{
				config.GetTextures(Entity, delegate(Texture2D texture, Texture2D _, Texture2D _, Texture2D _)
				{
					if (texture.IsValid())
					{
						if (mesh.GetActiveMaterial(0) is StandardMaterial3D standardMaterial3D)
						{
							standardMaterial3D.AlbedoTexture = texture;
						}
						else if (mesh.GetActiveMaterial(0) is ShaderMaterial shaderMaterial2)
						{
							shaderMaterial2.SetShaderParameter(TexAlbedoName, texture);
						}
					}
				});
			}
		}
		UpdateColors();
	}

	public void UpdateColors()
	{
		ResolveSceneReferences();
		if (!GameController.Instance.IsValid())
		{
			return;
		}
		Color skinColor = GetEntity<Player>().GetColor();
		Color noseColor = GameController.Instance.NoseColorsConfig.GetColor(_noseColor.Value);
		Color shirtColor = GameController.Instance.ShirtColorsConfig.GetColor(_shirtColor.Value);
		Color pantsColor = GameController.Instance.PantsColorsConfig.GetColor(_pantsColor.Value);
		Color shoeColor = GameController.Instance.ShoeColorsConfig.GetColor(_shoeColor.Value);
		ApplyColorToMeshes(skinColor, SkinColoredMeshes);
		ApplyColorToMeshes(noseColor, NoseColoredMeshes);
		ApplyColorToMeshes(pantsColor, PantsColoredMeshes);
		ApplyColorToMeshes(shoeColor, ShoeColoredMeshes);
		ApplyColorToMeshesEmission(skinColor, SkinColoredMeshesEmission);
		if (SkinColoredParticles.IsValid())
		{
			StandardMaterial3D particleMaterial = (StandardMaterial3D)SkinColoredParticles.DrawPass1.SurfaceGetMaterial(0);
			if (particleMaterial != null)
			{
				particleMaterial.AlbedoColor = skinColor;
			}
		}
		if (MeshSlotShirt.IsValid() && MeshSlotShirt.GetActiveMaterial(0) is ShaderMaterial shaderMaterial)
		{
			shaderMaterial.SetShaderParameter(Constants.ColorKey, shirtColor);
		}
	}

	private void ApplyColorToMeshes(Color color, MeshInstance3D[] meshes)
	{
		if (meshes == null)
		{
			return;
		}
		foreach (MeshInstance3D meshInstance in meshes)
		{
			if (meshInstance.IsValid() && meshInstance.GetActiveMaterial(0) is StandardMaterial3D material)
			{
				material.AlbedoColor = color;
			}
		}
	}

	private void ApplyColorToMeshesEmission(Color color, MeshInstance3D[] meshes)
	{
		if (meshes == null)
		{
			return;
		}
		foreach (MeshInstance3D meshInstance in meshes)
		{
			if (meshInstance.IsValid() && meshInstance.GetActiveMaterial(0) is StandardMaterial3D material)
			{
				material.EmissionEnabled = true;
				material.Emission = color;
			}
		}
	}

	private void ResolveSceneReferences()
	{
		const string modelRoot = "../diggahChar02/armature_default_pc/Skeleton3D/";
		MeshSlotEars ??= GetNodeOrNull<MeshInstance3D>(modelRoot + "char_ears_01");
		MeshSlotEyebrows ??= GetNodeOrNull<MeshInstance3D>(modelRoot + "char_eyebrows_01");
		MeshSlotEyes ??= GetNodeOrNull<MeshInstance3D>(modelRoot + "char_eyeball_01");
		MeshSlotEyelids ??= GetNodeOrNull<MeshInstance3D>(modelRoot + "char_eyelid_01");
		MeshSlotTeeth ??= GetNodeOrNull<MeshInstance3D>(modelRoot + "char_teeth_01");
		MeshSlotNose ??= GetNodeOrNull<MeshInstance3D>(modelRoot + "char_nose_01");
		MeshSlotShirt ??= GetNodeOrNull<MeshInstance3D>(modelRoot + "char_top_01");
		HatSlot ??= GetNodeOrNull<Node3D>(modelRoot + "PhysicsBoneAnchor/HatSlot");
		PickaxeSlot ??= GetNodeOrNull<Node3D>(modelRoot + "LeftArm/Attachment/AxeNode");
		Skeleton ??= GetNodeOrNull<Skeleton3D>(modelRoot.TrimEnd('/') );
		if (MeshesToInstantiate == null || MeshesToInstantiate.Length == 0)
		{
			MeshesToInstantiate = new MeshInstance3D[] { MeshSlotEars, MeshSlotEyes, MeshSlotEyebrows, MeshSlotEyelids, GetNodeOrNull<MeshInstance3D>(modelRoot + "char_hands"), GetNodeOrNull<MeshInstance3D>(modelRoot + "char_hands_001"), GetNodeOrNull<MeshInstance3D>(modelRoot + "char_head"), GetNodeOrNull<MeshInstance3D>(modelRoot + "char_neck"), MeshSlotNose, GetNodeOrNull<MeshInstance3D>(modelRoot + "char_shoes_01"), MeshSlotTeeth, GetNodeOrNull<MeshInstance3D>(modelRoot + "char_top_01_001"), GetNodeOrNull<MeshInstance3D>(modelRoot + "char_tounge") };
		}
		if (SkinColoredMeshes == null || SkinColoredMeshes.Length == 0)
		{
			SkinColoredMeshes = new MeshInstance3D[] { MeshSlotEars, MeshSlotEyebrows, GetNodeOrNull<MeshInstance3D>(modelRoot + "char_hands"), GetNodeOrNull<MeshInstance3D>(modelRoot + "char_hands_001"), GetNodeOrNull<MeshInstance3D>(modelRoot + "char_head"), GetNodeOrNull<MeshInstance3D>(modelRoot + "char_neck"), MeshSlotEyelids, GetNodeOrNull<MeshInstance3D>("../GhostHeadParent/GhostHead/pratfall_skull/armature_default_pc/Skeleton3D/Skull") };
		}
		NoseColoredMeshes ??= new MeshInstance3D[] { MeshSlotNose };
		PantsColoredMeshes ??= new MeshInstance3D[] { GetNodeOrNull<MeshInstance3D>(modelRoot + "char_top_01_001") };
		ShoeColoredMeshes ??= new MeshInstance3D[] { GetNodeOrNull<MeshInstance3D>(modelRoot + "char_shoes_01") };
		SkinColoredMeshesEmission ??= new MeshInstance3D[] { GetNodeOrNull<MeshInstance3D>("../GhostHeadParent/GhostHead/pratfall_skull/armature_default_pc/Skeleton3D/BoneAttachment3D/Eye_Right"), GetNodeOrNull<MeshInstance3D>("../GhostHeadParent/GhostHead/pratfall_skull/armature_default_pc/Skeleton3D/BoneAttachment3D/Eye_Left") };
	}

	public void ClearSaveGameOfEquippedCosmeticType(CosmeticSlotType slotType)
	{
		for (int i = 0; i < SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Count; i++)
		{
			CosmeticConfig config = PersistentIds.GetPersistentId<CosmeticConfig>(SavegameManager.CurrentSavegame.EquippedCosmeticConfigs[i]);
			if (config != null && config.SlotType == slotType)
			{
				SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.RemoveAt(i--);
			}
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
		return ComponentType.PlayerCosmeticsComponent;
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
