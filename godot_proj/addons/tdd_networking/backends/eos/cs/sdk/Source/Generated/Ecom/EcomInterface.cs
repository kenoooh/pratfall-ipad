using System;

namespace Epic.OnlineServices.Ecom;

public sealed class EcomInterface : Handle
{
	public const int CATALOGITEMID_MAX_LENGTH = 32;

	public const int CATALOGITEM_API_LATEST = 1;

	public const int CATALOGITEM_ENTITLEMENTENDTIMESTAMP_UNDEFINED = -1;

	public const int CATALOGOFFERID_MAX_LENGTH = 32;

	public const int CATALOGOFFER_API_LATEST = 5;

	public const int CATALOGOFFER_EFFECTIVEDATETIMESTAMP_UNDEFINED = -1;

	public const int CATALOGOFFER_EXPIRATIONTIMESTAMP_UNDEFINED = -1;

	public const int CATALOGOFFER_RELEASEDATETIMESTAMP_UNDEFINED = -1;

	public const int CATALOGRELEASE_API_LATEST = 1;

	public const int CHECKOUTENTRY_API_LATEST = 1;

	public const int CHECKOUT_API_LATEST = 2;

	public const int CHECKOUT_MAX_ENTRIES = 10;

	public const int COPYENTITLEMENTBYID_API_LATEST = 2;

	public const int COPYENTITLEMENTBYINDEX_API_LATEST = 1;

	public const int COPYENTITLEMENTBYNAMEANDINDEX_API_LATEST = 1;

	public const int COPYITEMBYID_API_LATEST = 1;

	public const int COPYITEMIMAGEINFOBYINDEX_API_LATEST = 1;

	public const int COPYITEMRELEASEBYINDEX_API_LATEST = 1;

	public const int COPYLASTREDEEMEDENTITLEMENTBYINDEX_API_LATEST = 1;

	public const int COPYLASTREDEEMENTITLEMENTSRESULTBYINDEX_API_LATEST = 1;

	public const int COPYOFFERBYID_API_LATEST = 3;

	public const int COPYOFFERBYINDEX_API_LATEST = 3;

	public const int COPYOFFERIMAGEINFOBYINDEX_API_LATEST = 1;

	public const int COPYOFFERITEMBYINDEX_API_LATEST = 1;

	public const int COPYTRANSACTIONBYID_API_LATEST = 1;

	public const int COPYTRANSACTIONBYINDEX_API_LATEST = 1;

	public const int ENTITLEMENTID_MAX_LENGTH = 32;

	public const int ENTITLEMENT_API_LATEST = 2;

	public const int ENTITLEMENT_ENDTIMESTAMP_UNDEFINED = -1;

	public const int GETENTITLEMENTSBYNAMECOUNT_API_LATEST = 1;

	public const int GETENTITLEMENTSCOUNT_API_LATEST = 1;

	public const int GETITEMIMAGEINFOCOUNT_API_LATEST = 1;

	public const int GETITEMRELEASECOUNT_API_LATEST = 1;

	public const int GETLASTREDEEMEDENTITLEMENTSCOUNT_API_LATEST = 1;

	public const int GETLASTREDEEMENTITLEMENTSRESULTCOUNT_API_LATEST = 1;

	public const int GETOFFERCOUNT_API_LATEST = 1;

	public const int GETOFFERIMAGEINFOCOUNT_API_LATEST = 1;

	public const int GETOFFERITEMCOUNT_API_LATEST = 1;

	public const int GETTRANSACTIONCOUNT_API_LATEST = 1;

	public const int ITEMOWNERSHIP_API_LATEST = 1;

	public const int KEYIMAGEINFO_API_LATEST = 1;

	public const int QUERYENTITLEMENTS_API_LATEST = 3;

	public const int QUERYENTITLEMENTS_MAX_ENTITLEMENT_IDS = 256;

	public const int QUERYENTITLEMENTTOKEN_API_LATEST = 1;

	public const int QUERYENTITLEMENTTOKEN_MAX_ENTITLEMENT_IDS = 32;

	public const int QUERYOFFERS_API_LATEST = 1;

	public const int QUERYOWNERSHIPBYSANDBOXIDSOPTIONS_API_LATEST = 1;

	public const int QUERYOWNERSHIPTOKEN_API_LATEST = 2;

	public const int QUERYOWNERSHIPTOKEN_MAX_CATALOGITEM_IDS = 32;

