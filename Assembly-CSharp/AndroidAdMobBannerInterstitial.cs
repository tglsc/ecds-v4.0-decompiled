using UnityEngine;

public class AndroidAdMobBannerInterstitial : MonoBehaviour
{
	public string InterstitialUnityId;

	public string sceneBannerId => Application.loadedLevelName + "_" + base.gameObject.name;

	private void Awake()
	{
		if (Singleton<AndroidAdMobController>.instance.IsInited)
		{
			if (!Singleton<AndroidAdMobController>.instance.InterstisialUnitId.Equals(InterstitialUnityId))
			{
				Singleton<AndroidAdMobController>.instance.SetInterstisialsUnitID(InterstitialUnityId);
			}
		}
		else
		{
			Singleton<AndroidAdMobController>.instance.Init(InterstitialUnityId);
		}
	}

	private void Start()
	{
		ShowBanner();
	}

	public void ShowBanner()
	{
		Singleton<AndroidAdMobController>.instance.StartInterstitialAd();
	}
}
