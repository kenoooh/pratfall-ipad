using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Epic.OnlineServices;

public sealed class Helper
{
	private struct Allocation
	{
		public int Size { get; private set; }

		public object Cache { get; private set; }

		public bool? IsArrayItemAllocated { get; private set; }

		public Allocation(int size, object cache, bool? isArrayItemAllocated = null)
		{
			Size = size;
			Cache = cache;
			IsArrayItemAllocated = isArrayItemAllocated;
		}
	}

	private struct PinnedBuffer
	{
		public GCHandle Handle { get; private set; }

		public int RefCount { get; set; }

		public PinnedBuffer(GCHandle handle)
		{
			Handle = handle;
			RefCount = 1;
		}
	}

	private class DelegateHolder
	{
		public List<Delegate> Delegates { get; private set; } = new List<Delegate>();

		public ulong? NotificationId { get; set; }

		public DelegateHolder(params Delegate[] delegates)
		{
			Delegates.AddRange(delegates.Where((Delegate d) => (object)d != null));
		}
	}

	private static Dictionary<ulong, Allocation> s_Allocations = new Dictionary<ulong, Allocation>();

	private static Dictionary<ulong, PinnedBuffer> s_PinnedBuffers = new Dictionary<ulong, PinnedBuffer>();

	private static Dictionary<nint, DelegateHolder> s_Callbacks = new Dictionary<nint, DelegateHolder>();

	private static Dictionary<string, DelegateHolder> s_StaticCallbacks = new Dictionary<string, DelegateHolder>();

	private static long s_LastClientDataId = 0L;

	private static Dictionary<nint, object> s_ClientDatas = new Dictionary<nint, object>();

	internal static void AddCallback(out nint clientDataPointer, object clientData, params Delegate[] delegates)
	{
		clientDataPointer = AddClientData(clientData);
		lock (s_Callbacks)
		{
			s_Callbacks.Add(clientDataPointer, new DelegateHolder(delegates));
		}
	}

	internal static void AddCallback(nint clientDataPointer, params Delegate[] delegates)
	{
		lock (s_Callbacks)
		{
			if (s_Callbacks.TryGetValue(clientDataPointer, out var delegateHolder))
			{
				delegateHolder.Delegates.AddRange(delegates.Where((Delegate d) => (object)d != null));
			}
		}
	}

	internal static void RemoveCallback(nint clientDataPointer)
	{
		lock (s_Callbacks)
		{
			s_Callbacks.Remove(clientDataPointer);
		}
		RemoveClientData(clientDataPointer);
	}

	internal static bool TryGetCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
	{
		Get<TCallbackInfoInternal, TCallbackInfo>(ref callbackInfoInternal, out callbackInfo, out var clientDataPointer);
		callback = null;
		lock (s_Callbacks)
		{
			if (s_Callbacks.TryGetValue(clientDataPointer, out var delegateHolder))
			{
				callback = delegateHolder.Delegates.FirstOrDefault((Delegate d) => d.GetType() == typeof(TCallback)) as TCallback;
				return callback != null;
			}
		}
		return false;
	}

	internal static bool TryGetAndRemoveCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
	{
		Get<TCallbackInfoInternal, TCallbackInfo>(ref callbackInfoInternal, out callbackInfo, out var clientDataPointer);
		callback = null;
		ulong? notificationId = null;
		lock (s_Callbacks)
		{
			if (s_Callbacks.TryGetValue(clientDataPointer, out var delegateHolder))
			{
				callback = delegateHolder.Delegates.FirstOrDefault((Delegate d) => d.GetType() == typeof(TCallback)) as TCallback;
				notificationId = delegateHolder.NotificationId;
			}
		}
		if (callback != null)
		{
			if (!notificationId.HasValue && callbackInfo.GetResultCode().HasValue && Common.IsOperationComplete(callbackInfo.GetResultCode().Value))
			{
				RemoveCallback(clientDataPointer);
			}
			return true;
		}
		return false;
	}

