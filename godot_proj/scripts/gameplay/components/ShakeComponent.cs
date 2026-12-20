using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ShakeComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Vector3 AxisMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public float ShakeStrength = 1f;

	[Export(PropertyHint.None, "")]
	public bool Enabled;

	[Export(PropertyHint.None, "")]
	public Node3D NodeToShake;

	private Vector3 _initialPosition;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_initialPosition = NodeToShake.Position;
	}

	public override void _Process(double delta)
	{
		if (Enabled)
		{
			Vector3 randomOffset = default(Vector3);
			randomOffset.X = (float)GD.RandRange(0f - ShakeStrength, ShakeStrength) * AxisMultiplier.X;
			randomOffset.Y = (float)GD.RandRange(0f - ShakeStrength, ShakeStrength) * AxisMultiplier.Y;
			randomOffset.Z = (float)GD.RandRange(0f - ShakeStrength, ShakeStrength) * AxisMultiplier.Z;
			NodeToShake.Position = _initialPosition + randomOffset;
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
		return ComponentType.ShakeComponent;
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
