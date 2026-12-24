using System.Collections.Generic;

public class ScoreCollection
{
	public Dictionary<int, GCScore> AllTimeScores = new Dictionary<int, GCScore>();

	public Dictionary<int, GCScore> WeekScores = new Dictionary<int, GCScore>();

	public Dictionary<int, GCScore> TodayScores = new Dictionary<int, GCScore>();
}
