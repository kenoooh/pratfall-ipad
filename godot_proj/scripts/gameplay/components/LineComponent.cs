using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class LineComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D Mesh;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D CollisionShape;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	public NetworkVarVector3 StartPosition = new NetworkVarVector3();

	public NetworkVarVector3 EndPosition = new NetworkVarVector3();

	private float _visualProgress = 1f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(StartPosition);
		Entity.NetworkComponent.RegisterVar(EndPosition);
	}

	public void OnStart()
	{
		Node3D root = GetEntity<Node3D>();
		root.GlobalPosition = (StartPosition.Value + EndPosition.Value) / 2f;
		root.LookAtSafe(EndPosition.Value, Vector3.Up);
		UpdateVisualProgress(1f);
		if (!Particles.IsValid())
		{
			return;
		}
		ParticleProcessMaterial mat = (ParticleProcessMaterial)Particles.ProcessMaterial.Duplicate();
		mat.EmissionBoxExtents = new Vector3(mat.EmissionBoxExtents.X, mat.EmissionBoxExtents.Y, (EndPosition.Value - StartPosition.Value).Length());
		Particles.ProcessMaterial = mat;
		Particles.Emitting = true;
		Particles.Reparent(root.GetParentNode3D());
		WaitJob.Create(delegate
		{
			if (Particles.IsValid())
			{
				Particles.QueueFree();
			}
		}, 3.0);
	}

	public void UpdateVisualProgress(float progress)
	{
		_visualProgress = progress;
		Mesh.Scale = new Vector3(1f, 1f, (EndPosition.Value - StartPosition.Value).Length() * _visualProgress);
		Mesh.GlobalPosition = (StartPosition.Value + (StartPosition.Value + (EndPosition.Value - StartPosition.Value) * _visualProgress)) / 2f;
		if (!Mesh.Scale.IsZeroApprox())
		{
			CollisionShape.Scale = Mesh.Scale;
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
		return ComponentType.LineComponent;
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
