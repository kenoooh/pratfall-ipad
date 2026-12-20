using System;

[Flags]
public enum NetworkVoiceMuteReason
{
	None = 0,
	PushToTalk = 1,
	User = 2,
	SystemBlockList = 4,
	LocalBlockList = 8,
	SystemChat = 0x10
}
