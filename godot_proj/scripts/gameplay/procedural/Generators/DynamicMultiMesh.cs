using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class DynamicMultiMesh : MultiMesh
{
	private List<int> _freeIndices = new List<int>();

	private Transform3D _offScreenTransform = new Transform3D(Basis.Identity, new Vector3(0f, 100000f, 0f));

	public int AddInstance(Transform3D transform)
	{
		int index = base.InstanceCount;
		if (_freeIndices.Count > 0)
		{
			index = _freeIndices[_freeIndices.Count - 1];
			_freeIndices.RemoveAt(_freeIndices.Count - 1);
		}
		else
		{
			base.InstanceCount++;
		}
		SetInstanceTransform(index, transform);
		ResetInstancePhysicsInterpolation(index);
		return index;
	}

	public void FreeInstance(int index)
	{
		if (!_freeIndices.Contains(index))
		{
			_freeIndices.Add(index);
			SetInstanceTransform(index, _offScreenTransform);
			ResetInstancePhysicsInterpolation(index);
		}
	}
}
