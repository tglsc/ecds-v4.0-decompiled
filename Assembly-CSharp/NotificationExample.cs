using UnityEngine;

public class NotificationExample : BaseIOSFeaturePreview
{
	private void OnGUI()
	{
		UpdateToStartPos();
		GUI.Label(new Rect(StartX, StartY, Screen.width, 40f), "Local and Push Notifications", style);
		StartY += YLableStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Schedule Notification Silet"))
		{
			IOSNotificationController.instance.ScheduleNotification(15, "Your Notification Text No Sound", sound: false);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Schedule Notification"))
		{
			IOSNotificationController.instance.ScheduleNotification(15, "Your Notification Text", sound: true);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Cansel All Notifications"))
		{
			IOSNotificationController.instance.CancelNotifications();
		}
		StartX = XStartPos;
		StartY += YButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Reg Device For Push Notif. "))
		{
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Show Notification Banner"))
		{
			IOSNotificationController.instance.ShowNotificationBanner("Title", "Message");
		}
	}

	private void OnTokenReived(CEvent e)
	{
		IOSNotificationDeviceToken iOSNotificationDeviceToken = e.data as IOSNotificationDeviceToken;
		Debug.Log("OnTokenReived");
		Debug.Log(iOSNotificationDeviceToken.tokenString);
		IOSDialog.Create("OnTokenReived", iOSNotificationDeviceToken.tokenString);
		IOSNotificationController.instance.removeEventListener("device_token_received", OnTokenReived);
	}
}
