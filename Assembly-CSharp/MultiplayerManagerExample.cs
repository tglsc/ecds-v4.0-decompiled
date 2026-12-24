using UnityEngine;

public class MultiplayerManagerExample : MonoBehaviour
{
	private void Awake()
	{
		GameCenterManager.init();
		GameCenterMultiplayer.instance.addEventListener("player_connected", OnGCPlayerConnected);
		GameCenterMultiplayer.instance.addEventListener("player_disconnected", OnGCPlayerDisconnected);
		GameCenterMultiplayer.instance.addEventListener("match_started", OnGCMatchStart);
		GameCenterMultiplayer.instance.addEventListener("data_received", OnGCDataReceived);
	}

	private void OnGUI()
	{
	}

	private void OnGCPlayerConnected(CEvent e)
	{
		string text = e.data as string;
		IOSNativePopUpManager.showMessage("Player Connected", "playerid: " + text);
	}

	private void OnGCPlayerDisconnected(CEvent e)
	{
		string text = e.data as string;
		IOSNativePopUpManager.showMessage("Player Disconnected", "playerid: " + text);
	}

	private void OnGCMatchStart(CEvent e)
	{
		GameCenterMatchData gameCenterMatchData = e.data as GameCenterMatchData;
		IOSNativePopUpManager.showMessage("OnMatchStart", "let's playe now \n  Other player count: " + gameCenterMatchData.playerIDs.Count);
	}

	private void OnGCDataReceived(CEvent e)
	{
	}
}
