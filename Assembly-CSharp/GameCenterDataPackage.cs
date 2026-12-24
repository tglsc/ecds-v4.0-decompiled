using System;
using System.Collections.Generic;

public class GameCenterDataPackage
{
	private string _playerID;

	private byte[] _buffer;

	public string playerID => _playerID;

	public byte[] buffer => _buffer;

	public GameCenterDataPackage(string player, string receivedData)
	{
		_playerID = player;
		string[] array = receivedData.Split(","[0]);
		List<byte> list = new List<byte>();
		string[] array2 = array;
		foreach (string value in array2)
		{
			list.Add(Convert.ToByte(value));
		}
		_buffer = list.ToArray();
	}
}
