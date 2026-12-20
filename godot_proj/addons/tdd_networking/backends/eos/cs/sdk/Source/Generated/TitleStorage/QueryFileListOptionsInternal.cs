using System;

namespace Epic.OnlineServices.TitleStorage;

internal struct QueryFileListOptionsInternal : ISettable<QueryFileListOptions>, IDisposable
{
	private int m_ApiVersion;

	private nint m_LocalUserId;

	private nint m_ListOfTags;

	private uint m_ListOfTagsCount;

	public void Set(ref QueryFileListOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId, ref m_LocalUserId);
		Helper.Set(other.ListOfTags, ref m_ListOfTags, out m_ListOfTagsCount, true);
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_LocalUserId);
		Helper.Dispose(ref m_ListOfTags);
	}
}
