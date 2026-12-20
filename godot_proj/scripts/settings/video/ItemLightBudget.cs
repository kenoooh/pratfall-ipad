using System.Collections.Generic;
using Godot;

public partial class ItemLightBudget : Node
{
	private const double UpdateInterval = 0.2;

	public int Budget;

	private readonly List<(Light3D Light, uint CullMask)> _lights = new List<(Light3D, uint)>();

	private readonly List<(float Distance, int Index)> _order = new List<(float, int)>();

	private double _time;

	public void Add(Light3D light)
	{
		_lights.Add((light, light.LightCullMask));
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		_time += delta;
		if (_time < 0.2)
		{
			return;
		}
		_time = 0.0;
		_lights.RemoveAll(((Light3D Light, uint CullMask) entry) => !GodotObject.IsInstanceValid(entry.Light));
		Camera3D camera = GetViewport().GetCamera3D();
		if (!camera.IsValid())
		{
			return;
		}
		Vector3 cameraPosition = camera.GlobalPosition;
		_order.Clear();
		for (int i = 0; i < _lights.Count; i++)
		{
			Light3D light = _lights[i].Light;
			float distance = (light.IsVisibleInTree() ? light.GlobalPosition.DistanceSquaredTo(cameraPosition) : float.MaxValue);
			_order.Add((distance, i));
		}
		_order.Sort(((float Distance, int Index) a, (float Distance, int Index) b) => a.Distance.CompareTo(b.Distance));
		int limit = ((Budget > 0) ? Budget : int.MaxValue);
		for (int rank = 0; rank < _order.Count; rank++)
		{
			(Light3D Light, uint CullMask) tuple = _lights[_order[rank].Index];
			Light3D light2 = tuple.Light;
			uint cullMask = tuple.CullMask;
			uint mask = ((rank < limit) ? cullMask : 0u);
			if (light2.LightCullMask != mask)
			{
				light2.LightCullMask = mask;
			}
		}
	}
}
