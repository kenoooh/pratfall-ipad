#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;

public static class DualContour3D
{
	private sealed class PartialScratch
	{
		public readonly System.Collections.Generic.Dictionary<long, int> VertIndices = new System.Collections.Generic.Dictionary<long, int>(1024);

		public readonly List<Vector3> Vertices = new List<Vector3>(1024);

		public readonly List<int> Indices = new List<int>(4096);

		public readonly List<byte> Materials = new List<byte>(1024);

		public readonly Vector3[] Changes = new Vector3[12];

		public readonly Vector3[] Normals = new Vector3[12];
	}

	private sealed class MeshBuffers
	{
		public Vector3[] Vertices = System.Array.Empty<Vector3>();

		public Vector3[] Normals = System.Array.Empty<Vector3>();

		public Color[] Colors = System.Array.Empty<Color>();

		public float[] Custom0 = System.Array.Empty<float>();

		public float[] Custom1 = System.Array.Empty<float>();

		public int[] Indices = System.Array.Empty<int>();

		public void Ensure(int count)
		{
			if (Vertices.Length < count)
			{
				int size = Math.Max(count, Vertices.Length * 2);
				Vertices = new Vector3[size];
				Normals = new Vector3[size];
				Colors = new Color[size];
				Custom0 = new float[size * 4];
				Custom1 = new float[size * 4];
				Indices = new int[size];
				for (int i = 0; i < size; i++)
				{
					Indices[i] = i;
				}
			}
		}
	}

	[ThreadStatic]
	private static PartialScratch _partialScratch;

	[ThreadStatic]
	private static MeshBuffers _meshBuffers;

	public static readonly bool UseSurfaceTool = false;

	private const Mesh.ArrayFormat CustomRgbaFloatFormat = (Mesh.ArrayFormat)516096L;

	private static Vector3[] changes = new Vector3[12];

	private static Vector3[] normals = new Vector3[12];

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static long PackKey(int x, int y, int z)
	{
		return ((long)x << 40) ^ ((long)y << 20) ^ z;
	}

