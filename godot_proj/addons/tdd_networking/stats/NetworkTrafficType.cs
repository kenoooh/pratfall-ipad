using System;

[Flags]
public enum NetworkTrafficType : byte
{
	Everything = 0,
	GameData = 1,
	VoiceData = 2
}
