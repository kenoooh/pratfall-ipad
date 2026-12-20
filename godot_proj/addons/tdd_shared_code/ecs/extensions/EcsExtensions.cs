using System.Runtime.CompilerServices;
using Godot;

public static class EcsExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsEntityValid(this IEntity entity)
	{
		return GodotObject.IsInstanceValid((GodotObject)entity);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsComponentValid(this IComponent component)
	{
		return GodotObject.IsInstanceValid((GodotObject)component);
	}
}
