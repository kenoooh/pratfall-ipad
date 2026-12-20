using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class CosmeticUnlockVisualizerComponent : Node3D, IComponent
{
	[Export(PropertyHint.None, "")]
	public CosmeticConfig CosmeticConfig;

	[Export(PropertyHint.None, "")]
	public Node3D UnlockedVisual;

	[Export(PropertyHint.None, "")]
	public Node3D NotUnlockedVisual;

	private float _timer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		UpdateVisuals();
	}

	public override void _Process(double delta)
	{
		_timer += (float)delta;
		if (_timer > 1f)
		{
			_timer--;
			UpdateVisuals();
		}
	}

	private void UpdateVisuals()
	{
		bool isUnlocked = CosmeticConfig.IsLocallyUnlocked();
		if (UnlockedVisual.IsValid())
		{
			UnlockedVisual.Visible = isUnlocked;
		}
		if (NotUnlockedVisual.IsValid())
		{
			NotUnlockedVisual.Visible = !isUnlocked;
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.CosmeticUnlockVisualizerComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
