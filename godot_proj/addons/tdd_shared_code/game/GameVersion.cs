using System;
using Godot;

public class GameVersion
{
	private string _cachedVersion;

	private string _cachedEngineVersion;

	private uint _cachedShortVersionNumber;

	private uint _cachedVersionNumber;

	public uint Major { get; } = 1u;

	public uint Minor { get; } = 4u;

	public uint Patch { get; }

	public string BuildNumber { get; } = "R6363";

	public string BuildDate { get; } = "2026-12-03 11:01:02";

	public string BuildCommit { get; } = "a85c89a99";

	public string GetVersionNumberWithoutLetters()
	{
		return $"{Major}.{Minor}.{Patch}.{BuildNumber.Substring(1)}";
	}

	public string GetVersion()
	{
		if (string.IsNullOrEmpty(_cachedVersion))
		{
			_cachedVersion = $"{Major}.{Minor}.{Patch}.{BuildNumber} ({BuildCommit})";
		}
		return _cachedVersion;
	}

	public uint GetShortVersionNumber()
	{
		if (_cachedShortVersionNumber == 0)
		{
			_cachedShortVersionNumber = Major * 1000 + Minor * 100 + Patch * 10;
		}
		return _cachedShortVersionNumber;
	}

	public uint GetVersionNumber()
	{
		if (_cachedVersionNumber == 0)
		{
			uint buildNumeric = 0u;
			if (!string.IsNullOrEmpty(BuildNumber) && BuildNumber.Length > 1)
			{
				uint.TryParse(BuildNumber.AsSpan(1), out buildNumeric);
			}
			_cachedVersionNumber = Major * 1000 + Minor * 100 + Patch * 10 + buildNumeric;
		}
		return _cachedVersionNumber;
	}

	public string GetEngineVersion()
	{
		if (_cachedEngineVersion == null)
		{
			_cachedEngineVersion = Engine.GetVersionInfo()["string"].AsString();
		}
		return _cachedEngineVersion;
	}
}
