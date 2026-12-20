using System;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class EmissiveLightComponent : Node, IComponent
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshInstance;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public float BlinkSpeed = 0.25f;

	[Export(PropertyHint.None, "")]
	public Color EmissiveColor = Colors.Red;

	[Export(PropertyHint.None, "")]
	public float MinIntensity = 0.1f;

	[Export(PropertyHint.None, "")]
	public float MaxIntensity = 1f;

	private StandardMaterial3D _material;

	private double _time;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		_material = ((StandardMaterial3D)(MeshInstance.GetSurfaceOverrideMaterial(0)?.Duplicate())) ?? new StandardMaterial3D();
		if (MeshInstance.GetSurfaceOverrideMaterial(0) == null)
		{
			_material.EmissionEnabled = true;
			MeshInstance.SetSurfaceOverrideMaterial(0, _material);
		}
	}

	public override void _Process(double delta)
	{
		_time += delta;
		float intensity = Mathf.Lerp(MinIntensity, MaxIntensity, (Mathf.Sin((float)_time * BlinkSpeed * (float)Math.PI * 2f) + 1f) / 2f);
		_material.EmissionEnabled = true;
		_material.Set(Constants.EmissionEnergyMultiplierParam, intensity);
		_material.Set(Constants.EmissionParam, EmissiveColor);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.EmissiveLightComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
