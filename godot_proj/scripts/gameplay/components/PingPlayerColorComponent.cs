using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PingPlayerColorComponent : Node, IComponent, ILifecycleHandler
{
	private const float MinBrightness = 0.9f;

	private static readonly Dictionary<int, StandardMaterial3D> MaterialsByColor = new Dictionary<int, StandardMaterial3D>(16);

	[Export(PropertyHint.None, "")]
	public MeshInstance3D Mesh;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (!PlayerManager.Instance.IsValid() || !Mesh.IsValid())
		{
			return;
		}
		Player owner = PlayerManager.Instance.GetPlayer(Entity.NetworkComponent.OwnerIndex.Value);
		if (!owner.IsValid())
		{
			return;
		}
		Color color = GetPingColor(owner.GetColor());
		int key = (Mathf.RoundToInt(color.R * 255f) << 16) | (Mathf.RoundToInt(color.G * 255f) << 8) | Mathf.RoundToInt(color.B * 255f);
		if (!MaterialsByColor.TryGetValue(key, out var material))
		{
			if (!(Mesh.GetSurfaceOverrideMaterial(0) is StandardMaterial3D source))
			{
				return;
			}
			material = CreateMaterial(source, color);
			MaterialsByColor[key] = material;
		}
		Mesh.SetSurfaceOverrideMaterial(0, material);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	private static Color GetPingColor(Color playerColor)
	{
		float brightness = Mathf.Max(playerColor.R, Mathf.Max(playerColor.G, playerColor.B));
		if (brightness >= 0.9f)
		{
			return playerColor;
		}
		if (brightness <= 0.001f)
		{
			return new Color(0.9f, 0.9f, 0.9f);
		}
		float scale = 0.9f / brightness;
		return new Color(playerColor.R * scale, playerColor.G * scale, playerColor.B * scale);
	}

	private static StandardMaterial3D CreateMaterial(StandardMaterial3D source, Color color)
	{
		StandardMaterial3D material = (StandardMaterial3D)source.Duplicate();
		material.AlbedoColor = new Color(color.R, color.G, color.B, source.AlbedoColor.A);
		if (source.NextPass is StandardMaterial3D sourcePass)
		{
			StandardMaterial3D pass = (StandardMaterial3D)sourcePass.Duplicate();
			pass.AlbedoColor = new Color(color.R, color.G, color.B, sourcePass.AlbedoColor.A);
			material.NextPass = pass;
		}
		return material;
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PingPlayerColorComponent;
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
