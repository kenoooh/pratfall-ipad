using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class BoneAttachmentSyncComponent : BoneAttachment3D, IComponent
{
	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Process(double delta)
	{
		base._Process(delta);
		Transform3D bone = Entity.PlayerCosmeticsComponent.Bones[base.BoneIdx].GlobalTransform;
		base.GlobalTransform = bone;
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.BoneAttachmentSyncComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
