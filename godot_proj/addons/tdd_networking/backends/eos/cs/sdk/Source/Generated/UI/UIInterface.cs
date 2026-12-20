using System;

namespace Epic.OnlineServices.UI;

public sealed class UIInterface : Handle
{
	public const int ACKNOWLEDGECORRELATIONID_API_LATEST = 1;

	public const int ACKNOWLEDGEEVENTID_API_LATEST = 1;

	public const int ADDNOTIFYDISPLAYSETTINGSUPDATED_API_LATEST = 1;

	public const int ADDNOTIFYMEMORYMONITOROPTIONS_API_LATEST = 1;

	public const int ADDNOTIFYMEMORYMONITOR_API_LATEST = 1;

	public const int ADDNOTIFYONSCREENKEYBOARDREQUESTED_API_LATEST = 1;

	public const int CONFIGUREONSCREENKEYBOARD_API_LATEST = 1;

	public const int EVENTID_INVALID = 0;

	public const int GETFRIENDSEXCLUSIVEINPUT_API_LATEST = 1;

	public const int GETFRIENDSVISIBLE_API_LATEST = 1;

	public const int GETTOGGLEFRIENDSBUTTON_API_LATEST = 1;

	public const int GETTOGGLEFRIENDSKEY_API_LATEST = 1;

	public const int HIDEFRIENDS_API_LATEST = 1;

	public const int ISSOCIALOVERLAYPAUSED_API_LATEST = 1;

	public const int PAUSESOCIALOVERLAY_API_LATEST = 1;

	public const int PREPRESENT_API_LATEST = 1;

	public const int RECT_API_LATEST = 1;

	public const int REPORTINPUTSTATE_API_LATEST = 2;

	public const int SETDISPLAYPREFERENCE_API_LATEST = 1;

	public const int SETTOGGLEFRIENDSBUTTON_API_LATEST = 1;

	public const int SETTOGGLEFRIENDSKEY_API_LATEST = 1;

	public const int SHOWBLOCKPLAYER_API_LATEST = 1;

	public const int SHOWFRIENDS_API_LATEST = 1;

	public const int SHOWNATIVEPROFILE_API_LATEST = 1;

	public const int SHOWREPORTPLAYER_API_LATEST = 1;

	public UIInterface()
	{
	}