	private static Vector3 Solve3x3(float AtA00, float AtA01, float AtA02, float AtA10, float AtA11, float AtA12, float AtA20, float AtA21, float AtA22, float Atb0, float Atb1, float Atb2, int vx, int vy, int vz, Vector3[] changes, Vector3[] normals, int changeCount)
	{
		float a00 = AtA00;
		float a1 = AtA01;
		float a2 = AtA02;
		float a3 = Atb0;
		float a10 = AtA10;
		float a11 = AtA11;
		float a12 = AtA12;
		float a13 = Atb1;
		float a20 = AtA20;
		float a21 = AtA21;
		float a22 = AtA22;
		float a23 = Atb2;
		int pivot = 0;
		float maxAbs = MathF.Abs(a00);
		float val = MathF.Abs(a10);
		if (val > maxAbs)
		{
			maxAbs = val;
			pivot = 1;
		}
		val = MathF.Abs(a20);
		if (val > maxAbs)
		{
			maxAbs = val;
			pivot = 2;
		}
		if (!(maxAbs < 1E-06f))
		{
			switch (pivot)
			{
			case 1:
			{
				float num5 = a00;
				a00 = a10;
				a10 = num5;
				float num6 = a1;
				a1 = a11;
				a11 = num6;
				float num7 = a2;
				a2 = a12;
				a12 = num7;
				float num8 = a3;
				a3 = a13;
				a13 = num8;
				break;
			}
			case 2:
			{
				float num = a00;
				a00 = a20;
				a20 = num;
				float num2 = a1;
				a1 = a21;
				a21 = num2;
				float num3 = a2;
				a2 = a22;
				a22 = num3;
				float num4 = a3;
				a3 = a23;
				a23 = num4;
				break;
			}
			}
			float pivVal = a00;
			a00 /= pivVal;
			a1 /= pivVal;
			a2 /= pivVal;
			a3 /= pivVal;
			float factor = a10;
			if (MathF.Abs(factor) >= 1E-09f)
			{
				a10 -= factor * a00;
				a11 -= factor * a1;
				a12 -= factor * a2;
				a13 -= factor * a3;
			}
			factor = a20;
			if (MathF.Abs(factor) >= 1E-09f)
			{
				a20 -= factor * a00;
				a21 -= factor * a1;
				a22 -= factor * a2;
				a23 -= factor * a3;
			}
			pivot = 1;
			maxAbs = MathF.Abs(a11);
			val = MathF.Abs(a21);
			if (val > maxAbs)
			{
				maxAbs = val;
				pivot = 2;
			}
			if (!(maxAbs < 1E-06f))
			{
				if (pivot == 2)
				{
					float num9 = a11;
					a11 = a21;
					a21 = num9;
					float num10 = a12;
					a12 = a22;
					a22 = num10;
					float num11 = a13;
					a13 = a23;
					a23 = num11;
				}
				pivVal = a11;
				a11 /= pivVal;
				a12 /= pivVal;
				a13 /= pivVal;
				factor = a21;
				if (MathF.Abs(factor) >= 1E-09f)
				{
					a21 -= factor * a11;
					a22 -= factor * a12;
					a23 -= factor * a13;
				}
				if (!(MathF.Abs(a22) < 1E-06f))
				{
					pivVal = a22;
					a22 /= pivVal;
					a23 /= pivVal;
					float xsol2 = a23 / a22;
					float xsol3 = (a13 - a12 * xsol2) / a11;
					float xsol4 = (a3 - a1 * xsol3 - a2 * xsol2) / a00;
					Vector3 vert = new Vector3(xsol4, xsol3, xsol2);
					vert.X = ClampSafe(vert.X, vx, (float)vx + 1f);
					vert.Y = ClampSafe(vert.Y, vy, (float)vy + 1f);
					vert.Z = ClampSafe(vert.Z, vz, (float)vz + 1f);
					return vert;
				}
			}
		}
		Vector3 centroid = Vector3.Zero;
		float totalW = 0f;
		for (int i = 0; i < changeCount; i++)
		{
			float w = MathF.Max(0.001f, normals[i].Length());
			centroid += changes[i] * w;
			totalW += w;
		}
		centroid /= totalW;
		centroid.X = ClampSafe(centroid.X, vx, (float)vx + 1f);
		centroid.Y = ClampSafe(centroid.Y, vy, (float)vy + 1f);
		centroid.Z = ClampSafe(centroid.Z, vz, (float)vz + 1f);
		return centroid;
	}

	private static float ClampSafe(float value, float min, float max)
	{
		if ((double)min > (double)max)
		{
			return min;
		}
		if ((double)value < (double)min)
		{
			return min;
		}
		if (!((double)value > (double)max))
		{
			return value;
		}
		return max;
	}

