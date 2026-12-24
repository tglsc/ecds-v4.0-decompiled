using System;
using System.Collections;
using Prime31.WinPhoneAds;
using UnityEngine;
using UnityEngine.Advertisements;

public class Ads : MonoBehaviour
{
	private const float TIME_DELAY_ADS = 165f;

	private const string KEY_ADCOLONY = "keyAdColonyCounter";

	private const string ADMOB_BANNER_GOOGLEPLAY_ID = "REMOVED";

	private const string ADMOB_INTERSTITIAL_GOOGLEPLAY_ID = "REMOVED";

	private const string ADCOLONY_GOOGLEPLAY_APP_ID = "REMOVED";

	private const string ADCOLONY_GOOGLEPLAY_ZONE_ID = "REMOVED";

	private const string ADCOLONY_GOOGLEPLAY_ZONE_REWARDS_ID = "REMOVED";

	private const string UNITY_ADS_GOOGLEPLAY_ID = "REMOVED";

	private const string UNITY_ADS_GOOGLEPLAY_VIDEO_REWARDS_ZONE = "rewardedVideoZone";

	private const string VUNGLE_GOOGLEPLAY_ID = "com.aim.racing";

	private const string ADMOB_BANNER_AMAZON_ID = "REMOVED";

	private const string ADMOB_INTERSTITIAL_AMAZON_ID = "REMOVED";

	private const string ADCOLONY_AMAZON_APP_ID = "REMOVED";

	private const string ADCOLONY_AMAZON_ZONE_ID = "REMOVED";

	private const string ADCOLONY_AMAZON_ZONE_REWARDS_ID = "REMOVED";

	private const string UNITY_ADS_AMAZON_ID = "";

	private const string UNITY_ADS_AMAZON_VIDEO_REWARDS_ZONE = "";

	private const string VUNGLE_AMAZON_ID = "REMOVED";

	private const string ADCOLONY_IOS_APP_ID = "REMOVED";

	private const string ADCOLONY_IOS_ZONE_ID = "REMOVED";

	private const string ADCOLONY_IOS_ZONE_REWARDS_ID = "REMOVED";

	private const string UNITY_ADS_IOS_ID = "REMOVED";

	private const string UNITY_ADS_IOS_VIDEO_REWARDS_ZONE = "rewardedVideoZone";

	private const string VUNGLE_IOS_ID = "959498315";

	private const string AD_UNIT_ID = "REMOVED";

	private const string APPLICATION_ID = "REMOVED";

	private const int NUM_ADCOLONY = 4;

	private const int TIME_TO_AD = 3;

	private const float VIDEO_AVAILABILITY_CHECK_TIME = 2f;

	private string ADCOLONY_ANDROID_APP_ID;

	private string ADCOLONY_ANDROID_ZONE_ID;

	private string ADCOLONY_ANDROID_ZONE_REWARDS_ID;

	private string VUNGLE_ANDROID_ID;

	private static int counter;

	private int adTemp;

	public UIPanel PnAdsComing;

	public UILabel LbTime;

	private float timeOut = 2f;

	private bool disabledAds;

	public AdmobAdAgent admob;

	private Task videoTask;

	private bool testMode;

	public AmazonAdsSource amazonAdsSource;

	public bool currentVideoAvailableStatus;

	private void OnEnable()
	{
		AdColony.OnVideoFinished = (AdColony.VideoFinishedDelegate)Delegate.Combine(AdColony.OnVideoFinished, new AdColony.VideoFinishedDelegate(OnVideoFinished));
		EventSubscriptionsForRewards();
	}

	private void OnDisable()
	{
		AdColony.OnVideoFinished = (AdColony.VideoFinishedDelegate)Delegate.Remove(AdColony.OnVideoFinished, new AdColony.VideoFinishedDelegate(OnVideoFinished));
		EventUnsubscriptionsForRewards();
	}

	private void Awake()
	{
		SetIds();
	}

	private void Start()
	{
		counter = PlayerPrefs.GetInt("keyAdColonyCounter", 1);
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		adTemp = 3;
		Vungle.init(VUNGLE_ANDROID_ID, "959498315");
		AdColony.Configure("version:1.0,store:google", ADCOLONY_ANDROID_APP_ID, ADCOLONY_ANDROID_ZONE_ID, ADCOLONY_ANDROID_ZONE_REWARDS_ID);
		if (MySingleton<Manager>.Instance.platform == Manager.Platform.Amazon)
		{
			amazonAdsSource.Init();
		}
		LoadIntersticial();
	}

