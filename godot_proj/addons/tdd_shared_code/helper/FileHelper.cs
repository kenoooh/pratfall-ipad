#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Diagnostics;
using System.IO;
using Godot;

public static class FileHelper
{
	private static readonly string[] Suffixes = new string[5] { "B", "KB", "MB", "GB", "TB" };

	public static bool OpenDirectoryInFileExplorer(string path)
	{
		if (!Game.Platform.IsSupportingDirectFileAccess() || Game.Platform.IsHandheld() || OS.GetName() != "Windows")
		{
			return false;
		}
		try
		{
			if (path.IsNotNullOrEmpty() && Directory.Exists(path))
			{
				Process.Start("explorer.exe", path);
			}
			return true;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return false;
		}
	}

	public static void DeleteDirectoryRecursive(string path)
	{
		using DirAccess dir = DirAccess.Open(path);
		if (dir == null)
		{
			return;
		}
		dir.ListDirBegin();
		string entry = dir.GetNext();
		while (entry != string.Empty)
		{
			if (entry != "." && entry != "..")
			{
				string fullPath = path + "/" + entry;
				if (dir.CurrentIsDir())
				{
					DeleteDirectoryRecursive(fullPath);
				}
				else
				{
					DirAccess.RemoveAbsolute(fullPath);
				}
			}
			entry = dir.GetNext();
		}
		dir.ListDirEnd();
		DirAccess.RemoveAbsolute(path);
	}

	public static long GetGodotFolderSize(string path)
	{
		DirAccess dir = DirAccess.Open(path);
		if (dir == null)
		{
			return 0L;
		}
		long size = 0L;
		dir.ListDirBegin();
		string fileName = dir.GetNext();
		while (fileName != string.Empty)
		{
			if (fileName == "." || fileName == "..")
			{
				fileName = dir.GetNext();
				continue;
			}
			string fullPath = path + "/" + fileName;
			if (dir.CurrentIsDir())
			{
				size += GetGodotFolderSize(fullPath);
			}
			else
			{
				Godot.FileAccess file = Godot.FileAccess.Open(fullPath, Godot.FileAccess.ModeFlags.Read);
				if (file != null)
				{
					size += (long)file.GetLength();
					file.Close();
				}
			}
			fileName = dir.GetNext();
		}
		dir.ListDirEnd();
		return size;
	}

	public static string GetGodotFolderSizeFormatted(string path)
	{
		return FormatBytes(GetGodotFolderSize(path));
	}

	public static long GetGlobalFolderSize(string path)
	{
		long size = 0L;
		foreach (string file in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
		{
			size += new FileInfo(file).Length;
		}
		return size;
	}

	public static string GetGlobalFolderSizeFormatted(string path)
	{
		return FormatBytes(GetGlobalFolderSize(path));
	}

	public static string FormatBytes(long bytes)
	{
		int index = 0;
		double value = bytes;
		while (value >= 1024.0 && index < Suffixes.Length - 1)
		{
			value /= 1024.0;
			index++;
		}
		if (index == 0)
		{
			return $"{bytes} {Suffixes[index]}";
		}
		return $"{value:F2} {Suffixes[index]}";
	}
}
