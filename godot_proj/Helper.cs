using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;

public static class Helper
{
	private static readonly HashSet<string> ImperialLocales = new HashSet<string> { "en_US", "en_LR", "en_MM" };

	private static readonly HashSet<string> ImperialRegions = new HashSet<string> { "US", "LR", "MM" };

	public static StringName GetSavegameName()
	{
		int instanceId = -1;
		if (instanceId <= 0)
		{
			return new StringName("savegame");
		}
		return new StringName("savegame_" + instanceId);
	}

	public static T GetChildOfType<T>(Node node, Func<T, bool> predicate = null) where T : Node
	{
		int childCount = node.GetChildCount();
		for (int i = 0; i < childCount; i++)
		{
			if (node.GetChild(i) is T typedChild && (predicate == null || predicate(typedChild)))
			{
				return typedChild;
			}
		}
		return null;
	}

	public static T GetChildOfTypeRecursive<T>(Node node, Func<T, bool> predicate = null) where T : Node
	{
		foreach (Node child in node.GetChildren())
		{
			if (child is T typedChild && (predicate == null || predicate(typedChild)))
			{
				return typedChild;
			}
			T result = GetChildOfTypeRecursive(child, predicate);
			if (result != null)
			{
				return result;
			}
		}
		return null;
	}

	public static void IterateChildrenRecursively<T>(Node node, Func<Node, bool> enter, Action<T> onChild) where T : Node
	{
		List<Node> children = node.RentChildBuffer();
		try
		{
			for (int i = 0; i < children.Count; i++)
			{
				Node child = children[i];
				if (child is T typedChild)
				{
					onChild(typedChild);
				}
				if (enter(child))
				{
					IterateChildrenRecursively(child, enter, onChild);
				}
			}
		}
		finally
		{
			GodotExtensions.ReturnChildBuffer(children);
		}
	}

	public static T GetParentOfType<T>(Node node) where T : Node
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node current = node.GetParent();
		while (current.IsValid())
		{
			if (current is T result)
			{
				return result;
			}
			current = current.GetParent();
		}
		return null;
	}

	public static IEntity GetEntityInParent(Node node)
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node current = node.GetParent();
		while (current.IsValid())
		{
			if (current is IEntity result)
			{
				return result;
			}
			current = current.GetParent();
		}
		return null;
	}

	public static void IterateParentsRecursively<T>(Node node, Func<Node, bool> enter, Action<T> onParent) where T : Node
	{
		Node parent = node.GetParent();
		if (parent != null)
		{
			if (parent is T typedParent)
			{
				onParent(typedParent);
			}
			if (enter(parent))
			{
				IterateParentsRecursively(parent, enter, onParent);
			}
		}
	}

	public static NetworkComponent FindNetworkComponentUp(Node node)
	{
		Node currentParent = node.GetParent();
		while (currentParent.IsValid())
		{
			NetworkComponent networkObject = GetChildOfType<NetworkComponent>(currentParent);
			if (networkObject.IsValid())
			{
				return networkObject;
			}
			currentParent = currentParent.GetParent();
		}
		return null;
	}

	public static bool IsParentOf(Node node, Node parent)
	{
		if (!node.IsValid())
		{
			return false;
		}
		Node current = node;
		while (current.IsValid())
		{
			if (current == parent)
			{
				return true;
			}
			current = current.GetParent();
		}
		return false;
	}

	public static string SnakeToTitle(string snakeCase)
	{
		if (string.IsNullOrEmpty(snakeCase))
		{
			return snakeCase;
		}
		string[] parts = snakeCase.Split('_');
		for (int i = 0; i < parts.Length; i++)
		{
			string part = parts[i];
			if (part.Length != 0)
			{
				parts[i] = char.ToUpperInvariant(part[0]) + part.Substring(1).ToLowerInvariant();
			}
		}
		return string.Join(" ", parts);
	}

	public static bool IsMetricLocale(string lang = null)
	{
		return !ImperialLocales.Contains(string.IsNullOrEmpty(lang) ? OS.GetLocale() : lang);
	}

	public static bool IsMetricRegion()
	{
		string region = Game.Platform?.GetCurrentRegionISOCode();
		if (!string.IsNullOrEmpty(region))
		{
			return !ImperialRegions.Contains(region);
		}
		return IsMetricLocale();
	}

	public static int ConvertMetersToUserUnits(float meters)
	{
		int rounded = 0;
		if (SettingsManager.Current.General.UseMetricUnits)
		{
			return (int)meters;
		}
		return ConvertMetersToFeet(meters);
	}

	public static int ConvertMetersToFeet(float meters)
	{
		int feet = (int)(meters * 3.281f);
		if (feet < 0)
		{
			feet = 0;
		}
		return feet;
	}

	public static int GetCalendarWeekAndYear()
	{
		return GetCalendarWeekAndYear(DateTime.UtcNow);
	}

	public static int GetCalendarWeekAndYear(DateTime date)
	{
		int weekOfYear = ISOWeek.GetWeekOfYear(date);
		int year = ISOWeek.GetYear(date);
		return weekOfYear * 10000 + year;
	}

	public static int GetSecondsUntilNextWeek()
	{
		DateTime now = DateTime.UtcNow;
		int daysUntilNextMonday = (int)(1 - now.DayOfWeek + 7) % 7;
		if (daysUntilNextMonday == 0)
		{
			daysUntilNextMonday = 7;
		}
		return (int)(now.Date.AddDays(daysUntilNextMonday) - now).TotalSeconds;
	}
}
