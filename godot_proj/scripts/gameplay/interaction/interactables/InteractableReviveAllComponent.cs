using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableReviveAllComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D LightMesh;

	[Export(PropertyHint.None, "")]
	public Color DisabledLightColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public Node3D RevivePoint;

	[Export(PropertyHint.None, "")]
	public bool OnlyOnce = true;

	[Export(PropertyHint.None, "")]
	public AudioClip ErrorSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ParticlesToDisable;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (!Enabled)
		{
			return;
		}
		LightMesh.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)LightMesh.GetActiveMaterial(0).Duplicate());
		if (CustomGameManager.GetGameSettings(CustomGameSettings.DisableHydrantRevive, defaultValue: false))
		{
			InteractableComponent interactable = Interactable;
			interactable.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(interactable.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)((InteractionComponent component, InteractableComponent interactableComponent) => false));
			((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
		}
		InteractableComponent interactable2 = Interactable;
		interactable2.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable2.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (!AnyPlayerDead())
			{
				Node3D entity = GetEntity<Node3D>();
				ErrorSound.Play(entity.GlobalPosition);
			}
			else
			{
				if (OnlyOnce)
				{
					Interactable.IsInteractable = false;
					ParticlesToDisable.Emitting = false;
					((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
				}
				if (Player.LocalPlayer.DeathComponent.IsDead())
				{
					Player.LocalPlayer.PlayerReviveComponent.RequestRevive(RevivePoint.GlobalPosition, 50, freeze: true, directRevive: false, playEffects: true);
				}
			}
		});
	}

	private bool AnyPlayerDead()
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.DeathComponent.IsDead())
			{
				return true;
			}
		}
		return false;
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
		return ComponentType.InteractableReviveAllComponent;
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
