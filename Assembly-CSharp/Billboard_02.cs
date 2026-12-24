using UnityEngine;

public class Billboard_02 : MonoBehaviour
{
	private Transform transformCar;

	private void OnEnable()
	{
		transformCar = MySingleton<Manager>.Instance.gameLogic.car;
		CancelInvoke("UpdateBillboarding");
		InvokeRepeating("UpdateBillboarding", 0f, 0.05f);
	}

	private void OnDisable()
	{
		CancelInvoke("UpdateBillboarding");
	}

	private void UpdateBillboarding()
	{
		base.transform.LookAt(transformCar.position);
	}
}