	private void SetIds()
	{
		if (MySingleton<Manager>.Instance.platform == Manager.Platform.GooglePlay)
		{
			admob.bannerAdUnitIdAndroid = "REMOVED";
			admob.interstitialAdUnitIdAndroid = "REMOVED";
			ADCOLONY_ANDROID_APP_ID = "REMOVED";
			ADCOLONY_ANDROID_ZONE_ID = "REMOVED";
			ADCOLONY_ANDROID_ZONE_REWARDS_ID = "REMOVED";
			VUNGLE_ANDROID_ID = "com.aim.racing";
		}
		if (MySingleton<Manager>.Instance.platform == Manager.Platform.Amazon)
		{
			admob.bannerAdUnitIdAndroid = "REMOVED";
			admob.interstitialAdUnitIdAndroid = "REMOVED";
			ADCOLONY_ANDROID_APP_ID = "REMOVED";
			ADCOLONY_ANDROID_ZONE_ID = "REMOVED";
			ADCOLONY_ANDROID_ZONE_REWARDS_ID = "REMOVED";
			VUNGLE_ANDROID_ID = "REMOVED";
		}
	}

	private void LoadWPBanner()
	{
		Debug.Log("LoadWPBanner");
		WinPhoneAdConfig winPhoneAdConfig = new WinPhoneAdConfig();
		winPhoneAdConfig.adUnitId = "REMOVED";
		winPhoneAdConfig.applicationId = "REMOVED";
		winPhoneAdConfig.verticalAlignment = WinPhoneAdVerticalAlignment.Bottom;
		winPhoneAdConfig.width = 480.0;
		winPhoneAdConfig.height = 80.0;
		winPhoneAdConfig.margins = new RectOffset(0, 0, 0, 0);
		WinPhoneAdConfig adConfig = winPhoneAdConfig;
		WinPhoneAd.createAdControl(adConfig);
	}

	public void ShowAdmobOrAdColony()
	{
		if (disabledAds)
		{
			return;
		}
		counter++;
		PlayerPrefs.SetInt("keyAdColonyCounter", counter);
		if (Application.levelCount == 2)
		{
			RestartCounter();
		}
		if (counter % 4 == 0)
		{
			string aDCOLONY_ANDROID_ZONE_ID = ADCOLONY_ANDROID_ZONE_ID;
			if (AdColony.IsVideoAvailable(aDCOLONY_ANDROID_ZONE_ID))
			{
				AdColony.ShowVideoAd(aDCOLONY_ANDROID_ZONE_ID);
				return;
			}
		}
		if (MySingleton<Manager>.Instance.platform == Manager.Platform.Amazon && amazonAdsSource.CanShowAd())
		{
			amazonAdsSource.ShowInterstitial();
			return;
		}
		AdmobAd.Instance().ShowInterstitialAd();
		LoadIntersticial();
	}

	private void OnLevelWasLoaded(int level)
	{
		if (!disabledAds)
		{
			if (level == 2)
			{
				RestartCounter();
			}
			else
			{
				CancelInvoke("ShowCounterAds");
			}
		}
	}

	public void RestartCounter()
	{
		if (!disabledAds)
		{
			CancelInvoke("ShowCounterAds");
			InvokeRepeating("ShowCounterAds", 165f, 165f);
		}
	}

	private void ShowCounterAds()
	{
		if (!disabledAds)
		{
			NGUITools.SetActive(PnAdsComing.gameObject, state: true);
			InvokeRepeating("AdTime", 1f, 1f);
			Invoke("ShowAdmobOrAdColony", 3f);
		}
	}

	public void CancelPnMsg()
	{
		if (!disabledAds)
		{
			CancelInvoke("ShowAdmobOrAdColony");
			CancelInvoke("AdTime");
			adTemp = 3;
			LbTime.text = $"AD IN ... {adTemp}";
			NGUITools.SetActive(PnAdsComing.gameObject, state: false);
		}
	}

	private void AdTime()
	{
		if (!disabledAds)
		{
			if (adTemp >= 0)
			{
				adTemp--;
			}
			if (adTemp < 0)
			{
				CancelInvoke("AdTime");
				adTemp = 3;
				NGUITools.SetActive(PnAdsComing.gameObject, state: false);
			}
			LbTime.text = $"AD IN ... {adTemp}";
		}
	}

	public void LoadIntersticial()
	{
		if (!disabledAds)
		{
			Invoke("DoLoadIntersticial", 0.2f);
		}
	}

	private void DoLoadIntersticial()
	{
		if (!disabledAds)
		{
			AdmobAd.Instance().LoadInterstitialAd(hide: true);
		}
	}

	public void DisableAllAds()
	{
		AdmobAd.Instance().DisableAd();
		disabledAds = true;
		CancelInvoke("ShowAdmobOrAdColony");
		CancelInvoke("AdTime");
		CancelInvoke("DoLoadIntersticial");
	}

