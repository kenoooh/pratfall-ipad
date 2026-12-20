using System;

public sealed class BruteNativeCallAttribute : Attribute
{
	public string Function;

	public string Header;

	public string Library;

	public BruteNativeCallAttribute(string function)
	{
		Function = function;
	}
}