	public static VoxelData SampleFieldCached(float x, float y, float z, int minX, int minY, int minZ, float[] densityCache, byte[] materialCache)
	{
		try
		{
			int x2 = Mathf.FloorToInt(x);
			int y2 = Mathf.FloorToInt(y);
			int z2 = Mathf.FloorToInt(z);
			int lx = x2 - (minX - 1);
			int ly = y2 - (minY - 1);
			int lz = z2 - (minZ - 1);
			float fx = x - (float)x2;
			float fy = y - (float)y2;
			float fz = z - (float)z2;
			float num = densityCache[VoxelChunk3DComponent.Idx(lx, ly, lz)];
			float d100 = densityCache[VoxelChunk3DComponent.Idx(lx + 1, ly, lz)];
			float d101 = densityCache[VoxelChunk3DComponent.Idx(lx, ly + 1, lz)];
			float d110 = densityCache[VoxelChunk3DComponent.Idx(lx + 1, ly + 1, lz)];
			float d111 = densityCache[VoxelChunk3DComponent.Idx(lx, ly, lz + 1)];
			float d112 = densityCache[VoxelChunk3DComponent.Idx(lx + 1, ly, lz + 1)];
			float d113 = densityCache[VoxelChunk3DComponent.Idx(lx, ly + 1, lz + 1)];
			float d114 = densityCache[VoxelChunk3DComponent.Idx(lx + 1, ly + 1, lz + 1)];
			float num2 = Mathf.Lerp(num, d100, fx);
			float d115 = Mathf.Lerp(d111, d112, fx);
			float d116 = Mathf.Lerp(d101, d110, fx);
			float d117 = Mathf.Lerp(d113, d114, fx);
			float num3 = Mathf.Lerp(num2, d116, fy);
			float d118 = Mathf.Lerp(d115, d117, fy);
			float density = Mathf.Lerp(num3, d118, fz);
			int nearestX = ((fx < 0.5f) ? x2 : (x2 + 1));
			int nearestY = ((fy < 0.5f) ? y2 : (y2 + 1));
			int nearestZ = ((fz < 0.5f) ? z2 : (z2 + 1));
			byte mat = materialCache[VoxelChunk3DComponent.Idx(nearestX - (minX - 1), nearestY - (minY - 1), nearestZ - (minZ - 1))];
			VoxelData result = new VoxelData();
			result.density = density;
			result.materialId = mat;
			return result;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return default(VoxelData);
		}
	}

	public static Vector3 SampleNormalCached(float x, float y, float z, int minX, int minY, int minZ, float[] densityCache, byte[] materialCache)
	{
		float eps = 0.01f;
		float x2 = SampleFieldCached(x + eps, y, z, minX, minY, minZ, densityCache, materialCache).density - SampleFieldCached(x - eps, y, z, minX, minY, minZ, densityCache, materialCache).density;
		float dy = SampleFieldCached(x, y + eps, z, minX, minY, minZ, densityCache, materialCache).density - SampleFieldCached(x, y - eps, z, minX, minY, minZ, densityCache, materialCache).density;
		float dz = SampleFieldCached(x, y, z + eps, minX, minY, minZ, densityCache, materialCache).density - SampleFieldCached(x, y, z - eps, minX, minY, minZ, densityCache, materialCache).density;
		return new Vector3(x2, dy, dz).Normalized();
	}

