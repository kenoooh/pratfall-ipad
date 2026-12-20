namespace Epic.OnlineServices.Ecom;

internal struct KeyImageInfoInternal : IGettable<KeyImageInfo>
{
	private int m_ApiVersion;

	private nint m_Type;

	private nint m_Url;

	private uint m_Width;

	private uint m_Height;

	public void Get(out KeyImageInfo other)
	{
		other = default(KeyImageInfo);
		Helper.Get(m_Type, out Utf8String TypePublic);
		other.Type = TypePublic;
		Helper.Get(m_Url, out Utf8String UrlPublic);
		other.Url = UrlPublic;
		other.Width = m_Width;
		other.Height = m_Height;
	}
}
