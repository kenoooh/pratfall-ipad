using System;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public sealed class BruteNativeTypeAttribute : Attribute
{
	public string Name;

	public string Header;

	public BruteNativeTypeAttribute(string name)
	{
		Name = name;
	}
}