	internal static bool TryGetStructCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct
	{
		Get<TCallbackInfoInternal, TCallbackInfo>(ref callbackInfoInternal, out callbackInfo, out var clientDataPointer);
		callback = null;
		lock (s_Callbacks)
		{
			if (s_Callbacks.TryGetValue(clientDataPointer, out var delegateHolder))
			{
				callback = delegateHolder.Delegates.FirstOrDefault((Delegate d) => d.GetType() == typeof(TCallback)) as TCallback;
				if (callback != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static void RemoveCallbackByNotificationId(ulong notificationId)
	{
		nint clientDataPointer = IntPtr.Zero;
		lock (s_Callbacks)
		{
			clientDataPointer = s_Callbacks.SingleOrDefault((KeyValuePair<nint, DelegateHolder> pair) => pair.Value.NotificationId.HasValue && pair.Value.NotificationId == notificationId).Key;
		}
		RemoveCallback(clientDataPointer);
	}

	internal static void AddStaticCallback(string key, params Delegate[] delegates)
	{
		lock (s_StaticCallbacks)
		{
			s_StaticCallbacks.Remove(key);
			s_StaticCallbacks.Add(key, new DelegateHolder(delegates));
		}
	}

	internal static bool TryGetStaticCallback<TCallback>(string key, out TCallback callback) where TCallback : class
	{
		callback = null;
		lock (s_StaticCallbacks)
		{
			if (s_StaticCallbacks.TryGetValue(key, out var delegateHolder))
			{
				callback = delegateHolder.Delegates.FirstOrDefault((Delegate d) => d.GetType() == typeof(TCallback)) as TCallback;
				if (callback != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static void AssignNotificationIdToCallback(nint clientDataPointer, ulong notificationId)
	{
		if (notificationId == 0L)
		{
			RemoveCallback(clientDataPointer);
			return;
		}
		lock (s_Callbacks)
		{
			if (s_Callbacks.TryGetValue(clientDataPointer, out var delegateHolder))
			{
				delegateHolder.NotificationId = notificationId;
			}
		}
	}

	private static nint AddClientData(object clientData)
	{
		lock (s_ClientDatas)
		{
			nint clientDataPointer = new IntPtr(++s_LastClientDataId);
			s_ClientDatas.Add(clientDataPointer, clientData);
			return clientDataPointer;
		}
	}

	private static void RemoveClientData(nint clientDataPointer)
	{
		lock (s_ClientDatas)
		{
			s_ClientDatas.Remove(clientDataPointer);
		}
	}

	private static object GetClientData(nint clientDataPointer)
	{
		lock (s_ClientDatas)
		{
			s_ClientDatas.TryGetValue(clientDataPointer, out var clientData);
			return clientData;
		}
	}

	private static void Convert<THandle>(nint from, out THandle to) where THandle : Handle, new()
	{
		to = null;
		if (from != IntPtr.Zero)
		{
			to = new THandle();
			to.InnerHandle = from;
		}
	}

	private static void Convert(Handle from, out nint to)
	{
		to = IntPtr.Zero;
		if (from != null)
		{
			to = from.InnerHandle;
		}
	}

	private static void Convert(byte[] from, out Utf8String to)
	{
		to = null;
		if (from != null)
		{
			to = Encoding.ASCII.GetString(from, 0, GetAnsiStringLength(from));
		}
	}

	private static void Convert(string from, out byte[] to, int fromLength)
	{
		if (from == null)
		{
			from = "";
		}
		to = new byte[fromLength];
		Encoding.ASCII.GetBytes(from, 0, from.Length, to, 0);
		to[from.Length] = 0;
	}

	private static void Convert<TArray>(TArray[] from, out int to)
	{
		to = 0;
		if (from != null)
		{
			to = from.Length;
		}
	}

	private static void Convert<TArray>(TArray[] from, out uint to)
	{
		to = 0u;
		if (from != null)
		{
			to = (uint)from.Length;
		}
	}

	private static void Convert<TArray>(ArraySegment<TArray> from, out int to)
	{
		to = from.Count;
	}

	private static void Convert<T>(ArraySegment<T> from, out uint to)
	{
		to = (uint)from.Count;
	}

	private static void Convert(int from, out bool to)
	{
		to = from != 0;
	}

	private static void Convert(bool from, out int to)
	{
		to = (from ? 1 : 0);
	}

	private static void Convert(DateTimeOffset? from, out long to)
	{
		to = -1L;
		if (from.HasValue)
		{
			DateTime unixStart = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			long unixTimestampSeconds = (from.Value.UtcDateTime - unixStart).Ticks / 10000000;
			to = unixTimestampSeconds;
		}
	}

	private static void Convert(long from, out DateTimeOffset? to)
	{
		to = null;
		if (from >= 0)
		{
			DateTime unixStart = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			long unixTimeStampTicks = from * 10000000;
			to = new DateTimeOffset(unixStart.Ticks + unixTimeStampTicks, TimeSpan.Zero);
		}
	}

	internal static void Get<TArray>(TArray[] from, out int to)
	{
		Convert(from, out to);
	}

	internal static void Get<TArray>(TArray[] from, out uint to)
	{
		Convert(from, out to);
	}

	internal static void Get(ArraySegment<byte> from, out uint to)
	{
		Convert(from, out to);
	}

	internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		from.Get(out to);
	}

	internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic? to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		TPublic toPublic = default(TPublic);
		from.Get(out toPublic);
		to = toPublic;
	}

	internal static void Get<T>(T from, out T? to) where T : struct
	{
		to = from;
	}

	internal static void Get(int from, out bool to)
	{
		Convert(from, out to);
	}

	internal static void Get(int from, out bool? to)
	{
		Convert(from, out var intermediate);
		to = intermediate;
	}

	internal static void Get(bool from, out int to)
	{
		Convert(from, out to);
	}

	internal static void Get(long from, out DateTimeOffset? to)
	{
		Convert(from, out to);
	}

	internal static void Get(nint from, out ArraySegment<byte> to, uint arrayLength)
	{
		to = default(ArraySegment<byte>);
		if (arrayLength != 0)
		{
			byte[] bytes = new byte[arrayLength];
			Marshal.Copy(from, bytes, 0, (int)arrayLength);
			to = new ArraySegment<byte>(bytes);
		}
	}

	internal static void Get(nint from, out Utf8String[] to, int arrayLength, bool isArrayItemAllocated)
	{
		GetAllocation<Utf8String>(from, out to, arrayLength, isArrayItemAllocated);
	}

	internal static void Get(nint from, out Utf8String[] to, uint arrayLength, bool isArrayItemAllocated)
	{
		GetAllocation<Utf8String>(from, out to, (int)arrayLength, isArrayItemAllocated);
	}

	internal static void Get<T>(nint from, out T[] to, uint arrayLength, bool isArrayItemAllocated) where T : struct
	{
		GetAllocation<T>(from, out to, (int)arrayLength, isArrayItemAllocated);
	}

	internal static void Get<T>(nint from, out T[] to, int arrayLength, bool isArrayItemAllocated) where T : struct
	{
		GetAllocation<T>(from, out to, arrayLength, isArrayItemAllocated);
	}

	internal static void Get<THandle>(nint from, out THandle to) where THandle : Handle, new()
	{
		Convert(from, out to);
	}

	internal static void Get<THandle>(nint from, out THandle[] to, uint arrayLength) where THandle : Handle, new()
	{
		GetAllocation<THandle>(from, out to, (int)arrayLength);
	}

	internal static void Get(nint from, out nint[] to, uint arrayLength)
	{
		GetAllocation<nint>(from, out to, (int)arrayLength, isArrayItemAllocated: false);
	}

	internal static void Get<TInternal, TPublic>(TInternal[] from, out TPublic[] to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = null;
		if (from != null)
		{
			to = new TPublic[from.Length];
			for (int index = 0; index < from.Length; index++)
			{
				from[index].Get(out to[index]);
			}
		}
	}

	internal static void Get<TInternal, TPublic>(nint from, out TPublic[] to, int arrayLength, bool isArrayItemAllocated) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		Get(from, out TInternal[] fromInternal, arrayLength, isArrayItemAllocated);
		Get(fromInternal, out to);
	}

	internal static void Get<TInternal, TPublic>(nint from, out TPublic[] to, uint arrayLength, bool isArrayItemAllocated) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		Get<TInternal, TPublic>(from, out to, (int)arrayLength, isArrayItemAllocated);
	}

	internal static void Get<T>(nint from, out T? to) where T : struct
	{
		GetAllocation(from, out to);
	}

	internal static void Get(byte[] from, out Utf8String to)
	{
		Convert(from, out to);
	}

	internal static void Get(nint from, out object to)
	{
		to = GetClientData(from);
	}

	internal static void Get(nint from, out Utf8String to)
	{
		GetAllocation(from, out to);
	}

	internal static void Get<TInternal, TPublic>(nint from, out TPublic to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = default(TPublic);
		Get(from, out TInternal? fromInternal);
		if (fromInternal.HasValue)
		{
			fromInternal.Value.Get(out to);
		}
	}

	internal static void Get<TInternal, TPublic>(nint from, out TPublic? to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
	{
		to = null;
		Get(from, out TInternal? fromInternal);
		if (fromInternal.HasValue)
		{
			fromInternal.Value.Get(out var toPublic);
			to = toPublic;
		}
	}

	internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic to, out nint clientDataPointer) where TInternal : struct, ICallbackInfoInternal, IGettable<TPublic> where TPublic : struct
	{
		from.Get(out to);
		clientDataPointer = from.ClientDataPointer;
	}

	public static int GetAllocationCount()
	{
		return s_Allocations.Count + s_PinnedBuffers.Aggregate(0, (int acc, KeyValuePair<ulong, PinnedBuffer> x) => acc + x.Value.RefCount) + s_Callbacks.Count + s_ClientDatas.Count;
	}

	internal static void Copy(byte[] from, nint to)
	{
		if (from != null && to != IntPtr.Zero)
		{
			Marshal.Copy(from, 0, to, from.Length);
		}
	}

	internal static void Copy(ArraySegment<byte> from, nint to)
	{
		if (from.Count != 0 && to != IntPtr.Zero)
		{
			Marshal.Copy(from.Array, from.Offset, to, from.Count);
		}
	}

	internal static void Dispose(ref nint value)
	{
		RemoveCallback(value);
		RemoveAllocation(ref value);
		RemovePinnedBuffer(ref value);
		value = 0;
	}

	internal static void Dispose(ref IDisposable disposable)
	{
		disposable?.Dispose();
	}

	internal static void Dispose<TDisposable>(ref TDisposable disposable) where TDisposable : struct, IDisposable
	{
		disposable.Dispose();
	}

	private static int GetAnsiStringLength(byte[] bytes)
	{
		int length = 0;
		for (int i = 0; i < bytes.Length && bytes[i] != 0; i++)
		{
			length++;
		}
		return length;
	}

	private static int GetAnsiStringLength(nint pointer)
	{
		int length;
		for (length = 0; Marshal.ReadByte(pointer, length) != 0; length++)
		{
		}
		return length;
	}

	[UnconditionalSuppressMessage("Trimming", "IL2091", Justification = "Only used with structs")]
	private static void GetAllocation<T>(nint source, out T target)
	{
		target = default(T);
		if (source == IntPtr.Zero)
		{
			return;
		}
		if (TryGetAllocationCache(source, out var allocationCache) && allocationCache != null)
		{
			if (!(allocationCache.GetType() == typeof(T)))
			{
				throw new CachedTypeAllocationException(source, allocationCache.GetType(), typeof(T));
			}
			target = (T)allocationCache;
		}
		else
		{
			target = Marshal.PtrToStructure<T>(source);
		}
	}

	[UnconditionalSuppressMessage("Trimming", "IL2091", Justification = "Only used with structs")]
	private unsafe static void GetAllocation<T>(nint source, out T? target) where T : struct
	{
		target = null;
		if (source == IntPtr.Zero)
		{
			return;
		}
		if (TryGetAllocationCache(source, out var allocationCache) && allocationCache != null)
		{
			if (!(allocationCache.GetType() == typeof(T)))
			{
				throw new CachedTypeAllocationException(source, allocationCache.GetType(), typeof(T));
			}
			target = (T?)allocationCache;
		}
		else if (typeof(T).IsEnum)
		{
			target = Unsafe.ReadUnaligned<T>((void*)source);
		}
		else
		{
			target = Marshal.PtrToStructure<T>(source);
		}
	}

	private static void GetAllocation<THandle>(nint source, out THandle[] target, int arrayLength) where THandle : Handle, new()
	{
		target = null;
		if (source == IntPtr.Zero)
		{
			return;
		}
		if (TryGetAllocationCache(source, out var allocationCache) && allocationCache != null)
		{
			if (!(allocationCache.GetType() == typeof(THandle[])))
			{
				throw new CachedTypeAllocationException(source, allocationCache.GetType(), typeof(THandle[]));
			}
			Array cachedArray = (Array)allocationCache;
			if (cachedArray.Length != arrayLength)
			{
				throw new CachedArrayAllocationException(source, cachedArray.Length, arrayLength);
			}
			target = cachedArray as THandle[];
		}
		else
		{
			int itemSize = IntPtr.Size;
			List<THandle> items = new List<THandle>();
			for (int itemIndex = 0; itemIndex < arrayLength; itemIndex++)
			{
				Convert(Marshal.ReadIntPtr(new IntPtr(((IntPtr)source).ToInt64() + itemIndex * itemSize)), out THandle item);
				items.Add(item);
			}
			target = items.ToArray();
		}
	}

	private static void GetAllocation<T>(nint from, out T[] to, int arrayLength, bool isArrayItemAllocated)
	{
		to = null;
		if (from == IntPtr.Zero)
		{
			return;
		}
		if (TryGetAllocationCache(from, out var allocationCache) && allocationCache != null)
		{
			if (allocationCache.GetType() == typeof(T[]))
			{
				Array cachedArray = (Array)allocationCache;
				if (cachedArray.Length == arrayLength)
				{
					to = cachedArray as T[];
					return;
				}
				throw new CachedArrayAllocationException(from, cachedArray.Length, arrayLength);
			}
			throw new CachedTypeAllocationException(from, allocationCache.GetType(), typeof(T[]));
		}
		int itemSize = ((!isArrayItemAllocated) ? Marshal.SizeOf<T>() : IntPtr.Size);
		List<T> items = new List<T>();
		for (int itemIndex = 0; itemIndex < arrayLength; itemIndex++)
		{
			nint itemPointer = new IntPtr(((IntPtr)from).ToInt64() + itemIndex * itemSize);
			if (isArrayItemAllocated)
			{
				itemPointer = Marshal.ReadIntPtr(itemPointer);
			}
			T item;
			if (typeof(T) == typeof(Utf8String))
			{
				GetAllocation(itemPointer, out var str);
				item = (T)(object)str;
			}
			else
			{
				GetAllocation(itemPointer, out item);
			}
			items.Add(item);
		}
		to = items.ToArray();
	}

	private static void GetAllocation(nint source, out Utf8String target)
	{
		target = null;
		if (source != IntPtr.Zero)
		{
			int length = GetAnsiStringLength(source);
			byte[] bytes = new byte[length + 1];
			Marshal.Copy(source, bytes, 0, length + 1);
			target = new Utf8String(bytes);
		}
	}

	internal static nint AddAllocation(int size)
	{
		if (size == 0)
		{
			return IntPtr.Zero;
		}
		nint pointer = Marshal.AllocHGlobal(size);
		Marshal.WriteByte(pointer, 0, 0);
		lock (s_Allocations)
		{
			s_Allocations.Add((ulong)pointer, new Allocation(size, null));
			return pointer;
		}
	}

	internal static nint AddAllocation(uint size)
	{
		return AddAllocation((int)size);
	}

	private static nint AddAllocation<T>(int size, T cache)
	{
		if (size == 0 || cache == null)
		{
			return IntPtr.Zero;
		}
		nint pointer = Marshal.AllocHGlobal(size);
		Marshal.StructureToPtr(cache, pointer, fDeleteOld: false);
		lock (s_Allocations)
		{
			s_Allocations.Add((ulong)pointer, new Allocation(size, cache));
			return pointer;
		}
	}

	private static nint AddAllocation<T>(int size, T[] cache, bool? isArrayItemAllocated)
	{
		if (size == 0 || cache == null)
		{
			return IntPtr.Zero;
		}
		nint pointer = Marshal.AllocHGlobal(size);
		Marshal.WriteByte(pointer, 0, 0);
		lock (s_Allocations)
		{
			s_Allocations.Add((ulong)pointer, new Allocation(size, cache, isArrayItemAllocated));
			return pointer;
		}
	}

	private static nint AddAllocation<T>(T[] array, bool isArrayItemAllocated)
	{
		if (array == null)
		{
			return IntPtr.Zero;
		}
		int itemSize = ((!isArrayItemAllocated && !(typeof(T).BaseType == typeof(Handle))) ? Marshal.SizeOf<T>() : IntPtr.Size);
		nint newArrayPointer = AddAllocation(array.Length * itemSize, array, isArrayItemAllocated);
		for (int itemIndex = 0; itemIndex < array.Length; itemIndex++)
		{
			T item = (T)array.GetValue(itemIndex);
			if (isArrayItemAllocated)
			{
				nint newItemPointer = ((!(typeof(T) == typeof(Utf8String))) ? AddAllocation(Marshal.SizeOf<T>(), item) : AddPinnedBuffer((Utf8String)(object)item));
				nint itemPointer = new IntPtr(((IntPtr)newArrayPointer).ToInt64() + itemIndex * itemSize);
				Marshal.StructureToPtr(newItemPointer, itemPointer, fDeleteOld: false);
				continue;
			}
			nint itemPointer2 = new IntPtr(((IntPtr)newArrayPointer).ToInt64() + itemIndex * itemSize);
			if (typeof(T).BaseType == typeof(Handle))
			{
				Convert((Handle)(object)item, out var newItemPointer2);
				Marshal.StructureToPtr(newItemPointer2, itemPointer2, fDeleteOld: false);
			}
			else
			{
				Marshal.StructureToPtr(item, itemPointer2, fDeleteOld: false);
			}
		}
		return newArrayPointer;
	}

	private static void RemoveAllocation(ref nint pointer)
	{
		if (pointer == IntPtr.Zero)
		{
			return;
		}
		Allocation allocation;
		lock (s_Allocations)
		{
			if (!s_Allocations.TryGetValue((ulong)pointer, out allocation))
			{
				return;
			}
			s_Allocations.Remove((ulong)pointer);
		}
		if (allocation.IsArrayItemAllocated.HasValue)
		{
			int itemSize = IntPtr.Size;
			Array array = allocation.Cache as Array;
			for (int itemIndex = 0; itemIndex < array.Length; itemIndex++)
			{
				if (allocation.IsArrayItemAllocated.Value)
				{
					nint itemPointer = new IntPtr(((IntPtr)pointer).ToInt64() + itemIndex * itemSize);
					itemPointer = Marshal.ReadIntPtr(itemPointer);
					Dispose(ref itemPointer);
					continue;
				}
				object item = array.GetValue(itemIndex);
				if (item is IDisposable && item is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		if (allocation.Cache is IDisposable && allocation.Cache is IDisposable disposable2)
		{
			disposable2.Dispose();
		}
		Marshal.FreeHGlobal(pointer);
		pointer = IntPtr.Zero;
	}

	private static bool TryGetAllocationCache(nint pointer, out object cache)
	{
		cache = null;
		lock (s_Allocations)
		{
			if (s_Allocations.TryGetValue((ulong)pointer, out var allocation))
			{
				cache = allocation.Cache;
				return true;
			}
		}
		return false;
	}

	private static nint AddPinnedBuffer(byte[] buffer, int offset)
	{
		if (buffer == null)
		{
			return IntPtr.Zero;
		}
		GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
		ulong pointer = (ulong)Marshal.UnsafeAddrOfPinnedArrayElement(buffer, offset);
		lock (s_PinnedBuffers)
		{
			if (s_PinnedBuffers.ContainsKey(pointer))
			{
				PinnedBuffer pinned = s_PinnedBuffers[pointer];
				pinned.RefCount++;
				s_PinnedBuffers[pointer] = pinned;
			}
			else
			{
				s_PinnedBuffers.Add(pointer, new PinnedBuffer(handle));
			}
			return (nint)pointer;
		}
	}

	private static nint AddPinnedBuffer(Utf8String str)
	{
		if (str == null || str.Bytes == null)
		{
			return IntPtr.Zero;
		}
		return AddPinnedBuffer(str.Bytes, 0);
	}

	internal static nint AddPinnedBuffer(ArraySegment<byte> array)
	{
		if (array == null)
		{
			return IntPtr.Zero;
		}
		return AddPinnedBuffer(array.Array, array.Offset);
	}

	internal static nint AddPinnedBuffer(byte[] array)
	{
		if (array == null)
		{
			return IntPtr.Zero;
		}
		return AddPinnedBuffer(array, 0);
	}

	private static void RemovePinnedBuffer(ref nint pointer)
	{
		if (pointer == IntPtr.Zero)
		{
			return;
		}
		lock (s_PinnedBuffers)
		{
			ulong pointerKey = (ulong)pointer;
			if (s_PinnedBuffers.TryGetValue(pointerKey, out var pinnedBuffer))
			{
				pinnedBuffer.RefCount--;
				if (pinnedBuffer.RefCount == 0)
				{
					s_PinnedBuffers.Remove(pointerKey);
					pinnedBuffer.Handle.Free();
				}
				else
				{
					s_PinnedBuffers[pointerKey] = pinnedBuffer;
				}
			}
		}
		pointer = IntPtr.Zero;
	}

	internal static void Set<T>(T from, ref T? to) where T : struct
	{
		to = from;
	}

	internal static void Set<T>(T? from, ref T to) where T : struct
	{
		to = default(T);
		if (from.HasValue)
		{
			to = from.Value;
		}
	}

	internal static void Set<T>(T? from, ref T? to) where T : struct
	{
		to = from;
	}

	internal static void Set(bool? from, ref int to)
	{
		to = 0;
		if (from.HasValue)
		{
			Convert(from.Value, out to);
		}
	}

	internal static void Set<T>(T from, ref nint to) where T : struct
	{
		Dispose(ref to);
		to = AddAllocation(Marshal.SizeOf<T>(), from);
		Marshal.StructureToPtr(from, to, fDeleteOld: false);
	}

	internal static void Set<T>(T? from, ref nint to) where T : struct
	{
		Dispose(ref to);
		if (from.HasValue)
		{
			to = AddAllocation(Marshal.SizeOf<T>(), from);
			Marshal.StructureToPtr(from.Value, to, fDeleteOld: false);
		}
	}

	internal static void Set(object from, ref nint to)
	{
		Dispose(ref to);
		AddCallback(out to, from);
	}

	internal static void Set(Utf8String from, ref nint to)
	{
		Dispose(ref to);
		to = AddPinnedBuffer(from);
	}

	internal static void Set(Handle from, ref nint to)
	{
		Convert(from, out to);
	}

	internal static void Set<T>(T[] from, ref nint to, bool isArrayItemAllocated)
	{
		Dispose(ref to);
		to = AddAllocation(from, isArrayItemAllocated);
	}

	internal static void Set(ArraySegment<byte> from, ref nint to, out uint arrayLength)
	{
		Dispose(ref to);
		to = AddPinnedBuffer(from);
		Get(from, out arrayLength);
	}

	internal static void Set<T>(T[] from, ref nint to, out int arrayLength, bool isArrayItemAllocated)
	{
		Set(from, ref to, isArrayItemAllocated);
		Get(from, out arrayLength);
	}

	internal static void Set<T>(T[] from, ref nint to, out uint arrayLength, bool isArrayItemAllocated)
	{
		Set(from, ref to, isArrayItemAllocated);
		Get(from, out arrayLength);
	}

	internal static void Set(DateTimeOffset? from, ref long to)
	{
		Convert(from, out to);
	}

	internal static void Set(bool from, ref int to)
	{
		Convert(from, out to);
	}

	internal static void Set(Utf8String from, ref byte[] to, int stringLength)
	{
		Convert(from, out to, stringLength);
	}

	internal static void Set<TPublic, TInternal>(ref TPublic from, ref TInternal to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		to.Set(ref from);
	}

	internal static void Set<TPublic, TInternal>(TPublic? from, ref nint to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		Dispose(ref to);
		to = 0;
		if (from.HasValue)
		{
			TInternal toInternal = default(TInternal);
			TPublic fromValue = from.Value;
			toInternal.Set(ref fromValue);
			to = AddAllocation(Marshal.SizeOf<TInternal>(), toInternal);
		}
	}

	internal static void Set<TPublic, TInternal>(TPublic? from, ref TInternal to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		Dispose(ref to);
		to = default(TInternal);
		if (from.HasValue)
		{
			TPublic fromValue = from.Value;
			to.Set(ref fromValue);
		}
	}

	internal static void Set(Utf8String[] from, ref nint to, out int arrayLength, bool isArrayItemAllocated)
	{
		Dispose(ref to);
		to = AddAllocation(from, isArrayItemAllocated);
		Get(from, out arrayLength);
	}

	internal static void Set(Utf8String[] from, ref nint to, out uint arrayLength, bool isArrayItemAllocated)
	{
		Set(from, ref to, out int arrayLengthIntermediate, isArrayItemAllocated);
		arrayLength = (uint)arrayLengthIntermediate;
	}

	internal static void Set<TPublic, TInternal>(TPublic from, ref nint to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		Dispose(ref to);
		TInternal toInternal = default(TInternal);
		toInternal.Set(ref from);
		to = AddAllocation(Marshal.SizeOf<TInternal>(), toInternal);
	}

	internal static void Set<TPublic, TInternal>(TPublic[] from, ref nint to, out int arrayLength, bool isArrayItemAllocated) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		Dispose(ref to);
		arrayLength = 0;
		if (from != null)
		{
			TInternal[] toInternal = new TInternal[from.Length];
			for (int index = 0; index < from.Length; index++)
			{
				toInternal[index].Set(ref from[index]);
			}
			Set(toInternal, ref to, isArrayItemAllocated);
			Get(from, out arrayLength);
		}
	}

	internal static void Set<TPublic, TInternal>(TPublic[] from, ref nint to, out uint arrayLength, bool isArrayItemAllocated) where TPublic : struct where TInternal : struct, ISettable<TPublic>
	{
		Helper.Set<TPublic, TInternal>(from, ref to, out int arrayLengthIntermediate, isArrayItemAllocated);
		arrayLength = (uint)arrayLengthIntermediate;
	}
}
