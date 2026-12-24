using System.Collections;
using UnityEngine;

public class LevelZone : MonoBehaviour
{
	public enum StatusLevel
	{
		Unloaded = 1,
		Loaded = 2,
		Loading = 3,
		DontTouch = -1
	}

	public string nameSceneZone;

	public string[] childsZones;

	public Manager.ZoneActive zone;

	public Transform spawnTransformZone;

	public StatusLevel statusLevel;

	public bool needInstall;

	public bool needMiniLoading;

	public InfoWorkshop[] infoWorkshopArray;

	private bool alreadyInstalled
	{
		get
		{
			return SettingsManager.GetBool("key" + nameSceneZone + "installed", defaultValue: false);
		}
		set
		{
			SettingsManager.SetBool("key" + nameSceneZone + "installed", value);
		}
	}

	public bool isLoaded => statusLevel == StatusLevel.Loaded;

	public bool isLoading => statusLevel == StatusLevel.Loading;

	public bool isUnloaded => statusLevel == StatusLevel.Unloaded;

	public void ForceLoadLevel()
	{
		statusLevel = StatusLevel.Loaded;
		if (zone != 0)
		{
			MySingleton<Manager>.Instance.levelZone = this;
		}
		Application.LoadLevelAdditive(nameSceneZone);
	}

	public void ForceUnloadLevel()
	{
		UnloadZone();
	}

	public static void UnloadAllZones(LevelZone[] allZones)
	{
		foreach (LevelZone levelZone in allZones)
		{
			levelZone.UnloadZone();
		}
	}

	public void ProcessTriggerEvent(LevelZoneTrigger zone, Collider other, bool isTriggerEnter)
	{
		if (other.CompareTag("Player") || other.CompareTag("Car"))
		{
			if (isLoading && zone.isTriggerForLimitLoadingZone && isTriggerEnter)
			{
				StartCoroutine(WaitingLoadingZone());
			}
			else if (isUnloaded && !isLoading && zone.isTriggerForLoad && isTriggerEnter)
			{
				StartCoroutine(LoadZone());
			}
			else if (isLoaded && zone.isTriggerForUnload && !isTriggerEnter)
			{
				UnloadZone();
			}
		}
	}

	private IEnumerator WaitingLoadingZone()
	{
		MySingleton<Manager>.Instance.gameLogic.guiLogic.HideHUD();
		Time.timeScale = 0f;
		while (isLoading)
		{
			yield return StartCoroutine(CoroutineUtil.WaitForRealSeconds(0.15f));
		}
		Time.timeScale = 1f;
		MySingleton<Manager>.Instance.guiGameLogic.ShowHUD();
	}

	private void UnloadZone()
	{
		GameObject gameObject = GameObject.Find(nameSceneZone);
		if ((bool)gameObject)
		{
			if (childsZones != null && childsZones.Length > 0)
			{
				string[] array = childsZones;
				foreach (string text in array)
				{
					GameObject gameObject2 = GameObject.Find(text);
					if ((bool)gameObject2)
					{
						Object.Destroy(gameObject2);
					}
				}
			}
			Object.Destroy(gameObject);
			statusLevel = StatusLevel.Unloaded;
			Resources.UnloadUnusedAssets();
		}
		else if (Debug.isDebugBuild)
		{
			Debug.LogError("Se ha intentado descargar la zona" + nameSceneZone + " que no se ha encontrado en la escena");
		}
	}

	private IEnumerator LoadZone()
	{
		statusLevel = StatusLevel.Loading;
		if (Debug.isDebugBuild)
		{
			Debug.Log(nameSceneZone + "-Starting Load");
		}
		if (zone != 0)
		{
			MySingleton<Manager>.Instance.levelZone = this;
		}
		if (needInstall && !alreadyInstalled)
		{
			MySingleton<Manager>.Instance.gameLogic.guiLogic.ShowChangeZonePanel();
			yield return null;
			MySingleton<Manager>.Instance.gameLogic.ResetCarInput();
			yield return null;
			Application.LoadLevelAdditive(nameSceneZone);
			statusLevel = StatusLevel.Loaded;
			yield return null;
			alreadyInstalled = true;
			MySingleton<Manager>.Instance.gameLogic.ResetCarInput();
			yield return null;
			MySingleton<Manager>.Instance.gameLogic.guiLogic.ShowHUD();
			yield break;
		}
		if (Debug.isDebugBuild)
		{
		}
		AsyncOperation lAsync = Application.LoadLevelAdditiveAsync(nameSceneZone);
		if (needMiniLoading)
		{
			MySingleton<Manager>.Instance.gameLogic.guiLogic.ShowMiniLoading();
		}
		yield return null;
		while (!lAsync.isDone)
		{
			yield return StartCoroutine(CoroutineUtil.WaitForRealSeconds(0.15f));
		}
		if (needMiniLoading)
		{
			MySingleton<Manager>.Instance.gameLogic.guiLogic.HideMiniLoading();
		}
		yield return null;
		statusLevel = StatusLevel.Loaded;
		yield return lAsync;
	}
}
