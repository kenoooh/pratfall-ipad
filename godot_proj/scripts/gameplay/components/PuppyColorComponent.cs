using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PuppyColorComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshInstance;

	[Export(PropertyHint.None, "")]
	public GradientTexture1D GradientTexture1D;

	private static StandardMaterial3D[] _randomMaterials;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	private void SetupColorsIfNeeded()
	{
		if (_randomMaterials == null)
		{
			_randomMaterials = (_randomMaterials = new StandardMaterial3D[10]);
			for (int i = 0; i < _randomMaterials.Length; i++)
			{
				StandardMaterial3D mat = (StandardMaterial3D)MeshInstance.GetSurfaceOverrideMaterial(0).Duplicate();
				mat.AlbedoColor = GradientTexture1D.Gradient.Sample((float)i / (float)_randomMaterials.Length);
				_randomMaterials[i] = mat;
			}
		}
	}

	public override void _Ready()
	{
		base._Ready();
		SetupColorsIfNeeded();
		MeshInstance.SetSurfaceOverrideMaterial(0, _randomMaterials[GD.Randi() % _randomMaterials.Length]);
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
		return ComponentType.PuppyColorComponent;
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
