public class GPScore
{
	private int _rank;

	private int _score;

	private string _playerId;

	private string _leaderboardId;

	private GPCollectionType _collection;

	private GPBoardTimeSpan _timeSpan;

	public int rank => _rank;

	public int score => _score;

	public string playerId => _playerId;

	public string leaderboardId => _leaderboardId;

	public GPCollectionType collection => _collection;

	public GPBoardTimeSpan timeSpan => _timeSpan;

	public GPScore(int vScore, int vRank, GPBoardTimeSpan vTimeSpan, GPCollectionType sCollection, string lid, string pid)
	{
		_score = vScore;
		_rank = vRank;
		_playerId = pid;
		_leaderboardId = lid;
		_timeSpan = vTimeSpan;
		_collection = sCollection;
	}
}
