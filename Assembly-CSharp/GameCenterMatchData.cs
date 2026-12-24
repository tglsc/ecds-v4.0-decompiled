using System.Collections.Generic;

public class GameCenterMatchData
{
	private List<string> _playerIDs = new List<string>();

	public List<string> playerIDs => _playerIDs;

	public GameCenterMatchData(List<string> ids)
	{
		_playerIDs = ids;
	}
}
