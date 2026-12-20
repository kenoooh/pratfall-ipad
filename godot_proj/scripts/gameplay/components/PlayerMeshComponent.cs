using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerMeshComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	private MeshInstance3D[] Meshes;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void SetVisible(bool visible)
	{
		MeshInstance3D[] meshes = Meshes;
		for (int i = 0; i < meshes.Length; i++)
		{
			meshes[i].Visible = visible;
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerMeshComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
