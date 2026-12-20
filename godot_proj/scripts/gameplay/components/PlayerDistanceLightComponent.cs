using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerDistanceLightComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public int MaxLightsForward = 1000;

	[Export(PropertyHint.None, "")]
	public int MaxLightsCompatibility = 100;

	[Export(PropertyHint.None, "")]
	public float CheckInterval = 2f;

	private float _timer;

	private int _working;

	private List<(DistanceLightComponent, Vector3)> _cachedLightsCopy = new List<(DistanceLightComponent, Vector3)>();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public static Comparer<(DistanceLightComponent, Vector3)> CreateLightComparer(Vector3 playerPos)
	{
		return Comparer<(DistanceLightComponent, Vector3)>.Create(delegate((DistanceLightComponent, Vector3) n1, (DistanceLightComponent, Vector3) n2)
		{
			if (!n1.Item1.IsValid())
			{
				return 1;
			}
			return (!n2.Item1.IsValid()) ? (-1) : playerPos.DistanceSquaredTo(n1.Item2).CompareTo(playerPos.DistanceSquaredTo(n2.Item2));
		});
	}

	public override void _Process(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && Interlocked.CompareExchange(ref _working, 0, 0) <= 0)
		{
			_timer += (float)delta;
			if (_timer >= CheckInterval)
			{
				_timer -= CheckInterval;
				UpdateLights();
			}
		}
	}

	public void TriggerLightUpdate()
	{
		_timer = CheckInterval;
	}

	private void UpdateLights()
	{
		if (!NodeInstanceRegistry.Instance.GetInstancesDict().TryGetValue(typeof(DistanceLightComponent), out var lights))
		{
			return;
		}
		Vector3 playerPos = Entity.CameraShakeComponent.GetCurrentCameraPosition();
		int maxLights = MaxLightsForward;
		if (GodotHelper.GetRenderer() != GodotRenderer.ForwardPlus)
		{
			maxLights = MaxLightsCompatibility;
		}
		if (lights.Count < maxLights)
		{
			for (int i = 0; i < lights.Count; i++)
			{
				DistanceLightComponent distanceLight = lights[i] as DistanceLightComponent;
				if (distanceLight.IsValid())
				{
					distanceLight.SetEnabled(enabled: true);
				}
			}
			return;
		}
		Interlocked.Increment(ref _working);
		_cachedLightsCopy.Clear();
		_cachedLightsCopy.EnsureCapacity(lights.Count);
		foreach (Node item in lights)
		{
			DistanceLightComponent distanceLight2 = item as DistanceLightComponent;
			if (distanceLight2.IsValid())
			{
				_cachedLightsCopy.Add((distanceLight2, distanceLight2.GlobalPosition));
			}
		}
		BudgetWorker.Instance.EnqueueInThread(delegate
		{
			_cachedLightsCopy.Sort(CreateLightComparer(playerPos));
			BudgetWorker.Instance.Enqueue(delegate
			{
				for (int j = 0; j < _cachedLightsCopy.Count; j++)
				{
					if (_cachedLightsCopy[j].Item1.IsValid())
					{
						_cachedLightsCopy[j].Item1.SetEnabled(j < maxLights);
					}
				}
				Interlocked.Decrement(ref _working);
			});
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
		return ComponentType.PlayerDistanceLightComponent;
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
