using UnityEngine;

public class CarPacksShowcase : MonoBehaviour
{
	public void OnEnable()
	{
		MySingleton<Manager>.Instance.guiStoreLogic.PutCarSpinner(MySingleton<Manager>.Instance.indexLastCarInstantiate);
	}

	public void OnPackSelected(BillingManager.CarPackId pack)
	{
	}

	public void OnCarSelected(int carId)
	{
		MySingleton<Manager>.Instance.guiStoreLogic.PutCarSpinner(carId);
	}
}
