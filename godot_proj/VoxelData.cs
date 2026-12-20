using System;

public struct VoxelData : IEquatable<VoxelData>
{
	public float density = float.MaxValue;

	public byte materialId = 0;

	public VoxelData()
	{
	}

	public bool Equals(VoxelData other)
	{
		if (density.Equals(other.density))
		{
			return materialId == other.materialId;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is VoxelData other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(density, materialId);
	}
}
