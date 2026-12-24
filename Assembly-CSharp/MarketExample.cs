using UnityEngine;

public class MarketExample : BaseIOSFeaturePreview
{
	private void Awake()
	{
		PaymentManagerExample.init();
	}

	private void OnGUI()
	{
		UpdateToStartPos();
		GUI.Label(new Rect(StartX, StartY, Screen.width, 40f), "In-App Purchases", style);
		StartY += YLableStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Perfrom Buy"))
		{
			PaymentManagerExample.buyItem("your.product.id1.here");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Perfrom Buy2"))
		{
			PaymentManagerExample.buyItem("your.product.id2.here");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Restore Purshases"))
		{
			IOSInAppPurchaseManager.instance.restorePurchases();
		}
		StartX = XStartPos;
		StartY += YButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Verifay Last Purshase"))
		{
			IOSInAppPurchaseManager.instance.verifyLastPurchase("https://sandbox.itunes.apple.com/verifyReceipt");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Load Product View"))
		{
			IOSStoreProductView iOSStoreProductView = new IOSStoreProductView("333700869");
			iOSStoreProductView.Load();
		}
	}
}
