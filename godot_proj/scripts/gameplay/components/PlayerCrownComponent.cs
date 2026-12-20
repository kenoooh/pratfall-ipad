using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerCrownComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D CrownVisual;

	[Export(PropertyHint.None, "")]
	public Node3D FakeCrownVisual;

	[Export(PropertyHint.None, "")]
	public PackedScene CrownScene;

	[Export(PropertyHint.None, "")]
	public AudioClip PickupLocalCrownSound;

	[Export(PropertyHint.None, "")]
	public AudioClip PickupNonLocalCrownSound;

	[Export(PropertyHint.None, "")]
	public AudioClip DropLocalCrownSound;

	[Export(PropertyHint.None, "")]
	public AudioClip DropNonLocalCrownSound;

	private NetworkVarBool _hasCrown = new NetworkVarBool();

	private IEntity __internalEntity;

	public bool HasCrown => _hasCrown.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_hasCrown);
		_hasCrown.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				Node3D entity = GetEntity<Node3D>();
				if (Entity.NetworkComponent.HasAuthority())
				{
					PickupLocalCrownSound.Play(entity.GlobalPosition);
				}
				else
				{
					PickupNonLocalCrownSound.Play(entity.GlobalPosition);
				}
			}
			else
			{
				Node3D entity2 = GetEntity<Node3D>();
				if (Entity.NetworkComponent.HasAuthority())
				{
					DropLocalCrownSound.Play(entity2.GlobalPosition);
				}
				else
				{
					DropNonLocalCrownSound.Play(entity2.GlobalPosition);
				}
			}
			UpdateCrownVisibility();
		};
	}

	public void OnStart()
	{
		RagdollComponent ragdollComponent = Entity.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Combine(ragdollComponent.OnRagdollChanged, new Action<bool>(OnRagdollChanged));
		Player entity = GetEntity<Player>();
		entity.OnNodesHiddenLocally = (Action<bool>)Delegate.Combine(entity.OnNodesHiddenLocally, new Action<bool>(OnNodesHiddenLocally));
	}

	public void OnDestroy()
	{
		Player entity = GetEntity<Player>();
		entity.OnNodesHiddenLocally = (Action<bool>)Delegate.Remove(entity.OnNodesHiddenLocally, new Action<bool>(OnNodesHiddenLocally));
		RagdollComponent ragdollComponent = Entity.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Remove(ragdollComponent.OnRagdollChanged, new Action<bool>(OnRagdollChanged));
	}

	private void OnNodesHiddenLocally(bool obj)
	{
		UpdateCrownVisibility();
	}

	private void UpdateCrownVisibility()
	{
		CrownVisual.Visible = _hasCrown.Value;
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (!_hasCrown.Value)
			{
				FakeCrownVisual.Visible = false;
				return;
			}
			Player player = GetEntity<Player>();
			FakeCrownVisual.Visible = player.NodesHiddenLocallyVisiblity;
			CrownVisual.Visible = !FakeCrownVisual.Visible;
		}
	}

	private void OnRagdollChanged(bool obj)
	{
		if (obj && _hasCrown.Value && Entity.NetworkComponent.HasAuthority())
		{
			_hasCrown.Value = false;
			RigidBody3D obj2 = Network.ComponentManager.SpawnNetworkPrefab(CrownScene).RootNode as RigidBody3D;
			obj2.GlobalPosition = CrownVisual.GlobalPosition;
			obj2.GlobalRotation = CrownVisual.GlobalRotation;
		}
	}

	public void TakeCrown()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_hasCrown.Value = true;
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
		return ComponentType.PlayerCrownComponent;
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
