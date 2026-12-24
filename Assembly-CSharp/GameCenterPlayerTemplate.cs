using System;
using UnityEngine;

public class GameCenterPlayerTemplate
{
	private string _playerId;

	private string _displayName;

	private string _alias;

	private Texture2D _avatar;

	public string playerId => _playerId;

	public string alias => _alias;

	public string displayName => _displayName;

	public Texture2D avatar => _avatar;

	public GameCenterPlayerTemplate(string pId, string pName, string pAlias)
	{
		_playerId = pId;
		_displayName = pName;
		_alias = pAlias;
	}

	public void SetAvatar(string base64String)
	{
		if (base64String.Length != 0)
		{
			byte[] data = Convert.FromBase64String(base64String);
			_avatar = new Texture2D(1, 1);
			_avatar.LoadImage(data);
		}
	}
}
