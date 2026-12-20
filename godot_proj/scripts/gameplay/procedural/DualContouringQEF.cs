using Godot;

public static class DualContouringQEF
{
	private static bool SolveLinear3x3(float[,] m, float[] b, out Vector3 xOut)
	{
		float[,] a = new float[3, 4];
		for (int i = 0; i < 3; i++)
		{
			a[i, 0] = m[i, 0];
			a[i, 1] = m[i, 1];
			a[i, 2] = m[i, 2];
			a[i, 3] = b[i];
		}
		for (int col = 0; col < 3; col++)
		{
			int pivot = col;
			float maxAbs = Mathf.Abs(a[col, col]);
			for (int r = col + 1; r < 3; r++)
			{
				float val = Mathf.Abs(a[r, col]);
				if (val > maxAbs)
				{
					maxAbs = val;
					pivot = r;
				}
			}
			if (maxAbs < 1E-06f)
			{
				xOut = Vector3.Zero;
				return false;
			}
			if (pivot != col)
			{
				for (int c = col; c < 4; c++)
				{
					float tmp = a[col, c];
					a[col, c] = a[pivot, c];
					a[pivot, c] = tmp;
				}
			}
			float pivVal = a[col, col];
			for (int j = col; j < 4; j++)
			{
				a[col, j] /= pivVal;
			}
			for (int k = col + 1; k < 3; k++)
			{
				float factor = a[k, col];
				if (!(Mathf.Abs(factor) < 1E-09f))
				{
					for (int l = col; l < 4; l++)
					{
						a[k, l] -= factor * a[col, l];
					}
				}
			}
		}
		float[] x = new float[3];
		for (int r2 = 2; r2 >= 0; r2--)
		{
			float s = a[r2, 3];
			for (int n = r2 + 1; n < 3; n++)
			{
				s -= a[r2, n] * x[n];
			}
			x[r2] = s / a[r2, r2];
		}
		xOut = new Vector3(x[0], x[1], x[2]);
		return true;
	}

	public static Vector3 SolveQEF3D(float x, float y, float z, Vector3[] positions, Vector3[] normals, int changeCount)
	{
		if (changeCount == 0)
		{
			return new Vector3(x + 0.5f, y + 0.5f, z + 0.5f);
		}
		float[,] AtA = new float[3, 3];
		float[] Atb = new float[3];
		for (int i = 0; i < changeCount; i++)
		{
			Vector3 nr = normals[i];
			Vector3 p = positions[i];
			float[] ai = new float[3] { nr.X, nr.Y, nr.Z };
			float bi = p.Dot(nr);
			for (int r = 0; r < 3; r++)
			{
				Atb[r] += ai[r] * bi;
				for (int c = 0; c < 3; c++)
				{
					AtA[r, c] += ai[r] * ai[c];
				}
			}
		}
		if (SolveLinear3x3(AtA, Atb, out var v))
		{
			v.X = Mathf.Clamp(v.X, x, x + 1f);
			v.Y = Mathf.Clamp(v.Y, y, y + 1f);
			v.Z = Mathf.Clamp(v.Z, z, z + 1f);
			return v;
		}
		Vector3 centroid = Vector3.Zero;
		float totalW = 0f;
		for (int j = 0; j < changeCount; j++)
		{
			float w = Mathf.Max(0.001f, normals[j].Length());
			centroid += positions[j] * w;
			totalW += w;
		}
		centroid /= totalW;
		centroid.X = Mathf.Clamp(centroid.X, x, x + 1f);
		centroid.Y = Mathf.Clamp(centroid.Y, y, y + 1f);
		centroid.Z = Mathf.Clamp(centroid.Z, z, z + 1f);
		return centroid;
	}
}
