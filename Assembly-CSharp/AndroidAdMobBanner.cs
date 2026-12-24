using System.Collections.Generic;
using UnityEngine;

public class AndroidAdMobBanner : MonoBehaviour
{
	public string BannersUnityId;

	public GADBannerSize size = GADBannerSize.SMART_BANNER;

	public TextAnchor anchor = TextAnchor.LowerCenter;

	public int width;

	public int height;

	private static Dictionary<string, GoogleMobileAdBanner> _refisterdBanners;

	public static Dictionary<string, GoogleMobileAdBanner> refisterdBanners
	{
		get
		{
			if (_refisterdBanners == null)
			{
				_refisterdBanners = new Dictionary<string, GoogleMobileAdBanner>();
			}
			return _refisterdBanners;
		}
	}

	public string sceneBannerId => Application.loadedLevelName + "_" + base.gameObject.name;

	private void Awake()
	{
		if (Singleton<AndroidAdMobController>.instance.IsInited)
		{
			if (!Singleton<AndroidAdMobController>.instance.BannersUunitId.Equals(BannersUnityId))
			{
				Singleton<AndroidAdMobController>.instance.SetBannersUnitID(BannersUnityId);
			}
		}
		else
		{
			Singleton<AndroidAdMobController>.instance.Init(BannersUnityId);
		}
	}

	private void Start()
	{
		ShowBanner();
	}

	private void OnDestroy()
	{
		HideBanner();
	}

	public void ShowBanner()
	{
		GoogleMobileAdBanner googleMobileAdBanner;
		if (refisterdBanners.ContainsKey(sceneBannerId))
		{
			googleMobileAdBanner = refisterdBanners[sceneBannerId];
		}
		else
		{
			googleMobileAdBanner = Singleton<AndroidAdMobController>.instance.CreateAdBanner(anchor, size);
			refisterdBanners.Add(sceneBannerId, googleMobileAdBanner);
		}
		if (googleMobileAdBanner.IsLoaded && !googleMobileAdBanner.IsOnScreen)
		{
			googleMobileAdBanner.Show();
		}
	}

	public void HideBanner()
	{
		if (!refisterdBanners.ContainsKey(sceneBannerId))
		{
			return;
		}
		GoogleMobileAdBanner googleMobileAdBanner = refisterdBanners[sceneBannerId];
		if (googleMobileAdBanner.IsLoaded)
		{
			if (googleMobileAdBanner.IsOnScreen)
			{
				googleMobileAdBanner.Hide();
			}
		}
		else
		{
			googleMobileAdBanner.ShowOnLoad = false;
		}
	}
}