	private void OnVideoFinished(bool var)
	{
		MySingleton<Manager>.Instance.AdsEnded();
	}

	public void OnBannerAdFailed(string error)
	{
		Debug.LogError(error);
		Invoke("ShowBannerAd", 5f);
	}

	public void ShowBannerAd()
	{
		AdmobAd.Instance().LoadBannerAd(AdmobAd.BannerAdType.Universal_SmartBanner, AdmobAd.AdLayout.Bottom_Centered);
	}

	private void EventSubscriptionsForRewards()
	{
		AdColony.OnV4VCResult = (AdColony.V4VCResultDelegate)Delegate.Combine(AdColony.OnV4VCResult, new AdColony.V4VCResultDelegate(OnVideoRewardCompleteAdColony));
		Vungle.onAdViewedEvent += OnVideoRewardCompleteVungle;
		StartCoroutine(UpdateVideoAvailableStatus());
	}

	private void EventUnsubscriptionsForRewards()
	{
		AdColony.OnV4VCResult = (AdColony.V4VCResultDelegate)Delegate.Remove(AdColony.OnV4VCResult, new AdColony.V4VCResultDelegate(OnVideoRewardCompleteAdColony));
		Vungle.onAdViewedEvent -= OnVideoRewardCompleteVungle;
		StopCoroutine(UpdateVideoAvailableStatus());
	}

	private IEnumerator UpdateVideoAvailableStatus()
	{
		bool isVideoRewardsAvailable = MySingleton<Manager>.Instance.ads.IsVideoRewardAvailable();
		if (isVideoRewardsAvailable != currentVideoAvailableStatus)
		{
			currentVideoAvailableStatus = isVideoRewardsAvailable;
			if ((bool)MySingleton<Manager>.Instance.guiCurrentLogic)
			{
				MySingleton<Manager>.Instance.guiCurrentLogic.OnVideoRewardsAvailabilityChanged(currentVideoAvailableStatus);
			}
		}
		yield return StartCoroutine(CoroutineUtil.WaitForRealSeconds(2f));
		StartCoroutine(UpdateVideoAvailableStatus());
	}

	private void OnVideoRewardCompleteAdColony(bool success, string name, int amount)
	{
		OnVideoRewardComplete(success);
	}

	private void OnVideoRewardCompleteUnityAds(ShowResult showResult)
	{
		OnVideoRewardComplete(showResult == ShowResult.Finished);
	}

	private void OnVideoRewardCompleteVungle(double watched, double length)
	{
		OnVideoRewardComplete(length - watched < 1.0);
	}

	private void OnVideoRewardComplete(bool success)
	{
		if (success)
		{
			videoTask.SetProgress(1f);
			MySingleton<Manager>.Instance.guiCurrentLogic.OnVideoRewardsFinished(videoTask);
		}
	}

	public bool IsVideoRewardAvailable()
	{
		if (AdColony.IsV4VCAvailable() || AdColony.IsV4VCAvailable(ADCOLONY_ANDROID_ZONE_REWARDS_ID))
		{
			return true;
		}
		if (Vungle.isAdvertAvailable())
		{
			return true;
		}
		return false;
	}

	public void ShowVideoReward(Task task)
	{
		videoTask = task;
		if (AdColony.IsV4VCAvailable() || AdColony.IsV4VCAvailable(ADCOLONY_ANDROID_ZONE_REWARDS_ID))
		{
			AdColony.ShowV4VC(popup_result: false, ADCOLONY_ANDROID_ZONE_REWARDS_ID);
		}
		else if (Vungle.isAdvertAvailable())
		{
			Vungle.playAd(incentivized: true, string.Empty);
		}
	}

	public void TryShowAdColony()
	{
		if (AdColony.IsV4VCAvailable() || AdColony.IsV4VCAvailable(ADCOLONY_ANDROID_ZONE_REWARDS_ID))
		{
			AdColony.ShowV4VC(popup_result: false, ADCOLONY_ANDROID_ZONE_REWARDS_ID);
		}
	}

	public void TryShowVungle()
	{
		if (Vungle.isAdvertAvailable())
		{
			Vungle.playAd(incentivized: true, string.Empty);
		}
	}

	public void TryShowUnityAds()
	{
		if (Advertisement.isReady("rewardedVideoZone"))
		{
			ShowOptions showOptions = new ShowOptions();
			showOptions.pause = true;
			showOptions.resultCallback = OnVideoRewardCompleteUnityAds;
			Advertisement.Show("rewardedVideoZone", showOptions);
		}
	}
}
