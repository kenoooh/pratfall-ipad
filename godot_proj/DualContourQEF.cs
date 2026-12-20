using System.Collections.Generic;
using Godot;

public class DualContourQEF
{
	private readonly float[,] A;

	private readonly float[] b;

	private readonly float?[] fixedValues;

	public DualContourQEF(float[,] A, float[] b, float?[] fixedValues)
	{
		this.A = A;
		this.b = b;
		this.fixedValues = fixedValues;
	}

	public float Evaluate(Vector3 x)
	{
		float[] xv = new float[3] { x.X, x.Y, x.Z };
		float sum = 0f;
		for (int i = 0; i < A.GetLength(0); i++)
		{
			float dot = 0f;
			for (int j = 0; j < 3; j++)
			{
				dot += A[i, j] * xv[j];
			}
			sum += (dot - b[i]) * (dot - b[i]);
		}
		return Mathf.Sqrt(sum);
	}

	public (float, Vector3) Solve()
	{
		float[,] AtA = new float[3, 3];
		float[] Atb = new float[3];
		for (int i = 0; i < A.GetLength(0); i++)
		{
			for (int j = 0; j < 3; j++)
			{
				Atb[j] += A[i, j] * b[i];
				for (int k = 0; k < 3; k++)
				{
					AtA[j, k] += A[i, j] * A[i, k];
				}
			}
		}
		Vector3 result = Solve3x3(AtA, Atb);
		for (int l = 0; l < 3; l++)
		{
			if (fixedValues[l].HasValue)
			{
				if (l == 0)
				{
					result.X = fixedValues[l].Value;
				}
				if (l == 1)
				{
					result.Y = fixedValues[l].Value;
				}
				if (l == 2)
				{
					result.Z = fixedValues[l].Value;
				}
			}
		}
		return (Evaluate(result), result);
	}

	public DualContourQEF FixAxis(int axis, float value)
	{
		int rows = A.GetLength(0);
		int cols = 3;
		float[,] newA = new float[rows, cols - 1];
		float[] newB = new float[rows];
		for (int i = 0; i < rows; i++)
		{
			newB[i] = b[i] - A[i, axis] * value;
			int newCol = 0;
			for (int j = 0; j < cols; j++)
			{
				if (j != axis)
				{
					newA[i, newCol] = A[i, j];
					newCol++;
				}
			}
		}
		float?[] newFixed = new float?[3];
		fixedValues.CopyTo(newFixed, 0);
		newFixed[axis] = value;
		return new DualContourQEF(newA, newB, newFixed);
	}

	public static DualContourQEF Make3D(List<Vector3> positions, List<Vector3> normals)
	{
		int n = positions.Count;
		float[,] A = new float[n, 3];
		float[] b = new float[n];
		for (int i = 0; i < n; i++)
		{
			Vector3 nrm = normals[i];
			Vector3 pos = positions[i];
			A[i, 0] = nrm.X;
			A[i, 1] = nrm.Y;
			A[i, 2] = nrm.Z;
			b[i] = pos.Dot(nrm);
		}
		return new DualContourQEF(A, b, new float?[3]);
	}

	private static Vector3 Solve3x3(float[,] m, float[] b)
	{
		float det = m[0, 0] * (m[1, 1] * m[2, 2] - m[1, 2] * m[2, 1]) - m[0, 1] * (m[1, 0] * m[2, 2] - m[1, 2] * m[2, 0]) + m[0, 2] * (m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0]);
		if (Mathf.Abs(det) < 1E-06f)
		{
			return Vector3.Zero;
		}
		float num = b[0] * (m[1, 1] * m[2, 2] - m[1, 2] * m[2, 1]) - m[0, 1] * (b[1] * m[2, 2] - m[1, 2] * b[2]) + m[0, 2] * (b[1] * m[2, 1] - m[1, 1] * b[2]);
		float dy = m[0, 0] * (b[1] * m[2, 2] - m[1, 2] * b[2]) - b[0] * (m[1, 0] * m[2, 2] - m[1, 2] * m[2, 0]) + m[0, 2] * (m[1, 0] * b[2] - b[1] * m[2, 0]);
		return new Vector3(z: (m[0, 0] * (m[1, 1] * b[2] - b[1] * m[2, 1]) - m[0, 1] * (m[1, 0] * b[2] - b[1] * m[2, 0]) + b[0] * (m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0])) / det, x: num / det, y: dy / det);
	}
}
