public class IOSBillingInitChecker
{
	public delegate void BilliginitListner();

	private BilliginitListner _listner;

	public IOSBillingInitChecker(BilliginitListner listner)
	{
		_listner = listner;
		if (IOSInAppPurchaseManager.instance.IsStoreLoaded)
		{
			_listner();
			return;
		}
		IOSInAppPurchaseManager.instance.addEventListener("store_kit_initialized", OnStoreKitInit);
		if (!IOSInAppPurchaseManager.instance.IsWaitingLoadResult)
		{
			IOSInAppPurchaseManager.instance.loadStore();
		}
	}

	private void OnStoreKitInit()
	{
		IOSInAppPurchaseManager.instance.removeEventListener("store_kit_initialized", OnStoreKitInit);
		_listner();
	}
}
