using UnityEngine;

public class GameCenterExample : BaseIOSFeaturePreview
{
	public int hiScore = 100;

	private string leaderBoardId = "your.leaderbord1.id.here";

	private string leaderBoardId2 = "your.leaderbord2.id.here";

	private string TEST_ACHIEVEMENT_1_ID = "your.achievement.id1.here";

	private string TEST_ACHIEVEMENT_2_ID = "your.achievement.id2.here";

	private static bool IsInited;

	private void Awake()
	{
		if (!IsInited)
		{
			GameCenterManager.registerAchievement(TEST_ACHIEVEMENT_1_ID);
			GameCenterManager.registerAchievement(TEST_ACHIEVEMENT_2_ID);
			GameCenterManager.dispatcher.addEventListener("game_center_achievements_loaded", OnAchievementsLoaded);
			GameCenterManager.dispatcher.addEventListener("game_center_achievement_progress", OnAchievementProgress);
			GameCenterManager.dispatcher.addEventListener("game_center_achievements_reset", OnAchievementsReset);
			GameCenterManager.dispatcher.addEventListener("game_center_leader_board_score_loaded", OnLeaderBoarScoreLoaded);
			GameCenterManager.dispatcher.addEventListener("game_center_player_authenticated", OnAuth);
			GameCenterManager.dispatcher.addEventListener("game_center_player_authentification_failed", OnAuthFailed);
			GameCenterManager.init();
			IsInited = true;
		}
	}

	private void OnGUI()
	{
		UpdateToStartPos();
		if (GameCenterManager.player != null)
		{
			GUI.Label(new Rect(100f, 10f, Screen.width, 40f), "ID: " + GameCenterManager.player.playerId);
			GUI.Label(new Rect(100f, 20f, Screen.width, 40f), "Name: " + GameCenterManager.player.displayName);
			GUI.Label(new Rect(100f, 30f, Screen.width, 40f), "Alias: " + GameCenterManager.player.alias);
			if (GameCenterManager.player.avatar != null)
			{
				GUI.DrawTexture(new Rect(10f, 10f, 75f, 75f), GameCenterManager.player.avatar);
			}
		}
		StartY += YLableStep;
		StartY += YLableStep;
		StartY += YLableStep;
		GUI.Label(new Rect(StartX, StartY, Screen.width, 40f), "GameCneter Leaderboards", style);
		StartY += YLableStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Show Leaderboards"))
		{
			GameCenterManager.showLeaderBoards();
		}
		StartY += YButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Show Leader Board1"))
		{
			GameCenterManager.showLeaderBoard(leaderBoardId);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Report Score LB 1"))
		{
			hiScore++;
			GameCenterManager.reportScore(hiScore, leaderBoardId);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Get Score LB 1"))
		{
			GameCenterManager.getScore(leaderBoardId);
		}
		StartX = XStartPos;
		StartY += YButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Show Leader Board2"))
		{
			GameCenterManager.showLeaderBoard(leaderBoardId2);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Show Leader Board2 Today"))
		{
			GameCenterManager.showLeaderBoard(leaderBoardId2, GCBoardTimeSpan.TODAY);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Report Score LB2"))
		{
			hiScore++;
			GameCenterManager.reportScore(hiScore, leaderBoardId2);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Get Score LB 2"))
		{
			GameCenterManager.getScore(leaderBoardId2);
		}
		StartX = XStartPos;
		StartY += YButtonStep;
		StartY += YLableStep;
		GUI.Label(new Rect(StartX, StartY, Screen.width, 40f), "GameCneter Achievements", style);
		StartY += YLableStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Show Achievements"))
		{
			GameCenterManager.showAchievements();
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Reset Achievements"))
		{
			GameCenterManager.resetAchievements();
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Submit Achievements1"))
		{
			GameCenterManager.submitAchievement(GameCenterManager.getAchievementProgress(TEST_ACHIEVEMENT_1_ID) + 2.432f, TEST_ACHIEVEMENT_1_ID);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Submit Achievements2"))
		{
			GameCenterManager.submitAchievement(88.66f, TEST_ACHIEVEMENT_2_ID, isCompleteNotification: false);
		}
	}

	private void OnAchievementsLoaded()
	{
		Debug.Log("Achievemnts was loaded from IOS Game Center");
		foreach (AchievementTemplate achievement in GameCenterManager.achievements)
		{
			Debug.Log(achievement.id + ":  " + achievement.progress);
		}
	}

	private void OnAchievementsReset()
	{
		Debug.Log("All  Achievemnts was reseted");
	}

	private void OnAchievementProgress(CEvent e)
	{
		Debug.Log("OnAchievementProgress");
		AchievementTemplate achievementTemplate = e.data as AchievementTemplate;
		Debug.Log(achievementTemplate.id + ":  " + achievementTemplate.progress);
	}

	private void OnLeaderBoarScoreLoaded(CEvent e)
	{
		LeaderBoardScoreData leaderBoardScoreData = e.data as LeaderBoardScoreData;
		IOSNativePopUpManager.showMessage("Leader Board " + leaderBoardScoreData.leaderBoardId, "Score: " + leaderBoardScoreData.leaderBoardScore + "\nRank:" + leaderBoardScoreData.GetRank());
	}

	private void OnAuth()
	{
		IOSNativePopUpManager.showMessage("Player Authed ", "ID: " + GameCenterManager.player.playerId + "\nAlias: " + GameCenterManager.player.alias);
	}

	private void OnAuthFailed()
	{
		IOSNativePopUpManager.showMessage("Game Cneter ", "Player auntification failed");
	}
}
