using UnityEngine;

public class DeviceTokenListner : MonoBehaviour
{
	public static void Create()
	{
		new GameObject("DeviceTockenListner").AddComponent<DeviceTokenListner>();
	}

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		IOSMessage.Create("Push registration disabled", "Uncomment 'FixedUpdate' function inside DeviceTokenListner class");
	}
}
