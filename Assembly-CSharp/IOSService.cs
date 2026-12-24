using UnityEngine;

public class IOSService : MonoBehaviour
{
	private string leaderBoardId = "com.aim.taxicity.mostmoney";

	private static bool IsInited;

	private void Awake()
	{
		if (!IsInited)
		{
			GameCenterManager.dispatcher.addEventListener("game_center_leader_board_score_loaded", OnLeaderBoarScoreLoaded);
			GameCenterManager.dispatcher.addEventListener("game_center_player_authenticated", OnAuth);
			GameCenterManager.dispatcher.addEventListener("game_center_player_authentification_failed", OnAuthFailed);
			GameCenterManager.init();
			IsInited = true;
		}
	}

	private void OnLeaderBoarScoreLoaded(CEvent e)
	{
		LeaderBoardScoreData leaderBoardScoreData = e.data as LeaderBoardScoreData;
		IOSNativePopUpManager.showMessage("Leader Board " + leaderBoardScoreData.leaderBoardId, "Score: " + leaderBoardScoreData.leaderBoardScore + "\nRank:" + leaderBoardScoreData.GetRank());
	}

	private void OnAuth()
	{
	}

	private void OnAuthFailed()
	{
		IOSNativePopUpManager.showMessage("Game Center", "Authentication failed");
	}

	public void ShowLeaderBoard()
	{
		GameCenterManager.showLeaderBoard(leaderBoardId);
	}

	public void SubmitScore(int score)
	{
		GameCenterManager.reportScore(score, leaderBoardId);
	}
}
