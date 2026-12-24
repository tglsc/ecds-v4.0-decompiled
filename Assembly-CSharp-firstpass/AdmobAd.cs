using System;
using System.Collections.Generic;
using UnityEngine;

public class AdmobAd
{
	public enum BannerAdType
	{
		Universal_SmartBanner,
		Universal_Banner_320x50,
		Tablets_IAB_MRect_300x250,
		Tablets_IAB_Banner_468x60,
		Tablets_IAB_LeaderBoard_728x90,
		Tablets_IAB_SkyScraper_160x600
	}

	public enum AdLayout
	{
		Top_Centered,
		Top_Left,
		Top_Right,
		Bottom_Centered,
		Bottom_Left,
		Bottom_Right,
		Middle_Centered,
		Middle_Left,
		Middle_Right
	}

	public enum TagForChildrenDirectedTreatment
	{
		Unset,
		Yes,
		No
	}

	private class AdmobAdNativeHelper : IAdmobAdNativeHelper
	{
		private AndroidJavaObject _plugin;

		public void CreateInstance(string className, string instanceMethod)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(className);
			_plugin = androidJavaClass.CallStatic<AndroidJavaObject>(instanceMethod, new object[0]);
		}

		public void Call(string methodName, params object[] args)
		{
			_plugin.Call(methodName, args);
		}

		public void Call(string methodName, string signature, object arg)
		{
			IntPtr methodID = AndroidJNI.GetMethodID(_plugin.GetRawClass(), methodName, signature);
			AndroidJNI.CallObjectMethod(_plugin.GetRawObject(), methodID, AndroidJNIHelper.CreateJNIArgArray(new object[1] { arg }));
		}

