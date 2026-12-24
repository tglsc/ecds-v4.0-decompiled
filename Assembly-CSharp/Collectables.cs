using System.Collections.Generic;
using UnityEngine;

public class Collectables : MonoBehaviour
{
	public enum CollectableType
	{
		None,
		Baylon,
		Hommer,
		Buhaira,
		Limpeza
	}

	public const string ICON_NAME_BAYLON = "Icon_Baylon";

	public const string ICON_NAME_HOMMER = "Icon_Hommer";

	public const string ICON_NAME_BUHAIRA = "Icon_Buhaira";

	public const string ICON_NAME_LIMPEZA = "Icon_Limpeza";

	private List<InfoCar> infoCarList = new List<InfoCar>();

	public int collectableId;

	public CollectableType collectableType;

	public GUIGameLogic guiGameLogic;

	private bool flagHited;

	public string key => (int)collectableType + ":" + collectableId;

	private void Start()
	{
		Dictionary<CollectableType, List<int>> maxCollectables = MySingleton<Manager>.Instance.stats.maxCollectables;
		if (!maxCollectables.ContainsKey(collectableType))
		{
			List<int> value = new List<int>();
			maxCollectables.Add(collectableType, value);
		}
		if (!maxCollectables[collectableType].Contains(collectableId))
		{
			maxCollectables[collectableType].Add(collectableId);
		}
		Dictionary<CollectableType, List<int>> collectablesCounter = MySingleton<Manager>.Instance.stats.collectablesCounter;
		if (!collectablesCounter.ContainsKey(collectableType))
		{
			return;
		}
		List<int> list = collectablesCounter[collectableType];
		foreach (int item in list)
		{
			if (item == collectableId)
			{
				Object.Destroy(base.transform.parent.gameObject);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Car") && !flagHited)
		{
			flagHited = true;
			base.transform.parent.gameObject.SetActive(value: false);
			UpdateCollectablesNUEVO();
			MySingleton<Manager>.Instance.guiGameLogic.UnlockTheseCars(GetInfoCarFor());
		}
	}

	public void UpdateCollectables()
	{
	}

	public void UpdateCollectablesNUEVO()
	{
		Dictionary<CollectableType, List<int>> collectablesCounter = MySingleton<Manager>.Instance.stats.collectablesCounter;
		if (collectablesCounter.ContainsKey(collectableType))
		{
			collectablesCounter[collectableType].Add(collectableId);
		}
		else
		{
			List<int> list = new List<int>();
			list.Add(collectableId);
			collectablesCounter.Add(collectableType, list);
		}
		SettingsManager.SetCollectablesStatus(MySingleton<Manager>.Instance.stats.collectablesCounter);
		MySingleton<Manager>.Instance.stats.collectablesCounter = collectablesCounter;
		if (!guiGameLogic)
		{
			guiGameLogic = MySingleton<Manager>.Instance.gameLogic.guiLogic;
		}
		guiGameLogic.ShowCollectablePanel(collectableType);
		MySingleton<Manager>.Instance.gameLogic.PlayAudioCollectableCollected();
	}

	public static string GetIconNameFor(CollectableType collecType)
	{
		string text = string.Empty;
		switch (collecType)
		{
		case CollectableType.Baylon:
			text = "Icon_Baylon";
			break;
		case CollectableType.Hommer:
			text = "Icon_Hommer";
			break;
		case CollectableType.Buhaira:
			text = "Icon_Buhaira";
			break;
		case CollectableType.Limpeza:
			text = "Icon_Limpeza";
			break;
		case CollectableType.None:
			text = "NoCollectable";
			break;
		}
		if (text == string.Empty && Debug.isDebugBuild)
		{
			Debug.LogError("Revisar el emparejamiento de \"enumerado de tipos de collecionables\" con nombres de iconos para cada tipo");
		}
		return text;
	}

	public List<InfoCar> GetInfoCarFor()
	{
		InfoCar[] carsInfoPrefabs = MySingleton<Manager>.Instance.carsInfoPrefabs;
		foreach (InfoCar infoCar in carsInfoPrefabs)
		{
			if (infoCar.collectableType == collectableType)
			{
				infoCarList.Add(infoCar);
			}
		}
		return infoCarList;
	}
}
