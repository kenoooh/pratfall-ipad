using System;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class KnockbackOnHitComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		if (!Entity.HitPointsComponent.IsValid())
		{
			return;
		}
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, (Action<ushort, NetworkComponent>)delegate(ushort hp, NetworkComponent networkCmp)
		{
			if (hp == 0 && networkCmp.IsValid())
			{
				Player parentOfType = Helper.GetParentOfType<Player>(networkCmp);
				if (parentOfType.IsValid() && !parentOfType.PlayerBuffComponent_KnockbackResistance.IsEnabled)
				{
					Node3D entity = GetEntity<Node3D>();
					Vector3 vector = parentOfType.GlobalPosition - entity.GlobalPosition;
					vector.Y = 0f;
					vector = vector.Normalized();
					Vector3 vector2 = vector;
					vector2.Y = 0.5f;
					vector2 = vector2.Normalized();
					parentOfType.ApplyImpulseSafe(vector2 * parentOfType.Mass * 10f);
					parentOfType.PlayerUnconsciousComponent.SetUnconsciousFor(2f);
					HitSound.Play(entity.GlobalPosition);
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
		return ComponentType.KnockbackOnHitComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
