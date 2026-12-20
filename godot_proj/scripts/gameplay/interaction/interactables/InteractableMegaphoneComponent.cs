using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableMegaphoneComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D IndicatorMesh;

	[Export(PropertyHint.None, "")]
	public Color IndicatorColorActive = Colors.Red;

	[Export(PropertyHint.None, "")]
	public Color IndicatorColorInactive = Colors.Gray;

	private NetworkVarBool _isActive = new NetworkVarBool();

	private Player _lastAffectedPlayer;

	private StandardMaterial3D _indicatorMaterial;

	private bool _isIndicating;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_indicatorMaterial = (StandardMaterial3D)IndicatorMesh.GetActiveMaterial(0).Duplicate();
		IndicatorMesh.SetSurfaceOverrideMaterial(0, _indicatorMaterial);
		Entity.NetworkComponent.RegisterVar(_isActive);
		_isActive.OnValueChanged += delegate(bool b)
		{
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority() && Interactable.CurrentInteractableHolder.IsValid())
			{
				Player entity = Interactable.CurrentInteractableHolder.GetEntity<Player>();
				if (entity.NetworkComponent.HasAuthority())
				{
					if (b)
					{
						SetAudioEffect(entity, enabled: true);
						_lastAffectedPlayer = entity;
					}
					else
					{
						SetAudioEffect(entity, enabled: false);
						_lastAffectedPlayer = null;
					}
				}
			}
		};
		InteractableComponent interactable = Interactable;
		interactable.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable.OnPickedUp, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = true;
			}
		});
		InteractableComponent interactable2 = Interactable;
		interactable2.OnEnabled = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable2.OnEnabled, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = true;
			}
		});
		InteractableComponent interactable3 = Interactable;
		interactable3.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable3.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = false;
			}
			ClearAudioEffect();
		});
		InteractableComponent interactable4 = Interactable;
		interactable4.OnDisabled = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable4.OnDisabled, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = false;
			}
		});
	}

	private void ClearAudioEffect()
	{
		if (_lastAffectedPlayer.IsValid())
		{
			SetAudioEffect(_lastAffectedPlayer, enabled: false);
			_lastAffectedPlayer = null;
		}
	}

	private void SetAudioEffect(Player player, bool enabled)
	{
		if (player.IsValid() && player.NetworkComponent.IsValid() && player.NetworkVoicePlayerComponent.IsValid() && player.NetworkComponent.HasAuthority())
		{
			player.NetworkVoicePlayerComponent.SetMegaphoneActive(enabled);
		}
	}

	public override void _Process(double delta)
	{
		bool indicatorOn = false;
		if (Interactable.CurrentInteractableHolder.IsValid())
		{
			Player player = Interactable.CurrentInteractableHolder.GetEntity<Player>();
			if (player.IsValid() && player.NetworkVoicePlayerComponent.HasVoiceData)
			{
				indicatorOn = true;
			}
		}
		if (_isIndicating != indicatorOn)
		{
			_isIndicating = indicatorOn;
			_indicatorMaterial.AlbedoColor = (indicatorOn ? IndicatorColorActive : IndicatorColorInactive);
		}
	}

	public void OnDestroy()
	{
		ClearAudioEffect();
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
		return ComponentType.InteractableMegaphoneComponent;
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
