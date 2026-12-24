using UnityEngine;

public class GUIStoreLogic : GUILogic
{
	private const string UI_ROOT_NAME_GAME_OBJECT = "UI Root";

	public DailyRewardLogic dailyRewardLogic;

	private GameObject currentUIRootDisabled;

	[SerializeField]
	private UIPanel pnInfoReward;

	[SerializeField]
	private UIPanel pnPackStore;

	[SerializeField]
	private UIPanel pnPurchaseInfo;

	[SerializeField]
	private UIPanel pnStore;

	[SerializeField]
	private UIPanel pnInfoPurchaseFailed;

	[SerializeField]
	private UIPanel pnNoInternet;

	[SerializeField]
	private UILabel lbQuantity;

	[SerializeField]
	private UILabel lbCreditsStore;

	[SerializeField]
	private UILabel lbCreditsStorePack;

	[SerializeField]
	private UILabel lbCreditsDailyRewards;

	[SerializeField]
	private UIPanel pnDailyRewards;

	[SerializeField]
	private UIPanel pnInfo;

	public UILabel lbInfoTitle;

	public UILabel lbInfoText;

	[SerializeField]
	private UIWidget btShowVideo;

	[SerializeField]
	private UIWidget lbVideoNotAvailable;

	public UIPanel pnLoadingPurchase;

	[HideInInspector]
	public BackButtonStore backButton;

	public AudioSource rewardClaimedSound;

	public UIGrid carsGrid;

	public int currentCarId;

	public InfoCar.PurchasablePack currentPack;

	public UILabel lbPurchaseInfo;

	private GameObject currentCar;

	public Transform spinner;

	public UIWidget btBuyPack;

	public UIWidget btBuyCar;

	public UIWidget btPackBought;

	public UIPanel pnScrollViewCars;

	public UISprite spSoloPack;

	public UISprite spriteCar;

	public UISprite spriteCredits;

	public Camera mainCamera;

	public UIDailyRewardSpriteLogic[] dailyRewardSprites;

	public UIWidget btClaimDailyReward;

	public UILabel lbDailyReward;

	public UILabel lbDailyRewardsInfo;

	public UISprite spCarReward;

	public UIWidget btOkInfoReward;

	private void Awake()
	{
		MySingleton<Manager>.Instance.guiStoreLogic = this;
		if (backButton == null)
		{
			backButton = base.gameObject.AddComponent<BackButtonStore>();
		}
		MySingleton<Manager>.Instance.taskManager.taskWatchVideoForCredits = new Task(TaskManager.TaskId.WatchVideoForCredits.ToString(), new RewardCredit(150));
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		currentUIRootDisabled = GameObject.Find("UI Root");
		if (!currentUIRootDisabled)
		{
			Debug.LogError("Revisar que el UI Root de la escena se llama como indica la constante UI_ROOT_NAME_GAME_OBJECT");
		}
		NGUITools.SetActive(currentUIRootDisabled.gameObject, state: false);
		UpdateGUI();
		ShowInfoIfFlag();
		ShowPurchasablePack();
		ShowInfoPanel(MySingleton<Manager>.Instance.storeInitData.titleInfo, MySingleton<Manager>.Instance.storeInitData.textInfo, MySingleton<Manager>.Instance.storeInitData.InfoStore);
	}

	private void OnDisable()
	{
		NGUITools.SetActive(currentUIRootDisabled.gameObject, state: true);
		currentUIRootDisabled = null;
	}

	public void ShowInfoPanel(string title, string info, bool show)
	{
		if (title != null && title != string.Empty)
		{
			lbInfoTitle.text = title;
		}
		if (info != null && info != string.Empty)
		{
			lbInfoText.text = info;
		}
		MySingleton<Manager>.Instance.storeInitData.titleInfo = null;
		MySingleton<Manager>.Instance.storeInitData.textInfo = null;
		MySingleton<Manager>.Instance.storeInitData.InfoStore = false;
		if (show)
		{
			NGUITools.SetActive(pnStore.gameObject, state: false);
			NGUITools.SetActive(pnInfo.gameObject, state: true);
		}
	}

