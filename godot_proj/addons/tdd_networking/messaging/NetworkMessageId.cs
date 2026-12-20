public enum NetworkMessageId : byte
{
	Invalid = 0,
	HandshakeRequest = 1,
	HandshakeResponse = 2,
	Ping = 3,
	MemberJoined = 4,
	KickMember = 5,
	ChangeAuthority = 6,
	ChangeAuthorityResponse = 7,
	RequestFullFrame = 20,
	FullFrame = 21,
	FullFrameCompressed = 22,
	ReliableFrame = 23,
	ReliableFrameCompressed = 24,
	UnreliableFrame = 25,
	UnreliableFrameCompressed = 26,
	VoiceData = 40
}
