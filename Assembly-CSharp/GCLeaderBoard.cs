using System.Collections.Generic;

public class GCLeaderBoard
{
	public ScoreCollection SocsialCollection = new ScoreCollection();

	public ScoreCollection GlobalCollection = new ScoreCollection();

	public Dictionary<string, int> currentPlayerRank = new Dictionary<string, int>();

	private string _id;

	public string id => _id;

	public GCLeaderBoard(string leaderBoardId)
	{
		_id = leaderBoardId;
	}

	public GCScore GetCurrentPlayerScore(GCBoardTimeSpan timeSpan, GCCollectionType collection)
	{
		string key = timeSpan.ToString() + "_" + collection;
		if (currentPlayerRank.ContainsKey(key))
		{
			int rank = currentPlayerRank[key];
			return GetScore(rank, timeSpan, collection);
		}
		return null;
	}

	public void UpdateCurrentPlayerRank(int rank, GCBoardTimeSpan timeSpan, GCCollectionType collection)
	{
		string key = timeSpan.ToString() + "_" + collection;
		if (currentPlayerRank.ContainsKey(key))
		{
			currentPlayerRank[key] = rank;
		}
		else
		{
			currentPlayerRank.Add(key, rank);
		}
	}

	public GCScore GetScore(int rank, GCBoardTimeSpan scope, GCCollectionType collection)
	{
		ScoreCollection scoreCollection = GlobalCollection;
		switch (collection)
		{
		case GCCollectionType.GLOBAL:
			scoreCollection = GlobalCollection;
			break;
		case GCCollectionType.FRIENDS:
			scoreCollection = SocsialCollection;
			break;
		}
		Dictionary<int, GCScore> dictionary = scoreCollection.AllTimeScores;
		switch (scope)
		{
		case GCBoardTimeSpan.ALL_TIME:
			dictionary = scoreCollection.AllTimeScores;
			break;
		case GCBoardTimeSpan.TODAY:
			dictionary = scoreCollection.TodayScores;
			break;
		case GCBoardTimeSpan.WEEK:
			dictionary = scoreCollection.WeekScores;
			break;
		}
		if (dictionary.ContainsKey(rank))
		{
			return dictionary[rank];
		}
		return null;
	}

	public void UpdateScore(GCScore s)
	{
		ScoreCollection scoreCollection = GlobalCollection;
		switch (s.collection)
		{
		case GCCollectionType.GLOBAL:
			scoreCollection = GlobalCollection;
			break;
		case GCCollectionType.FRIENDS:
			scoreCollection = SocsialCollection;
			break;
		}
		Dictionary<int, GCScore> dictionary = scoreCollection.AllTimeScores;
		switch (s.timeSpan)
		{
		case GCBoardTimeSpan.ALL_TIME:
			dictionary = scoreCollection.AllTimeScores;
			break;
		case GCBoardTimeSpan.TODAY:
			dictionary = scoreCollection.TodayScores;
			break;
		case GCBoardTimeSpan.WEEK:
			dictionary = scoreCollection.WeekScores;
			break;
		}
		if (dictionary.ContainsKey(s.GetRank()))
		{
			dictionary[s.GetRank()] = s;
		}
		else
		{
			dictionary.Add(s.GetRank(), s);
		}
	}
}
