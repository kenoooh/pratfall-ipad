namespace Epic.OnlineServices.Presence;

public sealed class PresenceModification : Handle
{
	public PresenceModification()
	{
	}

	public PresenceModification(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result DeleteData(ref PresenceModificationDeleteDataOptions options)
	{
		PresenceModificationDeleteDataOptionsInternal optionsInternal = default(PresenceModificationDeleteDataOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_PresenceModification_DeleteData(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void Release()
	{
		Bindings.EOS_PresenceModification_Release(base.InnerHandle);
	}

	public Result SetData(ref PresenceModificationSetDataOptions options)
	{
		PresenceModificationSetDataOptionsInternal optionsInternal = default(PresenceModificationSetDataOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_PresenceModification_SetData(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetJoinInfo(ref PresenceModificationSetJoinInfoOptions options)
	{
		PresenceModificationSetJoinInfoOptionsInternal optionsInternal = default(PresenceModificationSetJoinInfoOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_PresenceModification_SetJoinInfo(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetRawRichText(ref PresenceModificationSetRawRichTextOptions options)
	{
		PresenceModificationSetRawRichTextOptionsInternal optionsInternal = default(PresenceModificationSetRawRichTextOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_PresenceModification_SetRawRichText(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetStatus(ref PresenceModificationSetStatusOptions options)
	{
		PresenceModificationSetStatusOptionsInternal optionsInternal = default(PresenceModificationSetStatusOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_PresenceModification_SetStatus(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetTemplateData(ref PresenceModificationSetTemplateDataOptions options)
	{
		PresenceModificationSetTemplateDataOptionsInternal optionsInternal = default(PresenceModificationSetTemplateDataOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_PresenceModification_SetTemplateData(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetTemplateId(ref PresenceModificationSetTemplateIdOptions options)
	{
		PresenceModificationSetTemplateIdOptionsInternal optionsInternal = default(PresenceModificationSetTemplateIdOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_PresenceModification_SetTemplateId(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}
}