	public const int QUERYOWNERSHIP_API_LATEST = 2;

	public const int QUERYOWNERSHIP_MAX_CATALOG_IDS = 400;

	public const int QUERYOWNERSHIP_MAX_SANDBOX_IDS = 10;

	public const int REDEEMENTITLEMENTS_API_LATEST = 2;

	public const int REDEEMENTITLEMENTS_MAX_IDS = 32;

	public const int TRANSACTIONID_MAXIMUM_LENGTH = 64;

	public const int TRANSACTIONID_MAX_LENGTH = 64;

	public const int TRANSACTION_COPYENTITLEMENTBYINDEX_API_LATEST = 1;

	public const int TRANSACTION_GETENTITLEMENTSCOUNT_API_LATEST = 1;

	public EcomInterface()
	{
	}

	public EcomInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public void Checkout(ref CheckoutOptions options, object clientData, OnCheckoutCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		CheckoutOptionsInternal optionsInternal = default(CheckoutOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Ecom_Checkout(base.InnerHandle, ref optionsInternal, clientDataPointer, OnCheckoutCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result CopyEntitlementById(ref CopyEntitlementByIdOptions options, out Entitlement? outEntitlement)
	{
		CopyEntitlementByIdOptionsInternal optionsInternal = default(CopyEntitlementByIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outEntitlementPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyEntitlementById(base.InnerHandle, ref optionsInternal, out outEntitlementPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<EntitlementInternal, Entitlement>(outEntitlementPointer, out outEntitlement);
		if (outEntitlementPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_Entitlement_Release(outEntitlementPointer);
		}
		return result;
	}

	public Result CopyEntitlementByIndex(ref CopyEntitlementByIndexOptions options, out Entitlement? outEntitlement)
	{
		CopyEntitlementByIndexOptionsInternal optionsInternal = default(CopyEntitlementByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outEntitlementPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyEntitlementByIndex(base.InnerHandle, ref optionsInternal, out outEntitlementPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<EntitlementInternal, Entitlement>(outEntitlementPointer, out outEntitlement);
		if (outEntitlementPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_Entitlement_Release(outEntitlementPointer);
		}
		return result;
	}

	public Result CopyEntitlementByNameAndIndex(ref CopyEntitlementByNameAndIndexOptions options, out Entitlement? outEntitlement)
	{
		CopyEntitlementByNameAndIndexOptionsInternal optionsInternal = default(CopyEntitlementByNameAndIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outEntitlementPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyEntitlementByNameAndIndex(base.InnerHandle, ref optionsInternal, out outEntitlementPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<EntitlementInternal, Entitlement>(outEntitlementPointer, out outEntitlement);
		if (outEntitlementPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_Entitlement_Release(outEntitlementPointer);
		}
		return result;
	}

	public Result CopyItemById(ref CopyItemByIdOptions options, out CatalogItem? outItem)
	{
		CopyItemByIdOptionsInternal optionsInternal = default(CopyItemByIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outItemPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyItemById(base.InnerHandle, ref optionsInternal, out outItemPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<CatalogItemInternal, CatalogItem>(outItemPointer, out outItem);
		if (outItemPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_CatalogItem_Release(outItemPointer);
		}
		return result;
	}

	public Result CopyItemImageInfoByIndex(ref CopyItemImageInfoByIndexOptions options, out KeyImageInfo? outImageInfo)
	{
		CopyItemImageInfoByIndexOptionsInternal optionsInternal = default(CopyItemImageInfoByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outImageInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyItemImageInfoByIndex(base.InnerHandle, ref optionsInternal, out outImageInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<KeyImageInfoInternal, KeyImageInfo>(outImageInfoPointer, out outImageInfo);
		if (outImageInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_KeyImageInfo_Release(outImageInfoPointer);
		}
		return result;
	}

	public Result CopyItemReleaseByIndex(ref CopyItemReleaseByIndexOptions options, out CatalogRelease? outRelease)
	{
		CopyItemReleaseByIndexOptionsInternal optionsInternal = default(CopyItemReleaseByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outReleasePointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyItemReleaseByIndex(base.InnerHandle, ref optionsInternal, out outReleasePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<CatalogReleaseInternal, CatalogRelease>(outReleasePointer, out outRelease);
		if (outReleasePointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_CatalogRelease_Release(outReleasePointer);
		}
		return result;
	}

	public Result CopyLastRedeemEntitlementsResultByIndex(ref CopyLastRedeemEntitlementsResultByIndexOptions options, out Utf8String outEntitlementId)
	{
		CopyLastRedeemEntitlementsResultByIndexOptionsInternal optionsInternal = default(CopyLastRedeemEntitlementsResultByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		int inOutEntitlementIdLength = 33;
		nint outEntitlementIdPointer = Helper.AddAllocation(inOutEntitlementIdLength);
		Result result = Bindings.EOS_Ecom_CopyLastRedeemEntitlementsResultByIndex(base.InnerHandle, ref optionsInternal, outEntitlementIdPointer, ref inOutEntitlementIdLength);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outEntitlementIdPointer, out outEntitlementId);
		Helper.Dispose(ref outEntitlementIdPointer);
		return result;
	}

	public Result CopyLastRedeemedEntitlementByIndex(ref CopyLastRedeemedEntitlementByIndexOptions options, out Utf8String outRedeemedEntitlementId)
	{
		CopyLastRedeemedEntitlementByIndexOptionsInternal optionsInternal = default(CopyLastRedeemedEntitlementByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		int inOutRedeemedEntitlementIdLength = 33;
		nint outRedeemedEntitlementIdPointer = Helper.AddAllocation(inOutRedeemedEntitlementIdLength);
		Result result = Bindings.EOS_Ecom_CopyLastRedeemedEntitlementByIndex(base.InnerHandle, ref optionsInternal, outRedeemedEntitlementIdPointer, ref inOutRedeemedEntitlementIdLength);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outRedeemedEntitlementIdPointer, out outRedeemedEntitlementId);
		Helper.Dispose(ref outRedeemedEntitlementIdPointer);
		return result;
	}

	public Result CopyOfferById(ref CopyOfferByIdOptions options, out CatalogOffer? outOffer)
	{
		CopyOfferByIdOptionsInternal optionsInternal = default(CopyOfferByIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outOfferPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyOfferById(base.InnerHandle, ref optionsInternal, out outOfferPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<CatalogOfferInternal, CatalogOffer>(outOfferPointer, out outOffer);
		if (outOfferPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_CatalogOffer_Release(outOfferPointer);
		}
		return result;
	}

	public Result CopyOfferByIndex(ref CopyOfferByIndexOptions options, out CatalogOffer? outOffer)
	{
		CopyOfferByIndexOptionsInternal optionsInternal = default(CopyOfferByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outOfferPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyOfferByIndex(base.InnerHandle, ref optionsInternal, out outOfferPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<CatalogOfferInternal, CatalogOffer>(outOfferPointer, out outOffer);
		if (outOfferPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_CatalogOffer_Release(outOfferPointer);
		}
		return result;
	}

	public Result CopyOfferImageInfoByIndex(ref CopyOfferImageInfoByIndexOptions options, out KeyImageInfo? outImageInfo)
	{
		CopyOfferImageInfoByIndexOptionsInternal optionsInternal = default(CopyOfferImageInfoByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outImageInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyOfferImageInfoByIndex(base.InnerHandle, ref optionsInternal, out outImageInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<KeyImageInfoInternal, KeyImageInfo>(outImageInfoPointer, out outImageInfo);
		if (outImageInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_KeyImageInfo_Release(outImageInfoPointer);
		}
		return result;
	}

	public Result CopyOfferItemByIndex(ref CopyOfferItemByIndexOptions options, out CatalogItem? outItem)
	{
		CopyOfferItemByIndexOptionsInternal optionsInternal = default(CopyOfferItemByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outItemPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyOfferItemByIndex(base.InnerHandle, ref optionsInternal, out outItemPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<CatalogItemInternal, CatalogItem>(outItemPointer, out outItem);
		if (outItemPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_CatalogItem_Release(outItemPointer);
		}
		return result;
	}

	public Result CopyTransactionById(ref CopyTransactionByIdOptions options, out Transaction outTransaction)
	{
		CopyTransactionByIdOptionsInternal optionsInternal = default(CopyTransactionByIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outTransactionInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyTransactionById(base.InnerHandle, ref optionsInternal, out outTransactionInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outTransactionInnerHandle, out outTransaction);
		return result;
	}

	public Result CopyTransactionByIndex(ref CopyTransactionByIndexOptions options, out Transaction outTransaction)
	{
		CopyTransactionByIndexOptionsInternal optionsInternal = default(CopyTransactionByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outTransactionInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_CopyTransactionByIndex(base.InnerHandle, ref optionsInternal, out outTransactionInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outTransactionInnerHandle, out outTransaction);
		return result;
	}

	public uint GetEntitlementsByNameCount(ref GetEntitlementsByNameCountOptions options)
	{
		GetEntitlementsByNameCountOptionsInternal optionsInternal = default(GetEntitlementsByNameCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetEntitlementsByNameCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetEntitlementsCount(ref GetEntitlementsCountOptions options)
	{
		GetEntitlementsCountOptionsInternal optionsInternal = default(GetEntitlementsCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetEntitlementsCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetItemImageInfoCount(ref GetItemImageInfoCountOptions options)
	{
		GetItemImageInfoCountOptionsInternal optionsInternal = default(GetItemImageInfoCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetItemImageInfoCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetItemReleaseCount(ref GetItemReleaseCountOptions options)
	{
		GetItemReleaseCountOptionsInternal optionsInternal = default(GetItemReleaseCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetItemReleaseCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetLastRedeemEntitlementsResultCount(ref GetLastRedeemEntitlementsResultCountOptions options)
	{
		GetLastRedeemEntitlementsResultCountOptionsInternal optionsInternal = default(GetLastRedeemEntitlementsResultCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetLastRedeemEntitlementsResultCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetLastRedeemedEntitlementsCount(ref GetLastRedeemedEntitlementsCountOptions options)
	{
		GetLastRedeemedEntitlementsCountOptionsInternal optionsInternal = default(GetLastRedeemedEntitlementsCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetLastRedeemedEntitlementsCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetOfferCount(ref GetOfferCountOptions options)
	{
		GetOfferCountOptionsInternal optionsInternal = default(GetOfferCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetOfferCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetOfferImageInfoCount(ref GetOfferImageInfoCountOptions options)
	{
		GetOfferImageInfoCountOptionsInternal optionsInternal = default(GetOfferImageInfoCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetOfferImageInfoCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetOfferItemCount(ref GetOfferItemCountOptions options)
	{
		GetOfferItemCountOptionsInternal optionsInternal = default(GetOfferItemCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetOfferItemCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetTransactionCount(ref GetTransactionCountOptions options)
	{
		GetTransactionCountOptionsInternal optionsInternal = default(GetTransactionCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_GetTransactionCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryEntitlementToken(ref QueryEntitlementTokenOptions options, object clientData, OnQueryEntitlementTokenCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryEntitlementTokenOptionsInternal optionsInternal = default(QueryEntitlementTokenOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Ecom_QueryEntitlementToken(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryEntitlementTokenCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryEntitlements(ref QueryEntitlementsOptions options, object clientData, OnQueryEntitlementsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryEntitlementsOptionsInternal optionsInternal = default(QueryEntitlementsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Ecom_QueryEntitlements(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryEntitlementsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryOffers(ref QueryOffersOptions options, object clientData, OnQueryOffersCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryOffersOptionsInternal optionsInternal = default(QueryOffersOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Ecom_QueryOffers(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryOffersCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryOwnership(ref QueryOwnershipOptions options, object clientData, OnQueryOwnershipCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryOwnershipOptionsInternal optionsInternal = default(QueryOwnershipOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Ecom_QueryOwnership(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryOwnershipCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryOwnershipBySandboxIds(ref QueryOwnershipBySandboxIdsOptions options, object clientData, OnQueryOwnershipBySandboxIdsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryOwnershipBySandboxIdsOptionsInternal optionsInternal = default(QueryOwnershipBySandboxIdsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Ecom_QueryOwnershipBySandboxIds(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryOwnershipBySandboxIdsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryOwnershipToken(ref QueryOwnershipTokenOptions options, object clientData, OnQueryOwnershipTokenCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryOwnershipTokenOptionsInternal optionsInternal = default(QueryOwnershipTokenOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Ecom_QueryOwnershipToken(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryOwnershipTokenCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RedeemEntitlements(ref RedeemEntitlementsOptions options, object clientData, OnRedeemEntitlementsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		RedeemEntitlementsOptionsInternal optionsInternal = default(RedeemEntitlementsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Ecom_RedeemEntitlements(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRedeemEntitlementsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
