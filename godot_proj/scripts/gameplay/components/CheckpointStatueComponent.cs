using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class CheckpointStatueComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public Node3D RespawnPoint;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D LightMesh;

	[Export(PropertyHint.None, "")]
	public Color EnabledLightColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public Color DisabledLightColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public int NewHealth = 50;

	[Export(PropertyHint.None, "")]
	public AudioClip SetCheckpointSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D EnabledParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ParticlesToDisable;

	[Export(PropertyHint.None, "")]
	public bool DestroyOnRevive = true;

	private NetworkVarBool _isMarked = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (LightMesh.IsValid())
		{
			LightMesh.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)LightMesh.GetActiveMaterial(0).Duplicate());
		}
		if (!DestroyOnRevive && CustomGameManager.GetGameSettings(CustomGameSettings.DisableHydrantRevive, defaultValue: false))
		{
			InteractableComponent interactable = Interactable;
			interactable.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(interactable.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)((InteractionComponent component, InteractableComponent interactableComponent) => false));
			if (LightMesh.IsValid())
			{
				((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
			}
		}
		Entity.NetworkComponent.RegisterVar(_isMarked);
		_isMarked.OnValueChanged += delegate(bool b)
		{
			if (DestroyOnRevive)
			{
				Interactable.IsInteractable = !b;
				if (LightMesh.IsValid())
				{
					((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = EnabledLightColor;
				}
			}
			else if (b)
			{
				Interactable.IsInteractable = false;
				if (LightMesh.IsValid())
				{
					((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
				}
			}
			EnabledParticles.Emitting = b;
		};
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		InteractableComponent interactable = Interactable;
		interactable.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			Interactable.IsInteractable = false;
			if (Entity.NetworkComponent.HasAuthority())
			{
				component.Entity.PlayerCheckpointComponent.SetCheckpointComponent(this);
			}
		});
	}

	public void TriggerRevive(IEntity entity)
	{
		EnabledParticles.Emitting = false;
		if (ParticlesToDisable.IsValid())
		{
			ParticlesToDisable.Emitting = false;
		}
		DeferredManager.Instance.Schedule(delegate
		{
			Node3D entity2 = GetEntity<Node3D>();
			if (entity2.IsValid())
			{
				if (RespawnPoint.IsValid())
				{
					entity.PlayerReviveComponent.RequestRevive(RespawnPoint.GlobalPosition, NewHealth, freeze: true, directRevive: false, playEffects: true, byStatue: true);
				}
				else
				{
					entity.PlayerReviveComponent.RequestRevive(entity2.GlobalPosition, NewHealth, freeze: true, directRevive: false, playEffects: true, byStatue: true);
				}
				if (Entity.ChunkEntityComponent.IsValid())
				{
					Entity.ChunkEntityComponent.MarkDead();
				}
				if (DestroyOnRevive)
				{
					entity2.QueueFree();
				}
			}
		});
	}

	public void Mark()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Node3D root = GetEntity<Node3D>();
			SetCheckpointSound.Play(root.GlobalPosition);
			_isMarked.Value = true;
			if (Entity.ChunkEntityComponent.IsValid())
			{
				Entity.ChunkEntityComponent.UnRegister();
			}
		}
	}

	public void Unmark()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isMarked.Value = false;
			if (Entity.ChunkEntityComponent.IsValid())
			{
				Entity.ChunkEntityComponent.Register();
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
		return ComponentType.CheckpointStatueComponent;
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
