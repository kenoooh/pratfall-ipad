using System;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class RequireComponentAttribute<T> : Attribute where T : IComponent
{
	public Type ComponentType => typeof(T);
}
