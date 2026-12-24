using System.Collections.Generic;
using UnityEngine;

public class PTPGameController : MonoBehaviour
{
	public GameObject pref;

	private DisconnectButton d;

	private ConectionButton b;

	private ClickManager m;

	public static PTPGameController instance;

	private List<GameObject> spheres = new List<GameObject>();

	private void Awake()
	{
		instance = this;
		GameCenterManager.dispatcher.addEventListener("game_center_player_authenticated", OnPlayerAuth);
		GameCenterManager.init();
		b = base.gameObject.AddComponent<ConectionButton>();
		b.enabled = false;
		d = base.gameObject.AddComponent<DisconnectButton>();
		d.enabled = false;
		m = base.gameObject.GetComponent<ClickManager>();
		m.enabled = false;
		GameCenterMultiplayer.instance.addEventListener("player_disconnected", OnGCPlayerDisconnected);
		GameCenterMultiplayer.instance.addEventListener("match_started", OnGCMatchStart);
	}

	public void createRedSphere(Vector3 pos)
	{
		GameObject gameObject = Object.Instantiate(pref) as GameObject;
		gameObject.transform.position = pos;
		gameObject.renderer.enabled = true;
		gameObject.renderer.material = new Material(gameObject.renderer.material);
		gameObject.renderer.material.color = Color.red;
		spheres.Add(gameObject);
	}

	public void createGreenSphere(Vector3 pos)
	{
		GameObject gameObject = Object.Instantiate(pref) as GameObject;
		gameObject.transform.position = pos;
		gameObject.renderer.enabled = true;
		gameObject.renderer.material = new Material(gameObject.renderer.material);
		gameObject.renderer.material.color = Color.green;
		spheres.Add(gameObject);
	}

	private void OnPlayerAuth()
	{
		IOSNativePopUpManager.showMessage("Player Authed ", "ID: " + GameCenterManager.player.playerId + "\nName: " + GameCenterManager.player.displayName);
		cleanUpScene();
	}

	private void OnGCPlayerDisconnected(CEvent e)
	{
		IOSNativePopUpManager.showMessage("Disconnect", "Game finished");
		cleanUpScene();
	}

	private void OnGCMatchStart(CEvent e)
	{
		GameCenterMatchData gameCenterMatchData = e.data as GameCenterMatchData;
		IOSNativePopUpManager.showMessage("OnMatchStart", "let's playe now \n  Other player count: " + gameCenterMatchData.playerIDs.Count);
		m.enabled = true;
		b.enabled = false;
		d.enabled = true;
	}

	private void cleanUpScene()
	{
		b.enabled = true;
		m.enabled = false;
		d.enabled = false;
		foreach (GameObject sphere in spheres)
		{
			Object.Destroy(sphere);
		}
		spheres.Clear();
	}
}