	public void ShowInfoRewardPanel(string amount)
	{
		lbQuantity.text = amount;
		UIAutoResizeLabel component = lbQuantity.GetComponent<UIAutoResizeLabel>();
		if ((bool)component)
		{
			component.RecenterInParent();
		}
		rewardClaimedSound.ignoreListenerVolume = true;
		rewardClaimedSound.Play();
		backButton.function = GUIStoreButton.StoreButtonFunction.HideInfoPanel;
		NGUITools.SetActive(pnInfoReward.gameObject, state: true);
	}

	public void HideInfoPanel()
	{
		NGUITools.SetActive(pnInfoReward.gameObject, state: false);
		NGUITools.SetActive(pnPurchaseInfo.gameObject, state: false);
		backButton.function = GUIStoreButton.StoreButtonFunction.ExitStore;
	}

	public void ShowInfoPurchaseFailedPanel()
	{
		NGUITools.SetActive(pnInfoPurchaseFailed.gameObject, state: true);
		backButton.function = GUIStoreButton.StoreButtonFunction.HideInfoPurchaseFailed;
	}

	public void HideInfoPurchaseFailedPanel()
	{
		NGUITools.SetActive(pnInfoPurchaseFailed.gameObject, state: false);
		backButton.function = GUIStoreButton.StoreButtonFunction.ExitStore;
	}

	public void UpdateGUI()
	{
		UpdateCredits();
		UpdateRewards();
		OnVideoRewardsAvailabilityChanged(MySingleton<Manager>.Instance.ads.IsVideoRewardAvailable());
	}

	public void UpdateCredits()
	{
		lbCreditsStore.text = Unibiller.GetCurrencyBalance("credits").ToString();
		lbCreditsStorePack.text = Unibiller.GetCurrencyBalance("credits").ToString();
		lbCreditsDailyRewards.text = Unibiller.GetCurrencyBalance("credits").ToString();
	}

	public void UpdateRewards()
	{
		if (!SettingsManager.IsFirstTimeLastDayReward("keyFirstTimeLastDayDayliReward"))
		{
			NGUITools.SetActive(spriteCar.gameObject, state: false);
			NGUITools.SetActive(spriteCredits.gameObject, state: true);
		}
		if (dailyRewardLogic.UpdateDailyReward())
		{
			btClaimDailyReward.GetComponent<TweenColor>().enabled = true;
			btClaimDailyReward.GetComponent<TweenScale>().enabled = true;
			lbDailyReward.text = Localization.Get("claim");
			return;
		}
		TweenColor component = btClaimDailyReward.GetComponent<TweenColor>();
		component.enabled = false;
		btClaimDailyReward.GetComponent<TweenScale>().enabled = false;
		btClaimDailyReward.GetComponent<UISprite>().color = component.from;
		btClaimDailyReward.transform.localScale = Vector3.one;
		lbDailyReward.text = Localization.Get("view");
	}

	public override void UpdateLocalizeLabels()
	{
	}

	public void ShowVideoRewardForCredits()
	{
		if (MySingleton<Manager>.Instance.ads.IsVideoRewardAvailable())
		{
			MySingleton<Manager>.Instance.ads.ShowVideoReward(new Task(TaskManager.TaskId.WatchVideoForCredits.ToString(), new RewardCredit(150)));
		}
	}

	public void ShowInternetFailedPanel(bool show)
	{
		if (show)
		{
			backButton.function = GUIStoreButton.StoreButtonFunction.HideInternetFailPanel;
		}
		NGUITools.SetActive(pnNoInternet.gameObject, show);
	}

