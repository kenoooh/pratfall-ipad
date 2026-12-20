using Godot;

public struct VoxelChangeRequest
{
	public Vector3I Pos;

	public VoxelData Data;

	public bool IsChunkRemove;

	public bool IsChunkAdd;

	public VoxelChunk3DComponent Chunk;
}
