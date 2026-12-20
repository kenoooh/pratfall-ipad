using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PickaxePlayerColorComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshInstance3D;

	[Export(PropertyHint.None, "")]
	public int MaterialIndex;

	private Color _lastColor = Colors.White;

	private StandardMaterial3D _material;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		_material = (StandardMaterial3D)MeshInstance3D.GetActiveMaterial(MaterialIndex).Duplicate();
		MeshInstance3D.SetSurfaceOverrideMaterial(MaterialIndex, _material);
	}

	public override void _Process(double delta)
	{
		Player player = GetEntity<Player>();
		if (player.GetColor() != _lastColor)
		{
			_lastColor = player.GetColor();
			Color color = _lastColor;
			_material.AlbedoColor = color * 4f;
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PickaxePlayerColorComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