	public void ShowDailyRewardsPanel(bool show)
	{
		if (show)
		{
			dailyRewardLogic.UpdateDailyReward();
			backButton.function = GUIStoreButton.StoreButtonFunction.HideDailyRewardsPanel;
		}
		else
		{
			backButton.function = GUIStoreButton.StoreButtonFunction.ExitStore;
		}
		NGUITools.SetActive(pnDailyRewards.gameObject, show);
	}

	public void ShowEarnedCar()
	{
		MySingleton<Manager>.Instance.carUnlockedId = 25;
		ExitStore();
		if (MySingleton<Manager>.Instance.storeInitData.lastSceneLoaded == 2)
		{
			MySingleton<Manager>.Instance.guiGameLogic.BackToMenu();
		}
		else
		{
			Application.LoadLevel(1);
		}
	}

	public void ClaimReward()
	{
		dailyRewardLogic.ClaimDay();
		UpdateGUI();
	}

	public void CanCollectLogic(int day)
	{
		for (int i = 0; i < 5; i++)
		{
			if (i < day)
			{
				dailyRewardSprites[i].ShowDone();
			}
			else if (i == day)
			{
				dailyRewardSprites[i].ShowToday();
			}
			else if (i == day + 1)
			{
				dailyRewardSprites[i].ShowTomorrow();
			}
			else
			{
				dailyRewardSprites[i].HideAll();
			}
		}
	}

	public void CannotCollectLogic(int day)
	{
		for (int i = 0; i < 5; i++)
		{
			if (i < day)
			{
				dailyRewardSprites[i].ShowDone();
			}
			else if (i == day)
			{
				dailyRewardSprites[i].ShowTomorrow();
			}
			else
			{
				dailyRewardSprites[i].HideAll();
			}
		}
	}

	public void ResetLogic(bool lastDay)
	{
		if (!lastDay)
		{
			for (int i = 0; i < 5; i++)
			{
				switch (i)
				{
				case 0:
					dailyRewardSprites[i].ShowToday();
					break;
				case 1:
					dailyRewardSprites[i].ShowTomorrow();
					break;
				default:
					dailyRewardSprites[i].HideAll();
					break;
				}
			}
			return;
		}
		for (int j = 0; j < 5; j++)
		{
			if (j == 0)
			{
				dailyRewardSprites[j].ShowTomorrow();
			}
			else
			{
				dailyRewardSprites[j].HideAll();
			}
		}
	}

	public void ShowPanelInfoReward(decimal value)
	{
		backButton.function = GUIStoreButton.StoreButtonFunction.HideInfoPanel;
		lbQuantity.text = value.ToString();
		if (value < 0m)
		{
			NGUITools.SetActive(spCarReward.gameObject, state: true);
		}
		NGUITools.SetActive(pnInfoReward.gameObject, state: true);
		rewardClaimedSound.ignoreListenerVolume = true;
		rewardClaimedSound.Play();
	}

	public void TestAlmostADay()
	{
		dailyRewardLogic.TestAlmostADay();
	}

	public void TestMoreThanADay()
	{
		dailyRewardLogic.TestMoreThanADay();
	}

	public void ShowPurchasablePack()
	{
		if (MySingleton<Manager>.Instance.storeInitData.pack != 0)
		{
			NGUITools.SetActive(pnStore.gameObject, state: false);
			NGUITools.SetActive(pnPackStore.gameObject, state: true);
			mainCamera = Camera.main;
			mainCamera.enabled = false;
			ShowThisPack(MySingleton<Manager>.Instance.storeInitData.pack, reloadCar: false);
			MySingleton<Manager>.Instance.storeInitData.pack = InfoCar.PurchasablePack.none;
		}
		backButton.function = GUIStoreButton.StoreButtonFunction.ExitStore;
	}

