namespace Epic.OnlineServices.Lobby;

internal struct AttributeInternal : IGettable<Attribute>
{
	private int m_ApiVersion;

	private nint m_Data;

	private LobbyAttributeVisibility m_Visibility;

	public void Get(out Attribute other)
	{
		other = default(Attribute);
		Helper.Get<AttributeDataInternal, AttributeData>(m_Data, out AttributeData? DataPublic);
		other.Data = DataPublic;
		other.Visibility = m_Visibility;
	}
}