	public static void DualContour3DUpdateMesh_Partial(ref float[] densityCache, ref byte[] materialCache, int minX, int minY, int minZ, int maxX, int maxY, int maxZ, Vector3 offset, ref List<Vector3> vertArray, ref List<int> indices, ref List<byte> vertMaterials)
	{
		PartialScratch obj = _partialScratch ?? (_partialScratch = new PartialScratch());
		System.Collections.Generic.Dictionary<long, int> vertIndices = obj.VertIndices;
		List<Vector3> scratchVertices = obj.Vertices;
		List<int> scratchIndices = obj.Indices;
		List<byte> scratchMaterials = obj.Materials;
		vertIndices.Clear();
		scratchVertices.Clear();
		scratchIndices.Clear();
		scratchMaterials.Clear();
		Vector3[] changes = obj.Changes;
		Vector3[] normals = obj.Normals;
		float AtA00 = 0f;
		float AtA10 = 0f;
		float AtA20 = 0f;
		float AtA21 = 0f;
		float AtA22 = 0f;
		float AtA23 = 0f;
		float AtA24 = 0f;
		float AtA25 = 0f;
		float AtA26 = 0f;
		float Atb0 = 0f;
		float Atb1 = 0f;
		float Atb2 = 0f;
		for (int x = minX; x < maxX; x++)
		{
			for (int y = minY; y < maxY; y++)
			{
				for (int z = minZ; z < maxZ; z++)
				{
					float d000 = SampleFieldCached(x, y, z, minX, minY, minZ, densityCache, materialCache).density;
					float d100 = SampleFieldCached(x + 1, y, z, minX, minY, minZ, densityCache, materialCache).density;
					float d101 = SampleFieldCached(x, y + 1, z, minX, minY, minZ, densityCache, materialCache).density;
					float d110 = SampleFieldCached(x + 1, y + 1, z, minX, minY, minZ, densityCache, materialCache).density;
					float d111 = SampleFieldCached(x, y, z + 1, minX, minY, minZ, densityCache, materialCache).density;
					float d112 = SampleFieldCached(x + 1, y, z + 1, minX, minY, minZ, densityCache, materialCache).density;
					float d113 = SampleFieldCached(x, y + 1, z + 1, minX, minY, minZ, densityCache, materialCache).density;
					float d114 = SampleFieldCached(x + 1, y + 1, z + 1, minX, minY, minZ, densityCache, materialCache).density;
					int changeCount = 0;
					if (d000 > 0f != d111 > 0f)
					{
						changes[changeCount++] = new Vector3(x, y, (float)z + d000 / (d000 - d111));
					}
					if (d100 > 0f != d112 > 0f)
					{
						changes[changeCount++] = new Vector3(x + 1, y, (float)z + d100 / (d100 - d112));
					}
					if (d101 > 0f != d113 > 0f)
					{
						changes[changeCount++] = new Vector3(x, y + 1, (float)z + d101 / (d101 - d113));
					}
					if (d110 > 0f != d114 > 0f)
					{
						changes[changeCount++] = new Vector3(x + 1, y + 1, (float)z + d110 / (d110 - d114));
					}
					if (d000 > 0f != d101 > 0f)
					{
						changes[changeCount++] = new Vector3(x, (float)y + d000 / (d000 - d101), z);
					}
					if (d100 > 0f != d110 > 0f)
					{
						changes[changeCount++] = new Vector3(x + 1, (float)y + d100 / (d100 - d110), z);
					}
					if (d111 > 0f != d113 > 0f)
					{
						changes[changeCount++] = new Vector3(x, (float)y + d111 / (d111 - d113), z + 1);
					}
					if (d112 > 0f != d114 > 0f)
					{
						changes[changeCount++] = new Vector3(x + 1, (float)y + d112 / (d112 - d114), z + 1);
					}
					if (d000 > 0f != d100 > 0f)
					{
						changes[changeCount++] = new Vector3((float)x + d000 / (d000 - d100), y, z);
					}
					if (d101 > 0f != d110 > 0f)
					{
						changes[changeCount++] = new Vector3((float)x + d101 / (d101 - d110), y + 1, z);
					}
					if (d111 > 0f != d112 > 0f)
					{
						changes[changeCount++] = new Vector3((float)x + d111 / (d111 - d112), y, z + 1);
					}
					if (d113 > 0f != d114 > 0f)
					{
						changes[changeCount++] = new Vector3((float)x + d113 / (d113 - d114), y + 1, z + 1);
					}
					if (changeCount > 1)
					{
						for (int i = 0; i < changeCount; i++)
						{
							normals[i] = SampleNormalCached(changes[i].X, changes[i].Y, changes[i].Z, minX, minY, minZ, densityCache, materialCache);
						}
						AtA00 = 0f;
						AtA10 = 0f;
						AtA20 = 0f;
						AtA21 = 0f;
						AtA22 = 0f;
						AtA23 = 0f;
						AtA24 = 0f;
						AtA25 = 0f;
						AtA26 = 0f;
						Atb0 = 0f;
						Atb1 = 0f;
						Atb2 = 0f;
						for (int j = 0; j < changeCount; j++)
						{
							Vector3 nr = normals[j];
							Vector3 p = changes[j];
							float bi = p.X * nr.X + p.Y * nr.Y + p.Z * nr.Z;
							Atb0 += nr.X * bi;
							Atb1 += nr.Y * bi;
							Atb2 += nr.Z * bi;
							AtA00 += nr.X * nr.X;
							AtA21 += nr.X * nr.Y;
							AtA24 += nr.X * nr.Z;
							AtA22 += nr.Y * nr.Y;
							AtA25 += nr.Y * nr.Z;
							AtA26 += nr.Z * nr.Z;
						}
						AtA10 = AtA21;
						AtA20 = AtA24;
						AtA23 = AtA25;
						Vector3 vert = Solve3x3(AtA00, AtA21, AtA24, AtA10, AtA22, AtA25, AtA20, AtA23, AtA26, Atb0, Atb1, Atb2, x, y, z, changes, normals, changeCount);
						long key = PackKey(x, y, z);
						scratchVertices.Add(vert + offset);
						vertIndices[key] = scratchVertices.Count - 1;
						scratchMaterials.Add(SampleFieldCached(x, y, z, minX, minY, minZ, densityCache, materialCache).materialId);
					}
				}
			}
		}
		for (int k = minX; k < maxX; k++)
		{
			for (int l = minY; l < maxY; l++)
			{
				for (int m = minZ; m < maxZ; m++)
				{
					long k2 = PackKey(k - 1, l - 1, m);
					long k3 = PackKey(k, l - 1, m);
					long k4 = PackKey(k, l, m);
					long k5 = PackKey(k - 1, l, m);
					if (vertIndices.ContainsKey(k2))
					{
						bool num = SampleFieldCached(k, l, m, minX, minY, minZ, densityCache, materialCache).density > 0f;
						bool solid2 = SampleFieldCached(k, l, m + 1, minX, minY, minZ, densityCache, materialCache).density > 0f;
						if (num != solid2)
						{
							AddQuad(scratchIndices, vertIndices[k2], vertIndices[k3], vertIndices[k4], vertIndices[k5], solid2, k, l, m);
						}
					}
					k2 = PackKey(k - 1, l, m - 1);
					k3 = PackKey(k, l, m - 1);
					k4 = PackKey(k, l, m);
					k5 = PackKey(k - 1, l, m);
					if (vertIndices.ContainsKey(k2))
					{
						bool solid3 = SampleFieldCached(k, l, m, minX, minY, minZ, densityCache, materialCache).density > 0f;
						bool solid4 = SampleFieldCached(k, l + 1, m, minX, minY, minZ, densityCache, materialCache).density > 0f;
						if (solid3 != solid4)
						{
							AddQuad(scratchIndices, vertIndices[k2], vertIndices[k3], vertIndices[k4], vertIndices[k5], solid3, k, l, m);
						}
					}
					k2 = PackKey(k, l - 1, m - 1);
					k3 = PackKey(k, l, m - 1);
					k4 = PackKey(k, l, m);
					k5 = PackKey(k, l - 1, m);
					if (vertIndices.ContainsKey(k2))
					{
						bool num2 = SampleFieldCached(k, l, m, minX, minY, minZ, densityCache, materialCache).density > 0f;
						bool solid5 = SampleFieldCached(k + 1, l, m, minX, minY, minZ, densityCache, materialCache).density > 0f;
						if (num2 != solid5)
						{
							AddQuad(scratchIndices, vertIndices[k2], vertIndices[k3], vertIndices[k4], vertIndices[k5], solid5, k, l, m);
						}
					}
				}
			}
		}
		CopyExact(scratchVertices, vertArray);
		CopyExact(scratchIndices, indices);
		CopyExact(scratchMaterials, vertMaterials);
	}

