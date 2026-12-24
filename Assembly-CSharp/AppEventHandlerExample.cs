using UnityEngine;

public class AppEventHandlerExample : MonoBehaviour
{
	private void Awake()
	{
		IOSNativeAppEvents.instance.addEventListener("applicationDidBecomeActive", OnApplicationDidBecomeActive);
		IOSNativeAppEvents.instance.addEventListener("applicationDidReceiveMemoryWarning", OnApplicationDidReceiveMemoryWarning);
	}

	private void OnApplicationDidBecomeActive()
	{
		Debug.Log("Catched  OnApplicationDidBecomeActive event");
	}

	private void OnApplicationDidReceiveMemoryWarning()
	{
		Debug.Log("Catched  OnApplicationDidReceiveMemoryWarning event");
	}
}
