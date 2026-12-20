using Godot;

[GlobalClass]
public partial class Generator_VoxelNoiseMaterial : ProceduralGenerator
{
	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public NoiseGraphResource NoiseGraph;

	[Export(PropertyHint.None, "")]
	public bool Cut;

	private NoiseNodeResource_Master _masterNoiseNode;

	private NoiseGraphResource _instancedNoiseGraph;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		if (NoiseGraph.IsValid())
		{
			_instancedNoiseGraph = NoiseGraph.CreateDuplicate();
			_masterNoiseNode = _instancedNoiseGraph.GetMasterNode();
			_masterNoiseNode.CacheNodesWithSeed(_instancedNoiseGraph, seed);
		}
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if (!_masterNoiseNode.IsValid())
		{
			return;
		}
		float sdf = _masterNoiseNode.GetValue3D(_instancedNoiseGraph, pos.X, pos.Y, pos.Z, biomeMapping.MinWorldDepth).Item1;
		if (Cut)
		{
			if (depth < 0f - sdf)
			{
				depth = 0f - sdf;
				if (Material.IsValid())
				{
					materialId = Material.MaterialId;
				}
			}
		}
		else if (depth > sdf)
		{
			depth = sdf;
			if (Material.IsValid())
			{
				materialId = Material.MaterialId;
			}
		}
	}
}
