using System;
using UnityEngine;

public class JSHelper : MonoBehaviour
{
	private string leaderBoardId = "your.leaderbord1.id.here";

	private string TEST_ACHIEVEMENT_1_ID = "your.achievement.id1.here";

	private string TEST_ACHIEVEMENT_2_ID = "your.achievement.id2.here";

	private void InitGameCneter()
	{
		GameCenterManager.registerAchievement(TEST_ACHIEVEMENT_1_ID);
		GameCenterManager.registerAchievement(TEST_ACHIEVEMENT_2_ID);
		GameCenterManager.dispatcher.addEventListener("game_center_achievements_loaded", OnAchievementsLoaded);
		GameCenterManager.dispatcher.addEventListener("game_center_achievement_progress", OnAchievementProgress);
		GameCenterManager.dispatcher.addEventListener("game_center_achievements_reset", OnAchievementsReset);
		GameCenterManager.dispatcher.addEventListener("game_center_leader_board_score_loaded", OnLeaderBoarScoreLoaded);
		GameCenterManager.dispatcher.addEventListener("game_center_player_authenticated", OnAuth);
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		GameCenterManager.init();
		Debug.Log("InitGameCneter");
	}

	private void SubmitScore(int val)
	{
		Debug.Log("SubmitScore");
		GameCenterManager.reportScore(val, leaderBoardId);
	}

	private void SubmitAchievement(string data)
	{
		string[] array = data.Split("|"[0]);
		float percent = Convert.ToSingle(array[0]);
		string text = array[1];
		Debug.Log("SubmitAchievement: " + text + "  " + percent);
		GameCenterManager.submitAchievement(percent, text);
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
		IOSNativePopUpManager.showMessage("Leader Board " + leaderBoardScoreData.leaderBoardId, "Score: " + leaderBoardScoreData.leaderBoardScore);
	}

	private void OnAuth()
	{
		IOSNativePopUpManager.showMessage("Player Authed ", "ID: " + GameCenterManager.player.playerId + "\nName: " + GameCenterManager.player.displayName);
	}
}
