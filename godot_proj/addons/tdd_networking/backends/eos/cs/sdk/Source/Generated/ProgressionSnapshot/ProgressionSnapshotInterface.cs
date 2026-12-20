using System;

namespace Epic.OnlineServices.ProgressionSnapshot;

public sealed class ProgressionSnapshotInterface : Handle
{
	public const int ADDPROGRESSION_API_LATEST = 1;

	public const int BEGINSNAPSHOT_API_LATEST = 1;

	public const int DELETESNAPSHOT_API_LATEST = 1;

	public const int ENDSNAPSHOT_API_LATEST = 1;

	public const int INVALID_PROGRESSIONSNAPSHOTID = 0;

	public const int SUBMITSNAPSHOT_API_LATEST = 1;

	public ProgressionSnapshotInterface()
	{
	}

	public ProgressionSnapshotInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result AddProgression(ref AddProgressionOptions options)
	{
		AddProgressionOptionsInternal optionsInternal = default(AddProgressionOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_ProgressionSnapshot_AddProgression(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result BeginSnapshot(ref BeginSnapshotOptions options, out uint outSnapshotId)
	{
		BeginSnapshotOptionsInternal optionsInternal = default(BeginSnapshotOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_ProgressionSnapshot_BeginSnapshot(base.InnerHandle, ref optionsInternal, out outSnapshotId);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void DeleteSnapshot(ref DeleteSnapshotOptions options, object clientData, OnDeleteSnapshotCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		DeleteSnapshotOptionsInternal optionsInternal = default(DeleteSnapshotOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_ProgressionSnapshot_DeleteSnapshot(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDeleteSnapshotCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result EndSnapshot(ref EndSnapshotOptions options)
	{
		EndSnapshotOptionsInternal optionsInternal = default(EndSnapshotOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_ProgressionSnapshot_EndSnapshot(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void SubmitSnapshot(ref SubmitSnapshotOptions options, object clientData, OnSubmitSnapshotCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		SubmitSnapshotOptionsInternal optionsInternal = default(SubmitSnapshotOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_ProgressionSnapshot_SubmitSnapshot(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSubmitSnapshotCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
