using System;
using System.Collections.Generic;
using System.Text;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public static class SettingsManager
{
	public enum Units
	{
		KMH,
		MPH
	}

	public enum Language
	{
		English,
		Spanish,
		Portuguese
	}

	private const string KEY_MUSIC_VOLUME = "keyMusicVolume";

	private const string CONTROL = "control";

	private const string KEY_UNITS = "keyUnits";

	private const string MUSIC = "music";

	public const string KEY_DISTANCE_DROVE_BY_CAR = "keyDistanceDroveByCar";

	public const string KEY_METERS_DROVE = "keyMetersDrove";

	public const string KEY_PICKED_COLLECTABLES = "keyPickedCollectables";

	public const string KEY_PICKED_COLLECTABLES_ID_ARRAY = "keyPickedCollectablesIdArray";

	private const string KEY_CURRENT_CAR_SELECTED_ID = "keyCurrentCarSelectedId";

	public const string KEY_CAR_BOUGHT = "keyCarBought";

	public const string KEY_CAR = "keyCar";

	private const string KEY_LANGUAGE = "language";

	private const string KEY_COLLECTABLES_STATUS = "collectables_status";

	public const string KEY_CARS_NEED_FIRST_PRECACHED = "keyCarsNeedFirstLoad";

	private const string KEY_RATE = "keyRate";

	private const string KEY_VALUE_SEPARATOR = ">";

	private const string DICTIONARY_ENTRIES_SEPARATOR = ";";

	private const string LIST_ELEMENTS_SEPARATOR = ",";

	private const string SPLIT_TUPLE = ";";

	private const char SPLIT_KEY_VALUE = ',';

	public static void ToggleControl()
	{
		switch (MySingleton<Manager>.Instance.controls)
		{
		case Manager.Controls.Acelerometer:
			MySingleton<Manager>.Instance.controls = Manager.Controls.Buttons;
			break;
		case Manager.Controls.Buttons:
			MySingleton<Manager>.Instance.controls = Manager.Controls.Wheel;
			break;
		case Manager.Controls.Wheel:
			MySingleton<Manager>.Instance.controls = Manager.Controls.Acelerometer;
			break;
		}
		PlayerPrefs.SetInt("control", (int)MySingleton<Manager>.Instance.controls);
	}

	public static void SetControl(Manager.Controls newControl)
	{
		MySingleton<Manager>.Instance.controls = newControl;
		PlayerPrefs.SetInt("control", (int)MySingleton<Manager>.Instance.controls);
	}

	public static Manager.Controls GetControl()
	{
		Manager.Controls result = Manager.Controls.Wheel;
		switch (PlayerPrefs.GetInt("control", 2))
		{
		case 0:
			result = Manager.Controls.Wheel;
			break;
		case 1:
			result = Manager.Controls.Acelerometer;
			break;
		case 2:
			result = Manager.Controls.Buttons;
			break;
		}
		return result;
	}

	public static int GetMetersDrove()
	{
		return ObscuredPrefs.GetInt("keyMetersDrove", 0);
	}

	public static void SetMetersDrove(int value)
	{
		MySingleton<Manager>.Instance.stats.metersDrove = value;
		ObscuredPrefs.SetInt("keyMetersDrove", value);
	}

	public static int[] GetPickedCollectablesIdArray()
	{
		string @string = PlayerPrefs.GetString("keyPickedCollectablesIdArray", string.Empty);
		string[] array = @string.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
		int[] array2 = new int[array.Length];
		for (int i = 0; i != array.Length; i++)
		{
			string s = array[i];
			array2[i] = int.Parse(s);
		}
		return array2;
	}

	public static void DeleteOldCollectables()
	{
		PlayerPrefs.DeleteKey("keyPickedCollectablesIdArray");
	}

	public static int GetRate()
	{
		return PlayerPrefs.GetInt("keyRate", 0);
	}

	public static void SetRate(int rate)
	{
		PlayerPrefs.SetInt("keyRate", rate);
	}

	public static float GetMusicVolume()
	{
		return PlayerPrefs.GetFloat("keyMusicVolume", 0.6f);
	}

	public static void SetMusicVolume(float volume)
	{
		PlayerPrefs.SetFloat("keyMusicVolume", volume);
	}

	public static Language GetLanguage()
	{
		return (Language)PlayerPrefs.GetInt("language", 0);
	}

	public static void SetLanguage(Language language)
	{
		MySingleton<Manager>.Instance.language = language;
		PlayerPrefs.SetInt("language", (int)language);
	}

	public static Units GetUnits()
	{
		return (Units)PlayerPrefs.GetInt("keyUnits", 0);
	}

	public static void SetUnits(Units units)
	{
		MySingleton<Manager>.Instance.units = units;
		PlayerPrefs.SetInt("keyUnits", (int)units);
	}

	public static int GetCurrentCarSelectedId()
	{
		return ObscuredPrefs.GetInt("keyCurrentCarSelectedId", 0);
	}

	public static void SetCurrentCarSelectedId(int id)
	{
		MySingleton<Manager>.Instance.indexCurrentCarId = id;
		ObscuredPrefs.SetInt("keyCurrentCarSelectedId", id);
	}

	public static bool IsCarBought(string keyId)
	{
		return GetBool(keyId + "keyCarBought", defaultValue: false);
	}

	public static void SetCarBought(string keyId, bool val)
	{
		SetBool(keyId + "keyCarBought", val);
	}

	public static int GetDistanceDrove(string keyId)
	{
		return ObscuredPrefs.GetInt(keyId + "keyDistanceDroveByCar", 0);
	}

	public static void SetDistanceDrove(string keyId, int distance)
	{
		ObscuredPrefs.SetInt(keyId + "keyDistanceDroveByCar", distance);
	}

	public static float GetRewardValue(string keyId)
	{
		return ObscuredPrefs.GetFloat(keyId);
	}

	public static void SetTaskValue(Task task)
	{
		ObscuredPrefs.SetFloat(task.taskId, task.progress);
	}

	public static void SetCollectablesStatus(Dictionary<Collectables.CollectableType, List<int>> collectablesStatus)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<Collectables.CollectableType> list = new List<Collectables.CollectableType>(collectablesStatus.Keys);
		for (int i = 0; i < collectablesStatus.Count; i++)
		{
			Collectables.CollectableType collectableType = list[i];
			List<int> list2 = collectablesStatus[collectableType];
			if (list2 != null && list2.Count > 0)
			{
				stringBuilder.Append(collectableType);
				stringBuilder.Append(">");
				for (int j = 0; j < list2.Count; j++)
				{
					stringBuilder.Append(list2[j]);
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append(";");
		}
		ObscuredPrefs.SetString("collectables_status", stringBuilder.ToString());
	}

	public static Dictionary<Collectables.CollectableType, List<int>> GetCollectablesStatus()
	{
		Dictionary<Collectables.CollectableType, List<int>> dictionary = new Dictionary<Collectables.CollectableType, List<int>>();
		string @string = ObscuredPrefs.GetString("collectables_status", string.Empty);
		if (!string.IsNullOrEmpty(@string))
		{
			Collectables.CollectableType collectableType = Collectables.CollectableType.None;
			string[] array = @string.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				List<int> list = new List<int>();
				string[] array3 = text.Split(">".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length != 2)
				{
					Debug.LogError("Serialized entry should have exactly 2 elements.");
					return null;
				}
				collectableType = (Collectables.CollectableType)(int)Enum.Parse(typeof(Collectables.CollectableType), array3[0]);
				string text2 = array3[1];
				string[] array4 = text2.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
				string[] array5 = array4;
				foreach (string s in array5)
				{
					list.Add(int.Parse(s));
				}
				dictionary.Add(collectableType, list);
			}
		}
		return dictionary;
	}

	public static DateTime GetTime(string keyTime)
	{
		return new DateTime(ObscuredPrefs.GetLong(keyTime, 0L));
	}

	public static void SetTime(string keyTime, DateTime time)
	{
		ObscuredPrefs.SetLong(keyTime, time.Ticks);
	}

	public static int GetDayForDailyReward()
	{
		return ObscuredPrefs.GetInt("keyDailyRewardDay", 0);
	}

	public static void SetDayForDailyReward(int day)
	{
		ObscuredPrefs.SetInt("keyDailyRewardDay", day);
	}

	public static bool IsFirstTimeLastDayReward(string keyId)
	{
		return GetBool(keyId, defaultValue: true);
	}

	public static void SetFirstTimeLastDayReward(string keyId, bool val)
	{
		SetBool(keyId, val);
	}

	public static Color GetCarColor(int id, Color defaultColor)
	{
		return GetColor("Car" + id + "Color", defaultColor);
	}

	public static void SetCarColor(int id, Color color)
	{
		SetColor("Car" + id + "Color", color);
	}

	public static void SetBool(string key, bool value)
	{
		ObscuredPrefs.SetInt(key, value ? 1 : 0);
	}

	public static bool GetBool(string key, bool defaultValue)
	{
		switch (ObscuredPrefs.GetInt(key, defaultValue ? 1 : 0))
		{
		case 0:
			return false;
		case 1:
			return true;
		default:
			Debug.LogError("Error retrieving bool " + key + " from PlayerPrefs.");
			return defaultValue;
		}
	}

	public static void SetColor(string key, Color color)
	{
		ObscuredPrefs.SetString(key, color.r + ";" + color.g + ";" + color.b + ";" + color.a);
	}

	public static Color GetColor(string key, Color defaultColor)
	{
		if (!ObscuredPrefs.HasKey(key))
		{
			return defaultColor;
		}
		string[] array = ObscuredPrefs.GetString(key).Split(";".ToCharArray());
		return new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
	}
}
