using Godot;

[GlobalClass]
public partial class Generator_VoxelOverride : ProceduralGenerator
{
	[Export(PropertyHint.None, "")]
	public NoiseGraphResource NoiseGraph;

	[Export(PropertyHint.None, "")]
	public Vector2 ValidRange = new Vector2(-1f, 1f);

	private NoiseGraphResource _instancedNoiseGraph;

	private NoiseNodeResource_Master _masterNoiseNode;

	protected int _seed;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		_seed = seed;
		if (NoiseGraph.IsValid())
		{
			_instancedNoiseGraph = NoiseGraph.CreateDuplicate();
			_masterNoiseNode = _instancedNoiseGraph.GetMasterNode();
			_masterNoiseNode.CacheNodesWithSeed(_instancedNoiseGraph, seed);
		}
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		base.Generate(field, spawnType, biomeMapping, pos, ref depth, ref materialId);
		var (val, mat) = _masterNoiseNode.GetValue3D(_instancedNoiseGraph, pos.X, pos.Y, pos.Z, biomeMapping.MinWorldDepth);
		if (val >= ValidRange.X && val <= ValidRange.Y)
		{
			depth = 0f - val;
			materialId = (byte)mat;
		}
	}
}
