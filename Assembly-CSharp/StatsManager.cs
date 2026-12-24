using System.Collections.Generic;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
	private const float TIME_FOR_SAVE_STATS = 5f;

	public int metersDrove;

	public int carId;

	public int startingTotalDistance;

	public int startingIdDistance;

	[HideInInspector]
	public Dictionary<Collectables.CollectableType, List<int>> collectablesCounter;

	[HideInInspector]
	public Dictionary<Collectables.CollectableType, List<int>> maxCollectables;

	private void Awake()
	{
		carId = MySingleton<Manager>.Instance.indexCurrentCarId;
		collectablesCounter = new Dictionary<Collectables.CollectableType, List<int>>();
		maxCollectables = new Dictionary<Collectables.CollectableType, List<int>>();
	}

	private void OnEnable()
	{
		UpdateDataFromPlayerPrefs();
		DistanceInitData();
	}

	public void StartingSaveDataIntoPlayerprefs()
	{
		InvokeRepeating("SaveDataIntoPlayerPrefs", 0f, 5f);
	}

	public void CancelSaveDateIntoPlayerprefs()
	{
		CancelInvoke("SaveDataIntoPlayerPrefs");
	}

	private void OnDisable()
	{
		CancelInvoke("SaveDataIntoPlayerPrefs");
		SaveDataIntoPlayerPrefs();
	}

	private void UpdateDataFromPlayerPrefs()
	{
		metersDrove = SettingsManager.GetMetersDrove();
		InitCollectables();
	}

	public void SaveDataIntoPlayerPrefs()
	{
		SettingsManager.SetMetersDrove(metersDrove);
		SettingsManager.SetDistanceDrove(carId.ToString(), GetDistanceDrove());
	}

	private void InitCollectables()
	{
		int[] pickedCollectablesIdArray = SettingsManager.GetPickedCollectablesIdArray();
		if (pickedCollectablesIdArray.Length > 0)
		{
			List<int> list = new List<int>();
			int[] array = pickedCollectablesIdArray;
			foreach (int item in array)
			{
				list.Add(item);
			}
			collectablesCounter.Add(Collectables.CollectableType.Baylon, list);
			SettingsManager.SetCollectablesStatus(collectablesCounter);
			SettingsManager.DeleteOldCollectables();
		}
		collectablesCounter = SettingsManager.GetCollectablesStatus();
	}

	public void IncrementMetersDrove(float deltaMeters)
	{
		metersDrove += Mathf.RoundToInt(deltaMeters);
	}

	public bool AllCollectedForThisCar(InfoCar infoCar)
	{
		return AllCollected(infoCar.collectableType, infoCar);
	}

	private bool AllCollected(Collectables.CollectableType collectableType, InfoCar infoCar = null)
	{
		if (collectablesCounter.ContainsKey(collectableType))
		{
			int count = collectablesCounter[collectableType].Count;
			int num = -1;
			num = ((!(infoCar == null)) ? infoCar.quantity : maxCollectables[collectableType].Count);
			return count == num;
		}
		return false;
	}

	public int GetCollectablesRemainingForThisCar(InfoCar infoCar)
	{
		return GetCollectablesRemaining(infoCar.collectableType, infoCar);
	}

	public int GetCollectablesRemaining(Collectables.CollectableType collectableType, InfoCar infoCar = null)
	{
		int num = 0;
		if (collectablesCounter.ContainsKey(collectableType))
		{
			num = collectablesCounter[collectableType].Count;
		}
		if (infoCar == null)
		{
			int count = maxCollectables[collectableType].Count;
			return count - num;
		}
		return infoCar.quantity - num;
	}

	public void DistanceInitData()
	{
		startingTotalDistance = SettingsManager.GetMetersDrove();
		startingIdDistance = SettingsManager.GetDistanceDrove(carId.ToString());
	}

	public int GetDistanceDrove()
	{
		return metersDrove - startingTotalDistance + startingIdDistance;
	}
}
