using Godot;

public struct ChunkInstanceMeshMapping
{
	public Mesh Mesh;

	public int Index;

	public Vector3 Pos;

	public bool DespawnOnChunkUnload;

	public Transform3D Transform;
}
