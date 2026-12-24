using System.Collections.Generic;
using UnityEngine;

public class GameCenterMultiplayer : EventDispatcher
{
	public const string PLAYER_CONNECTED = "player_connected";

	public const string PLAYER_DISCONNECTED = "player_disconnected";

	public const string MATCH_STARTED = "match_started";

	public const string DATA_RECEIVED = "data_received";

	private static GameCenterMultiplayer _instance;

	private GameCenterMatchData _match;

	public static GameCenterMultiplayer instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindObjectOfType(typeof(GameCenterMultiplayer)) as GameCenterMultiplayer;
				if (_instance == null)
				{
					_instance = new GameObject("GameCenterMultiplayer").AddComponent<GameCenterMultiplayer>();
				}
			}
			return _instance;
		}
	}

	public GameCenterMatchData match => _match;

	public void FindMatch(int minPlayers, int maxPlayers)
	{
	}

	public void SendDataToAll(byte[] buffer, int sendType)
	{
	}

	public void sendDataToPlayers(byte[] buffer, int sendType, params object[] players)
	{
	}

	public void disconnect()
	{
	}

	private void OnGameCenterPlayerConnected(string playerID)
	{
		dispatch("player_connected", playerID);
	}

	private void OnGameCenterPlayerDisconnected(string playerID)
	{
		dispatch("player_disconnected", playerID);
	}

	private void OnGameCenterMatchStarted(string array)
	{
		string[] array2 = array.Split("|"[0]);
		List<string> list = new List<string>();
		string[] array3 = array2;
		foreach (string text in array3)
		{
			if (text != "endofline")
			{
				list.Add(text);
			}
		}
		_match = new GameCenterMatchData(list);
		dispatch("match_started", _match);
	}

	private void OnMatchDataReceived(string array)
	{
		string[] array2 = array.Split("|"[0]);
		GameCenterDataPackage data = new GameCenterDataPackage(array2[0], array2[1]);
		dispatch("data_received", data);
	}
}
