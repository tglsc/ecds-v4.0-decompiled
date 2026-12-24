using System;
using System.Collections.Generic;
using UnityEngine;

public class GameCenterManager : MonoBehaviour
{
	public const string GAME_CENTER_PLAYER_AUTHENTICATED = "game_center_player_authenticated";

	public const string GAME_CENTER_PLAYER_AUTHENTIFICATION_FAILED = "game_center_player_authentification_failed";

	public const string GAME_CENTER_ACHIEVEMENTS_RESET = "game_center_achievements_reset";

	public const string GAME_CENTER_ACHIEVEMENTS_LOADED = "game_center_achievements_loaded";

	public const string GAME_CENTER_LEADER_BOARD_SCORE_LOADED = "game_center_leader_board_score_loaded";

	public const string GAME_CENTER_LEADER_BOARD_SCORE_LIST_LOADED = "game_center_leader_board_score_list_loaded";

	public const string GAME_CENTER_LEADER_BOARD_SCORE_LIST_FAILED_TO_LOADED = "game_center_leader_board_score_list_failed_to_loaded";

	public const string GAME_CENTER_ACHIEVEMENT_PROGRESS = "game_center_achievement_progress";

	public const string GAME_CENTER_USER_INFO_LOADED = "game_center_user_info_loaded";

	public const string GAME_CENTER_USER_INFO_FAILED_TO_LOAD = "game_center_user_info_failed_to_load";

	public const string GAME_CENTER_FRIEND_LIST_LOADED = "game_center_friend_list_loaded";

	public const string GAME_CENTER_FRIEND_LIST_FAILED_TO_LOAD = "game_center_friend_list_failed_to_load";

	private static bool _IsInited = false;

	private static bool _IsPlayerAuthed = false;

	private static List<AchievementTemplate> _achievements = new List<AchievementTemplate>();

	private static EventDispatcherBase _dispatcher = new EventDispatcherBase();

	private static Dictionary<string, GCLeaderBoard> _leaderboards = new Dictionary<string, GCLeaderBoard>();

	private static Dictionary<string, GameCenterPlayerTemplate> _players = new Dictionary<string, GameCenterPlayerTemplate>();

	private static List<string> _friendsList = new List<string>();

	private static GameCenterPlayerTemplate _player = null;

	public static List<AchievementTemplate> achievements => _achievements;

	public static Dictionary<string, GameCenterPlayerTemplate> players => _players;

	public static EventDispatcherBase dispatcher => _dispatcher;

	public static GameCenterPlayerTemplate player => _player;

	public static bool IsInited => _IsInited;

	public static bool IsPlayerAuthed => _IsPlayerAuthed;

	public static List<string> friendsList => _friendsList;

