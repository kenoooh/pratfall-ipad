using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class NodeRandomizerComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float Chance = 10f;

	[Export(PropertyHint.None, "")]
	public Node3D[] Nodes;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if ((float)new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(base.GlobalPosition.RoundToVector3I())).Next(0, 10000) / 100f < Chance)
		{
			Node3D[] nodes = Nodes;
			for (int i = 0; i < nodes.Length; i++)
			{
				nodes[i].Visible = true;
			}
		}
		else
		{
			Node3D[] nodes = Nodes;
			for (int i = 0; i < nodes.Length; i++)
			{
				nodes[i].Visible = false;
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
		return ComponentType.NodeRandomizerComponent;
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
