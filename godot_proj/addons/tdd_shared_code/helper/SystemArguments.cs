using System;
using System.Collections.Generic;
using Godot;

public static class SystemArguments
{
	private static string[] _all;

	public static string[] All
	{
		get
		{
			if (_all != null)
			{
				return _all;
			}
			List<string> list = new List<string>();
			list.AddRange(System.Environment.GetCommandLineArgs());
			list.AddRange(OS.GetCmdlineArgs());
			list.AddRange(OS.GetCmdlineUserArgs());
			_all = list.ToArray();
			return _all;
		}
	}

	public static string GetArgFor(string argument, string defaultValue = null)
	{
		string[] args = All;
		string argumentValue = defaultValue;
		for (int i = 0; i < args.Length - 1; i++)
		{
			if (args[i] == argument)
			{
				argumentValue = args[i + 1];
			}
		}
		return argumentValue;
	}

	public static bool HasFlag(string flag)
	{
		return Array.IndexOf(All, flag) >= 0;
	}
}
