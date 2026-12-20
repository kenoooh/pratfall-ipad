using System;

[AttributeUsage(AttributeTargets.Class)]
public sealed class BruteNativeModuleAttribute : Attribute
{
	public string Library;

	public string IncludeDir;

	public string LibDir;

	public string RuntimeDll;

	public string PrereqHeader;

	public string Ps5RuntimeModule;
}
