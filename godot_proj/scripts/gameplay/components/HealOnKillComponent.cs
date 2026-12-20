using System;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class HealOnKillComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public ushort HealAmount = 50;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, (Action<ushort, NetworkComponent>)delegate(ushort hp, NetworkComponent networkCmp)
		{
			if (hp == 0 && networkCmp.IsValid())
			{
				Player parentOfType = Helper.GetParentOfType<Player>(networkCmp);
				if (parentOfType.IsValid())
				{
					parentOfType.HitPointsComponent.Heal(HealAmount);
				}
			}
		});
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.HealOnKillComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
