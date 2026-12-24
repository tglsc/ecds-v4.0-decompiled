using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUIGameLogic : GUILogic
{
	public const string GAME_OBJECT_NAME = "GUIGameLogic";

	public const string ISLAND_ID = "com.aim.racingisland";

	public const string TO_UNLOCK = "to_unlock";

	public const string OTHER_GAME = "other_game";

	public const string UNITS_KMH_SPRITE_NAME = "kmh";

	public const string UNITS_MPH_SPRITE_NAME = "mph";

	public static readonly Color COLOR_SELECTED = Color.white;

	public static readonly Color COLOR_UNSELECTED = new Color(1f, 1f, 1f, 0.5f);

	public static readonly Color COLOR_DARK_GRAY = new Color(0.6f, 0.6f, 0.6f);

	public static readonly Color COLOR_MAGENTA = new Color(1f, 0f, 0.35f);

	public UIWidget btTaskCompleteHUD;

	public UIWidget btTaskCompletePause;

	public UIPanel pnPause;

	public UILabel lbTotalDistance;

	public UIPanel pnHud;

	public UIPanel pnChangeZone;

	public UIPanel pnCantPaint;

	public UISprite spAbsStatus;

	public UISprite spTcStatus;

	public UISprite spEspStatus;

	public UIButton controlsWheelButton;

	public UIButton controlsAccelButton;

	public UIButton controlsArrowsButton;

	public UILabel lbGear;

	public UILabel lbSpeed;

	public UISprite spRevs;

	public UISprite spUnits;

	public UILabel lbControl;

	public UILabel lbUnits;

	public UILabel lbMusic;

	public UISlider btSliderVolume;

	public UILabel lbCredits;

	public GameObject arrows;

	public GameObject steeringWheel;

	[HideInInspector]
	public BackButtonGame backButton;

	private GameLogic logic;

	private Ads ads;

	public UIPanel pnAds;

	public UILabel lbTimeAd;

	public UISprite spSpeedUnit;

	public UILabel lbOdometer;

	public UILabel lbUnitsOdo;

	public UISprite btUnits;

	public UIPanel pnCarUnlocked;

	public UISprite spUnlockedCar;

	public UIPanel pnCollectablesLeft;

	public UILabel lbCollectablesLeft;

	public UISprite spCollectableLeft;

	public UIPanel pnLoadingBg;

	public UISprite spMiniLoading;

	public InfoCar nextCarByDistance;

	public int carUnlocked;

	public Font normalFont;

	public Font boldFont;

	public UILabel lbToUnlock;

	public UISprite spIsland;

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

	public UISprite spNextCar;

	public UIWidget btNextToUnlock;

	public GameObject collectablesLimpeza;

	public GameObject btRemoveAds;

	public LocalizedPriceForElement lbPrice;

	public UILabel lbInfoTitle;

	public UILabel lbInfoText;

	private void Start()
	{
		logic = MySingleton<Manager>.Instance.gameLogic;
		collectablesLimpeza.SetActive(value: true);
		MySingleton<Manager>.Instance.guiGameLogic = this;
		logic.guiLogic = this;
		HideRemoveAdsButtonIfBought();
		ads = MySingleton<Manager>.Instance.ads;
		ads.PnAdsComing = pnAds;
		ads.LbTime = lbTimeAd;
		MySingleton<Manager>.Instance.carUnlockedId = -1;
		logic.musicAudioSource.volume = SettingsManager.GetMusicVolume();
		backButton = base.gameObject.AddMissingComponent<BackButtonGame>();
		NextCarToUnlock();
		UpdateGUI();
		MySingleton<Manager>.Instance.analytics.LogScreen("Menu");
	}

	private void OnDisable()
	{
		CancelInvoke("CheckForNewCarAvailable");
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		UpdateCredits();
		UpdateTasksSprites();
		InvokeRepeating("CheckForNewCarAvailable", 0f, 0.5f);
	}

	private void UpdatePriceForInApps()
	{
		lbPrice.LocalizeLabel();
	}

	public override void UpdateLocalizeLabels()
	{
		UpdateUnlockNextCar();
	}

	private void LateUpdate()
	{
		UpdateHUD();
	}

	private void UpdateHUD()
	{
		lbGear.text = logic.GetGear();
		lbSpeed.text = logic.GetSpeed().ToString();
		spRevs.fillAmount = logic.GetRevs01Range();
		lbOdometer.text = Converter.MetersToCurrentUnits(MySingleton<Manager>.Instance.stats.metersDrove, includeUnits: false, includeDecimals: true);
	}

	private void UpdateGUI()
	{
		UpdateCredits();
		RefreshUnits();
		UpdateUnlockNextCar();
		ReloadSettings();
		UpdateTasksSprites();
		HideRemoveAdsButtonIfBought();
	}

	private void UpdateCredits()
	{
		lbTotalDistance.text = Converter.MetersToCurrentUnits(MySingleton<Manager>.Instance.stats.metersDrove, includeUnits: true, includeDecimals: true);
		lbCredits.text = Unibiller.GetCurrencyBalance("credits").ToString();
	}

	private void UpdateTasksSprites()
	{
		NGUITools.SetActive(btTaskCompleteHUD.gameObject, MySingleton<Manager>.Instance.taskManager.HasCompletedTasks());
		NGUITools.SetActive(btTaskCompletePause.gameObject, MySingleton<Manager>.Instance.taskManager.HasCompletedTasks());
	}

	private void NextCarToUnlock()
	{
		InfoCar[] carsInfoPrefabs = MySingleton<Manager>.Instance.carsInfoPrefabs;
		for (int i = 0; i != carsInfoPrefabs.Length; i++)
		{
			InfoCar infoCar = carsInfoPrefabs[i];
			if (infoCar.id != 1 && !infoCar.isBought && !infoCar.purchasable && infoCar.price > (float)MySingleton<Manager>.Instance.stats.metersDrove)
			{
				nextCarByDistance = infoCar;
				carUnlocked = i;
				return;
			}
		}
		nextCarByDistance = null;
		carUnlocked++;
	}

	public void CheckForNewCarAvailable()
	{
		if (nextCarByDistance == null)
		{
			CancelInvoke("CheckForNewCarAvailable");
			return;
		}
		UnlockThisCar(nextCarByDistance);
		NextCarToUnlock();
	}

	public void UnlockTheseCars(List<InfoCar> infoCar)
	{
		foreach (InfoCar item in infoCar)
		{
			UnlockThisCar(item);
		}
	}

	public void UnlockThisCar(InfoCar infoCar)
	{
		if ((float)MySingleton<Manager>.Instance.stats.metersDrove >= infoCar.price && infoCar.price > 0f && (!infoCar.isCollectable || (infoCar.isCollectable && MySingleton<Manager>.Instance.stats.AllCollectedForThisCar(infoCar))))
		{
			infoCar.isBought = true;
			spUnlockedCar.GetComponent<UISprite>().spriteName = infoCar.iconName;
			NGUITools.SetActive(pnCarUnlocked.gameObject, state: true);
			MySingleton<Manager>.Instance.carUnlockedId = infoCar.id;
			Invoke("DisableNewCarAvailable", 10f);
		}
	}

	public void ShowCollectablePanel(Collectables.CollectableType collectableType)
	{
		int count = MySingleton<Manager>.Instance.stats.collectablesCounter[collectableType].Count;
		int count2 = MySingleton<Manager>.Instance.stats.maxCollectables[collectableType].Count;
		lbCollectablesLeft.text = $"{count}/{count2}";
		spCollectableLeft.spriteName = Collectables.GetIconNameFor(collectableType);
		NGUITools.SetActiveSelf(pnCollectablesLeft.gameObject, state: true);
		Invoke("HideCollectablesPanel", 3f);
	}

	public void HideCollectablesPanel()
	{
		NGUITools.SetActiveSelf(pnCollectablesLeft.gameObject, state: false);
	}

	public void ShowCantPaintPanel()
	{
		NGUITools.SetActive(pnCantPaint.gameObject, state: true);
		Invoke("HideCantPaintPanel", 3f);
	}

	public void HideCantPaintPanel()
	{
		NGUITools.SetActive(pnCantPaint.gameObject, state: false);
	}

	public void ShowMiniLoading()
	{
		NGUITools.SetActive(pnLoadingBg.gameObject, state: true);
		spMiniLoading.alpha = 0f;
		TweenAlpha component = spMiniLoading.GetComponent<TweenAlpha>();
		component.ResetToBeginning();
		component.PlayForward();
		NGUITools.SetActive(spMiniLoading.gameObject, state: true);
	}

	public void HideMiniLoading()
	{
		spMiniLoading.alpha = 0f;
		NGUITools.SetActive(spMiniLoading.gameObject, state: false);
		NGUITools.SetActive(pnLoadingBg.gameObject, state: false);
	}

	public void DisableNewCarAvailable()
	{
		MySingleton<Manager>.Instance.carUnlockedId = -1;
		NGUITools.SetActive(pnCarUnlocked.gameObject, state: false);
	}

	public void ChangeAbs()
	{
		bool flag = logic.ChangeAbs();
		spAbsStatus.spriteName = ((!flag) ? "off" : "on");
	}

	public void ChangeEsp()
	{
		bool flag = logic.ChangeEsp();
		spEspStatus.spriteName = ((!flag) ? "off" : "on");
	}

	public void ChangeTc()
	{
		bool flag = logic.ChangeTc();
		spTcStatus.spriteName = ((!flag) ? "off" : "on");
	}

	public void NextCamera()
	{
		logic.NextCamera();
	}

	public void Gas(bool isPressed)
	{
		logic.Gas(isPressed);
	}

	public void Brake(bool isPressed)
	{
		logic.Brake(isPressed);
	}

	public void HandBrake(bool isPressed)
	{
		logic.Handbrake(isPressed);
	}

	public void DirLeft(bool isPressed)
	{
		logic.DirLeft(isPressed);
	}

	public void DirRight(bool isPressed)
	{
		logic.DirRight(isPressed);
	}

	public void Repair()
	{
		logic.Repair();
	}

	public void PauseMode()
	{
		StartCoroutine(WaitAndPutAd());
		PauseWithNoAds();
	}

	public void PauseWithNoAds()
	{
		MySingleton<Manager>.Instance.carUnlockedId = -1;
		MySingleton<Manager>.Instance.paused = true;
		backButton.function = GUIGameButton.GameButtonFunction.Resume;
		ShowPause();
		AudioListener.volume = 0f;
		logic.ResetCarInput();
		Time.timeScale = 0f;
	}

	private void ShowPause()
	{
		UpdateGUI();
		NGUITools.SetActive(pnPause.gameObject, state: true);
		NGUITools.SetActive(pnHud.gameObject, state: false);
	}

	public void Resume()
	{
		MySingleton<Manager>.Instance.paused = false;
		backButton.function = GUIGameButton.GameButtonFunction.Pause;
		ShowHUD();
		AudioListener.volume = 1f;
		SettingsManager.SetMusicVolume(btSliderVolume.value);
		logic.musicAudioSource.volume = SettingsManager.GetMusicVolume();
		Time.timeScale = 1f;
	}

	public void Restart()
	{
		ShowLoading();
		Time.timeScale = 1f;
		Application.LoadLevel(2);
	}

	public void ShowHUD()
	{
		NGUITools.SetActive(pnHud.gameObject, state: true);
		NGUITools.SetActive(pnPause.gameObject, state: false);
		NGUITools.SetActive(pnChangeZone.gameObject, state: false);
	}

	public void HideHUD()
	{
		NGUITools.SetActive(pnHud.gameObject, state: false);
	}

	public void ShowChangeZonePanel()
	{
		NGUITools.SetActive(pnChangeZone.gameObject, state: true);
		NGUITools.SetActive(pnHud.gameObject, state: false);
	}

	public void ShowLoading()
	{
		Object.Instantiate(MySingleton<Manager>.Instance.UIRootLoading);
	}

	public void BackToMenu()
	{
		Time.timeScale = 1f;
		AudioListener.volume = 1f;
		MySingleton<Manager>.Instance.paused = false;
		ShowLoading();
		MySingleton<Manager>.Instance.analytics.NotifyGameModeFinished();
		Application.LoadLevel(1);
	}

	public void BackToMenuWithAd()
	{
		BackToMenu();
	}

	public void OpenCompleteTask()
	{
		PauseWithNoAds();
		OpenStore();
	}

	public void Reset()
	{
		logic.Reset();
	}

	public void ReloadSettings()
	{
		controlsWheelButton.defaultColor = COLOR_DARK_GRAY;
		controlsAccelButton.defaultColor = COLOR_DARK_GRAY;
		controlsArrowsButton.defaultColor = COLOR_DARK_GRAY;
		switch (MySingleton<Manager>.Instance.controls)
		{
		case Manager.Controls.Acelerometer:
			controlsAccelButton.defaultColor = COLOR_SELECTED;
			NGUITools.SetActive(arrows, state: false);
			NGUITools.SetActive(steeringWheel, state: false);
			break;
		case Manager.Controls.Buttons:
			controlsArrowsButton.defaultColor = COLOR_SELECTED;
			NGUITools.SetActive(arrows, state: true);
			NGUITools.SetActive(steeringWheel, state: false);
			break;
		default:
			controlsWheelButton.defaultColor = COLOR_SELECTED;
			NGUITools.SetActive(arrows, state: false);
			NGUITools.SetActive(steeringWheel, state: true);
			break;
		}
		btSliderVolume.value = SettingsManager.GetMusicVolume();
		CarSettings component = logic.car.GetComponent<CarSettings>();
		spAbsStatus.spriteName = ((!component.abs) ? "off" : "on");
		spTcStatus.spriteName = ((!component.tc) ? "off" : "on");
		spEspStatus.spriteName = ((!component.esp) ? "off" : "on");
	}

	public void HideRemoveAdsButtonIfBought()
	{
		if (Unibiller.GetPurchaseCount("com.aim.racing.removeads") > 0)
		{
			NGUITools.SetActive(btRemoveAds, state: false);
		}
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

	public void HidePanelInfo()
	{
		NGUITools.SetActive(pnPause.gameObject, state: true);
		backButton.function = GUIGameButton.GameButtonFunction.Resume;
	}

	public void RemoveAds()
	{
		MySingleton<Manager>.Instance.currentLoadingPurchasePanel = Object.Instantiate(MySingleton<Manager>.Instance.pnLoadingPurchase) as GameObject;
		PurchasableItem purchasableItemById = Unibiller.GetPurchasableItemById("com.aim.racing.removeads");
		MySingleton<Manager>.Instance.unibill.InitiatePurchase(purchasableItemById);
	}

	public override void OnTaskFinished(Task finishedTask)
	{
		UpdateTasksSprites();
	}

	public void GoToGaraje()
	{
		MySingleton<Manager>.Instance.carUnlockedId = nextCarByDistance.id;
		BackToMenu();
	}

	private void UpdateUnlockNextCar()
	{
		if ((bool)nextCarByDistance)
		{
			spNextCar.spriteName = nextCarByDistance.iconName;
			lbToUnlock.text = Localization.Get("to_unlock");
			foreach (Transform item in UnlocksGrid.transform)
			{
				NGUITools.SetActive(item.gameObject, state: false);
			}
			NGUITools.SetActive(spIsland.gameObject, state: false);
			NGUITools.SetActive(spNextCar.gameObject, state: true);
			btNextToUnlock.GetComponent<GUIGameButton>().function = GUIGameButton.GameButtonFunction.NewCar;
			bool flag = true;
			if (nextCarByDistance.price > 0f)
			{
				float num = Mathf.Max(nextCarByDistance.price - (float)MySingleton<Manager>.Instance.stats.metersDrove, 0f);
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
			if (nextCarByDistance.collectableType != 0)
			{
				lbCollectables.text = string.Format(Localization.Get("collectablesLeft"), MySingleton<Manager>.Instance.stats.GetCollectablesRemainingForThisCar(nextCarByDistance));
				spMiniCar.spriteName = Collectables.GetIconNameFor(nextCarByDistance.collectableType);
				if (MySingleton<Manager>.Instance.stats.AllCollectedForThisCar(nextCarByDistance))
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
			if (nextCarByDistance.mustBeLoggedInFacebook)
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
			return;
		}
		foreach (Transform item2 in UnlocksGrid.transform)
		{
			NGUITools.SetActive(item2.gameObject, state: false);
		}
		NGUITools.SetActive(spNextCar.gameObject, state: false);
		NGUITools.SetActive(spIsland.gameObject, state: true);
		lbToUnlock.text = Localization.Get("other_game");
		btNextToUnlock.GetComponent<GUIGameButton>().function = GUIGameButton.GameButtonFunction.GoToIsland;
	}

	public void GoToIsland()
	{
		Application.OpenURL("market://details?id=com.aim.racingisland");
	}

	private IEnumerator WaitAndPutAd()
	{
		yield return StartCoroutine(CoroutineUtil.WaitForRealSeconds(0.5f));
		MySingleton<Manager>.Instance.ads.RestartCounter();
		MySingleton<Manager>.Instance.ads.CancelPnMsg();
		MySingleton<Manager>.Instance.ads.ShowAdmobOrAdColony();
	}

	public void SetUnits(SettingsManager.Units newUnits)
	{
		logic.SetUnits(newUnits);
		RefreshUnits();
		RefreshGUI();
	}

	private void RefreshGUI()
	{
		lbTotalDistance.text = Converter.MetersToCurrentUnits(MySingleton<Manager>.Instance.stats.metersDrove, includeUnits: true, includeDecimals: true);
		if ((bool)nextCarByDistance)
		{
			float value = Mathf.Max(nextCarByDistance.price - (float)MySingleton<Manager>.Instance.stats.metersDrove, 0f);
			string arg = Converter.MetersToCurrentUnits(value, includeUnits: true, includeDecimals: true);
			lbDistance.text = string.Format(Localization.Get("distanceLeft"), arg);
		}
	}

	private void RefreshUnits()
	{
		switch (MySingleton<Manager>.Instance.units)
		{
		case SettingsManager.Units.KMH:
			spSpeedUnit.spriteName = "kmh";
			lbUnitsOdo.text = "KM";
			lbUnits.text = "KM/H";
			btUnits.GetComponent<GUIGameButton>().function = GUIGameButton.GameButtonFunction.UnitsMPH;
			break;
		case SettingsManager.Units.MPH:
			spSpeedUnit.spriteName = "mph";
			lbUnitsOdo.text = "MI";
			lbUnits.text = "MPH";
			btUnits.GetComponent<GUIGameButton>().function = GUIGameButton.GameButtonFunction.UnitsKMH;
			break;
		}
	}

	public void VolumeChanged(float value)
	{
		logic.VolumeChanged(value);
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
		string title = Localization.Get("billing_purchase_success");
		ShowPanelInfo(title, " ");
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
	}
}
