using System;
using Godot;
using Godot.Collections;

[GlobalClass]
[Tool]
public partial class ProceduralSpawner : Node3D
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene PrefabToSpawn;

	[ExportGroup("Settings", "")]
	[ExportSubgroup("Distribution", "")]
	[Export(PropertyHint.None, "")]
	public int Seed;

	[Export(PropertyHint.None, "")]
	public float Amount = 10f;

	[Export(PropertyHint.None, "")]
	public float Radius = 100f;

	[Export(PropertyHint.None, "")]
	public float HeightRange = 20f;

	[ExportSubgroup("Position", "")]
	[Export(PropertyHint.None, "")]
	public bool RaycastToGround;

	[Export(PropertyHint.None, "")]
	public bool AlignWithGround;

	[Export(PropertyHint.None, "")]
	public float GroundOffset;

	[ExportSubgroup("Style", "")]
	[Export(PropertyHint.None, "")]
	public bool RandomizeSize;

	[Export(PropertyHint.None, "")]
	public Vector2 SizeRange = new Vector2(0.5f, 1.5f);

	[Export(PropertyHint.None, "")]
	public bool RandomizeRotation;

	[ExportToolButton("Spawn")]
	public Callable SpawnButton => Callable.From(SpawnObjects);

	[ExportToolButton("Remove")]
	public Callable RemoveButton => Callable.From(RemoveObjects);

	public void SpawnObjects()
	{
		GD.Print("SPAWNING");
		foreach (Node child in GetChildren())
		{
			child.QueueFree();
		}
		Random random = new Random(Seed);
		GD.Seed((ulong)Seed);
		for (int i = 0; (float)i < Amount; i++)
		{
			SpawnObject(random);
		}
	}

	public void RemoveObjects()
	{
		GD.Print("SPAWNING");
		foreach (Node child in GetChildren())
		{
			child.QueueFree();
		}
	}

	private void SpawnObject(Random random)
	{
		Vector3 pos = Vector3.Zero;
		pos.X = (random.NextSingle() * 2f - 1f) * Radius;
		pos.Y = (random.NextSingle() * 2f - 1f) * HeightRange;
		pos.Z = (random.NextSingle() * 2f - 1f) * Radius;
		pos += base.GlobalPosition;
		Vector3 normal = Vector3.Up;
		if (RaycastToGround)
		{
			PhysicsDirectSpaceState3D directSpaceState = GetWorld3D().DirectSpaceState;
			PhysicsRayQueryParameters3D rayQuery = new PhysicsRayQueryParameters3D
			{
				From = pos,
				To = pos + Vector3.Down * 1000f,
				CollisionMask = 1u
			};
			Dictionary result = directSpaceState.IntersectRay(rayQuery);
			if (result.Count > 0)
			{
				Vector3 vector = (Vector3)result["position"];
				normal = (Vector3)result["normal"];
				pos = vector + normal * GroundOffset;
			}
		}
		Node3D newObj = (Node3D)PrefabToSpawn.Instantiate(PackedScene.GenEditState.Disabled);
		AddChild(newObj, forceReadableName: false, InternalMode.Disabled);
		newObj.Owner = GetTree().GetEditedSceneRoot();
		newObj.GlobalPosition = pos;
		Transform3D transform = newObj.GlobalTransform;
		if (AlignWithGround)
		{
			transform.Basis.Y = normal;
			transform.Basis = transform.Basis.Orthonormalized();
		}
		newObj.GlobalTransform = transform;
		if (RandomizeRotation)
		{
			newObj.Rotate(newObj.Basis.Y, GD.Randf() * float.DegreesToRadians(360f));
		}
		if (RandomizeSize)
		{
			float s = (float)GD.RandRange(SizeRange.X, SizeRange.Y);
			newObj.SetScale(Vector3.One * s);
		}
	}
}
