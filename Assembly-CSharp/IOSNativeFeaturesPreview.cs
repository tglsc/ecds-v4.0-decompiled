using UnityEngine;

public class IOSNativeFeaturesPreview : BaseIOSFeaturePreview
{
	public static IOSNativePreviewBackButton back;

	private void Awake()
	{
		if (back == null)
		{
			back = IOSNativePreviewBackButton.Create();
		}
	}

	private void OnGUI()
	{
		UpdateToStartPos();
		GUI.Label(new Rect(StartX, StartY, Screen.width, 40f), "GameCneter Examples", style);
		StartY += YLableStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Basic Features"))
		{
			Application.LoadLevel("GameCenterGeneral");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Friends Load Example"))
		{
			Application.LoadLevel("FriendsLoadExample");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Custom LeaderBoard GUI"))
		{
			Application.LoadLevel("CustomLeaderBoardGUIExample");
		}
		StartX = XStartPos;
		StartY += YLableStep;
		StartY += YLableStep;
		GUI.Label(new Rect(StartX, StartY, Screen.width, 40f), "Main Features", style);
		StartX = XStartPos;
		StartY += YLableStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Billing"))
		{
			Application.LoadLevel("BillingExample");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "iAd App Network"))
		{
			Application.LoadLevel("iAdExample");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "iAd No Coding Example"))
		{
			Application.LoadLevel("iAdNoCodingExample");
		}
		StartX = XStartPos;
		StartY += YButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "iCloud"))
		{
			Application.LoadLevel("iCloudExampleScene");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Social Posting"))
		{
			Application.LoadLevel("SocialPostingExample");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Local And Push Notifications"))
		{
			Application.LoadLevel("NotificationExample");
		}
		StartX = XStartPos;
		StartY += YLableStep;
		StartY += YLableStep;
		GUI.Label(new Rect(StartX, StartY, Screen.width, 40f), "Networking", style);
		StartX = XStartPos;
		StartY += YLableStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Multiplayer Example"))
		{
			Application.LoadLevel("MultiplayerExampleScene");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "PtP Game Example"))
		{
			Application.LoadLevel("Pear-To-PearGameExample");
		}
		StartX = XStartPos;
		StartY += YLableStep;
		StartY += YLableStep;
		GUI.Label(new Rect(StartX, StartY, Screen.width, 40f), "Additional Features Features", style);
		StartX = XStartPos;
		StartY += YLableStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Native Popups and Events"))
		{
			Application.LoadLevel("PopUpsAndAppEventsHandelt");
		}
	}
}
