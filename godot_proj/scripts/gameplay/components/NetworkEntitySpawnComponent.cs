using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class NetworkEntitySpawnComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene Scene;

	public Action<IEntity> OnEntitySpawned;

	private NetworkVarNetworkComponent _networkComponent = new NetworkVarNetworkComponent();

	private IEntity __internalEntity;

	public IEntity SpawnedEntity => _networkComponent.Value?.Entity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public T GetSpawnedEntity<T>()
	{
		return (T)SpawnedEntity;
	}

	public override void _Ready()
	{
		base._Ready();
		Entity.NetworkComponent.RegisterVar(_networkComponent);
		_networkComponent.OnValueChanged += delegate(NetworkComponent component)
		{
			OnEntitySpawned?.Invoke(component.Entity);
		};
	}

	public void OnStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			DeferredManager.Instance.Schedule(delegate
			{
				SpawnEntity();
			});
		}
	}

	private void SpawnEntity()
	{
		Node3D obj = Network.ComponentManager.SpawnNetworkPrefab(Scene, this).RootNode as Node3D;
		IEntity entity = obj as IEntity;
		obj.GlobalPosition = base.GlobalPosition;
		obj.GlobalRotation = base.GlobalRotation;
		_networkComponent.Value = entity.NetworkComponent;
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
		return ComponentType.NetworkEntitySpawnComponent;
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