	public static void init()
	{
		if (!_IsInited)
		{
			_IsInited = true;
			GameObject gameObject = new GameObject("GameCenterManager");
			gameObject.AddComponent<GameCenterManager>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	public static void registerAchievement(string achievemenId)
	{
		bool flag = false;
		foreach (AchievementTemplate achievement in _achievements)
		{
			if (achievement.id.Equals(achievemenId))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			AchievementTemplate achievementTemplate = new AchievementTemplate();
			achievementTemplate.id = achievemenId;
			achievementTemplate.progress = 0f;
			_achievements.Add(achievementTemplate);
		}
	}

	public static void showLeaderBoard(string leaderBoradrId)
	{
		showLeaderBoard(leaderBoradrId, GCBoardTimeSpan.ALL_TIME);
	}

	public static void showLeaderBoard(string leaderBoradrId, GCBoardTimeSpan timeSpan)
	{
	}

	public static void showLeaderBoards()
	{
	}

	public static void reportScore(int score, string leaderBoradrId)
	{
	}

	public static void RetrieveFriends()
	{
	}

	public static void getScore(string leaderBoradrId, GCBoardTimeSpan timeSpan = GCBoardTimeSpan.ALL_TIME, GCCollectionType collection = GCCollectionType.FRIENDS)
	{
	}

	public static void loadScore(string leaderBoradrId, int from, int to, GCBoardTimeSpan timeSpan = GCBoardTimeSpan.ALL_TIME, GCCollectionType collection = GCCollectionType.FRIENDS)
	{
	}

	public static void issueLeaderboardChallenge(string leaderBoradrId, string message, string playerId)
	{
	}

	public static void issueLeaderboardChallenge(string leaderBoradrId, string message, string[] playerIds)
	{
	}

	public static void issueAchievementChallenge(string leaderBoradrId, string message, string playerId)
	{
	}

	public static void issueAchievementChallenge(string leaderBoradrId, string message, string[] playerIds)
	{
	}

	public static void showAchievements()
	{
	}

	public static void resetAchievements()
	{
	}

	public static void submitAchievement(float percent, string achievementId)
	{
		submitAchievement(percent, achievementId, isCompleteNotification: true);
	}

	public static void submitAchievement(float percent, string achievementId, bool isCompleteNotification)
	{
	}

	public static void loadUsersData(string[] UIDs)
	{
	}

	public static float getAchievementProgress(string id)
	{
		float result = 0f;
		foreach (AchievementTemplate achievement in _achievements)
		{
			if (achievement.id == id)
			{
				return achievement.progress;
			}
		}
		return result;
	}

	public static GCLeaderBoard GetLeaderBoard(string id)
	{
		if (_leaderboards.ContainsKey(id))
		{
			return _leaderboards[id];
		}
		return null;
	}

	public static GameCenterPlayerTemplate GetPlayerById(string playerID)
	{
		if (_players.ContainsKey(playerID))
		{
			return _players[playerID];
		}
		return null;
	}

	private void onLeaderBoardScore(string array)
	{
		string[] array2 = array.Split(","[0]);
		LeaderBoardScoreData leaderBoardScoreData = new LeaderBoardScoreData();
		leaderBoardScoreData.leaderBoardId = array2[0];
		leaderBoardScoreData.leaderBoardScore = array2[1];
		leaderBoardScoreData.rank = array2[2];
		dispatcher.dispatch("game_center_leader_board_score_loaded", leaderBoardScoreData);
	}

	private void onLeaderBoardScoreListLoaded(string array)
	{
		string[] array2 = array.Split(","[0]);
		string text = array2[0];
		GCBoardTimeSpan gCBoardTimeSpan = (GCBoardTimeSpan)Convert.ToInt32(array2[1]);
		GCCollectionType gCCollectionType = (GCCollectionType)Convert.ToInt32(array2[2]);
		GCLeaderBoard gCLeaderBoard;
		if (_leaderboards.ContainsKey(text))
		{
			gCLeaderBoard = _leaderboards[text];
		}
		else
		{
			gCLeaderBoard = new GCLeaderBoard(text);
			_leaderboards.Add(text, gCLeaderBoard);
		}
		for (int i = 3; i < array2.Length; i += 3)
		{
			string text2 = array2[i];
			string vScore = array2[i + 1];
			int num = Convert.ToInt32(array2[i + 2]);
			GCScore s = new GCScore(vScore, num, gCBoardTimeSpan, gCCollectionType, text, text2);
			gCLeaderBoard.UpdateScore(s);
			if (player != null && player.playerId.Equals(text2))
			{
				gCLeaderBoard.UpdateCurrentPlayerRank(num, gCBoardTimeSpan, gCCollectionType);
			}
		}
		dispatcher.dispatch("game_center_leader_board_score_list_loaded");
	}

	private void onLeaderBoardScoreListLoadFailed(string array)
	{
		dispatcher.dispatch("game_center_leader_board_score_list_failed_to_loaded");
	}

	private void onAchievementsReset(string array)
	{
		dispatcher.dispatch("game_center_achievements_reset");
	}

	private void onAchievementProgressChanged(string array)
	{
		string[] array2 = array.Split(","[0]);
		AchievementTemplate achievementTemplate = new AchievementTemplate();
		achievementTemplate.id = array2[0];
		achievementTemplate.progress = Convert.ToSingle(array2[1]);
		submitAchievement(achievementTemplate);
		dispatcher.dispatch("game_center_achievement_progress", achievementTemplate);
	}

	private void onAchievementsLoaded(string array)
	{
		if (array.Equals(string.Empty))
		{
			dispatcher.dispatch("game_center_achievements_loaded");
			return;
		}
		string[] array2 = array.Split(","[0]);
		for (int i = 0; i < array2.Length; i += 2)
		{
			AchievementTemplate achievementTemplate = new AchievementTemplate();
			achievementTemplate.id = array2[i];
			achievementTemplate.progress = Convert.ToSingle(array2[i + 1]);
			submitAchievement(achievementTemplate);
		}
		dispatcher.dispatch("game_center_achievements_loaded");
	}

	private void onAuthenticateLocalPlayer(string array)
	{
		string[] array2 = array.Split(","[0]);
		_player = new GameCenterPlayerTemplate(array2[0], array2[1], array2[2]);
		_IsPlayerAuthed = true;
		dispatcher.dispatch("game_center_player_authenticated");
	}

	private void onAuthenticationFailed(string array)
	{
		_IsPlayerAuthed = false;
		dispatcher.dispatch("game_center_player_authentification_failed");
	}

	private void onUserInfoLoaded(string array)
	{
		string[] array2 = array.Split(","[0]);
		string text = array2[0];
		string pName = array2[3];
		string pAlias = array2[2];
		string avatar = array2[1];
		GameCenterPlayerTemplate gameCenterPlayerTemplate = new GameCenterPlayerTemplate(text, pName, pAlias);
		gameCenterPlayerTemplate.SetAvatar(avatar);
		_players.Add(text, gameCenterPlayerTemplate);
		if (gameCenterPlayerTemplate.playerId == _player.playerId)
		{
			_player = gameCenterPlayerTemplate;
		}
		dispatcher.dispatch("game_center_user_info_loaded");
	}

	private void onUserInfoLoadFailed(string playerId)
	{
		dispatcher.dispatch("game_center_user_info_failed_to_load", playerId);
	}

	private void onFriendListLoaded(string data)
	{
		string[] array = data.Split("|"[0]);
		for (int i = 0; i < array.Length; i++)
		{
			_friendsList.Add(array[i]);
		}
		Debug.Log("Friends list loaded, total friends: " + _friendsList.Count);
		dispatcher.dispatch("game_center_friend_list_loaded");
	}

	private void onFriendListFailedToLoad(string data)
	{
		dispatcher.dispatch("game_center_friend_list_failed_to_load");
	}

	private void submitAchievement(AchievementTemplate tpl)
	{
		bool flag = false;
		foreach (AchievementTemplate achievement in _achievements)
		{
			if (achievement.id.Equals(tpl.id))
			{
				flag = true;
				achievement.progress = tpl.progress;
			}
		}
		if (!flag)
		{
			_achievements.Add(tpl);
		}
	}
}
