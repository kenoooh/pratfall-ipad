using Godot;

[GlobalClass]
public partial class NoiseNodeResource_Master_DirtCave : NoiseNodeResource_Master
{
	[Export(PropertyHint.None, "")]
	public FastNoiseLite NoiseA;

	[Export(PropertyHint.None, "")]
	public FastNoiseLite NoiseB;

	[Export(PropertyHint.None, "")]
	public FastNoiseLite NoiseC;

	[Export(PropertyHint.None, "")]
	public FastNoiseLite NoiseD;

	[Export(PropertyHint.None, "")]
	public Curve CoordCurveY1;

	[Export(PropertyHint.None, "")]
	public Curve CoordCurveY2;

	public override void CacheNodesWithSeed(NoiseGraphResource noiseGraph, int seed)
	{
		Seed = seed;
		NoiseA.Seed = seed;
		NoiseB.Seed = seed + 3;
		NoiseC.Seed = seed + 4125;
		NoiseD.Seed = seed + 14;
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		float a = 0f;
		float mat = 0f;
		float num = Mathf.Clamp(GetNoiseValue(NoiseA, x, y, z, Vector3.One, enableCoordCurve: true, 0f, 200f, 4f, yBiomeOffset), -1f, 1f);
		float noiseValue2 = GetNoiseValue(NoiseB, x, y, z, Vector3.One, enableCoordCurve: false, 75f, 200f, 4f, yBiomeOffset);
		noiseValue2 = Mathf.Clamp(noiseValue2, 0f, 1f);
		float const1 = 1f * CoordCurveY1.Sample(0f - y);
		noiseValue2 *= const1;
		float num2 = num + noiseValue2;
		float const2 = 1f * CoordCurveY2.Sample(0f - y);
		if (num2 * const2 >= 0.26f)
		{
			mat = 2f;
		}
		float noiseValue3 = GetNoiseValue(NoiseC, x, y, z, Vector3.One, enableCoordCurve: false, 75f, 200f, 4f, yBiomeOffset);
		float mask1Value = ((noiseValue3 > 0.6f && noiseValue3 < 1f) ? 1f : 0f);
		if (GetNoiseValue(NoiseD, x, y, z, Vector3.One, enableCoordCurve: false, 75f, 200f, 4f, yBiomeOffset) * mask1Value >= 10f)
		{
			mat = 10f;
		}
		a = num2;
		a *= -1f;
		a = Mathf.Clamp(a, -1f, 1f);
		a = (a + 1f) * 0.5f;
		a = Mathf.SmoothStep(0.1f, 0.9f, a);
		a -= 0.5f;
		return (a, mat);
	}

	private float GetNoiseValue(FastNoiseLite noise, float x, float y, float z, Vector3 coordMultiplier, bool enableCoordCurve, float slopeBegin, float slopeEnd, float initialSlope, float yBiomeOffset)
	{
		Vector3 multiplier = coordMultiplier;
		if (enableCoordCurve)
		{
			float oldY = 0f - y - yBiomeOffset;
			float u = (oldY - slopeBegin) / (slopeEnd - slopeBegin);
			float nY = 0f;
			if (oldY < slopeBegin)
			{
				nY = initialSlope * oldY;
			}
			else if (oldY < slopeEnd)
			{
				nY = initialSlope * slopeBegin + initialSlope * (oldY - slopeBegin) - (initialSlope - 1f) * (slopeEnd - slopeBegin) * (u * u * u - 0.5f * u * u * u * u);
			}
			else
			{
				u = 1f;
				nY = initialSlope * slopeBegin + initialSlope * (slopeEnd - slopeBegin) - (initialSlope - 1f) * (slopeEnd - slopeBegin) * (u * u * u - 0.5f * u * u * u * u) + (oldY - slopeEnd);
			}
			y = 0f - nY - yBiomeOffset;
			return noise.GetNoise3D(x * multiplier.X, y, z * multiplier.Z);
		}
		return noise.GetNoise3D(x * multiplier.X, y * multiplier.Y, z * multiplier.Z);
	}
}
