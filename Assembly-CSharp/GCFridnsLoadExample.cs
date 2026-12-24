using UnityEngine;

public class GCFridnsLoadExample : MonoBehaviour
{
	private string ChalangeLeadeboard = "your.leaderbord2.id.here";

	private string ChalangeAchivment = "your.achievement.id.here ";

	public GUIStyle headerStyle;

	public GUIStyle boardStyle;

	private bool renderFriendsList;

	private void Awake()
	{
		GameCenterManager.dispatcher.addEventListener("game_center_player_authenticated", OnAuth);
		GameCenterManager.dispatcher.addEventListener("game_center_player_authentification_failed", OnAuthFailed);
		GameCenterManager.dispatcher.addEventListener("game_center_friend_list_loaded", OnFriendListLoaded);
		GameCenterManager.init();
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(10f, 20f, 400f, 40f), "Friend List Load Example", headerStyle);
		if (GUI.Button(new Rect(300f, 10f, 150f, 50f), "Load Friends"))
		{
			GameCenterManager.RetrieveFriends();
		}
		if (!renderFriendsList)
		{
			return;
		}
		if (GUI.Button(new Rect(500f, 10f, 180f, 50f), "Leaberboard Chalange All"))
		{
			GameCenterManager.issueLeaderboardChallenge(ChalangeLeadeboard, "Your message here", GameCenterManager.friendsList.ToArray());
		}
		if (GUI.Button(new Rect(730f, 10f, 180f, 50f), "Achievement Chalange All"))
		{
			GameCenterManager.issueAchievementChallenge(ChalangeAchivment, "Your message here", GameCenterManager.friendsList.ToArray());
		}
		GUI.Label(new Rect(10f, 90f, 100f, 40f), "id", boardStyle);
		GUI.Label(new Rect(150f, 90f, 100f, 40f), "name", boardStyle);
		GUI.Label(new Rect(300f, 90f, 100f, 40f), "avatar ", boardStyle);
		int num = 1;
		foreach (string friends in GameCenterManager.friendsList)
		{
			GameCenterPlayerTemplate playerById = GameCenterManager.GetPlayerById(friends);
			if (playerById != null)
			{
				GUI.Label(new Rect(10f, 90 + 70 * num, 100f, 40f), playerById.playerId, boardStyle);
				GUI.Label(new Rect(150f, 90 + 70 * num, 100f, 40f), playerById.alias, boardStyle);
				if (playerById.avatar != null)
				{
					GUI.DrawTexture(new Rect(300f, 75 + 70 * num, 50f, 50f), playerById.avatar);
				}
				else
				{
					GUI.Label(new Rect(300f, 90 + 70 * num, 100f, 40f), "no photo ", boardStyle);
				}
				if (GUI.Button(new Rect(450f, 90 + 70 * num, 150f, 30f), "Chalange Leaberboard"))
				{
					GameCenterManager.issueLeaderboardChallenge(ChalangeLeadeboard, "Your message here", friends);
				}
				if (GUI.Button(new Rect(650f, 90 + 70 * num, 150f, 30f), "Chalange Achievement"))
				{
					GameCenterManager.issueAchievementChallenge(ChalangeAchivment, "Your message here", friends);
				}
				num++;
			}
		}
	}

	private void OnFriendListLoaded()
	{
		renderFriendsList = true;
	}

	private void OnAuth()
	{
		Debug.Log("Player Authed");
	}

	private void OnAuthFailed()
	{
		IOSNativePopUpManager.showMessage("Game Cneter ", "Player auntification failed");
	}
}
