using UnityEngine;

public class LbCustomGUIExample : MonoBehaviour
{
	private string leaderBoardId = "your.leaderbord2.id.here";

	public int hiScore = 100;

	public GUIStyle headerStyle;

	public GUIStyle boardStyle;

	private GCLeaderBoard loadedLeaderBoard;

	private GCCollectionType diplayCollection;

	private void Awake()
	{
		GameCenterManager.dispatcher.addEventListener("game_center_player_authenticated", OnAuth);
		GameCenterManager.dispatcher.addEventListener("game_center_player_authentification_failed", OnAuthFailed);
		GameCenterManager.dispatcher.addEventListener("game_center_leader_board_score_list_loaded", OnScoreListLoaded);
		GameCenterManager.init();
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(10f, 20f, 400f, 40f), "Custom Leader Board GUI Example", headerStyle);
		if (GUI.Button(new Rect(400f, 10f, 150f, 50f), "Load Friends Scores"))
		{
			GameCenterManager.loadScore(leaderBoardId, 1, 10);
		}
		if (GUI.Button(new Rect(600f, 10f, 150f, 50f), "Load Global Scores"))
		{
			GameCenterManager.loadScore(leaderBoardId, 1, 10, GCBoardTimeSpan.ALL_TIME, GCCollectionType.GLOBAL);
		}
		Color color = GUI.color;
		if (diplayCollection == GCCollectionType.GLOBAL)
		{
			GUI.color = Color.green;
		}
		if (GUI.Button(new Rect(800f, 10f, 170f, 50f), "Displying Global Scores"))
		{
			diplayCollection = GCCollectionType.GLOBAL;
		}
		GUI.color = color;
		if (diplayCollection == GCCollectionType.FRIENDS)
		{
			GUI.color = Color.green;
		}
		if (GUI.Button(new Rect(800f, 70f, 170f, 50f), "Displying Friends Scores"))
		{
			diplayCollection = GCCollectionType.FRIENDS;
		}
		GUI.color = color;
		GUI.Label(new Rect(10f, 90f, 100f, 40f), "rank", boardStyle);
		GUI.Label(new Rect(100f, 90f, 100f, 40f), "score", boardStyle);
		GUI.Label(new Rect(200f, 90f, 100f, 40f), "playerId", boardStyle);
		GUI.Label(new Rect(400f, 90f, 100f, 40f), "name ", boardStyle);
		GUI.Label(new Rect(550f, 90f, 100f, 40f), "avatar ", boardStyle);
		if (loadedLeaderBoard == null)
		{
			return;
		}
		for (int i = 1; i < 10; i++)
		{
			GCScore score = loadedLeaderBoard.GetScore(i, GCBoardTimeSpan.ALL_TIME, diplayCollection);
			if (score == null)
			{
				continue;
			}
			GUI.Label(new Rect(10f, 90 + 70 * i, 100f, 40f), i.ToString(), boardStyle);
			GUI.Label(new Rect(100f, 90 + 70 * i, 100f, 40f), score.GetIntScore().ToString(), boardStyle);
			GUI.Label(new Rect(200f, 90 + 70 * i, 100f, 40f), score.playerId, boardStyle);
			GameCenterPlayerTemplate playerById = GameCenterManager.GetPlayerById(score.playerId);
			if (playerById != null)
			{
				GUI.Label(new Rect(400f, 90 + 70 * i, 100f, 40f), playerById.alias, boardStyle);
				if (playerById.avatar != null)
				{
					GUI.DrawTexture(new Rect(550f, 75 + 70 * i, 50f, 50f), playerById.avatar);
				}
				else
				{
					GUI.Label(new Rect(550f, 90 + 70 * i, 100f, 40f), "no photo ", boardStyle);
				}
			}
			if (GUI.Button(new Rect(650f, 90 + 70 * i, 100f, 30f), "Chalange"))
			{
				GameCenterManager.issueLeaderboardChallenge(leaderBoardId, "Your message here", score.playerId);
			}
		}
	}

	private void OnScoreListLoaded()
	{
		Debug.Log("Scores loaded");
		loadedLeaderBoard = GameCenterManager.GetLeaderBoard(leaderBoardId);
	}

	private void OnAuth()
	{
		IOSNativePopUpManager.showMessage("Player Authed ", "ID: " + GameCenterManager.player.playerId + "\nName: " + GameCenterManager.player.displayName);
	}

	private void OnAuthFailed()
	{
		IOSNativePopUpManager.showMessage("Game Cneter ", "Player auntification failed");
	}
}
