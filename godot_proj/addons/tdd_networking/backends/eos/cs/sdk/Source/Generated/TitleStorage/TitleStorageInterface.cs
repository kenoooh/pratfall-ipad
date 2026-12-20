using System;

namespace Epic.OnlineServices.TitleStorage;

public sealed class TitleStorageInterface : Handle
{
	public const int COPYFILEMETADATAATINDEXOPTIONS_API_LATEST = 1;

	public const int COPYFILEMETADATAATINDEX_API_LATEST = 1;

	public const int COPYFILEMETADATABYFILENAMEOPTIONS_API_LATEST = 1;

	public const int COPYFILEMETADATABYFILENAME_API_LATEST = 1;

	public const int DELETECACHEOPTIONS_API_LATEST = 1;

	public const int DELETECACHE_API_LATEST = 1;

	public const int FILEMETADATA_API_LATEST = 2;

	public const int FILENAME_MAX_LENGTH_BYTES = 64;

	public const int GETFILEMETADATACOUNTOPTIONS_API_LATEST = 1;

	public const int GETFILEMETADATACOUNT_API_LATEST = 1;

	public const int QUERYFILELISTOPTIONS_API_LATEST = 1;

	public const int QUERYFILELIST_API_LATEST = 1;

	public const int QUERYFILEOPTIONS_API_LATEST = 1;

	public const int QUERYFILE_API_LATEST = 1;

	public const int READFILEOPTIONS_API_LATEST = 2;

	public const int READFILE_API_LATEST = 2;

	public TitleStorageInterface()
	{
	}

	public TitleStorageInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions options, out FileMetadata? outMetadata)
	{
		CopyFileMetadataAtIndexOptionsInternal optionsInternal = default(CopyFileMetadataAtIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outMetadataPointer = IntPtr.Zero;
		Result result = Bindings.EOS_TitleStorage_CopyFileMetadataAtIndex(base.InnerHandle, ref optionsInternal, out outMetadataPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<FileMetadataInternal, FileMetadata>(outMetadataPointer, out outMetadata);
		if (outMetadataPointer != IntPtr.Zero)
		{
			Bindings.EOS_TitleStorage_FileMetadata_Release(outMetadataPointer);
		}
		return result;
	}

	public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions options, out FileMetadata? outMetadata)
	{
		CopyFileMetadataByFilenameOptionsInternal optionsInternal = default(CopyFileMetadataByFilenameOptionsInternal);
		optionsInternal.Set(ref options);
		nint outMetadataPointer = IntPtr.Zero;
		Result result = Bindings.EOS_TitleStorage_CopyFileMetadataByFilename(base.InnerHandle, ref optionsInternal, out outMetadataPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<FileMetadataInternal, FileMetadata>(outMetadataPointer, out outMetadata);
		if (outMetadataPointer != IntPtr.Zero)
		{
			Bindings.EOS_TitleStorage_FileMetadata_Release(outMetadataPointer);
		}
		return result;
	}

	public Result DeleteCache(ref DeleteCacheOptions options, object clientData, OnDeleteCacheCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		DeleteCacheOptionsInternal optionsInternal = default(DeleteCacheOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Result result = Bindings.EOS_TitleStorage_DeleteCache(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDeleteCacheCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetFileMetadataCount(ref GetFileMetadataCountOptions options)
	{
		GetFileMetadataCountOptionsInternal optionsInternal = default(GetFileMetadataCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_TitleStorage_GetFileMetadataCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryFile(ref QueryFileOptions options, object clientData, OnQueryFileCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		QueryFileOptionsInternal optionsInternal = default(QueryFileOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Bindings.EOS_TitleStorage_QueryFile(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryFileCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryFileList(ref QueryFileListOptions options, object clientData, OnQueryFileListCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		QueryFileListOptionsInternal optionsInternal = default(QueryFileListOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Bindings.EOS_TitleStorage_QueryFileList(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryFileListCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public TitleStorageFileTransferRequest ReadFile(ref ReadFileOptions options, object clientData, OnReadFileCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		ReadFileOptionsInternal optionsInternal = default(ReadFileOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Helper.AddCallback(clientDataPointer, options.ReadFileDataCallback);
		Helper.AddCallback(clientDataPointer, options.FileTransferProgressCallback);
		nint num = Bindings.EOS_TitleStorage_ReadFile(base.InnerHandle, ref optionsInternal, clientDataPointer, OnReadFileCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out TitleStorageFileTransferRequest callResultReturn);
		return callResultReturn;
	}
}