	private static void CopyExact<T>(List<T> source, List<T> target)
	{
		target.Clear();
		target.EnsureCapacity(source.Count);
		target.AddRange(source);
	}

	public static void DualContour3DUpdateMesh_Finish(List<Vector3> vertArray, List<int> indices, List<byte> vertMaterials, Action<Mesh, ConcavePolygonShape3D> onFinished)
	{
		int triCount = indices.Count / 3;
		BudgetWorker.Instance.EnqueueInThread(delegate
		{
			long start = ProcgenProfiler.Begin();
			int num = triCount * 3;
			MeshBuffers meshBuffers = _meshBuffers ?? (_meshBuffers = new MeshBuffers());
			meshBuffers.Ensure(num);
			Vector3[] vertices = meshBuffers.Vertices;
			Vector3[] array = meshBuffers.Normals;
			Color[] colors = meshBuffers.Colors;
			float[] custom = meshBuffers.Custom0;
			float[] custom2 = meshBuffers.Custom1;
			for (int i = 0; i < triCount; i++)
			{
				int index = indices[i * 3];
				int index2 = indices[i * 3 + 1];
				int index3 = indices[i * 3 + 2];
				Vector3 vector = vertArray[index];
				Vector3 vector2 = vertArray[index2];
				Vector3 vector3 = vertArray[index3];
				Vector3 vector4 = (vector2 - vector).Cross(vector3 - vector).Normalized() * -2f;
				int num2 = i * 3;
				vertices[num2] = vector;
				vertices[num2 + 1] = vector2;
				vertices[num2 + 2] = vector3;
				array[num2] = vector4;
				array[num2 + 1] = vector4;
				array[num2 + 2] = vector4;
				(Color, Color, Color) tuple = ColorFromMaterialId(vertMaterials[index], vertMaterials[index2], vertMaterials[index3]);
				colors[num2] = tuple.Item1;
				colors[num2 + 1] = tuple.Item2;
				colors[num2 + 2] = tuple.Item3;
				int num3 = num2 * 4;
				custom[num3] = 1f;
				custom[num3 + 1] = 0f;
				custom[num3 + 2] = 0f;
				custom[num3 + 3] = 1f;
				custom[num3 + 4] = 0f;
				custom[num3 + 5] = 1f;
				custom[num3 + 6] = 0f;
				custom[num3 + 7] = 1f;
				custom[num3 + 8] = 0f;
				custom[num3 + 9] = 0f;
				custom[num3 + 10] = 1f;
				custom[num3 + 11] = 1f;
				custom2[num3] = (float)(int)vertMaterials[index] / 255f;
				custom2[num3 + 1] = 0f;
				custom2[num3 + 2] = 0f;
				custom2[num3 + 3] = 0f;
				custom2[num3 + 4] = 0f;
				custom2[num3 + 5] = (float)(int)vertMaterials[index2] / 255f;
				custom2[num3 + 6] = 0f;
				custom2[num3 + 7] = 0f;
				custom2[num3 + 8] = 0f;
				custom2[num3 + 9] = 0f;
				custom2[num3 + 10] = (float)(int)vertMaterials[index3] / 255f;
				custom2[num3 + 11] = 0f;
			}
			Span<Vector3> span = new Span<Vector3>(vertices, 0, num);
			SurfaceTool surfaceTool = (UseSurfaceTool ? CreateSurfaceTool(meshBuffers, num) : null);
			Godot.Collections.Array arrays = (UseSurfaceTool ? null : CreateSurfaceArrays(meshBuffers, num));
			ConcavePolygonShape3D shape = new ConcavePolygonShape3D();
			shape.Set(ConcavePolygonShape3D.PropertyName.Data, Variant.CreateFrom(span));
			ProcgenProfiler.End(ProcgenProfiler.Stage.MeshBuild, start);
			BudgetWorker.Instance.Enqueue(delegate
			{
				long start2 = ProcgenProfiler.Begin();
				Mesh arg;
				if (surfaceTool != null)
				{
					arg = surfaceTool.Commit(null, 0uL);
				}
				else
				{
					ArrayMesh arrayMesh = new ArrayMesh();
					if (arrays != null && arrays.Count > 0)
					{
						arrayMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays, null, null, (Mesh.ArrayFormat)516096L);
					}
					arg = arrayMesh;
				}
				ProcgenProfiler.End(ProcgenProfiler.Stage.MeshUpload, start2);
				onFinished(arg, shape);
			}, isHighPrio: true);
		});
	}

	private static Godot.Collections.Array CreateSurfaceArrays(MeshBuffers buffers, int count)
	{
		if (count == 0)
		{
			return null;
		}
		Godot.Collections.Array array = new Godot.Collections.Array();
		array.Resize(13);
		array[0] = Variant.CreateFrom(new Span<Vector3>(buffers.Vertices, 0, count));
		array[1] = Variant.CreateFrom(new Span<Vector3>(buffers.Normals, 0, count));
		array[3] = Variant.CreateFrom(new Span<Color>(buffers.Colors, 0, count));
		array[6] = Variant.CreateFrom(new Span<float>(buffers.Custom0, 0, count * 4));
		array[7] = Variant.CreateFrom(new Span<float>(buffers.Custom1, 0, count * 4));
		array[12] = Variant.CreateFrom(new Span<int>(buffers.Indices, 0, count));
		return array;
	}

	private static SurfaceTool CreateSurfaceTool(MeshBuffers buffers, int count)
	{
		SurfaceTool st = new SurfaceTool();
		st.Begin(Mesh.PrimitiveType.Triangles);
		st.SetCustomFormat(0, SurfaceTool.CustomFormat.RgbaFloat);
		st.SetCustomFormat(1, SurfaceTool.CustomFormat.RgbaFloat);
		for (int i = 0; i < count; i++)
		{
			st.AddIndex(i);
		}
		for (int j = 0; j < count; j++)
		{
			int c = j * 4;
			st.SetNormal(buffers.Normals[j]);
			st.SetColor(buffers.Colors[j]);
			st.SetCustom(0, new Color(buffers.Custom0[c], buffers.Custom0[c + 1], buffers.Custom0[c + 2], buffers.Custom0[c + 3]));
			st.SetCustom(1, new Color(buffers.Custom1[c], buffers.Custom1[c + 1], buffers.Custom1[c + 2], buffers.Custom1[c + 3]));
			st.AddVertex(buffers.Vertices[j]);
		}
		return st;
	}

	private static void AddColorFromMaterialId(Color[] colors, int index, byte materialId, int channel)
	{
		Vector4 color = ColorFromMaterialId(materialId, channel);
		colors[index] = new Color(color.X, color.Y, color.Z, color.W);
	}

	public static ushort FloatToHalf(float f)
	{
		int num = BitConverter.SingleToInt32Bits(f);
		uint sign = (uint)((num >>> 16) & 0x8000);
		uint exponent = (uint)((num >>> 23) & 0xFF);
		uint mantissa = (uint)(num & 0x7FFFFF);
		switch (exponent)
		{
		case 255u:
			if (mantissa != 0)
			{
				return (ushort)(sign | 0x7FFF);
			}
			return (ushort)(sign | 0x7C00);
		case 0u:
			return (ushort)sign;
		default:
		{
			int newExp = (int)(exponent - 127 + 15);
			if (newExp >= 31)
			{
				return (ushort)(sign | 0x7C00);
			}
			if (newExp <= 0)
			{
				if (newExp < -10)
				{
					return (ushort)sign;
				}
				mantissa |= 0x800000;
				int shift = 14 - newExp;
				return (ushort)(sign | (mantissa >> shift));
			}
			return (ushort)(sign | (uint)(newExp << 10) | (mantissa >> 13));
		}
		}
	}

	public static Vector4 ColorFromMaterialId(byte materialId, int channel)
	{
		if (channel == 1)
		{
			switch (materialId)
			{
			case 0:
				return new Vector4(1f, 0f, 0f, 0f);
			case 1:
				return new Vector4(0f, 1f, 0f, 0f);
			case 2:
				return new Vector4(0f, 0f, 1f, 0f);
			case 3:
				return new Vector4(0f, 0f, 0f, 1f);
			}
		}
		if (channel == 2)
		{
			switch (materialId)
			{
			case 4:
				return new Vector4(1f, 0f, 0f, 0f);
			case 5:
				return new Vector4(0f, 1f, 0f, 0f);
			case 6:
				return new Vector4(0f, 0f, 1f, 0f);
			case 7:
				return new Vector4(0f, 0f, 0f, 1f);
			}
		}
		if (channel == 3)
		{
			switch (materialId)
			{
			case 8:
				return new Vector4(1f, 0f, 0f, 0f);
			case 9:
				return new Vector4(0f, 1f, 0f, 0f);
			case 10:
				return new Vector4(0f, 0f, 1f, 0f);
			case 11:
				return new Vector4(0f, 0f, 0f, 1f);
			}
		}
		return new Vector4(0f, 0f, 0f, 0f);
	}

	public static (Color, Color, Color) ColorFromMaterialId(byte materialId1, byte materialId2, byte materialId3)
	{
		return (Colors.White, Colors.White, Colors.White);
	}

	private static void AddQuad(List<int> indices, int v0, int v1, int v2, int v3, bool swap, int x, int y, int z)
	{
		_ = indices.Count;
		if (swap)
		{
			indices.Add(v0);
			indices.Add(v3);
			indices.Add(v2);
			indices.Add(v2);
			indices.Add(v1);
			indices.Add(v0);
		}
		else
		{
			indices.Add(v0);
			indices.Add(v1);
			indices.Add(v2);
			indices.Add(v2);
			indices.Add(v3);
			indices.Add(v0);
		}
	}

	public static Vector3? DualContour3DFindBestVertex(Func<float, float, float, VoxelData> f, Func<float, float, float, Vector3> fNormal, int x, int y, int z)
	{
		float[,,] v = new float[2, 2, 2];
		for (int dx = 0; dx <= 1; dx++)
		{
			for (int dy = 0; dy <= 1; dy++)
			{
				for (int dz = 0; dz <= 1; dz++)
				{
					v[dx, dy, dz] = f(x + dx, y + dy, z + dz).density;
				}
			}
		}
		int changeCount = 0;
		for (int i = 0; i <= 1; i++)
		{
			for (int j = 0; j <= 1; j++)
			{
				if (v[i, j, 0] > 0f != v[i, j, 1] > 0f)
				{
					changes[changeCount++] = new Vector3(x + i, y + j, (float)z + Adapt(v[i, j, 0], v[i, j, 1]));
				}
			}
		}
		for (int k = 0; k <= 1; k++)
		{
			for (int l = 0; l <= 1; l++)
			{
				if (v[k, 0, l] > 0f != v[k, 1, l] > 0f)
				{
					changes[changeCount++] = new Vector3(x + k, (float)y + Adapt(v[k, 0, l], v[k, 1, l]), z + l);
				}
			}
		}
		for (int m = 0; m <= 1; m++)
		{
			for (int n = 0; n <= 1; n++)
			{
				if (v[0, m, n] > 0f != v[1, m, n] > 0f)
				{
					changes[changeCount++] = new Vector3((float)x + Adapt(v[0, m, n], v[1, m, n]), y + m, z + n);
				}
			}
		}
		if (changeCount <= 1)
		{
			return null;
		}
		for (int num = 0; num < changeCount; num++)
		{
			normals[num] = fNormal(changes[num].X, changes[num].Y, changes[num].Z).Normalized();
		}
		return DualContouringQEF.SolveQEF3D(x, y, z, changes, normals, changeCount);
	}

	private static float Adapt(float v0, float v1)
	{
		return v0 / (v0 - v1);
	}
}
