using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableVendingMachineComponent : Node3D, IComponent, ILifecycleHandler
{
	private static Dictionary<int, int> _failCounter = new Dictionary<int, int>();

	private const int MaxFailCount = 2;

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public CosmeticConfig[] Cosmetics;

	[Export(PropertyHint.None, "")]
	public int Price = 100;

	[Export(PropertyHint.None, "")]
	public int CosmeticChance = 30;

	[Export(PropertyHint.None, "")]
	public Node3D SpawnPosition;

	[Export(PropertyHint.None, "")]
	public float SpawnForceAmount = 1f;

	[Export(PropertyHint.None, "")]
	public float SpawnSpinAmount = 0.02f;

	[Export(PropertyHint.None, "")]
	public AudioClip SuccessSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D CosmeticParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D PriceParticles;

	[Export(PropertyHint.None, "")]
	public AudioClip FailSound;

	[Export(PropertyHint.None, "")]
	public PackedScene Capsule;

	[Export(PropertyHint.None, "")]
	public bool EnableFirstRollIsAlwaysCosmetic = true;

	[Export(PropertyHint.None, "")]
	public AnimationPlayer AnimationPlayer;

	[Export(PropertyHint.None, "")]
	public float DelayBlankSpawn = 3f;

	[Export(PropertyHint.None, "")]
	public float DelayCosmeticUnlock = 3f;

	private readonly StringName _animationNoMoney = new StringName("pull_nomoney");

	private readonly StringName _animationPrice = new StringName("pull_price");

	private readonly StringName _animationCosmetic = new StringName("pull_cosmetic");

	private readonly StringName _animationIdle = new StringName("idle");

	private NetworkVarBool _isRolling = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isRolling);
	}

	public void OnStart()
	{
		AnimationPlayer.Stop();
		AnimationPlayer.Play(_animationIdle);
		if (Enabled)
		{
			InteractableComponent interactable = Interactable;
			interactable.GetDetailInteractableText = (Func<InteractionComponent, InteractableComponent, string>)Delegate.Combine(interactable.GetDetailInteractableText, (Func<InteractionComponent, InteractableComponent, string>)((InteractionComponent component, InteractableComponent interactableComponent) => $"{GetUnlockedCosmeticCount()} / {GetTotalCosmeticCount()}"));
			InteractableComponent interactable2 = Interactable;
			interactable2.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(interactable2.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)((InteractionComponent component, InteractableComponent interactableComponent) => !_isRolling.Value));
			InteractableComponent interactable3 = Interactable;
			interactable3.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable3.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
			{
				if (!_isRolling.Value)
				{
					if (GoldManager.Instance.CanConsumePrice(Price))
					{
						if (EnableFirstRollIsAlwaysCosmetic && !SavegameManager.CurrentSavegame.HadFirstVendingMachineRoll)
						{
							RequestRollCosmetic();
						}
						else
						{
							bool flag = (float)GD.RandRange(0, 1000) / 10f < (float)CosmeticChance;
							if (_failCounter != null && _failCounter.ContainsKey(Price) && _failCounter[Price] >= 2)
							{
								flag = true;
							}
							if (flag)
							{
								RequestRollCosmetic();
							}
							else
							{
								RequestRollBlank();
							}
						}
					}
					else
					{
						Node3D entity = GetEntity<Node3D>();
						Entity.NetworkComponent.SendEvent(161, new NetworkEventInt(1), NetworkMessageSendOption.Reliable, "Constants.EventIdVendingMachineAnimation");
						AnimationPlayer.Stop();
						AnimationPlayer.Play(_animationNoMoney);
						FailSound.Play(entity.GlobalPosition);
					}
				}
			});
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 161)
		{
			if (_isRolling.Value)
			{
				return;
			}
			NetworkEventInt e = eventData.GetEvent<NetworkEventInt>();
			AnimationPlayer.Stop();
			AnimationPlayer.Play(_animationNoMoney);
			if (e.Value == 2)
			{
				AnimationPlayer.Play(_animationPrice);
			}
			else if (e.Value == 3)
			{
				AnimationPlayer.Play(_animationCosmetic);
			}
			else if (e.Value == 1)
			{
				AnimationPlayer.Play(_animationNoMoney);
			}
		}
		if (eventId == 168 && Entity.NetworkComponent.HasAuthority())
		{
			NetworkVendingMachineEvent e2 = eventData.GetEvent<NetworkVendingMachineEvent>();
			if (!_isRolling.Value)
			{
				if (e2.IsCosmetic)
				{
					RollCosmetic(e2.NetId);
				}
				else
				{
					RollBlank(e2.NetId);
				}
			}
		}
		if (eventId == 169 && !Entity.NetworkComponent.HasAuthority())
		{
			NetworkVendingMachineEvent e3 = eventData.GetEvent<NetworkVendingMachineEvent>();
			if (e3.IsCosmetic)
			{
				RollCosmetic(e3.NetId);
			}
			else
			{
				RollBlank(e3.NetId);
			}
		}
	}

	private int GetTotalCosmeticCount()
	{
		return Cosmetics.Length;
	}

	private int GetUnlockedCosmeticCount()
	{
		int count = 0;
		CosmeticConfig[] cosmetics = Cosmetics;
		for (int i = 0; i < cosmetics.Length; i++)
		{
			if (cosmetics[i].IsLocallyUnlocked())
			{
				count++;
			}
		}
		return count;
	}

	private bool HasCosmeticToUnlock()
	{
		for (int i = 0; i < Cosmetics.Length; i++)
		{
			if (!Cosmetics[i].IsLocallyUnlocked())
			{
				return true;
			}
		}
		return false;
	}

	private void RequestRollCosmetic()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (HasCosmeticToUnlock())
			{
				RollCosmetic(Player.LocalPlayer.NetworkComponent.NetworkId);
			}
			else
			{
				RollBlank(Player.LocalPlayer.NetworkComponent.NetworkId);
			}
		}
		else if (HasCosmeticToUnlock())
		{
			Entity.NetworkComponent.SendEvent(168, new NetworkVendingMachineEvent(Player.LocalPlayer.NetworkComponent.NetworkId, isCosmetic: true), NetworkMessageSendOption.Reliable, "Constants.EventIdRequestVendingMachine");
		}
		else
		{
			Entity.NetworkComponent.SendEvent(168, new NetworkVendingMachineEvent(Player.LocalPlayer.NetworkComponent.NetworkId, isCosmetic: false), NetworkMessageSendOption.Reliable, "Constants.EventIdRequestVendingMachine");
		}
	}

	private void RequestRollBlank()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			RollBlank(Player.LocalPlayer.NetworkComponent.NetworkId);
		}
		else
		{
			Entity.NetworkComponent.SendEvent(168, new NetworkVendingMachineEvent(Player.LocalPlayer.NetworkComponent.NetworkId, isCosmetic: false), NetworkMessageSendOption.Reliable, "Constants.EventIdRequestVendingMachine");
		}
	}

	private void RollCosmetic(NetworkId requester)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isRolling.Value = true;
			Entity.NetworkComponent.SendEvent(169, new NetworkVendingMachineEvent(requester, isCosmetic: true), NetworkMessageSendOption.Reliable, "Constants.EventIdAnswerVendingMachine");
		}
		if (requester == Player.LocalPlayer.NetworkComponent.NetworkId && GoldManager.Instance.TryConsumePrice(Price))
		{
			ActuallyUnlockCosmetic();
		}
		AnimationPlayer.Stop();
		AnimationPlayer.Play(_animationCosmetic);
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				if (CosmeticParticles.IsValid())
				{
					CosmeticParticles.Restart();
				}
				if (Entity.NetworkComponent.HasAuthority())
				{
					_isRolling.Value = false;
				}
			}
		}, DelayCosmeticUnlock);
	}

	private void ActuallyUnlockCosmetic()
	{
		if (EnableFirstRollIsAlwaysCosmetic && !SavegameManager.CurrentSavegame.HadFirstVendingMachineRoll)
		{
			SavegameManager.CurrentSavegame.HadFirstVendingMachineRoll = true;
			SavegameManager.Save();
		}
		if (_failCounter != null)
		{
			_failCounter.Remove(Price);
		}
		int randomOffset = GD.RandRange(0, Cosmetics.Length - 1);
		for (int i = 0; i < Cosmetics.Length; i++)
		{
			int index = (i + randomOffset) % Cosmetics.Length;
			CosmeticConfig cosmetic = Cosmetics[index];
			if (!cosmetic.IsLocallyUnlocked())
			{
				UnlockCosmetic(cosmetic);
				break;
			}
		}
	}

	private void UnlockCosmetic(CosmeticConfig cosmetic)
	{
		SavegameManager.CurrentSavegame.NewlyUnlockedStats.Add(cosmetic.PersistentId);
		SavegameManager.CurrentSavegame.UnlockedVendingMachineCosmetics.Add(cosmetic.PersistentId);
		SavegameManager.Save();
		Analytics.Track("VendingMachineUnlock", new AnalyticsVendingMachineUnlock(cosmetic.PersistentId, GetTotalCosmeticCount() - GetUnlockedCosmeticCount(), GetTotalCosmeticCount(), GetUnlockedCosmeticCount()));
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				ToastUIController.Instance.ShowPrice(cosmetic.GetDisplayName());
				if (Player.LocalPlayer.IsValid())
				{
					Player.LocalPlayer.InteractionComponent.UpdateLookAtInteractableHud();
				}
			}
		}, DelayCosmeticUnlock);
	}

	private void RollBlank(NetworkId requester)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isRolling.Value = true;
			Entity.NetworkComponent.SendEvent(169, new NetworkVendingMachineEvent(requester, isCosmetic: false), NetworkMessageSendOption.Reliable, "Constants.EventIdAnswerVendingMachine");
		}
		if (requester == Player.LocalPlayer.NetworkComponent.NetworkId && GoldManager.Instance.TryConsumePrice(Price) && _failCounter != null)
		{
			if (_failCounter.ContainsKey(Price))
			{
				_failCounter[Price]++;
			}
			else
			{
				_failCounter.Add(Price, 1);
			}
		}
		AnimationPlayer.Stop();
		AnimationPlayer.Play(_animationPrice);
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				if (Entity.NetworkComponent.HasAuthority())
				{
					RigidBody3DEntity rigidBody3DEntity = Network.ComponentManager.SpawnNetworkPrefab(Capsule).RootNode as RigidBody3DEntity;
					if (rigidBody3DEntity.IsValid())
					{
						rigidBody3DEntity.GlobalPosition = SpawnPosition.GlobalPosition;
						rigidBody3DEntity.ApplyCentralImpulse(SpawnPosition.GlobalBasis.Z * SpawnForceAmount);
						rigidBody3DEntity.ApplyTorqueImpulse(new Vector3((float)GD.RandRange(0f - SpawnSpinAmount, (0f - SpawnSpinAmount) * 4f), (float)GD.RandRange(0f - SpawnSpinAmount, SpawnSpinAmount), (float)GD.RandRange(0f - SpawnSpinAmount, SpawnSpinAmount)));
					}
				}
				Node3D entity = GetEntity<Node3D>();
				SuccessSound.Play(entity.GlobalPosition);
				if (PriceParticles.IsValid())
				{
					PriceParticles.Restart();
				}
				if (Entity.NetworkComponent.HasAuthority())
				{
					_isRolling.Value = false;
				}
			}
		}, DelayBlankSpawn);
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
		return ComponentType.InteractableVendingMachineComponent;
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
