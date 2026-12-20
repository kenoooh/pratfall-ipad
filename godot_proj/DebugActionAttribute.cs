using System;

[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public class DebugActionAttribute(string category = null) : Attribute
{
	public string Category { get; set; } = category;
}
