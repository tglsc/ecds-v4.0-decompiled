using UnityEngine;

public class InstanceTraffic : MonoBehaviour
{
	public GameObject trafficPrefab;

	public LayerMask layerMask = -1;

	private AIContoller ACScript;

	[HideInInspector]
	public GameObject carsParent;

	private void Awake()
	{
		if (MySingleton<Manager>.Instance.gameMode == Manager.GameMode.Traffic)
		{
			trafficPrefab.SetActive(value: true);
			MySingleton<Manager>.Instance.gameLogic.trafficModeInstantiater.SetActive(value: true);
			trafficPrefab.GetComponent<AIContoller>().InstantiateCars();
			carsParent = MySingleton<Manager>.Instance.gameLogic.carsParent;
			carsParent.SetActive(value: true);
		}
	}

	private void OnDisable()
	{
		if (MySingleton<Manager>.Instance.gameMode != Manager.GameMode.Traffic)
		{
			return;
		}
		if ((bool)trafficPrefab)
		{
			trafficPrefab.SetActive(value: false);
		}
		if (!carsParent)
		{
			return;
		}
		carsParent.SetActive(value: false);
		foreach (Transform item in carsParent.transform)
		{
			item.gameObject.SetActive(value: false);
			Object.Destroy(item.gameObject);
		}
	}
}
