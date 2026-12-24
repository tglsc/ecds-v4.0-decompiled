using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLogic : MonoBehaviour
{
	private const float STEP_DECREMENT = 0.075f;

	private const float STEP_INCREMENT = 0.075f;

	private const float STEP_HANDBRAKE = 0.085f;

	public const float INGAME_MUSIC_MAX_VOLUME = 0.6f;

	public const string AI_CONTROLLER_CITY = "AIContollerCity";

	public const string AI_CONTROLLER_FOREST = "AIContollerForest";

	public const string AI_CONTROLLER_AIRPORT = "AIContollerAirport";

	public const string CITY_START_POINT = "CityStartPoint";

	public const string FOREST_START_POINT = "ForestStartPoint";

	public Transform car;

	public GameObject carsParent;

	public CarSteeringWheel steer;

	[HideInInspector]
	public float gas;

	[HideInInspector]
	public float brakes;

	[HideInInspector]
	public float handbreak;

	public AudioSource musicAudioSource;

	public float dirLeft;

	[HideInInspector]
	public float dirRight;

	[HideInInspector]
	public GameObject trafficModeInstantiater;

	private GameObject aiControllerCity;

	private GameObject aiControllerForest;

	public GameObject checkPointPrefab;

	private AIContoller aiContoller;

	[HideInInspector]
	public GUIGameLogic guiLogic;

	public LevelZone firstLevelZone;

	public LevelZone[] allZones;

	[HideInInspector]
	public InfoWorkshop[] allInfoWorkshop;

	public List<Transform> carComponents;

	public GameObject instantiatedCar;

	private GameObject cityStartPoint;

	private GameObject forestStartPoint;

	public GameObject rootLoading;

	private void Awake()
	{
		rootLoading = Object.Instantiate(MySingleton<Manager>.Instance.UIRootLoading) as GameObject;
		carComponents = new List<Transform>();
		InstantiateCar();
		musicAudioSource = base.gameObject.GetComponent<AudioSource>();
		musicAudioSource.volume = SettingsManager.GetMusicVolume();
		MySingleton<Manager>.Instance.gameLogic = this;
	}

	private void Start()
	{
		MySingleton<Manager>.Instance.analytics.NotifyGameModeStarted();
		MySingleton<Manager>.Instance.stats.DistanceInitData();
		MySingleton<Manager>.Instance.stats.StartingSaveDataIntoPlayerprefs();
		MySingleton<Manager>.Instance.taskManager.StartingSaveDataRewardsLoop();
		CarSettings component = car.GetComponent<CarSettings>();
		component.abs = true;
		component.tc = true;
		component.esp = true;
	}

	private void OnEnable()
	{
		carComponents.Clear();
	}

	private void OnDisable()
	{
		MySingleton<Manager>.Instance.stats.SaveDataIntoPlayerPrefs();
		MySingleton<Manager>.Instance.stats.CancelSaveDateIntoPlayerprefs();
		MySingleton<Manager>.Instance.taskManager.CancelSaveDataRewardsLoop();
	}

	private void OnApplicationPause(bool pause)
	{
		if (!pause)
		{
			MySingleton<Manager>.Instance.AdsEnded();
		}
	}

	public void InitLogic()
	{
		if (MySingleton<Manager>.Instance.gameMode == Manager.GameMode.Checkpoint)
		{
			checkPointPrefab = Object.Instantiate(MySingleton<Manager>.Instance.checkpointsLogicCity) as GameObject;
			ReloadCheckPoints();
		}
	}

	public void ReloadCheckPoints()
	{
		CheckpointLogic component = checkPointPrefab.GetComponent<CheckpointLogic>();
		Transform[] checkpointsSorted = component.checkpointsSorted;
		NGUITools.SetActive(checkpointsSorted[component.actualIndex].gameObject, state: false);
		NGUITools.SetActive(checkpointsSorted[MySingleton<Manager>.Instance.currentCheckPoint].gameObject, state: true);
		component.actualIndex = MySingleton<Manager>.Instance.currentCheckPoint;
	}

	public void SetUnits(SettingsManager.Units newUnits)
	{
		SettingsManager.SetUnits(newUnits);
	}

	public void Reset()
	{
		car.transform.position = new Vector3(car.transform.position.x, car.transform.position.y + 3f, car.transform.position.z);
		car.transform.localRotation = Quaternion.Euler(new Vector3(0f, car.transform.localRotation.eulerAngles.y, 0f));
	}

	public bool ChangeAbs()
	{
		car.GetComponent<CarSettings>().abs = !car.GetComponent<CarSettings>().abs;
		return car.GetComponent<CarSettings>().abs;
	}

	public bool ChangeEsp()
	{
		car.GetComponent<CarSettings>().esp = !car.GetComponent<CarSettings>().esp;
		return car.GetComponent<CarSettings>().esp;
	}

	public bool ChangeTc()
	{
		car.GetComponent<CarSettings>().tc = !car.GetComponent<CarSettings>().tc;
		return car.GetComponent<CarSettings>().tc;
	}

	public void NextCamera()
	{
		car.GetComponent<CarCameras>().Next();
	}

	public void Repair()
	{
		car.GetComponent<CarDamage>().DoBounce();
	}

	public void Gas(bool isPressed)
	{
		if (isPressed)
		{
			CancelInvoke("DecrementGas");
			InvokeRepeating("IncrementGas", 0f, 0.1f);
		}
		else
		{
			CancelInvoke("IncrementGas");
			InvokeRepeating("DecrementGas", 0f, 0.1f);
		}
	}

	public void Brake(bool isPressed)
	{
		if (isPressed)
		{
			CancelInvoke("DecrementBrake");
			InvokeRepeating("IncrementBrake", 0f, 0.1f);
		}
		else
		{
			CancelInvoke("IncrementBrake");
			InvokeRepeating("DecrementBrake", 0f, 0.1f);
		}
	}

	public void Handbrake(bool isPressed)
	{
		if (isPressed)
		{
			CancelInvoke("DecrementHandbrake");
			InvokeRepeating("IncrementHandbrake", 0f, 0.1f);
		}
		else
		{
			CancelInvoke("IncrementHandbrake");
			InvokeRepeating("DecrementHandbrake", 0f, 0.1f);
		}
	}

	public void DirLeft(bool isPressed)
	{
		if (isPressed)
		{
			CancelInvoke("DecrementDirLeft");
			InvokeRepeating("IncrementDirLeft", 0f, 0.1f);
		}
		else
		{
			CancelInvoke("IncrementDirLeft");
			InvokeRepeating("DecrementDirLeft", 0f, 0.1f);
		}
	}

	public void DirRight(bool isPressed)
	{
		if (isPressed)
		{
			CancelInvoke("DecrementDirRight");
			InvokeRepeating("IncrementDirRight", 0f, 0.1f);
		}
		else
		{
			CancelInvoke("IncrementDirRight");
			InvokeRepeating("DecrementDirRight", 0f, 0.1f);
		}
	}

	private void IncrementGas()
	{
		gas += 0.075f;
		if (gas >= 1f)
		{
			gas = 1f;
			CancelInvoke("IncrementGas");
		}
	}

	private void IncrementBrake()
	{
		brakes -= 0.075f;
		if (brakes <= -1f)
		{
			brakes = -1f;
			CancelInvoke("IncrementBrake");
		}
	}

	private void DecrementGas()
	{
		gas -= 0.075f;
		if (gas <= 0f)
		{
			gas = 0f;
			CancelInvoke("DecrementGas");
		}
	}

	private void DecrementBrake()
	{
		brakes += 0.075f;
		if (brakes >= 0f)
		{
			brakes = 0f;
			CancelInvoke("DecrementBrake");
		}
	}

	private void IncrementHandbrake()
	{
		handbreak += 0.085f;
		if (handbreak >= 1f)
		{
			handbreak = 1f;
			CancelInvoke("IncrementHandbrake");
		}
	}

	private void DecrementHandbrake()
	{
		handbreak -= 0.085f;
		if (handbreak <= 0f)
		{
			handbreak = 0f;
			CancelInvoke("DecrementHandbrake");
		}
	}

	private void IncrementDirLeft()
	{
		dirLeft -= 0.075f;
		if (dirLeft <= -1f)
		{
			dirLeft = -1f;
			CancelInvoke("IncrementDirLeft");
		}
	}

	private void DecrementDirLeft()
	{
		dirLeft += 0.075f;
		if (dirLeft >= 0f)
		{
			dirLeft = 0f;
			CancelInvoke("DecrementDirLeft");
		}
	}

	private void IncrementDirRight()
	{
		dirRight += 0.075f;
		if (dirRight >= 1f)
		{
			dirRight = 1f;
			CancelInvoke("IncrementDirRight");
		}
	}

	private void DecrementDirRight()
	{
		dirRight -= 0.075f;
		if (dirRight <= 0f)
		{
			dirRight = 0f;
			CancelInvoke("DecrementDirRight");
		}
	}

	public void ResetCarInput()
	{
		gas = 0f;
		brakes = 0f;
		dirRight = 0f;
		dirLeft = 0f;
		CancelInvoke();
	}

	public int GetSpeed()
	{
		CarControl component = car.GetComponent<CarControl>();
		float num = Vector3.Dot(component.rigidbody.velocity, component.transform.forward);
		if (MySingleton<Manager>.Instance.units == SettingsManager.Units.KMH)
		{
			return (int)Mathf.Abs(num * 3.6f * 2f);
		}
		return (int)Mathf.Abs(num * 2.237f * 2f);
	}

	public string GetGear()
	{
		int gearInput = car.GetComponent<CarControl>().gearInput;
		if (gearInput > 0)
		{
			int currentGear = car.GetComponent<CarSound>().currentGear;
			return Mathf.Clamp(currentGear, 1, car.GetComponent<CarSound>().gearCount).ToString();
		}
		return (gearInput >= 0) ? "N" : "R";
	}

	public float GetRevs01Range()
	{
		float engineRPM = car.GetComponent<CarSound>().engineRPM;
		float engineGearUpRPM = car.GetComponent<CarSound>().engineGearUpRPM;
		float num = car.GetComponent<CarSound>().engineIdleRPM - 500f;
		return (engineRPM - num) / (engineGearUpRPM - num);
	}

	public void Driving(float deltaMeters)
	{
		MySingleton<Manager>.Instance.stats.IncrementMetersDrove(deltaMeters);
		MySingleton<Manager>.Instance.taskManager.taskDistance1.AddProgress(deltaMeters);
	}

	public void GoToWorkshop(InfoWorkshop infoWorkshop)
	{
		guiLogic.ShowLoading();
		MySingleton<Manager>.Instance.currentWorkshopId = infoWorkshop.Id;
		MySingleton<Manager>.Instance.currentLevelZoneName = MySingleton<Manager>.Instance.levelZone.nameSceneZone;
		Application.LoadLevel(3);
	}

	public void InstantiateCar()
	{
		InfoCar infoCar = MySingleton<Manager>.Instance.carsInfoPrefabs[MySingleton<Manager>.Instance.GetIndexArrayPosFromId(MySingleton<Manager>.Instance.indexCurrentCarId)];
		instantiatedCar = Object.Instantiate(Resources.Load(infoCar.idName) as GameObject) as GameObject;
		InfoCar infoCar2 = instantiatedCar.AddMissingComponent<InfoCar>();
		infoCar2.Initialize(infoCar);
		car = instantiatedCar.transform;
		instantiatedCar.SetActive(value: false);
		carComponents = new List<Transform>();
		instantiatedCar.GetComponent<CarControl>().FindGameLogic();
		cityStartPoint = GameObject.Find("CityStartPoint");
		forestStartPoint = GameObject.Find("ForestStartPoint");
		StartCoroutine(InitGame());
	}

	private IEnumerator InitGame()
	{
		foreach (Transform child in instantiatedCar.transform)
		{
			if (!child.gameObject.activeSelf && child.gameObject.tag != "InstantiateAI")
			{
				child.gameObject.SetActive(value: true);
				carComponents.Add(child);
			}
			else if (child.gameObject.tag == "InstantiateAI")
			{
				trafficModeInstantiater = child.gameObject;
			}
		}
		if (!MySingleton<Manager>.Instance.returningFromWorkshop)
		{
			firstLevelZone.ForceLoadLevel();
			instantiatedCar.transform.position = cityStartPoint.transform.position;
			instantiatedCar.transform.rotation = cityStartPoint.transform.rotation;
		}
		else
		{
			MySingleton<Manager>.Instance.returningFromWorkshop = false;
			LevelZone[] array = allZones;
			foreach (LevelZone zone in array)
			{
				if (!(zone.nameSceneZone == MySingleton<Manager>.Instance.currentLevelZoneName))
				{
					continue;
				}
				zone.ForceLoadLevel();
				yield return null;
				InfoWorkshop[] allInfoWorkshop = GameObject.Find(zone.nameSceneZone).GetComponent<InfoZone>().infoWorkshopArray;
				InfoWorkshop[] array2 = allInfoWorkshop;
				foreach (InfoWorkshop workshop in array2)
				{
					if (workshop.Id == MySingleton<Manager>.Instance.currentWorkshopId)
					{
						Transform spawnPoint = workshop.gameObject.GetComponent<WorkshopDoorLogic>().spawnPoint;
						instantiatedCar.transform.position = spawnPoint.position;
						instantiatedCar.transform.rotation = spawnPoint.rotation;
					}
				}
			}
		}
		rootLoading.SetActive(value: false);
		instantiatedCar.GetComponent<CarLogic>().LockXZMovements(state: true);
		instantiatedCar.GetComponent<CarLogic>().LockXZMovements(state: false);
		CarCameras camerasScript = instantiatedCar.GetComponent<CarCameras>();
		camerasScript.FixedCameras[0] = Camera.main;
		camerasScript.enabled = true;
		InitLogic();
		instantiatedCar.GetComponent<CarControl>().enabled = true;
		instantiatedCar.GetComponent<CarLogic>().enabled = true;
		instantiatedCar.GetComponent<CarExternalInputRandom>().enabled = true;
		instantiatedCar.GetComponent<CarSound>().enabled = true;
		instantiatedCar.GetComponent<CarCameras>().enabled = true;
		instantiatedCar.GetComponent<CarVisuals>().enabled = true;
		instantiatedCar.AddMissingComponent<Lifeguard>();
		instantiatedCar.SetActive(value: true);
	}

	public void PlayAudioCollectableCollected()
	{
		StartCoroutine(PlayAudioCollectable());
	}

	private IEnumerator PlayAudioCollectable()
	{
		GameObject go = new GameObject();
		go.transform.parent = base.transform;
		AudioClip audioCollectable = Resources.Load("collectable_collected") as AudioClip;
		AudioSource audioSource = go.AddMissingComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.clip = audioCollectable;
		audioSource.Play();
		yield return null;
		while (audioSource.isPlaying)
		{
			yield return new WaitForSeconds(0.3f);
		}
		Object.Destroy(go);
		yield return null;
		Resources.UnloadUnusedAssets();
		yield return null;
	}

	public void VolumeChanged(float value)
	{
		float num = Mathf.Lerp(0f, 0.6f, value);
		SettingsManager.SetMusicVolume(value);
	}
}
