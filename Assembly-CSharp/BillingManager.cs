using System.Collections.Generic;
using UnityEngine;

public class BillingManager : MonoBehaviour
{
	public enum InAppProduct
	{
		None,
		MiniPack,
		SmallPack,
		MediumPack,
		BigPack,
		MegaPack,
		RemoveAds
	}

	public enum CarPackId
	{
		None,
		LikeASir,
		FunOnWheels
	}

	public const string CURRENCY_CREDITS = "credits";

	public const string REMOVE_ADS_PURCHASE_ID = "com.aim.racing.removeads";

	public const string MINI_PACK_ID = "com.aim.racing.minipack";

	public const string SMALL_PACK_ID = "com.aim.racing.smallpack";

	public const string MEDIUM_PACK_ID = "com.aim.racing.mediumpack";

	public const string BIG_PACK_ID = "com.aim.racing.bigpack";

	public const string MEGA_PACK_ID = "com.aim.racing.megapack";

	public const decimal MINI_PACK_AMOUNT = 1000m;

	public const decimal SMALL_PACK_AMOUNT = 5500m;

	public const decimal MEDIUM_PACK_AMOUNT = 11500m;

	public const decimal BIG_PACK_AMOUNT = 24000m;

	public const decimal MEGA_PACK_AMOUNT = 62500m;

	public const decimal APPLY_PAINT_PRICE = 100m;

	public const int VIDEO_REWARD_CREDITS = 150;

	public const decimal SINGLE_CAR_PRICE = 3500m;

	public const decimal SINGLE_PACK_PRICE = 5500m;

	public Dictionary<CarPackId, int[]> carPacks;

	private void PopulateCarPacks()
	{
		carPacks.Add(CarPackId.LikeASir, new int[3] { 1, 2, 3 });
		carPacks.Add(CarPackId.FunOnWheels, new int[3] { 4, 5, 6 });
	}

