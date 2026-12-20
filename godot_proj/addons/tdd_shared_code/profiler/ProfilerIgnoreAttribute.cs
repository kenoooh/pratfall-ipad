using System;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method)]
public sealed class ProfilerIgnoreAttribute : Attribute
{
}
