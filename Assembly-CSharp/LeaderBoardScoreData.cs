using System;

public class LeaderBoardScoreData
{
	public string leaderBoardId;

	public string rank;

	public string leaderBoardScore;

	public float GetFloatScore()
	{
		return Convert.ToSingle(leaderBoardScore);
	}

	public int GetIntScore()
	{
		return Convert.ToInt32(leaderBoardScore);
	}

	public int GetRank()
	{
		return Convert.ToInt32(rank);
	}
}
