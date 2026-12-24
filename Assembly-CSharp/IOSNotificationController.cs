using UnityEngine;

public class IOSNotificationController : EventDispatcher
{
	public const string DEVICE_TOKEN_RECEIVED = "device_token_received";

	private static IOSNotificationController _instance;

	public static IOSNotificationController instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindObjectOfType(typeof(IOSNotificationController)) as IOSNotificationController;
				if (_instance == null)
				{
					_instance = new GameObject("IOSNotificationController").AddComponent<IOSNotificationController>();
				}
			}
			return _instance;
		}
	}

	public void ShowNotificationBanner(string title, string messgae)
	{
	}

	public void CancelNotifications()
	{
	}

	public void ScheduleNotification(int time, string message, bool sound)
	{
	}

	public void OnDeviceTockeReceived(IOSNotificationDeviceToken token)
	{
		dispatch("device_token_received", token);
	}
}