	private void Start()
	{
		if (Resources.Load("unibillInventory.json") == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("You must define your purchasable inventory within the inventory editor!");
			}
			base.gameObject.SetActive(value: false);
		}
		else
		{
			Unibiller.onBillerReady += onBillerReady;
			Unibiller.onTransactionsRestored += onTransactionsRestored;
			Unibiller.onPurchaseCancelled += onCancelled;
			Unibiller.onPurchaseFailed += onFailed;
			Unibiller.Initialise();
		}
	}

	private void onBillerReady(UnibillState state)
	{
		if (Debug.isDebugBuild)
		{
			Debug.Log("onBillerReady:" + state);
		}
		ProcessNonConsumablePurchases(string.Empty);
		if (MySingleton<Manager>.Instance.guiCurrentLogic != null)
		{
			MySingleton<Manager>.Instance.guiCurrentLogic.BillerInitialized(state);
		}
	}

	private void onTransactionsRestored(bool success)
	{
		if (Debug.isDebugBuild)
		{
			Debug.Log("Transactions restored: " + success);
		}
		ProcessNonConsumablePurchases(string.Empty);
		MySingleton<Manager>.Instance.guiCurrentLogic.PurchasesRestored(success);
		DisablePurchaseLoadingPanel();
	}

	private void onPurchased(PurchaseEvent e)
	{
		if (Debug.isDebugBuild)
		{
			Debug.Log("Purchase OK: " + e.PurchasedItem.Id);
			Debug.Log("Receipt: " + e.Receipt);
			Debug.Log($"{e.PurchasedItem.Id} has now been purchased {Unibiller.GetPurchaseCount(e.PurchasedItem)} times.");
		}
		if (e.PurchasedItem.PurchaseType == PurchaseType.Consumable)
		{
			ProcessConsumablePurchase(e.PurchasedItem.LocalId);
		}
		else if (e.PurchasedItem.PurchaseType == PurchaseType.NonConsumable)
		{
			ProcessNonConsumablePurchases(e.PurchasedItem.LocalId);
		}
		DisablePurchaseLoadingPanel();
		MySingleton<Manager>.Instance.guiCurrentLogic.PurchaseCompleted(e);
	}

	private void ProcessConsumablePurchase(string productId)
	{
		switch (productId)
		{
		case "com.aim.racing.minipack":
			Unibiller.CreditBalance("credits", 1000m);
			UpdateStoreGUI(1000m);
			break;
		case "com.aim.racing.smallpack":
			Unibiller.CreditBalance("credits", 5500m);
			UpdateStoreGUI(5500m);
			break;
		case "com.aim.racing.mediumpack":
			Unibiller.CreditBalance("credits", 11500m);
			UpdateStoreGUI(11500m);
			break;
		case "com.aim.racing.bigpack":
			Unibiller.CreditBalance("credits", 24000m);
			UpdateStoreGUI(24000m);
			break;
		case "com.aim.racing.megapack":
			Unibiller.CreditBalance("credits", 62500m);
			UpdateStoreGUI(62500m);
			break;
		}
	}

	private void ProcessNonConsumablePurchases(string productId = "")
	{
		if (Unibiller.GetPurchaseCount("com.aim.racing.removeads") > 0)
		{
			MySingleton<Manager>.Instance.ads.DisableAllAds();
		}
	}

	private void UpdateStoreGUI(decimal amount)
	{
	}

	private void onCancelled(PurchasableItem item)
	{
		if (Debug.isDebugBuild)
		{
			Debug.Log("Purchase cancelled: " + item.Id);
		}
		MySingleton<Manager>.Instance.guiCurrentLogic.PurchaseCanceled(item);
		DisablePurchaseLoadingPanel();
	}

	private void onFailed(PurchasableItem item)
	{
		if (Debug.isDebugBuild)
		{
			Debug.Log("Purchase failed: " + item.Id);
		}
		if (item.PurchaseType == PurchaseType.NonConsumable && Unibiller.GetPurchaseCount(item.Id) > 0)
		{
			RestorePurchases();
			return;
		}
		MySingleton<Manager>.Instance.guiCurrentLogic.PurchaseFailed(item);
		DisablePurchaseLoadingPanel();
	}

	private void DisablePurchaseLoadingPanel()
	{
		if (MySingleton<Manager>.Instance.currentLoadingPurchasePanel != null)
		{
			Object.Destroy(MySingleton<Manager>.Instance.currentLoadingPurchasePanel.gameObject);
		}
	}

	public static decimal GetCreditsAmount(string productId)
	{
		return productId switch
		{
			"com.aim.racing.minipack" => 1000m, 
			"com.aim.racing.smallpack" => 5500m, 
			"com.aim.racing.mediumpack" => 11500m, 
			"com.aim.racing.bigpack" => 24000m, 
			"com.aim.racing.megapack" => 62500m, 
			_ => -1m, 
		};
	}

	public static decimal GetCreditsAmount(InAppProduct product)
	{
		return GetCreditsAmount(GetProductId(product));
	}

	public static string GetProductId(InAppProduct product)
	{
		return product switch
		{
			InAppProduct.MiniPack => "com.aim.racing.minipack", 
			InAppProduct.SmallPack => "com.aim.racing.smallpack", 
			InAppProduct.MediumPack => "com.aim.racing.mediumpack", 
			InAppProduct.BigPack => "com.aim.racing.bigpack", 
			InAppProduct.MegaPack => "com.aim.racing.megapack", 
			InAppProduct.RemoveAds => "com.aim.racing.removeads", 
			_ => null, 
		};
	}

	public static PurchasableItem GetUnibillItem(InAppProduct product)
	{
		string productId = GetProductId(product);
		return Unibiller.GetPurchasableItemById(productId);
	}

	public void InitiatePurchase(PurchasableItem purchasableItem)
	{
		SetActive_OnPurchaseCompleteEvent(enable: true);
		Unibiller.initiatePurchase(purchasableItem, string.Empty);
	}

	public void InitiatePurchase(string purchasableItemName)
	{
		SetActive_OnPurchaseCompleteEvent(enable: true);
		Unibiller.initiatePurchase(purchasableItemName, string.Empty);
	}

	public void RestorePurchases()
	{
		SetActive_OnPurchaseCompleteEvent();
		Unibiller.restoreTransactions();
	}

	private void SetActive_OnPurchaseCompleteEvent(bool enable = false)
	{
		if (enable)
		{
			Unibiller.onPurchaseCompleteEvent -= onPurchased;
			Unibiller.onPurchaseCompleteEvent += onPurchased;
		}
		else
		{
			Unibiller.onPurchaseCompleteEvent -= onPurchased;
		}
	}
}