	public void ShowThisPack(InfoCar.PurchasablePack pack, bool reloadCar = true)
	{
		currentPack = pack;
		foreach (Transform item in carsGrid.transform)
		{
			item.gameObject.SetActive(value: false);
		}
		int num = 0;
		bool flag = true;
		bool flag2 = true;
		InfoCar[] carsInfoPrefabs = MySingleton<Manager>.Instance.carsInfoPrefabs;
		foreach (InfoCar infoCar in carsInfoPrefabs)
		{
			if (infoCar.purchasablePack == pack)
			{
				carsGrid.GetChild(num).gameObject.SetActive(value: true);
				carsGrid.GetChild(num).GetComponentInChildren<UISprite>().spriteName = infoCar.iconName;
				carsGrid.GetChild(num).GetComponentInChildren<GUICarId>().carId = infoCar.id;
				if (flag && reloadCar)
				{
					PutCarSpinner(infoCar.id);
					flag = false;
				}
				if (!infoCar.isBought)
				{
					flag2 = false;
				}
				num++;
			}
		}
		if (flag2)
		{
			HideBuyPackButton(show: true);
		}
		else
		{
			HideBuyPackButton(show: false);
		}
	}

	public void BuyThisPack()
	{
		if (Unibiller.GetCurrencyBalance("credits") < 5500m)
		{
			ShowOffersPanel(show: true, isPack: true);
			backButton.function = GUIStoreButton.StoreButtonFunction.HideOffersPanel;
			return;
		}
		rewardClaimedSound.ignoreListenerVolume = true;
		rewardClaimedSound.Play();
		Unibiller.DebitBalance("credits", 5500m);
		InfoCar[] carsInfoPrefabs = MySingleton<Manager>.Instance.carsInfoPrefabs;
		foreach (InfoCar infoCar in carsInfoPrefabs)
		{
			if (infoCar.purchasablePack == currentPack)
			{
				infoCar.isBought = true;
			}
		}
		UpdateCredits();
		HideBuyPackButton(show: true);
		HideSoloPackButton(show: true);
		HideBuyCarButton(show: true);
	}

	public void BuyThisCar()
	{
		if (Unibiller.GetCurrencyBalance("credits") < 3500m)
		{
			ShowOffersPanel(show: true);
			backButton.function = GUIStoreButton.StoreButtonFunction.HideOffersPanel;
			return;
		}
		rewardClaimedSound.ignoreListenerVolume = true;
		rewardClaimedSound.Play();
		Unibiller.DebitBalance("credits", 3500m);
		currentCar.GetComponent<InfoCar>().isBought = true;
		HideBuyCarButton(show: true);
		UpdateCredits();
	}

	public void ShowOffersPanel(bool show, bool isPack = false)
	{
		if (show)
		{
			int num = (int)(3500m - Unibiller.GetCurrencyBalance("credits"));
			if (isPack)
			{
				num = (int)(5500m - Unibiller.GetCurrencyBalance("credits"));
			}
			lbPurchaseInfo.text = string.Format(Localization.Get("need_more_credits_placeholder"), num.ToString());
		}
		NGUITools.SetActive(pnPurchaseInfo.gameObject, show);
		if (!show)
		{
			backButton.function = GUIStoreButton.StoreButtonFunction.ExitStore;
		}
	}

	public void PutCarSpinner(int carId)
	{
		bool flag = true;
		currentCarId = carId;
		if ((bool)currentCar && currentCar.GetComponent<InfoCar>().id != carId)
		{
			NGUITools.Destroy(currentCar);
		}
		if (!currentCar || ((bool)currentCar && currentCar.GetComponent<InfoCar>().id != carId))
		{
			InfoCar infoCar = MySingleton<Manager>.Instance.carsInfoPrefabs[MySingleton<Manager>.Instance.GetIndexArrayPosFromId(carId)];
			GameObject original = Resources.Load(infoCar.idName) as GameObject;
			currentCar = Object.Instantiate(original, spinner.position, spinner.rotation) as GameObject;
			SetLayerCulled(currentCar, LayerMask.NameToLayer("Store"), LayerMask.NameToLayer("Interior"));
			InfoCar infoCar2 = currentCar.AddMissingComponent<InfoCar>();
			infoCar2.Initialize(infoCar);
			currentCar.rigidbody.constraints = (RigidbodyConstraints)10;
			HideBuyCarButton(infoCar2.isBought || !infoCar2.purchasable);
			HideSoloPackButton(infoCar2.isBought || infoCar2.purchasable);
			Camera[] componentsInChildren = currentCar.GetComponentsInChildren<Camera>();
			Camera[] array = componentsInChildren;
			foreach (Camera camera in array)
			{
				camera.gameObject.SetActive(value: false);
			}
			flag = false;
			currentCar.transform.parent = spinner.transform;
		}
		pnScrollViewCars.GetComponent<UIScrollView>().ResetPosition();
	}

