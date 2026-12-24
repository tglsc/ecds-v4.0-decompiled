using System.Collections;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class GUIMenuLogic : GUILogic
{
	public const string DISTANCIA_RESTANTE_DESBLOQUEO = "distanceLeft";

	public const string CREDITS_LABEL = "car_credits";

	public const string COLECCIONABLES_RESTANTES_DESBLOQUEO = "collectablesLeft";

	public const string DISTANCIA_Y_COLECCIONABLES_RESTANTES = "distanceAndCollectablesLeft";

	public const string PACKAGE_FAMILY_NAME = "f4b49470-8c5f-4ab1-9efe-3813d26ced73_bq1zzqp093dhe";

	public const string EDYS_IOS_ID = "959498315";

	public const string PROMO_1_ANDROID_ID = "com.aim.airplanefight";

	public const string RACING_IOS_ID = "TODO";

	public const string GAME_OBJECT_NAME = "GUIMenuLogic";

	public UIButton btDrive;

	public UIButton btGaraje;

	public UIButton btStore;

	public UIButton btOtherGames;

	public UIWidget btTaskCompleteMenu;

	public UIWidget btTaskCompleteGarage;

	public UIWidget btTaskCompleteGameMode;

	public UISprite spNewCarUnlocked;

	public UIGrid UnlocksGrid;

	public GameObject spDistance;

	public UISprite spDistanceTick;

	public UILabel lbDistance;

	public GameObject spCollectables;

	public UISprite spCollectablesTick;

	public UISprite spMiniCar;

	public UILabel lbCollectables;

	public GameObject spFacebook;

	public UISprite spFacebookTick;

	public UIWidget pnPurchase;

	public UILabel lbPurchase;

	public UIPanel pnPurchaseInfo;

	public UILabel lbPurchaseInfo;

	public UISprite spTaskBg;

	public UILabel lbCreditsValue;

	public UIWidget btPackage;

	public GameObject CarsGrid;

	public UIPanel menuPanel;

	public UIPanel moreGamesPanel;

	public UIPanel ratePanel;

	public UIPanel exitPanel;

	public UIPanel gameModePanel;

	public UIPanel pnSelectCar;

	public UIWidget restorePurchases;

	public UIWidget moreGames;

	public GameObject rateButton;

	public UISprite btPreviousCar;

	public UISprite btNextCar;

	public UISprite btDriveIt;

	public GameObject lockedParent;

	public UISprite btFacebookLogin;

	public UISprite btFacebookInvite;

	public UILabel LbFacebookLoginLockContainer;

	public UISprite btFacebookLoginLock;

	public UISprite spFacebookLoginLockTick;

	public UISprite spCollectablesLeft;

	public GameObject newCarUnlocked;

	public Transform spawnMenu;

	public UILabel lbTotalDistanceGarage;

	public UILabel lbTotalDistanceMenu;

	public UILabel lbTotalDistanceGameMode;

	public UILabel lbCreditsMenu;

	public UILabel lbCreditsGarage;

	public UILabel lbCreditsGameMode;

	private GameObject currentCar;

	private int indexCurrentCarArrayPos;

	private Animator camAnimator;

	public Animator lightAnimator;

	private int toGarage = Animator.StringToHash("ToGarage");

	private int toShowroom = Animator.StringToHash("ToShowroom");

	public Camera mainCamera;

	private AudioListener audioListener;

	private int rateStatus;

	public BackButtonMenu backButton;

	private bool putCarBusy;

	private InfoCar infoCar;

	[SerializeField]
	private AudioClip carPurchasedSound;

	public UILabel lbInfoTitle;

	public UILabel lbInfoText;

	public GameObject btRemoveAds;

	public LocalizedPriceForElement lbPrice;

	private void Awake()
	{
		MySingleton<Manager>.Instance.guiMenuLogic = this;
		camAnimator = mainCamera.GetComponent<Animator>();
		indexCurrentCarArrayPos = MySingleton<Manager>.Instance.GetIndexArrayPosFromId(MySingleton<Manager>.Instance.indexCurrentCarId);
		if (Application.platform == RuntimePlatform.WP8Player)
		{
			NGUITools.SetActive(rateButton.gameObject, state: false);
			rateStatus = -1;
			if (Application.platform == RuntimePlatform.WP8Player)
			{
				NGUITools.SetActive(moreGames.gameObject, state: false);
			}
		}
		if (MySingleton<Manager>.Instance.platform == Manager.Platform.GooglePlay)
		{
			FacebookModelView.Instance.Start(btFacebookLogin, btFacebookInvite, btFacebookLoginLock, spFacebookLoginLockTick);
		}
		MySingleton<Manager>.Instance.currentCheckPoint = 0;
	}

	private IEnumerator Start()
	{
		if (backButton == null)
		{
			backButton = base.gameObject.AddComponent<BackButtonMenu>();
		}
		int indexNewCar = MySingleton<Manager>.Instance.carUnlockedId;
		if (indexNewCar < 0)
		{
			PutCar();
			while (putCarBusy)
			{
				yield return new WaitForSeconds(0.8f);
			}
			ShowMenu();
			ShowRate();
		}
		else
		{
			LoadUnlockedCar();
		}
		HideRemoveAdsButtonIfBought();
		yield return null;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		UpdateCreditsLabels();
		UpdateTaskSprite();
		UpdateNewCarSprite();
		RefreshCarsButtons();
		UnhoverButtons();
		if ((bool)currentCar)
		{
			UpdateUnlocks(currentCar.GetComponent<InfoCar>());
		}
	}

	public override void UpdateLocalizeLabels()
	{
		UpdatePriceForInApps();
	}

	private void ShowRate()
	{
		rateStatus = SettingsManager.GetRate();
		if (rateStatus != -1 && rateStatus % 3 == 0)
		{
			ShowRateMe();
			SettingsManager.SetRate(rateStatus + 1);
		}
		else if (rateStatus != -1)
		{
			SettingsManager.SetRate(rateStatus + 1);
		}
		else
		{
			NGUITools.SetActive(rateButton, state: false);
		}
	}

	public void LoadUnlockedCar()
	{
		InfoCar[] carsInfoPrefabs = MySingleton<Manager>.Instance.carsInfoPrefabs;
		for (int i = 0; i < carsInfoPrefabs.Length; i++)
		{
			if (carsInfoPrefabs[i].id == MySingleton<Manager>.Instance.carUnlockedId)
			{
				indexCurrentCarArrayPos = i;
				break;
			}
		}
		PutCar();
		UpdateUnlocks(currentCar.GetComponent<InfoCar>());
		ShowSelectCar(state: true, showOnly: true);
		MySingleton<Manager>.Instance.carUnlockedId = -1;
	}

	public void GoToGame()
	{
		MySingleton<Manager>.Instance.gameMode = Manager.GameMode.Free;
		ShowLoading();
		MySingleton<Manager>.Instance.needMoveToSpawnCarPosition = true;
		Application.LoadLevel(2);
	}

	public void GoToCheckpointGame()
	{
		MySingleton<Manager>.Instance.gameMode = Manager.GameMode.Checkpoint;
		ShowLoading();
		Application.LoadLevel(2);
	}

	public void GoToTrafficGame()
	{
		MySingleton<Manager>.Instance.gameMode = Manager.GameMode.Traffic;
		ShowLoading();
		Application.LoadLevel(2);
	}

	public void ShowGameMode()
	{
		backButton.function = GUIMenuButton.MenuButtonFunction.ShowMenuPanel;
		HideMenu();
		lbTotalDistanceGameMode.text = Converter.MetersToCurrentUnits(MySingleton<Manager>.Instance.stats.metersDrove, includeUnits: true, includeDecimals: true);
		lbCreditsGameMode.text = Unibiller.GetCurrencyBalance("credits").ToString();
		NGUITools.SetActive(gameModePanel.gameObject, state: true);
	}

	public void HideGameMode()
	{
		NGUITools.SetActive(gameModePanel.gameObject, state: false);
	}

	public void ShowMenu()
	{
		indexCurrentCarArrayPos = MySingleton<Manager>.Instance.GetIndexArrayPosFromId(SettingsManager.GetCurrentCarSelectedId());
		HideAll();
		lbTotalDistanceMenu.text = Converter.MetersToCurrentUnits(MySingleton<Manager>.Instance.stats.metersDrove, includeUnits: true, includeDecimals: true);
		lbCreditsMenu.text = Unibiller.GetCurrencyBalance("credits").ToString();
		UpdateTaskSprite();
		NGUITools.SetActive(menuPanel.gameObject, state: true);
		backButton.function = GUIMenuButton.MenuButtonFunction.ShowExit;
		UnhoverButtons();
	}

	public override void OnTaskFinished(Task finishedTask)
	{
		UpdateTaskSprite();
	}

	public void OpenCompleteTask()
	{
		UpdateTaskSprite();
		OpenStore();
	}

	public void GoMenuFromGarage()
	{
		lbTotalDistanceMenu.text = Converter.MetersToCurrentUnits(MySingleton<Manager>.Instance.stats.metersDrove, includeUnits: true, includeDecimals: true);
		lbCreditsMenu.text = Unibiller.GetCurrencyBalance("credits").ToString();
		UpdateTaskSprite();
		UpdateNewCarSprite();
		indexCurrentCarArrayPos = MySingleton<Manager>.Instance.GetIndexArrayPosFromId(SettingsManager.GetCurrentCarSelectedId());
		PutCar();
		PlayShowroomAnim();
		HideAll();
		NGUITools.SetActive(menuPanel.gameObject, state: true);
		HideRemoveRateButtinIfRated();
		backButton.function = GUIMenuButton.MenuButtonFunction.ShowExit;
		UnhoverButtons();
	}

	public void UnhoverButtons()
	{
		btGaraje.state = UIButtonColor.State.Normal;
		btDrive.state = UIButtonColor.State.Normal;
		btStore.state = UIButtonColor.State.Normal;
		btOtherGames.state = UIButtonColor.State.Normal;
	}

	private void HideMenu()
	{
		NGUITools.SetActive(menuPanel.gameObject, state: false);
	}

	public void ShowLoading()
	{
		Object.Instantiate(MySingleton<Manager>.Instance.UIRootLoading);
	}

	public void ShowMoreGames()
	{
		if (MySingleton<Manager>.Instance.platform == Manager.Platform.GooglePlay)
		{
			backButton.function = GUIMenuButton.MenuButtonFunction.ShowMenuPanel;
			NGUITools.SetActive(moreGamesPanel.gameObject, state: true);
			HideMenu();
		}
		if (MySingleton<Manager>.Instance.platform == Manager.Platform.Amazon)
		{
			Application.OpenURL("amzn://apps/android?p=" + MySingleton<Manager>.Instance.rateID + "&showAll=1");
		}
	}

	public void HideMoreGames()
	{
		backButton.function = GUIMenuButton.MenuButtonFunction.ShowExit;
		NGUITools.SetActive(moreGamesPanel.gameObject, state: false);
	}

	public void CloseMoreGames()
	{
		ShowMenu();
	}

	public void ShowRateMe()
	{
		backButton.function = GUIMenuButton.MenuButtonFunction.ShowMenuPanel;
		HideMenu();
		NGUITools.SetActive(ratePanel.gameObject, state: true);
	}

	public void HideRateMe()
	{
		backButton.function = GUIMenuButton.MenuButtonFunction.ShowExit;
		NGUITools.SetActive(ratePanel.gameObject, state: false);
	}

	public void RateYes()
	{
		SettingsManager.SetRate(-1);
		HideRemoveRateButtinIfRated();
		if (MySingleton<Manager>.Instance.platform == Manager.Platform.Amazon)
		{
			Application.OpenURL("amzn://apps/android?p=" + MySingleton<Manager>.Instance.rateID);
		}
		else if (MySingleton<Manager>.Instance.platform == Manager.Platform.GooglePlay)
		{
			Application.OpenURL("market://details?id=" + MySingleton<Manager>.Instance.rateID);
		}
		NGUITools.SetActive(ratePanel.gameObject, state: false);
		ShowMenu();
	}

	public void RateNo()
	{
		ShowMenu();
	}

	public void ExitYes()
	{
		Application.Quit();
	}

	public void ShowExit()
	{
		NGUITools.SetActive(exitPanel.gameObject, state: true);
		HideMenu();
		backButton.function = GUIMenuButton.MenuButtonFunction.ShowMenuPanel;
	}

	public void HideExit()
	{
		NGUITools.SetActive(exitPanel.gameObject, state: false);
		backButton.function = GUIMenuButton.MenuButtonFunction.ShowExit;
	}

	private void UpdateCreditsLabels()
	{
		lbCreditsMenu.text = Unibiller.GetCurrencyBalance("credits").ToString();
		lbCreditsGarage.text = Unibiller.GetCurrencyBalance("credits").ToString();
		lbCreditsGameMode.text = Unibiller.GetCurrencyBalance("credits").ToString();
	}

	private void UpdateTaskSprite()
	{
		MySingleton<Manager>.Instance.UpdateDailyReward();
		bool state = MySingleton<Manager>.Instance.taskManager.HasCompletedTasks();
		NGUITools.SetActive(btTaskCompleteMenu.gameObject, state);
		NGUITools.SetActive(btTaskCompleteGarage.gameObject, state);
		NGUITools.SetActive(btTaskCompleteGameMode.gameObject, state);
	}

	private void UpdateNewCarSprite()
	{
		NGUITools.SetActive(spNewCarUnlocked.gameObject, SetBoughtCars());
	}

	public void RemoveAds()
	{
		MySingleton<Manager>.Instance.currentLoadingPurchasePanel = Object.Instantiate(MySingleton<Manager>.Instance.pnLoadingPurchase) as GameObject;
		PurchasableItem purchasableItemById = Unibiller.GetPurchasableItemById("com.aim.racing.removeads");
		MySingleton<Manager>.Instance.unibill.InitiatePurchase(purchasableItemById);
		HideRemoveAdsButtonIfBought();
	}

	public void ShowSelectCar(bool state, bool showOnly = false)
	{
		RefreshCarsButtons();
		CenterScrollOnSelectedCar();
		NGUITools.SetActive(newCarUnlocked, state: false);
		lbTotalDistanceGarage.text = Converter.MetersToCurrentUnits(MySingleton<Manager>.Instance.stats.metersDrove, includeUnits: true, includeDecimals: true);
		lbCreditsGarage.text = Unibiller.GetCurrencyBalance("credits").ToString();
		if (state && showOnly)
		{
			HideAll();
		}
		PlayGarageAnim();
		backButton.function = GUIMenuButton.MenuButtonFunction.GoToMenuFromGarage;
		NGUITools.SetActiveSelf(pnSelectCar.gameObject, state);
		UpdateCar();
		UpdateUnlocks(currentCar.GetComponent<InfoCar>());
		if (MySingleton<Manager>.Instance.carUnlockedId < 0)
		{
			Invoke("AdsDelay", 0.35f);
		}
	}

	public void RefreshCarsButtons()
	{
		InfoCar[] carsInfoPrefabs = MySingleton<Manager>.Instance.carsInfoPrefabs;
		int num = 0;
		foreach (Transform item in CarsGrid.transform)
		{
			item.gameObject.GetComponent<CarButtonInfo>().SetId(num);
			item.GetComponent<UISprite>().spriteName = carsInfoPrefabs[num].iconName;
			num++;
		}
	}

	private void AdsDelay()
	{
		MySingleton<Manager>.Instance.ads.ShowAdmobOrAdColony();
	}

	private void HideAll()
	{
		NGUITools.SetActiveSelf(menuPanel.gameObject, state: false);
		NGUITools.SetActiveSelf(pnSelectCar.gameObject, state: false);
		NGUITools.SetActiveSelf(exitPanel.gameObject, state: false);
		NGUITools.SetActiveSelf(ratePanel.gameObject, state: false);
		NGUITools.SetActiveSelf(gameModePanel.gameObject, state: false);
		NGUITools.SetActiveSelf(moreGamesPanel.gameObject, state: false);
		NGUITools.SetActive(pnPurchaseInfo.gameObject, state: false);
	}

	public void ShowPanelInfo(string title, string info)
	{
		if (title != null && title != string.Empty)
		{
			MySingleton<Manager>.Instance.storeInitData.titleInfo = title;
		}
		if (info != null && info != string.Empty)
		{
			MySingleton<Manager>.Instance.storeInitData.textInfo = info;
		}
		MySingleton<Manager>.Instance.storeInitData.InfoStore = true;
		OpenStore();
	}

	public void HideRemoveAdsButtonIfBought()
	{
		if (Unibiller.GetPurchaseCount("com.aim.racing.removeads") > 0)
		{
			NGUITools.SetActive(btRemoveAds, state: false);
		}
	}

	public void HideRemoveRateButtinIfRated()
	{
		if (SettingsManager.GetRate() < 0)
		{
			NGUITools.SetActive(rateButton.gameObject, state: false);
		}
	}

	public void HidePurchaseInfoPanel()
	{
		NGUITools.SetActive(pnPurchaseInfo.gameObject, state: false);
	}

	public void OpenPackStore()
	{
		MySingleton<Manager>.Instance.storeInitData.pack = currentCar.GetComponent<InfoCar>().purchasablePack;
		OpenStore();
	}

	public void SelectThisCar()
	{
		SelectThisCar(indexCurrentCarArrayPos);
	}

	public void SelectThisCar(int index)
	{
		indexCurrentCarArrayPos = index;
		SettingsManager.SetCurrentCarSelectedId(MySingleton<Manager>.Instance.carsInfoPrefabs[index].id);
		PlayShowroomAnim();
		ShowMenu();
	}

	public void ShowConfirmationBuyCar(bool state, bool showOnly = false)
	{
		float price = currentCar.GetComponent<InfoCar>().price;
	}

	public void ShowPreviousCar()
	{
		ShowCar(indexCurrentCarArrayPos - 1);
		CenterScrollOnSelectedCar();
	}

	public void ShowNextCar()
	{
		ShowCar(indexCurrentCarArrayPos + 1);
		CenterScrollOnSelectedCar();
	}

	public void ShowCar(int value)
	{
		if (!putCarBusy && indexCurrentCarArrayPos != value)
		{
			NGUITools.SetActive(pnPurchaseInfo.gameObject, state: false);
			indexCurrentCarArrayPos = value;
			PutCar();
			UpdateUnlocks(currentCar.GetComponent<InfoCar>());
			UpdateNewCarSprite();
		}
	}

	private void UpdatePriceForInApps()
	{
		lbPrice.LocalizeLabel();
	}

	private void UpdateCar()
	{
		InfoCar component = currentCar.GetComponent<InfoCar>();
		bool state = indexCurrentCarArrayPos != 0;
		NGUITools.SetActiveSelf(btPreviousCar.gameObject, state);
		bool state2 = indexCurrentCarArrayPos != MySingleton<Manager>.Instance.carsInfoPrefabs.Length - 1;
		NGUITools.SetActiveSelf(btNextCar.gameObject, state2);
		bool isBought = component.isBought;
		NGUITools.SetActive(btDriveIt.gameObject, isBought);
		NGUITools.SetActive(lockedParent.gameObject, !isBought);
		float value = Mathf.Max(component.price - (float)MySingleton<Manager>.Instance.stats.metersDrove, 0f);
		string text = Converter.MetersToCurrentUnits(value, includeUnits: true, includeDecimals: true);
		bool isCollectable = component.isCollectable;
		bool flag = MySingleton<Manager>.Instance.stats.AllCollectedForThisCar(component);
		currentCar.GetComponent<CarVisuals>().enabled = true;
	}

	public void UpdateUnlocks(InfoCar infoCar)
	{
		if (infoCar.isBought)
		{
			NGUITools.SetActive(btDriveIt.gameObject, infoCar.isBought);
			NGUITools.SetActive(lockedParent.gameObject, !infoCar.isBought);
			return;
		}
		foreach (Transform item in UnlocksGrid.transform)
		{
			NGUITools.SetActive(item.gameObject, state: false);
		}
		if (infoCar.purchasablePack != 0)
		{
			NGUITools.SetActive(btPackage.gameObject, state: true);
			NGUITools.SetActive(pnPurchase.gameObject, state: false);
			NGUITools.SetActive(spTaskBg.gameObject, state: false);
			return;
		}
		NGUITools.SetActive(pnPurchase.gameObject, infoCar.purchasable);
		NGUITools.SetActive(spTaskBg.gameObject, !infoCar.purchasable);
		NGUITools.SetActive(btPackage.gameObject, state: false);
		if (infoCar.purchasable)
		{
			lbCreditsValue.text = 3500m.ToString();
			return;
		}
		bool flag = true;
		if (infoCar.price > 0f)
		{
			float num = Mathf.Max(infoCar.price - (float)MySingleton<Manager>.Instance.stats.metersDrove, 0f);
			string arg = Converter.MetersToCurrentUnits(num, includeUnits: true, includeDecimals: true);
			lbDistance.text = string.Format(Localization.Get("distanceLeft"), arg);
			if (num <= 0f)
			{
				spDistanceTick.GetComponent<UISprite>().spriteName = "checkbox_marked";
			}
			else
			{
				spDistanceTick.GetComponent<UISprite>().spriteName = "checkbox_not_marked";
				flag = false;
			}
			NGUITools.SetActive(spDistance, state: true);
		}
		if (infoCar.collectableType != 0)
		{
			infoCar = currentCar.GetComponent<InfoCar>();
			lbCollectables.text = string.Format(Localization.Get("collectablesLeft"), MySingleton<Manager>.Instance.stats.GetCollectablesRemainingForThisCar(infoCar));
			spMiniCar.spriteName = Collectables.GetIconNameFor(infoCar.collectableType);
			if (MySingleton<Manager>.Instance.stats.AllCollectedForThisCar(infoCar))
			{
				spCollectablesTick.GetComponent<UISprite>().spriteName = "checkbox_marked";
			}
			else
			{
				spCollectablesTick.GetComponent<UISprite>().spriteName = "checkbox_not_marked";
				flag = false;
			}
			NGUITools.SetActive(spCollectables, state: true);
		}
		if (infoCar.mustBeLoggedInFacebook)
		{
			if (FacebookModelView.Instance.IsLoggedIn)
			{
				spFacebookTick.GetComponent<UISprite>().spriteName = "checkbox_marked";
			}
			else
			{
				spFacebookTick.GetComponent<UISprite>().spriteName = "checkbox_not_marked";
				flag = false;
			}
			NGUITools.SetActive(spFacebook, state: true);
		}
		UnlocksGrid.Reposition();
		if (flag)
		{
			infoCar.isBought = true;
			NGUITools.SetActive(btDriveIt.gameObject, flag);
			NGUITools.SetActive(lockedParent.gameObject, !flag);
		}
	}

	public bool SetBoughtCars()
	{
		bool result = false;
		InfoCar[] carsInfoPrefabs = MySingleton<Manager>.Instance.carsInfoPrefabs;
		foreach (InfoCar infoCar in carsInfoPrefabs)
		{
			if (!infoCar.isBought && !infoCar.purchasable)
			{
				bool flag = true;
				if (infoCar.purchasablePack != 0)
				{
					flag = false;
				}
				if (infoCar.price > 0f)
				{
					float num = Mathf.Max(infoCar.price - (float)MySingleton<Manager>.Instance.stats.metersDrove, 0f);
					if (num > 0f)
					{
						flag = false;
					}
				}
				if (infoCar.collectableType != 0 && !MySingleton<Manager>.Instance.stats.AllCollectedForThisCar(infoCar))
				{
					flag = false;
				}
				if (infoCar.mustBeLoggedInFacebook && !FacebookModelView.Instance.IsLoggedIn)
				{
					flag = false;
				}
				if (flag)
				{
					infoCar.isBought = true;
				}
			}
			if (infoCar.isBought && !ObscuredPrefs.HasKey(infoCar.id + "keyDistanceDroveByCar"))
			{
				result = true;
			}
		}
		return result;
	}

	private void CenterScrollOnSelectedCar()
	{
		Transform child = CarsGrid.transform.GetChild(indexCurrentCarArrayPos);
		UIPanel uIPanel = NGUITools.FindInParents<UIPanel>(child.gameObject);
		if (uIPanel != null && uIPanel.clipping != 0)
		{
			UIScrollView component = uIPanel.GetComponent<UIScrollView>();
			Vector3 pos = -uIPanel.cachedTransform.InverseTransformPoint(child.position);
			if (!component.canMoveHorizontally)
			{
				pos.x = uIPanel.cachedTransform.localPosition.x;
			}
			if (!component.canMoveVertically)
			{
				pos.y = uIPanel.cachedTransform.localPosition.y;
			}
			SpringPanel.Begin(uIPanel.cachedGameObject, pos, 6f);
		}
	}

	public void PutCar()
	{
		putCarBusy = true;
		if ((bool)currentCar)
		{
			NGUITools.Destroy(currentCar);
		}
		if (indexCurrentCarArrayPos < 0 || indexCurrentCarArrayPos >= MySingleton<Manager>.Instance.carsInfoPrefabs.Length)
		{
			indexCurrentCarArrayPos = 0;
		}
		InfoCar infoCar = MySingleton<Manager>.Instance.carsInfoPrefabs[indexCurrentCarArrayPos];
		WasDrivedOrClicked(infoCar);
		GameObject original = Resources.Load(infoCar.idName) as GameObject;
		currentCar = Object.Instantiate(original, spawnMenu.position, spawnMenu.rotation) as GameObject;
		InfoCar infoCar2 = currentCar.AddMissingComponent<InfoCar>();
		infoCar2.Initialize(infoCar);
		currentCar.rigidbody.constraints = (RigidbodyConstraints)10;
		Camera[] componentsInChildren = currentCar.GetComponentsInChildren<Camera>();
		Camera[] array = componentsInChildren;
		foreach (Camera camera in array)
		{
			camera.gameObject.SetActive(value: false);
		}
		UpdateCar();
		MySingleton<Manager>.Instance.indexLastCarInstantiate = infoCar.id;
		putCarBusy = false;
	}

	public void LoadFirstTime()
	{
		InfoCar component = currentCar.GetComponent<InfoCar>();
		SettingsManager.SetCarColor(component.id, component.defaultColor);
	}

	public void WasDrivedOrClicked(InfoCar info)
	{
		if (info.isBought)
		{
			MySingleton<Manager>.Instance.stats.carId = info.id;
			if (!ObscuredPrefs.HasKey(info.id + "keyDistanceDroveByCar"))
			{
				SettingsManager.SetDistanceDrove(info.id.ToString(), 0);
			}
			MySingleton<Manager>.Instance.stats.DistanceInitData();
		}
	}

	public void PlayShowroomAnim()
	{
		ResetAllTriggers();
		camAnimator.SetTrigger(toShowroom);
		lightAnimator.SetTrigger(toShowroom);
	}

	public void PlayGarageAnim()
	{
		ResetAllTriggers();
		camAnimator.SetTrigger(toGarage);
		lightAnimator.SetTrigger(toGarage);
	}

	public void ResetAllTriggers()
	{
		camAnimator.ResetTrigger(toShowroom);
		camAnimator.ResetTrigger(toGarage);
		lightAnimator.ResetTrigger(toShowroom);
		lightAnimator.ResetTrigger(toGarage);
	}

	public void FacebookOnButtonClick()
	{
		FacebookModelView.Instance.LoginOrInvite("Title", "Message", 100);
	}

	public void FacebookLoginLockOnButtonClick()
	{
		FacebookModelView.Instance.LoginLock();
	}

	public void GooglePlayLoginOnButtonClick()
	{
		GooglePlayViewModel.Instance.Login();
	}

	public void GooglePlayLogoutOnButtonClick()
	{
		GooglePlayViewModel.Instance.Logout();
	}

	public void GooglePlayReportScoreOnButtonClick()
	{
		GooglePlayViewModel.Instance.ReportScore("CgkIzM6OqvYfEAIQAQ", 500L);
	}

	public void GooglePlayLeaderboardOnButtonClick()
	{
		GooglePlayViewModel.Instance.ShowLeaderboard("CgkIzM6OqvYfEAIQAQ");
	}

	public override void PurchasesRestored(bool success)
	{
		if (success)
		{
			string title = Localization.Get("billing_purchases_restored");
			ShowPanelInfo(title, " ");
		}
		else
		{
			string title2 = Localization.Get("billing_could_not_restore");
			string info = Localization.Get("check_internet");
			ShowPanelInfo(title2, info);
		}
		HideRemoveAdsButtonIfBought();
	}

	public override void PurchaseCompleted(PurchaseEvent purchase)
	{
		OpenStore(purchase);
		HideRemoveAdsButtonIfBought();
	}

	public override void PurchaseCanceled(PurchasableItem item)
	{
		string title = Localization.Get("billing_purchase_cancelled");
		string info = Localization.Get("billing_not_charged");
		ShowPanelInfo(title, info);
	}

	public override void PurchaseFailed(PurchasableItem item)
	{
		string title = Localization.Get("billing_purchase_failed");
		string info = Localization.Get("check_internet");
		ShowPanelInfo(title, info);
	}

	public override void BillerInitialized(UnibillState state)
	{
		UpdateLocalizeLabels();
	}

	public void PurchaseCar()
	{
		if (Unibiller.GetCurrencyBalance("credits") < 3500m)
		{
			ShowOffersPanel(show: true);
			return;
		}
		AudioSource.PlayClipAtPoint(carPurchasedSound, base.transform.position);
		Unibiller.DebitBalance("credits", 3500m);
		InfoCar component = currentCar.GetComponent<InfoCar>();
		component.isBought = true;
		WasDrivedOrClicked(component);
		SelectThisCar();
	}

	private void ShowOffersPanel(bool show)
	{
		if (show)
		{
			int num = (int)(3500m - Unibiller.GetCurrencyBalance("credits"));
			lbPurchaseInfo.text = string.Format(Localization.Get("need_more_credits_placeholder"), num.ToString());
		}
		NGUITools.SetActive(pnPurchaseInfo.gameObject, show);
	}

	private void RefreshGUIAfterPurchaseCar()
	{
		lbCreditsGarage.text = Unibiller.GetCurrencyBalance("credits").ToString();
		NGUITools.SetActive(btDriveIt.gameObject, state: true);
		NGUITools.SetActive(lockedParent.gameObject, state: false);
	}
}
