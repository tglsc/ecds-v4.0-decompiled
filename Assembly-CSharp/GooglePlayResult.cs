using System;

public class GooglePlayResult
{
	private GooglePlayResponceCode _response;

	private string _message;

	public string leaderboardId = string.Empty;

	public string achievementId = string.Empty;

	public GooglePlayResponceCode response => _response;

	public string message => _message;

	public bool isSuccess => _response == GooglePlayResponceCode.STATUS_OK;

	public bool isFailure => !isSuccess;

	public GooglePlayResult(string code)
	{
		_response = PlayServiceUtil.GetGPCodeFromInt(Convert.ToInt32(code));
		_message = _response.ToString();
	}
}
