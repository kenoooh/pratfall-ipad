using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableGumballComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int PopChance = 30;

	private NetworkVarBool _wasUsed = new NetworkVarBool();

	private Player _lastAffectedPlayer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_wasUsed);
		_wasUsed.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				GetEntity<Node3D>().Visible = false;
				if (!Entity.NetworkComponent.HasAuthority())
				{
					Interactable.IsInteractable = false;
				}
			}
		};
	}

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			Player entity = component.GetEntity<Player>();
			if (entity.IsValid() && entity.NetworkComponent.HasAuthority())
			{
				_wasUsed.Value = true;
				_lastAffectedPlayer = entity;
				if (entity.PlayerGumballComponent.IsBubbleVisible && GD.RandRange(0, 99) < PopChance)
				{
					entity.PlayerGumballComponent.Pop();
					DestroyGumball();
				}
				else if (!entity.PlayerGumballComponent.BlowOnce())
				{
					DestroyGumball();
				}
			}
		});
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (Interactable.GetIsCurrentlyBeeingHeld(needsToBeVisible: false) && (bool)_wasUsed)
		{
			Player player = Interactable.CurrentInteractableHolder.GetEntity<Player>();
			if (player.IsValid() && player.PlayerGumballComponent.IsBubbleVisible && !Interactable.GetIsCurrentlyBeeingHeld())
			{
				player.PlayerGumballComponent.Pop();
				DestroyGumball();
			}
		}
		else if ((bool)_wasUsed)
		{
			if (_lastAffectedPlayer.IsValid())
			{
				_lastAffectedPlayer.PlayerGumballComponent.Pop();
			}
			DestroyGumball();
		}
	}

	private void DestroyGumball()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			GetEntity<Node3D>().QueueFree();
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
		return ComponentType.InteractableGumballComponent;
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