		public ReturnType Call<ReturnType>(string methodName, params object[] args)
		{
			return _plugin.Call<ReturnType>(methodName, args);
		}
	}

	private static AdmobAd _instance;

	private AdmobAd()
	{
		AdmobAdAndroid.Instance().SetNativeHelper(new AdmobAdNativeHelper());
	}

	public static AdmobAd Instance()
	{
		if (_instance == null)
		{
			_instance = new AdmobAd();
		}
		return _instance;
	}

	public void Init(string adUnitId)
	{
		AdmobAdAndroid.Instance().Init(adUnitId, adUnitId, testMode: false);
	}

	public void Init(string bannerAdUnitId, string interstitialAdUnitId)
	{
		AdmobAdAndroid.Instance().Init(bannerAdUnitId, interstitialAdUnitId, testMode: false);
	}

	public void Init(string bannerAdUnitId, string interstitialAdUnitId, bool testMode)
	{
		AdmobAdAndroid.Instance().Init(bannerAdUnitId, interstitialAdUnitId, testMode);
	}

	public void Init(string bannerAdUnitIdAndroid, string interstitialAdUnitIdAndroid, string bannerAdUnitIdIOS, string interstitialAdUnitIdIOS, string bannerAdUnitIdWP, string interstitialAdUnitIdWP, bool testMode)
	{
		AdmobAdAndroid.Instance().Init(bannerAdUnitIdAndroid, interstitialAdUnitIdAndroid, testMode);
	}

	public void SetTestMode(bool testMode)
	{
		AdmobAdAndroid.Instance().SetTestMode(testMode);
	}

	public void LoadBannerAd(BannerAdType adType, AdLayout layout)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, (int)layout, 0, 0, hide: false, null, 0);
	}

	public void LoadBannerAd(BannerAdType adType, AdLayout layout, bool hide)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, (int)layout, 0, 0, hide, null, 0);
	}

	[Obsolete("LoadBannerAd(BannerAdType adType, AdLayout layout, int offsetX, int offsetY, bool hide) is deprecated, please call LoadBannerAd(BannerAdType adType, AdLayout layout, Vector2 offset, bool hide) instead.")]
	public void LoadBannerAd(BannerAdType adType, AdLayout layout, int offsetX, int offsetY, bool hide)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, (int)layout, offsetX, offsetY, hide, null, 0);
	}

	public void LoadBannerAd(BannerAdType adType, AdLayout layout, Vector2 offset, bool hide)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, (int)layout, offset, hide, null, 0);
	}

	[Obsolete("LoadBannerAd(BannerAdType adType, AdLayout layout, int offsetX, int offsetY, bool hide, Dictionary<string, string> extras, TagForChildrenDirectedTreatment tagForChildren) is deprecated, please call LoadBannerAd(BannerAdType adType, AdLayout layout, Vector2 offset, bool hide, Dictionary<string, string> extras, TagForChildrenDirectedTreatment tagForChildren) instead.")]
	public void LoadBannerAd(BannerAdType adType, AdLayout layout, int offsetX, int offsetY, bool hide, Dictionary<string, string> extras, TagForChildrenDirectedTreatment tagForChildren)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, (int)layout, offsetX, offsetY, hide, extras, (int)tagForChildren);
	}

	public void LoadBannerAd(BannerAdType adType, AdLayout layout, Vector2 offset, bool hide, Dictionary<string, string> extras, TagForChildrenDirectedTreatment tagForChildren)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, (int)layout, offset, hide, extras, (int)tagForChildren);
	}

	[Obsolete("LoadBannerAd(BannerAdType adType, AdLayout layout, int offsetX, int offsetY, bool hide, Dictionary<string, string> extras) is deprecated, please call LoadBannerAd(BannerAdType adType, AdLayout layout, Vector2 offset, bool hide, Dictionary<string, string> extras) instead.")]
	public void LoadBannerAd(BannerAdType adType, AdLayout layout, int offsetX, int offsetY, bool hide, Dictionary<string, string> extras)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, (int)layout, offsetX, offsetY, hide, extras, 0);
	}

	public void LoadBannerAd(BannerAdType adType, AdLayout layout, Vector2 offset, bool hide, Dictionary<string, string> extras)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, (int)layout, offset, hide, extras, 0);
	}

	public void LoadBannerAd(Vector2 adSize, AdLayout layout)
	{
		AdmobAdAndroid.Instance().LoadBannerAd(adSize, (int)layout, Vector2.zero, hide: false, null, 0);
	}

	public void LoadBannerAd(Vector2 adSize, AdLayout layout, Vector2 offset, bool hide, Dictionary<string, string> extras, TagForChildrenDirectedTreatment tagForChildren)
	{
		AdmobAdAndroid.Instance().LoadBannerAd(adSize, (int)layout, offset, hide, extras, (int)tagForChildren);
	}

	public void LoadBannerAd(BannerAdType adType, int top, int left)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, top, left, hide: false, null, 0);
	}

	public void LoadBannerAd(BannerAdType adType, int top, int left, bool hide)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, top, left, hide, null, 0);
	}

	public void LoadBannerAd(BannerAdType adType, int top, int left, bool hide, Dictionary<string, string> extras, TagForChildrenDirectedTreatment tagForChildren)
	{
		AdmobAdAndroid.Instance().LoadBannerAd((int)adType, top, left, hide, extras, (int)tagForChildren);
	}

	public void RefreshBannerAd()
	{
		AdmobAdAndroid.Instance().RefreshBannerAd();
	}

	public void ShowBannerAd()
	{
		AdmobAdAndroid.Instance().ShowBannerAd();
	}

	public void HideBannerAd()
	{
		AdmobAdAndroid.Instance().HideBannerAd();
	}

	public void RepositionBannerAd(AdLayout layout)
	{
		AdmobAdAndroid.Instance().RepositionBannerAd((int)layout, 0, 0);
	}

	public void RepositionBannerAd(AdLayout layout, int offsetX, int offsetY)
	{
		AdmobAdAndroid.Instance().RepositionBannerAd((int)layout, offsetX, offsetY);
	}

	public void DestroyBannerAd()
	{
		AdmobAdAndroid.Instance().DestroyBannerAd();
	}

	public void LoadInterstitialAd()
	{
		AdmobAdAndroid.Instance().LoadInterstitialAd(hide: false, null, 0);
	}

	public void LoadInterstitialAd(bool hide)
	{
		AdmobAdAndroid.Instance().LoadInterstitialAd(hide, null, 0);
	}

	public void LoadInterstitialAd(bool hide, Dictionary<string, string> extras, TagForChildrenDirectedTreatment tagForChildren)
	{
		AdmobAdAndroid.Instance().LoadInterstitialAd(hide, extras, (int)tagForChildren);
	}

	public void ShowInterstitialAd()
	{
		AdmobAdAndroid.Instance().ShowInterstitialAd();
	}

	public void DisableAd()
	{
		AdmobAdAndroid.Instance().DisableAd();
	}

	public void EnableAd()
	{
		AdmobAdAndroid.Instance().EnableAd();
	}

	public bool IsAdEnabled()
	{
		bool flag = true;
		return AdmobAdAndroid.Instance().IsAdEnabled();
	}

	public Vector2 GetAdSizeInPixels(BannerAdType adType)
	{
		Vector2 zero = Vector2.zero;
		return AdmobAdAndroid.Instance().GetAdSizeInPixels((int)adType);
	}
}
