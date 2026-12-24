using System;

public class GCScore
{
	private int _rank;

	private string _score;

	private string _playerId;

	private string _leaderboardId;

	private GCCollectionType _collection;

	private GCBoardTimeSpan _timeSpan;

	public int rank => _rank;

	public string score => _score;

	public string playerId => _playerId;

	public string leaderboardId => _leaderboardId;

	public GCCollectionType collection => _collection;

	public GCBoardTimeSpan timeSpan => _timeSpan;

	public GCScore(string vScore, int vRank, GCBoardTimeSpan vTimeSpan, GCCollectionType sCollection, string lid, string pid)
	{
		_score = vScore;
		_rank = vRank;
		_playerId = pid;
		_leaderboardId = lid;
		_timeSpan = vTimeSpan;
		_collection = sCollection;
	}

	public float GetFloatScore()
	{
		return Convert.ToSingle(_score);
	}

	public int GetIntScore()
	{
		return Convert.ToInt32(_score);
	}

	public int GetRank()
	{
		return rank;
	}
}
