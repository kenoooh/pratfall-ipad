using System.Collections.Generic;
using Godot;

public static class LeafGrowerHelper
{
	public static void GrowLeafs(Vector3 pos, Vector3 normal, Mesh[] meshes, Vector2I amountRange, float radius, float lerpDuration, Curve leafScaleCurve, ref List<(Mesh, Vector3, int)> spawnedLeafs, ref PlayerMonitorComponent playerMonitor, float leafBaseScale = 1f)
	{
		int leafCount = GD.RandRange(amountRange.X, amountRange.Y);
		for (int i = 0; i < leafCount; i++)
		{
			Mesh mesh = meshes[GD.Randi() % meshes.Length];
			Transform3D transform = Transform3D.Identity;
			float angle = GD.RandRange(0, 360);
			Vector3 leafPosition = new Basis(normal, angle) * normal.Cross(Vector3.Up).Normalized() * radius;
			transform.Origin = pos + leafPosition;
			transform = transform.LookingAtSafe(pos + leafPosition + normal, leafPosition);
			transform = transform.Scaled(Vector3.Zero);
			if (!InstanceDrawManager.Instance.IsValid())
			{
				continue;
			}
			Vector3I chunkPos = ProceduralCaveComponent.Instance.VoxelField.GetChunkIdFromWorldPosition(pos);
			int index = ProceduralCaveComponent.Instance.VoxelField.RegisterInstancedMeshOnChunk(pos, mesh, transform, despawnOnChunkUnload: false, forceSpawn: true);
			LerpJob.Create(delegate(LerpJob j, float p)
			{
				if (InstanceDrawManager.Instance.IsValid() && ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
				{
					transform = Transform3D.Identity;
					transform.Origin = pos + leafPosition;
					transform = transform.LookingAtSafe(pos + leafPosition + normal, leafPosition);
					transform = transform.ScaledLocal(leafScaleCurve.Sample(p) * Vector3.One * leafBaseScale);
					ProceduralCaveComponent.Instance.VoxelField.UpdateInstancedMeshOnChunk(chunkPos, mesh, index, transform);
				}
			}, delegate
			{
			}, lerpDuration);
			spawnedLeafs.Add((mesh, pos + leafPosition, index));
		}
		List<(Mesh, Vector3, int)> spawnedLeafRef = spawnedLeafs;
		if (playerMonitor.IsValid())
		{
			return;
		}
		playerMonitor = PlayerMonitorComponent.SpawnMonitor(pos, delegate
		{
			foreach (var current in spawnedLeafRef)
			{
				ProceduralCaveComponent.Instance.VoxelField.UnregisterInstancedMeshOnChunk(current.Item2, current.Item3, current.Item1);
			}
			spawnedLeafRef.Clear();
		});
	}
}