	public UIInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result AcknowledgeEventId(ref AcknowledgeEventIdOptions options)
	{
		AcknowledgeEventIdOptionsInternal optionsInternal = default(AcknowledgeEventIdOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_UI_AcknowledgeEventId(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public ulong AddNotifyDisplaySettingsUpdated(ref AddNotifyDisplaySettingsUpdatedOptions options, object clientData, OnDisplaySettingsUpdatedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyDisplaySettingsUpdatedOptionsInternal optionsInternal = default(AddNotifyDisplaySettingsUpdatedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_UI_AddNotifyDisplaySettingsUpdated(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDisplaySettingsUpdatedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyMemoryMonitor(ref AddNotifyMemoryMonitorOptions options, object clientData, OnMemoryMonitorCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyMemoryMonitorOptionsInternal optionsInternal = default(AddNotifyMemoryMonitorOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_UI_AddNotifyMemoryMonitor(base.InnerHandle, ref optionsInternal, clientDataPointer, OnMemoryMonitorCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyOnScreenKeyboardRequested(ref AddNotifyOnScreenKeyboardRequestedOptions options, object clientData, OnScreenKeyboardRequestedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyOnScreenKeyboardRequestedOptionsInternal optionsInternal = default(AddNotifyOnScreenKeyboardRequestedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_UI_AddNotifyOnScreenKeyboardRequested(base.InnerHandle, ref optionsInternal, clientDataPointer, OnScreenKeyboardRequestedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result ConfigureOnScreenKeyboard(ref ConfigureOnScreenKeyboardOptions options)
	{
		ConfigureOnScreenKeyboardOptionsInternal optionsInternal = default(ConfigureOnScreenKeyboardOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_UI_ConfigureOnScreenKeyboard(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public bool GetFriendsExclusiveInput(ref GetFriendsExclusiveInputOptions options)
	{
		GetFriendsExclusiveInputOptionsInternal optionsInternal = default(GetFriendsExclusiveInputOptionsInternal);
		optionsInternal.Set(ref options);
		int num = Bindings.EOS_UI_GetFriendsExclusiveInput(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out bool callResultReturn);
		return callResultReturn;
	}

	public bool GetFriendsVisible(ref GetFriendsVisibleOptions options)
	{
		GetFriendsVisibleOptionsInternal optionsInternal = default(GetFriendsVisibleOptionsInternal);
		optionsInternal.Set(ref options);
		int num = Bindings.EOS_UI_GetFriendsVisible(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out bool callResultReturn);
		return callResultReturn;
	}

	public NotificationLocation GetNotificationLocationPreference()
	{
		return Bindings.EOS_UI_GetNotificationLocationPreference(base.InnerHandle);
	}

	public InputStateButtonFlags GetToggleFriendsButton(ref GetToggleFriendsButtonOptions options)
	{
		GetToggleFriendsButtonOptionsInternal optionsInternal = default(GetToggleFriendsButtonOptionsInternal);
		optionsInternal.Set(ref options);
		InputStateButtonFlags result = Bindings.EOS_UI_GetToggleFriendsButton(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public KeyCombination GetToggleFriendsKey(ref GetToggleFriendsKeyOptions options)
	{
		GetToggleFriendsKeyOptionsInternal optionsInternal = default(GetToggleFriendsKeyOptionsInternal);
		optionsInternal.Set(ref options);
		KeyCombination result = Bindings.EOS_UI_GetToggleFriendsKey(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void HideFriends(ref HideFriendsOptions options, object clientData, OnHideFriendsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		HideFriendsOptionsInternal optionsInternal = default(HideFriendsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_UI_HideFriends(base.InnerHandle, ref optionsInternal, clientDataPointer, OnHideFriendsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public bool IsSocialOverlayPaused(ref IsSocialOverlayPausedOptions options)
	{
		IsSocialOverlayPausedOptionsInternal optionsInternal = default(IsSocialOverlayPausedOptionsInternal);
		optionsInternal.Set(ref options);
		int num = Bindings.EOS_UI_IsSocialOverlayPaused(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out bool callResultReturn);
		return callResultReturn;
	}

	public bool IsValidButtonCombination(InputStateButtonFlags buttonCombination)
	{
		Helper.Get(Bindings.EOS_UI_IsValidButtonCombination(base.InnerHandle, buttonCombination), out bool callResultReturn);
		return callResultReturn;
	}

	public bool IsValidKeyCombination(KeyCombination keyCombination)
	{
		Helper.Get(Bindings.EOS_UI_IsValidKeyCombination(base.InnerHandle, keyCombination), out bool callResultReturn);
		return callResultReturn;
	}

	public Result PauseSocialOverlay(ref PauseSocialOverlayOptions options)
	{
		PauseSocialOverlayOptionsInternal optionsInternal = default(PauseSocialOverlayOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_UI_PauseSocialOverlay(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result PrePresent(ref PrePresentOptions options)
	{
		PrePresentOptionsInternal optionsInternal = default(PrePresentOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_UI_PrePresent(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void RemoveNotifyDisplaySettingsUpdated(ulong id)
	{
		Bindings.EOS_UI_RemoveNotifyDisplaySettingsUpdated(base.InnerHandle, id);
		Helper.RemoveCallbackByNotificationId(id);
	}

	public void RemoveNotifyMemoryMonitor(ulong id)
	{
		Bindings.EOS_UI_RemoveNotifyMemoryMonitor(base.InnerHandle, id);
		Helper.RemoveCallbackByNotificationId(id);
	}

	public void RemoveNotifyOnScreenKeyboardRequested(ulong id)
	{
		Bindings.EOS_UI_RemoveNotifyOnScreenKeyboardRequested(base.InnerHandle, id);
		Helper.RemoveCallbackByNotificationId(id);
	}

	public Result ReportInputState(ref ReportInputStateOptions options)
	{
		ReportInputStateOptionsInternal optionsInternal = default(ReportInputStateOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_UI_ReportInputState(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetDisplayPreference(ref SetDisplayPreferenceOptions options)
	{
		SetDisplayPreferenceOptionsInternal optionsInternal = default(SetDisplayPreferenceOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_UI_SetDisplayPreference(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetToggleFriendsButton(ref SetToggleFriendsButtonOptions options)
	{
		SetToggleFriendsButtonOptionsInternal optionsInternal = default(SetToggleFriendsButtonOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_UI_SetToggleFriendsButton(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetToggleFriendsKey(ref SetToggleFriendsKeyOptions options)
	{
		SetToggleFriendsKeyOptionsInternal optionsInternal = default(SetToggleFriendsKeyOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_UI_SetToggleFriendsKey(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void ShowBlockPlayer(ref ShowBlockPlayerOptions options, object clientData, OnShowBlockPlayerCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		ShowBlockPlayerOptionsInternal optionsInternal = default(ShowBlockPlayerOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_UI_ShowBlockPlayer(base.InnerHandle, ref optionsInternal, clientDataPointer, OnShowBlockPlayerCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void ShowFriends(ref ShowFriendsOptions options, object clientData, OnShowFriendsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		ShowFriendsOptionsInternal optionsInternal = default(ShowFriendsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_UI_ShowFriends(base.InnerHandle, ref optionsInternal, clientDataPointer, OnShowFriendsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void ShowNativeProfile(ref ShowNativeProfileOptions options, object clientData, OnShowNativeProfileCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		ShowNativeProfileOptionsInternal optionsInternal = default(ShowNativeProfileOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_UI_ShowNativeProfile(base.InnerHandle, ref optionsInternal, clientDataPointer, OnShowNativeProfileCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void ShowReportPlayer(ref ShowReportPlayerOptions options, object clientData, OnShowReportPlayerCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		ShowReportPlayerOptionsInternal optionsInternal = default(ShowReportPlayerOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_UI_ShowReportPlayer(base.InnerHandle, ref optionsInternal, clientDataPointer, OnShowReportPlayerCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
