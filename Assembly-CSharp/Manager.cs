using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Manager : MySingleton<Manager>
{
	public enum ZoneActive
	{
		None,
		City,
		Forest,
		Airport
	}

	public enum Platform
	{
		GooglePlay,
		Amazon
	}

	public enum Controls
	{
		Wheel,
		Acelerometer,
		Buttons
	}

	public enum GameMode
	{
		Free,
		Checkpoint,
		Traffic
	}

	public const int SCENE_LOADING = 0;

	public const int SCENE_MENU = 1;

	public const int SCENE_GAME = 2;

	public const int SCENE_WORKSHOP = 3;

	public const int SCENE_STORE = 4;

	public const string SCENE_STORE_NAME_FOR_DESTROY = "4Store";

	public const string LAYER_TRAFFIC = "Traffic";

	public const string LAYER_WHEEL = "Wheel";

	public const int LAYER_WHEEL_INT = 16;

	public const string LAYER_CRASHABLE_ACTIVE = "CrashableActive";

	public const string LAYER_INTERIOR = "Interior";

	public const string LAYER_STORE = "Store";

	public const int LAYER_CRASHABLE_ACTIVE_INT = 17;

	public const int LAYER_IGNORE_RAYCAST_INT = 2;

	public const string TAG_CAR = "Car";

	public const string TAG_INSTANTIATE = "InstantiateAI";

	public const string TAG_PLAYER_CAR = "Player";

	public Ads ads;

	public BillingManager unibill;

	public GUILogic guiCurrentLogic;

	public GUIMenuLogic guiMenuLogic;

	public GUIGameLogic guiGameLogic;

	public GUIWorkshopLogic guiWorkshopLogic;

	public GUIStoreLogic guiStoreLogic;

	public GameLogic gameLogic;

	public GameObject UIRootLoading;

	public GameObject pnLoadingPurchase;

	public GameObject currentLoadingPurchasePanel;

	public int currentWorkshopId;

	public string currentLevelZoneName;

	public bool returningFromWorkshop;

	public int currentCheckPoint;

	public LevelZone levelZone;

	public GameObject aiControllerCityPrefab;

	public GameObject aiControllerForestPrefab;

	public GameObject checkpointsLogicCity;

	public GameObject checkpointsLogicForest;

	public bool paused;

	public InfoCar[] carsInfoPrefabs;

	public int indexCurrentCarId;

	public int indexLastCarInstantiate;

	[HideInInspector]
	public int carUnlockedId = -1;

	public SettingsManager.Language language;

	public List<LanguageToggleButton> allLanguages = new List<LanguageToggleButton>();

	[HideInInspector]
	public StatsManager stats;

	[HideInInspector]
	public TaskManager taskManager;

	[HideInInspector]
	public bool needMoveToSpawnCarPosition = true;

	public Platform platform;

	[HideInInspector]
	public GameMode gameMode;

	[HideInInspector]
	public Controls controls;

	[HideInInspector]
	public AnalyticsManager analytics;

	[HideInInspector]
	public TimeManager timeManager;

	public SettingsManager.Units units;

	public UISprite spLoading;

	public StoreInitData storeInitData;

	public string rateID => platform switch
	{
		Platform.Amazon => "com.aim.racing", 
		Platform.GooglePlay => "com.aim.racing", 
		_ => string.Empty, 
	};

	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		Screen.sleepTimeout = -1;
		LoadSettings();
		UnityEngine.Object.Instantiate(UIRootLoading);
		analytics = GetComponent<AnalyticsManager>();
		timeManager = GetComponent<TimeManager>();
		stats = GetComponent<StatsManager>();
		taskManager = GetComponent<TaskManager>();
	}

	private void Start()
	{
		StartCoroutine(GoToGame());
	}

	private void LoadSettings()
	{
		controls = SettingsManager.GetControl();
		units = SettingsManager.GetUnits();
		indexCurrentCarId = SettingsManager.GetCurrentCarSelectedId();
		language = SettingsManager.GetLanguage();
		Localization.language = language.ToString();
	}

	public int GetIndexArrayPosFromId(int id)
	{
		for (int i = 0; i < MySingleton<Manager>.Instance.carsInfoPrefabs.Length; i++)
		{
			if (MySingleton<Manager>.Instance.carsInfoPrefabs[i].id == id)
			{
				return i;
			}
		}
		return 0;
	}

	public void MoreCars()
	{
		if (platform == Platform.GooglePlay)
		{
			Application.OpenURL("market://search?q=pub:Turbo GT Racing Games");
		}
		if (platform == Platform.Amazon)
		{
			Application.OpenURL("amzn://apps/android?p=com.aim.racing&showAll=1");
		}
	}

	private IEnumerator GoToGame()
	{
		yield return new WaitForSeconds(0.3f);
		float total = carsInfoPrefabs.Length;
		float actual = 0f;
		if (SettingsManager.GetBool("keyCarsNeedFirstLoad", defaultValue: true))
		{
			InfoCar[] array = carsInfoPrefabs;
			foreach (InfoCar carInfo in array)
			{
				actual += 1f;
				float percent = actual / total;
				spLoading.fillAmount = percent;
				yield return null;
				ResourceRequest request = Resources.LoadAsync(carInfo.idName);
				while (!request.isDone)
				{
					yield return null;
				}
			}
			SettingsManager.SetBool("keyCarsNeedFirstLoad", value: false);
		}
		Application.LoadLevelAsync(1);
	}

	public void AdsStart()
	{
		if (MySingleton<Manager>.Instance.paused)
		{
			AudioListener.volume = 0f;
		}
	}

	public void AdsEnded()
	{
		if (MySingleton<Manager>.Instance.paused)
		{
			Time.timeScale = 0f;
		}
	}

	public void SetStoreReward(int newReward)
	{
		storeInitData.storeFlag = newReward;
	}

	public int ConsumeStoreFlag()
	{
		int storeFlag = storeInitData.storeFlag;
		storeInitData.storeFlag = -1;
		return storeFlag;
	}

	public void UpdateDailyReward()
	{
		if (MySingleton<Manager>.Instance.timeManager.HasTimeFromInternet())
		{
			DateTime time = SettingsManager.GetTime("keyLastDailyRewardClaimed");
			DateTime timeFromInternetPlusLocalTimenZone = MySingleton<Manager>.Instance.timeManager.GetTimeFromInternetPlusLocalTimenZone();
			double totalHours = timeFromInternetPlusLocalTimenZone.Date.Subtract(time.Date).TotalHours;
			if ((time.Ticks > 1 && totalHours > 24.0) || time.DayOfYear != timeFromInternetPlusLocalTimenZone.DayOfYear)
			{
				taskManager.taskDaily.AddProgress(1f);
			}
		}
	}
}
