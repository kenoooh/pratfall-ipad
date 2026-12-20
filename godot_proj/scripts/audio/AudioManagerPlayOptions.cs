using System;
using Godot;

public struct AudioManagerPlayOptions : IEquatable<AudioManagerPlayOptions>
{
	public float UnitSize = 1f;

	public float Volume = 1f;

	public StringName BusName = Constants.BusNameGame;

	public float MaxDB = 3f;

	public float Pitch = 1f;

	public float PanningStrength = 1f;

	public bool Is1D = false;

	public AudioManagerPlayOptions()
	{
	}

	public bool Equals(AudioManagerPlayOptions other)
	{
		if (UnitSize.Equals(other.UnitSize) && Volume.Equals(other.Volume) && BusName.Equals(other.BusName) && MaxDB.Equals(other.MaxDB) && Pitch.Equals(other.Pitch) && PanningStrength.Equals(other.PanningStrength))
		{
			return Is1D.Equals(other.Is1D);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is AudioManagerPlayOptions other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(UnitSize, Volume, BusName, MaxDB, Pitch, PanningStrength, Is1D);
	}
}
