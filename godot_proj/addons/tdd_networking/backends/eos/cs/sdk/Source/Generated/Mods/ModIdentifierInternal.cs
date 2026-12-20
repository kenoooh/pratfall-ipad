using System;

namespace Epic.OnlineServices.Mods;

internal struct ModIdentifierInternal : IGettable<ModIdentifier>, ISettable<ModIdentifier>, IDisposable
{
	private int m_ApiVersion;

	private nint m_NamespaceId;

	private nint m_ItemId;

	private nint m_ArtifactId;

	private nint m_Title;

	private nint m_Version;

	public void Get(out ModIdentifier other)
	{
		other = default(ModIdentifier);
		Helper.Get(m_NamespaceId, out Utf8String NamespaceIdPublic);
		other.NamespaceId = NamespaceIdPublic;
		Helper.Get(m_ItemId, out Utf8String ItemIdPublic);
		other.ItemId = ItemIdPublic;
		Helper.Get(m_ArtifactId, out Utf8String ArtifactIdPublic);
		other.ArtifactId = ArtifactIdPublic;
		Helper.Get(m_Title, out Utf8String TitlePublic);
		other.Title = TitlePublic;
		Helper.Get(m_Version, out Utf8String VersionPublic);
		other.Version = VersionPublic;
	}

	public void Set(ref ModIdentifier other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.NamespaceId, ref m_NamespaceId);
		Helper.Set(other.ItemId, ref m_ItemId);
		Helper.Set(other.ArtifactId, ref m_ArtifactId);
		Helper.Set(other.Title, ref m_Title);
		Helper.Set(other.Version, ref m_Version);
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_NamespaceId);
		Helper.Dispose(ref m_ItemId);
		Helper.Dispose(ref m_ArtifactId);
		Helper.Dispose(ref m_Title);
		Helper.Dispose(ref m_Version);
	}
}
