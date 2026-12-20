using System;

namespace Epic.OnlineServices.Ecom;

internal struct CheckoutOptionsInternal : ISettable<CheckoutOptions>, IDisposable
{
	private int m_ApiVersion;

	private nint m_LocalUserId;

	private nint m_OverrideCatalogNamespace;

	private uint m_EntryCount;

	private nint m_Entries;

	private CheckoutOrientation m_PreferredOrientation;

	public void Set(ref CheckoutOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set((Handle)other.LocalUserId, ref m_LocalUserId);
		Helper.Set(other.OverrideCatalogNamespace, ref m_OverrideCatalogNamespace);
		Helper.Set<CheckoutEntry, CheckoutEntryInternal>(other.Entries, ref m_Entries, out m_EntryCount, false);
		m_PreferredOrientation = other.PreferredOrientation;
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_LocalUserId);
		Helper.Dispose(ref m_OverrideCatalogNamespace);
		Helper.Dispose(ref m_Entries);
	}
}
