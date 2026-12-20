using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableScoreCounterComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableCountUp;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableCountDown;

	[Export(PropertyHint.None, "")]
	public Node3D[] NumberMeshes;

	[Export(PropertyHint.None, "")]
	public AudioClip CountChangedSound;

	private NetworkVarInt _count = new NetworkVarInt();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_count);
		_count.OnValueChanged += delegate(int count)
		{
			for (int i = 0; i < NumberMeshes.Length; i++)
			{
				NumberMeshes[i].Visible = i == count;
			}
		};
	}

	public void OnStart()
	{
		InteractableComponent interactableCountUp = InteractableCountUp;
		interactableCountUp.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableCountUp.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			Node3D entity = GetEntity<Node3D>();
			CountChangedSound.Play(entity.GlobalPosition);
			if (Entity.NetworkComponent.HasAuthority())
			{
				_count.Value = (_count.Value + 1) % 10;
			}
		});
		InteractableComponent interactableCountDown = InteractableCountDown;
		interactableCountDown.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableCountDown.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			Node3D entity = GetEntity<Node3D>();
			CountChangedSound.Play(entity.GlobalPosition);
			if (Entity.NetworkComponent.HasAuthority())
			{
				_count.Value = (_count.Value - 1 + 10) % 10;
			}
		});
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
		return ComponentType.InteractableScoreCounterComponent;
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
