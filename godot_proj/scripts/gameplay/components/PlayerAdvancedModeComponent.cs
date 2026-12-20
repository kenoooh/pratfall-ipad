using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerAdvancedModeComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene AdvancedScene;

	private bool _isAdvancedMode;

	private float _timer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_isAdvancedMode = !BuildHelper.IsValid();
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || !_isAdvancedMode)
		{
			return;
		}
		if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub)
		{
			_timer = 0f;
			return;
		}
		_timer += (float)delta;
		if (_timer >= 60f)
		{
			_timer--;
			RigidBody3DEntity entity = Network.ComponentManager.SpawnNetworkPrefab(AdvancedScene).RootNode as RigidBody3DEntity;
			if (entity.IsValid())
			{
				Node3D root = GetEntity<Node3D>();
				entity.GlobalPosition = root.GlobalPosition;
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
		return ComponentType.PlayerAdvancedModeComponent;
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