	public static void SetLayerCulled(GameObject go, int layer, int layerCulled)
	{
		go.layer = layer;
		Transform transform = go.transform;
		int i = 0;
		for (int childCount = transform.childCount; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.gameObject.layer != layerCulled)
			{
				SetLayerCulled(child.gameObject, layer, layerCulled);
			}
		}
	}

	public void ShowOrHideStore(bool show)
	{
		NGUITools.SetActive(pnStore.gameObject, show);
		NGUITools.SetActive(pnPurchaseInfo.gameObject, !show);
		NGUITools.SetActive(pnPackStore.gameObject, !show);
		backButton.function = GUIStoreButton.StoreButtonFunction.ExitStore;
	}

	public void HideBuyPackButton(bool show)
	{
		NGUITools.SetActive(btBuyPack.gameObject, !show);
		NGUITools.SetActive(btPackBought.gameObject, show);
	}

	public void HideBuyCarButton(bool show)
	{
		NGUITools.SetActive(btBuyCar.gameObject, !show);
	}

	public void HideSoloPackButton(bool show)
	{
		NGUITools.SetActive(spSoloPack.gameObject, !show);
	}

	public override void PurchasesRestored(bool success)
	{
	}

	public override void PurchaseCompleted(PurchaseEvent purchase)
	{
		if (purchase.PurchasedItem.PurchaseType == PurchaseType.Consumable)
		{
			string amount = BillingManager.GetCreditsAmount(purchase.PurchasedItem.LocalId).ToString();
			ShowInfoRewardPanel(amount);
		}
		UpdateGUI();
	}

	public override void PurchaseCanceled(PurchasableItem item)
	{
	}

	public override void PurchaseFailed(PurchasableItem item)
	{
		ShowInfoPurchaseFailedPanel();
	}

	public override void BillerInitialized(UnibillState state)
	{
	}

	public override void OnRewardClaimed(RewardItem reward)
	{
		if (reward is RewardCredit)
		{
			ShowInfoRewardPanel(reward.rewardAmount.ToString());
		}
		UpdateGUI();
	}

	public override void OnVideoRewardsFinished(Task task)
	{
		if (task.IsComplete())
		{
			task.reward.GiveReward();
			ShowInfoRewardPanel(task.reward.rewardAmount.ToString());
		}
		OnVideoRewardsAvailabilityChanged(isAvailable: false);
		MySingleton<Manager>.Instance.ads.currentVideoAvailableStatus = false;
	}

	public override void OnVideoRewardsAvailabilityChanged(bool isAvailable)
	{
		SetBtVideoRewardActive(isAvailable);
	}

	private void SetBtVideoRewardActive(bool isVideoAvailable)
	{
		NGUITools.SetActive(lbVideoNotAvailable.gameObject, !isVideoAvailable);
		NGUITools.SetActive(btShowVideo.gameObject, isVideoAvailable);
	}

	private void ShowInfoIfFlag()
	{
		int num = MySingleton<Manager>.Instance.ConsumeStoreFlag();
		if (num > 0)
		{
			ShowInfoRewardPanel(num.ToString());
		}
	}
}
