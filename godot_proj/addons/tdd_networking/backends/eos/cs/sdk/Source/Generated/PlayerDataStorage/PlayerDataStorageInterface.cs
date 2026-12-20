using System;

namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class PlayerDataStorageInterface : Handle
{
	public const int COPYFILEMETADATAATINDEXOPTIONS_API_LATEST = 1;

	public const int COPYFILEMETADATAATINDEX_API_LATEST = 1;

	public const int COPYFILEMETADATABYFILENAMEOPTIONS_API_LATEST = 1;

	public const int COPYFILEMETADATABYFILENAME_API_LATEST = 1;

	public const int DELETECACHEOPTIONS_API_LATEST = 1;

	public const int DELETECACHE_API_LATEST = 1;

	public const int DELETEFILEOPTIONS_API_LATEST = 1;

	public const int DELETEFILE_API_LATEST = 1;

	public const int DUPLICATEFILEOPTIONS_API_LATEST = 1;

	public const int DUPLICATEFILE_API_LATEST = 1;

	public const int FILEMETADATA_API_LATEST = 3;

	public const int FILENAME_MAX_LENGTH_BYTES = 64;

	public const int GETFILEMETADATACOUNTOPTIONS_API_LATEST = 1;

	public const int GETFILEMETADATACOUNT_API_LATEST = 1;

	public const int QUERYFILELISTOPTIONS_API_LATEST = 2;

	public const int QUERYFILELIST_API_LATEST = 2;

	public const int QUERYFILEOPTIONS_API_LATEST = 1;

	public const int QUERYFILE_API_LATEST = 1;

	public const int READFILEOPTIONS_API_LATEST = 2;

	public const int READFILE_API_LATEST = 2;

	public const int TIME_UNDEFINED = -1;

	public const int WRITEFILEOPTIONS_API_LATEST = 2;

	public const int WRITEFILE_API_LATEST = 2;

	public PlayerDataStorageInterface()
	{
	}

	public PlayerDataStorageInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions copyFileMetadataOptions, out FileMetadata? outMetadata)
	{
		CopyFileMetadataAtIndexOptionsInternal copyFileMetadataOptionsInternal = default(CopyFileMetadataAtIndexOptionsInternal);
		copyFileMetadataOptionsInternal.Set(ref copyFileMetadataOptions);
		nint outMetadataPointer = IntPtr.Zero;
		Result result = Bindings.EOS_PlayerDataStorage_CopyFileMetadataAtIndex(base.InnerHandle, ref copyFileMetadataOptionsInternal, out outMetadataPointer);
		Helper.Dispose(ref copyFileMetadataOptionsInternal);
		Helper.Get<FileMetadataInternal, FileMetadata>(outMetadataPointer, out outMetadata);
		if (outMetadataPointer != IntPtr.Zero)
		{
			Bindings.EOS_PlayerDataStorage_FileMetadata_Release(outMetadataPointer);
		}
		return result;
	}

	public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions copyFileMetadataOptions, out FileMetadata? outMetadata)
	{
		CopyFileMetadataByFilenameOptionsInternal copyFileMetadataOptionsInternal = default(CopyFileMetadataByFilenameOptionsInternal);
		copyFileMetadataOptionsInternal.Set(ref copyFileMetadataOptions);
		nint outMetadataPointer = IntPtr.Zero;
		Result result = Bindings.EOS_PlayerDataStorage_CopyFileMetadataByFilename(base.InnerHandle, ref copyFileMetadataOptionsInternal, out outMetadataPointer);
		Helper.Dispose(ref copyFileMetadataOptionsInternal);
		Helper.Get<FileMetadataInternal, FileMetadata>(outMetadataPointer, out outMetadata);
		if (outMetadataPointer != IntPtr.Zero)
		{
			Bindings.EOS_PlayerDataStorage_FileMetadata_Release(outMetadataPointer);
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
		Result result = Bindings.EOS_PlayerDataStorage_DeleteCache(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDeleteCacheCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void DeleteFile(ref DeleteFileOptions deleteOptions, object clientData, OnDeleteFileCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		DeleteFileOptionsInternal deleteOptionsInternal = default(DeleteFileOptionsInternal);
		deleteOptionsInternal.Set(ref deleteOptions);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Bindings.EOS_PlayerDataStorage_DeleteFile(base.InnerHandle, ref deleteOptionsInternal, clientDataPointer, OnDeleteFileCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref deleteOptionsInternal);
	}

	public void DuplicateFile(ref DuplicateFileOptions duplicateOptions, object clientData, OnDuplicateFileCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		DuplicateFileOptionsInternal duplicateOptionsInternal = default(DuplicateFileOptionsInternal);
		duplicateOptionsInternal.Set(ref duplicateOptions);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Bindings.EOS_PlayerDataStorage_DuplicateFile(base.InnerHandle, ref duplicateOptionsInternal, clientDataPointer, OnDuplicateFileCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref duplicateOptionsInternal);
	}

	public Result GetFileMetadataCount(ref GetFileMetadataCountOptions getFileMetadataCountOptions, out int outFileMetadataCount)
	{
		GetFileMetadataCountOptionsInternal getFileMetadataCountOptionsInternal = default(GetFileMetadataCountOptionsInternal);
		getFileMetadataCountOptionsInternal.Set(ref getFileMetadataCountOptions);
		Result result = Bindings.EOS_PlayerDataStorage_GetFileMetadataCount(base.InnerHandle, ref getFileMetadataCountOptionsInternal, out outFileMetadataCount);
		Helper.Dispose(ref getFileMetadataCountOptionsInternal);
		return result;
	}

	public void QueryFile(ref QueryFileOptions queryFileOptions, object clientData, OnQueryFileCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		QueryFileOptionsInternal queryFileOptionsInternal = default(QueryFileOptionsInternal);
		queryFileOptionsInternal.Set(ref queryFileOptions);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Bindings.EOS_PlayerDataStorage_QueryFile(base.InnerHandle, ref queryFileOptionsInternal, clientDataPointer, OnQueryFileCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref queryFileOptionsInternal);
	}

	public void QueryFileList(ref QueryFileListOptions queryFileListOptions, object clientData, OnQueryFileListCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		QueryFileListOptionsInternal queryFileListOptionsInternal = default(QueryFileListOptionsInternal);
		queryFileListOptionsInternal.Set(ref queryFileListOptions);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Bindings.EOS_PlayerDataStorage_QueryFileList(base.InnerHandle, ref queryFileListOptionsInternal, clientDataPointer, OnQueryFileListCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref queryFileListOptionsInternal);
	}

	public PlayerDataStorageFileTransferRequest ReadFile(ref ReadFileOptions readOptions, object clientData, OnReadFileCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		ReadFileOptionsInternal readOptionsInternal = default(ReadFileOptionsInternal);
		readOptionsInternal.Set(ref readOptions);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Helper.AddCallback(clientDataPointer, readOptions.ReadFileDataCallback);
		Helper.AddCallback(clientDataPointer, readOptions.FileTransferProgressCallback);
		nint num = Bindings.EOS_PlayerDataStorage_ReadFile(base.InnerHandle, ref readOptionsInternal, clientDataPointer, OnReadFileCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref readOptionsInternal);
		Helper.Get(num, out PlayerDataStorageFileTransferRequest callResultReturn);
		return callResultReturn;
	}

	public PlayerDataStorageFileTransferRequest WriteFile(ref WriteFileOptions writeOptions, object clientData, OnWriteFileCompleteCallback completionCallback)
	{
		if (completionCallback == null)
		{
			throw new ArgumentNullException("completionCallback");
		}
		WriteFileOptionsInternal writeOptionsInternal = default(WriteFileOptionsInternal);
		writeOptionsInternal.Set(ref writeOptions);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionCallback);
		Helper.AddCallback(clientDataPointer, writeOptions.WriteFileDataCallback);
		Helper.AddCallback(clientDataPointer, writeOptions.FileTransferProgressCallback);
		nint num = Bindings.EOS_PlayerDataStorage_WriteFile(base.InnerHandle, ref writeOptionsInternal, clientDataPointer, OnWriteFileCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref writeOptionsInternal);
		Helper.Get(num, out PlayerDataStorageFileTransferRequest callResultReturn);
		return callResultReturn;
	}
}
