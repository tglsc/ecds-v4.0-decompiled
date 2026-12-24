using UnityEngine;

public class PaymentManagerExample
{
	public const string SMALL_PACK = "your.product.id1.here";

	public const string NC_PACK = "your.product.id2.here";

	private static bool IsInited;

	public static void init()
	{
		if (!IsInited)
		{
			IOSInAppPurchaseManager.instance.addProductId("your.product.id1.here");
			IOSInAppPurchaseManager.instance.addProductId("your.product.id2.here");
			IOSInAppPurchaseManager.instance.addEventListener("product_bought", onProductBought);
			IOSInAppPurchaseManager.instance.addEventListener("transaction_failed", onTransactionFailed);
			IOSInAppPurchaseManager.instance.addEventListener("restore_transaction_failed", onRestoreTransactionFailed);
			IOSInAppPurchaseManager.instance.addEventListener("verification_response", onVerificationResponce);
			IOSInAppPurchaseManager.instance.addEventListener("store_kit_initialized", OnStoreKitInited);
			IOSInAppPurchaseManager.instance.loadStore();
			IsInited = true;
		}
	}

	public static void buyItem(string productId)
	{
		IOSInAppPurchaseManager.instance.buyProduct(productId);
	}

	private static void onProductBought(CEvent e)
	{
		IOSStoreKitResponse iOSStoreKitResponse = e.data as IOSStoreKitResponse;
		Debug.Log("STORE KIT GOT BUY: " + iOSStoreKitResponse.productIdentifier);
		Debug.Log("RECIPT: " + iOSStoreKitResponse.receipt);
		switch (iOSStoreKitResponse.productIdentifier)
		{
		}
		IOSNativePopUpManager.showMessage("Success", "product " + iOSStoreKitResponse.productIdentifier + " is purchased");
	}

	private static void onRestoreTransactionFailed()
	{
		IOSNativePopUpManager.showMessage("Fail", "Restore Failed");
	}

	private static void onTransactionFailed(CEvent e)
	{
		IOSStoreKitResponse iOSStoreKitResponse = e.data as IOSStoreKitResponse;
		IOSNativePopUpManager.showMessage("Fail", iOSStoreKitResponse.error);
	}

	private static void onVerificationResponce(CEvent e)
	{
		IOSStoreKitVerificationResponse iOSStoreKitVerificationResponse = e.data as IOSStoreKitVerificationResponse;
		IOSNativePopUpManager.showMessage("Verification", "Transaction verification status: " + iOSStoreKitVerificationResponse.status);
		Debug.Log("ORIGINAL JSON ON: " + iOSStoreKitVerificationResponse.originalJSON);
	}

	private static void OnStoreKitInited()
	{
		IOSInAppPurchaseManager.instance.removeEventListener("store_kit_initialized", OnStoreKitInited);
		IOSNativePopUpManager.showMessage("StoreKit Inited", "Avaliable products cound: " + IOSInAppPurchaseManager.instance.products.Count);
	}
}
