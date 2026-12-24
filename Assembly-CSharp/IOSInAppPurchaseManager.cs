using System;
using System.Collections.Generic;
using UnityEngine;

public class IOSInAppPurchaseManager : EventDispatcher
{
	public const string APPLE_VERIFICATION_SERVER = "https://buy.itunes.apple.com/verifyReceipt";

	public const string SANDBOX_VERIFICATION_SERVER = "https://sandbox.itunes.apple.com/verifyReceipt";

	public const string PRODUCT_BOUGHT = "product_bought";

	public const string TRANSACTION_FAILED = "transaction_failed";

	public const string RESTORE_TRANSACTION_FAILED = "restore_transaction_failed";

	public const string VERIFICATION_RESPONSE = "verification_response";

	public const string STORE_KIT_INITIALIZED = "store_kit_initialized";

	private bool _IsStoreLoaded;

	private bool _IsWaitingLoadResult;

	private bool _IsInAppPurchasesEnabled = true;

	private static int _nextId = 1;

	private List<string> _productsIds = new List<string>();

	private List<ProductTemplate> _products = new List<ProductTemplate>();

	private Dictionary<int, IOSStoreProductView> _productsView = new Dictionary<int, IOSStoreProductView>();

	private static IOSInAppPurchaseManager _instance;

	public static IOSInAppPurchaseManager instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("IOSInAppPurchaseManager");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				_instance = gameObject.AddComponent<IOSInAppPurchaseManager>();
			}
			return _instance;
		}
	}

	public List<ProductTemplate> products => _products;

	public bool IsStoreLoaded => _IsStoreLoaded;

	public bool IsInAppPurchasesEnabled => _IsInAppPurchasesEnabled;

	public bool IsWaitingLoadResult => _IsWaitingLoadResult;

	public static int nextId
	{
		get
		{
			_nextId++;
			return _nextId;
		}
	}

	public void loadStore()
	{
		if (_IsWaitingLoadResult || _IsStoreLoaded)
		{
			return;
		}
		_IsWaitingLoadResult = true;
		foreach (string inAppProduct in IOSNativeSettings.Instance.InAppProducts)
		{
			addProductId(inAppProduct);
		}
		string text = string.Empty;
		int count = _productsIds.Count;
		for (int i = 0; i < count; i++)
		{
			if (i != 0)
			{
				text += ",";
			}
			text += _productsIds[i];
		}
		IOSNativeMarketBridge.loadStore(text);
	}

	public void buyProduct(string productId)
	{
		if (!_IsStoreLoaded)
		{
			Debug.LogWarning("buyProduct shouldn't be called before store kit initialized");
			SendTransactionFailEvent(productId, "Store kit not yet initialized");
			return;
		}
		if (!_IsInAppPurchasesEnabled)
		{
			SendTransactionFailEvent(productId, "In App Purchases Disabled");
		}
		IOSNativeMarketBridge.buyProduct(productId);
	}

	public void addProductId(string productId)
	{
		if (!_productsIds.Contains(productId))
		{
			_productsIds.Add(productId);
		}
	}

	public ProductTemplate GetProductById(string id)
	{
		foreach (ProductTemplate product in products)
		{
			if (product.id.Equals(id))
			{
				return product;
			}
		}
		return null;
	}

	public void restorePurchases()
	{
		if (!_IsStoreLoaded || !_IsInAppPurchasesEnabled)
		{
			dispatch("restore_transaction_failed");
		}
		else
		{
			IOSNativeMarketBridge.restorePurchases();
		}
	}

	public void verifyLastPurchase(string url)
	{
		IOSNativeMarketBridge.verifyLastPurchase(url);
	}

	public void RegisterProductView(IOSStoreProductView view)
	{
		view.SetId(nextId);
		_productsView.Add(view.id, view);
	}

	private void onStoreKitStart(string data)
	{
		int num = Convert.ToInt32(data);
		if (num == 1)
		{
			_IsInAppPurchasesEnabled = true;
		}
		else
		{
			_IsInAppPurchasesEnabled = false;
		}
	}

	public void onStoreDataReceived(string data)
	{
		if (data.Equals(string.Empty))
		{
			Debug.Log("InAppPurchaseManager, no products avaiable: " + _products.Count);
			dispatch("store_kit_initialized");
			return;
		}
		string[] array = data.Split("|"[0]);
		for (int i = 0; i < array.Length; i += 7)
		{
			ProductTemplate productTemplate = new ProductTemplate();
			productTemplate.id = array[i];
			productTemplate.title = array[i + 1];
			productTemplate.description = array[i + 2];
			productTemplate.localizedPrice = array[i + 3];
			productTemplate.price = array[i + 4];
			productTemplate.currencyCode = array[i + 5];
			productTemplate.currencySymbol = array[i + 6];
			_products.Add(productTemplate);
		}
		Debug.Log("InAppPurchaseManager, tottal products loaded: " + _products.Count);
		_IsStoreLoaded = true;
		_IsWaitingLoadResult = false;
		dispatch("store_kit_initialized");
	}

	public void onProductBought(string array)
	{
		string[] array2 = array.Split("|"[0]);
		IOSStoreKitResponse iOSStoreKitResponse = new IOSStoreKitResponse();
		iOSStoreKitResponse.productIdentifier = array2[0];
		iOSStoreKitResponse.receipt = array2[1];
		dispatch("product_bought", iOSStoreKitResponse);
	}

	public void onTransactionFailed(string array)
	{
		string[] array2 = array.Split("|"[0]);
		SendTransactionFailEvent(array2[0], array2[1]);
	}

	public void onVerificationResult(string array)
	{
		string[] array2 = array.Split("|"[0]);
		IOSStoreKitVerificationResponse iOSStoreKitVerificationResponse = new IOSStoreKitVerificationResponse();
		iOSStoreKitVerificationResponse.status = Convert.ToInt32(array2[0]);
		iOSStoreKitVerificationResponse.originalJSON = array2[1];
		iOSStoreKitVerificationResponse.receipt = array2[2];
		dispatch("verification_response", iOSStoreKitVerificationResponse);
	}

	public void onRestoreTransactionFailed(string array)
	{
		dispatch("restore_transaction_failed");
	}

	private void OnProductViewLoaded(string viewId)
	{
		int key = Convert.ToInt32(viewId);
		if (_productsView.ContainsKey(key))
		{
			_productsView[key].OnContentLoaded();
		}
	}

	private void OnProductViewLoadedFailed(string viewId)
	{
		int key = Convert.ToInt32(viewId);
		if (_productsView.ContainsKey(key))
		{
			_productsView[key].OnContentLoadFailed();
		}
	}

	private void OnProductViewDismissed(string viewId)
	{
		int key = Convert.ToInt32(viewId);
		if (_productsView.ContainsKey(key))
		{
			_productsView[key].OnProductViewDismissed();
		}
	}

	private void SendTransactionFailEvent(string productIdentifier, string error)
	{
		IOSStoreKitResponse iOSStoreKitResponse = new IOSStoreKitResponse();
		iOSStoreKitResponse.productIdentifier = productIdentifier;
		iOSStoreKitResponse.error = error;
		dispatch("transaction_failed", iOSStoreKitResponse);
	}
}
