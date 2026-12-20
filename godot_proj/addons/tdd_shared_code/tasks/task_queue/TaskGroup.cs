using System;
using System.Collections.Generic;

public class TaskGroup : IPooledObject
{
	public bool IsParallel { get; set; }

	public List<Func<double, bool>> Tasks { get; } = new List<Func<double, bool>>();

	public bool IsInPool { get; set; }

	public void OnReturn()
	{
		IsParallel = false;
		Tasks.Clear();
	}
}
