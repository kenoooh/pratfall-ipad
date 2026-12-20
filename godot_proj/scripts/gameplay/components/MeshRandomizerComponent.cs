using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class MeshRandomizerComponent : Node3D, IComponent, ILifecycleHandler
{
	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		Array<Node> children = GetChildren();
		ulong seed = ProceduralCaveComponent.Instance.GetPositionSeed(base.GlobalPosition.RoundToVector3I());
		int index = new Pcg32(seed).Next(0, children.Count);
		Node targetNode = children[index];
		(targetNode as Node3D).Visible = true;
		Helper.IterateChildrenRecursively(targetNode, (Node node) => true, delegate(CollisionShape3D shape)
		{
			shape.Reparent(GetParent());
		});
		for (int i = 0; i < children.Count; i++)
		{
			if (i != index)
			{
				(children[i] as Node3D).Visible = false;
				Helper.IterateChildrenRecursively(children[i], (Node node) => true, delegate(CollisionShape3D otherCollider)
				{
					otherCollider.Disabled = true;
				});
			}
			StaticBody3D staticBody = Helper.GetChildOfTypeRecursive<StaticBody3D>(targetNode);
			if (staticBody.IsValid())
			{
				staticBody.QueueFree();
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
		return ComponentType.MeshRandomizerComponent;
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
