using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableScoreCounterRadialComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float[] Rotations;

	[Export(PropertyHint.None, "")]
	public Curve RotationCurve;

	[Export(PropertyHint.None, "")]
	public float RotationDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public AudioClip RotateClip;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableCountBlue0;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableCountBlue10;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableCountRed0;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableCountRed10;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableCountSet0;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableCountSet10;

	[Export(PropertyHint.None, "")]
	public Node3D MeshBlue0;

	[Export(PropertyHint.None, "")]
	public Node3D MeshBlue10;

	[Export(PropertyHint.None, "")]
	public Node3D MeshRed0;

	[Export(PropertyHint.None, "")]
	public Node3D MeshRed10;

	[Export(PropertyHint.None, "")]
	public Node3D MeshSet0;

	[Export(PropertyHint.None, "")]
	public Node3D MeshSet10;

	[Export(PropertyHint.None, "")]
	public CosmeticConfig HalloweenUnlockConfig;

	private NetworkVarInt _countBlue0 = new NetworkVarInt();

	private NetworkVarInt _countBlue10 = new NetworkVarInt();

	private NetworkVarInt _countRed0 = new NetworkVarInt();

	private NetworkVarInt _countRed10 = new NetworkVarInt();

	private NetworkVarInt _countSet0 = new NetworkVarInt();

	private NetworkVarInt _countSet10 = new NetworkVarInt();

	private JobHandle _rotationJobBlue0;

	private JobHandle _rotationJobBlue10;

	private JobHandle _rotationJobRed0;

	private JobHandle _rotationJobRed10;

	private JobHandle _rotationJobSet0;

	private JobHandle _rotationJobSet10;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_countBlue0);
		Entity.NetworkComponent.RegisterVar(_countBlue10);
		Entity.NetworkComponent.RegisterVar(_countRed0);
		Entity.NetworkComponent.RegisterVar(_countRed10);
		Entity.NetworkComponent.RegisterVar(_countSet0);
		Entity.NetworkComponent.RegisterVar(_countSet10);
		_countBlue0.OnValueChanged += delegate(int i)
		{
			HandleRotation(MeshBlue0, i, ref _rotationJobBlue0);
		};
		_countBlue10.OnValueChanged += delegate(int i)
		{
			HandleRotation(MeshBlue10, i, ref _rotationJobBlue10);
		};
		_countRed0.OnValueChanged += delegate(int i)
		{
			HandleRotation(MeshRed0, i, ref _rotationJobRed0);
		};
		_countRed10.OnValueChanged += delegate(int i)
		{
			HandleRotation(MeshRed10, i, ref _rotationJobRed10);
		};
		_countSet0.OnValueChanged += delegate(int i)
		{
			HandleRotation(MeshSet0, i, ref _rotationJobSet0);
		};
		_countSet10.OnValueChanged += delegate(int i)
		{
			HandleRotation(MeshSet10, i, ref _rotationJobSet10);
		};
	}

	private void HandleRotation(Node3D mesh, int target, ref JobHandle job)
	{
		RotateClip.Play(mesh.GlobalPosition);
		Job.Cancel(ref job);
		Vector3 rotation = mesh.Rotation;
		if (target == 0)
		{
			rotation = new Vector3(Mathf.DegToRad(-36f), 0f, 0f);
		}
		job = LerpJob.Create(delegate(LerpJob j, float d)
		{
			if (this.IsValid() && mesh.IsValid())
			{
				mesh.Rotation = rotation.Slerp(new Vector3(Mathf.DegToRad(Rotations[target]), 0f, 0f), RotationCurve.Sample(d));
			}
		}, delegate
		{
			if (HalloweenManager.Instance.IsValid() && HalloweenManager.Instance.IsEventInProgress)
			{
				if (_countRed10.Value == 3 && _countRed0.Value == 1 && _countSet0.Value == 0 && _countSet10.Value == 0 && _countBlue10.Value == 1 && _countBlue0.Value == 0)
				{
					HalloweenManager.Instance.UnlockCosmetic(HalloweenUnlockConfig);
				}
				if (_countRed10.Value == 1 && _countRed0.Value == 0 && _countSet0.Value == 0 && _countSet10.Value == 0 && _countBlue10.Value == 3 && _countBlue0.Value == 1)
				{
					HalloweenManager.Instance.UnlockCosmetic(HalloweenUnlockConfig);
				}
			}
		}, RotationDuration);
	}

	public void OnStart()
	{
		InteractableComponent interactableCountBlue = InteractableCountBlue0;
		interactableCountBlue.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableCountBlue.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_countBlue0.Value = (_countBlue0.Value + 1) % 10;
			}
		});
		InteractableComponent interactableCountBlue2 = InteractableCountBlue10;
		interactableCountBlue2.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableCountBlue2.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_countBlue10.Value = (_countBlue10.Value + 1) % 10;
			}
		});
		InteractableComponent interactableCountRed = InteractableCountRed0;
		interactableCountRed.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableCountRed.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_countRed0.Value = (_countRed0.Value + 1) % 10;
			}
		});
		InteractableComponent interactableCountRed2 = InteractableCountRed10;
		interactableCountRed2.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableCountRed2.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_countRed10.Value = (_countRed10.Value + 1) % 10;
			}
		});
		InteractableComponent interactableCountSet = InteractableCountSet0;
		interactableCountSet.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableCountSet.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_countSet0.Value = (_countSet0.Value + 1) % 10;
			}
		});
		InteractableComponent interactableCountSet2 = InteractableCountSet10;
		interactableCountSet2.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableCountSet2.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_countSet10.Value = (_countSet10.Value + 1) % 10;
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
		return ComponentType.InteractableScoreCounterRadialComponent;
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
