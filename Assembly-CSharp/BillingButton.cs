using UnityEngine;

public class BillingButton : MonoBehaviour
{
	public BillingManager.InAppProduct product;

	public void OnClick()
	{
		string productId = BillingManager.GetProductId(product);
		InitPurchase(productId);
	}

	private void InitPurchase(string productId)
	{
		MySingleton<Manager>.Instance.currentLoadingPurchasePanel = Object.Instantiate(MySingleton<Manager>.Instance.pnLoadingPurchase) as GameObject;
		MySingleton<Manager>.Instance.unibill.InitiatePurchase(productId);
	}
}
