using System;

[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public class DebugConsoleCommandAttribute(string name = null, string description = null) : Attribute
{
	public string Name { get; } = name;

	public string Description { get; } = description;
}
