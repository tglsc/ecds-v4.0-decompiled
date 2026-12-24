using UnityEngine;

public class AndroidGoogleAdsExample : MonoBehaviour
{
	private const string MY_BANNERS_AD_UNIT_ID = "REMOVED";

	private const string MY_INTERSTISIALS_AD_UNIT_ID = "REMOVED";

	private GoogleMobileAdBanner banner1;

	private GoogleMobileAdBanner banner2;

	private bool IsInterstisialsAdReady;

	public DefaultPreviewButton ShowIntersButton;

	public DefaultPreviewButton[] b1CreateButtons;

	public DefaultPreviewButton b1Hide;

	public DefaultPreviewButton b1Show;

	public DefaultPreviewButton b1Refresh;

	public DefaultPreviewButton b1Destroy;

	public DefaultPreviewButton[] b2CreateButtons;

	public DefaultPreviewButton b2Hide;

	public DefaultPreviewButton b2Show;

	public DefaultPreviewButton b2Refresh;

	public DefaultPreviewButton b2Destroy;

	private void Start()
	{
		Singleton<AndroidAdMobController>.instance.Init("REMOVED");
		Singleton<AndroidAdMobController>.instance.SetInterstisialsUnitID("REMOVED");
		Singleton<AndroidAdMobController>.instance.SetGender(GoogleGenger.Male);
		Singleton<AndroidAdMobController>.instance.AddKeyword("game");
		Singleton<AndroidAdMobController>.instance.SetBirthday(1989, AndroidMonth.MARCH, 18);
		Singleton<AndroidAdMobController>.instance.TagForChildDirectedTreatment(tagForChildDirectedTreatment: false);
		Singleton<AndroidAdMobController>.instance.AddTestDevice("REMOVED");
		Singleton<AndroidAdMobController>.instance.addEventListener("on_interstitial_ad_loaded", OnInterstisialsLoaded);
		Singleton<AndroidAdMobController>.instance.addEventListener("on_interstitial_ad_opened", OnInterstisialsOpen);
		Singleton<AndroidAdMobController>.instance.addEventListener("on_ad_purchase_request", OnInAppRequest);
	}

	private void StartInterstitialAd()
	{
		Singleton<AndroidAdMobController>.instance.StartInterstitialAd();
	}

	private void LoadInterstitialAd()
	{
		Singleton<AndroidAdMobController>.instance.LoadInterstitialAd();
	}

	private void ShowInterstitialAd()
	{
		Singleton<AndroidAdMobController>.instance.ShowInterstitialAd();
	}

	private void CreateBannerCustomPos()
	{
		banner1 = Singleton<AndroidAdMobController>.instance.CreateAdBanner(300, 100, GADBannerSize.BANNER);
	}

	private void CreateBannerUpperLeft()
	{
		banner1 = Singleton<AndroidAdMobController>.instance.CreateAdBanner(TextAnchor.UpperLeft, GADBannerSize.BANNER);
	}

	private void CreateBannerUpperCneter()
	{
		banner1 = Singleton<AndroidAdMobController>.instance.CreateAdBanner(TextAnchor.UpperCenter, GADBannerSize.BANNER);
	}

	private void CreateBannerBottomLeft()
	{
		banner1 = Singleton<AndroidAdMobController>.instance.CreateAdBanner(TextAnchor.LowerLeft, GADBannerSize.BANNER);
	}

	private void CreateBannerBottomCenter()
	{
		banner1 = Singleton<AndroidAdMobController>.instance.CreateAdBanner(TextAnchor.LowerCenter, GADBannerSize.BANNER);
	}

	private void CreateBannerBottomRight()
	{
		banner1 = Singleton<AndroidAdMobController>.instance.CreateAdBanner(TextAnchor.LowerRight, GADBannerSize.BANNER);
	}

	private void B1Hide()
	{
		banner1.Hide();
	}

	private void B1Show()
	{
		banner1.Show();
	}

	private void B1Refresh()
	{
		banner1.Refresh();
	}

	private void B1Destrouy()
	{
		Singleton<AndroidAdMobController>.instance.DestroyBanner(banner1.id);
		banner1 = null;
	}

	private void SmartTOP()
	{
		banner2 = Singleton<AndroidAdMobController>.instance.CreateAdBanner(TextAnchor.UpperCenter, GADBannerSize.SMART_BANNER);
	}

	private void SmartBottom()
	{
		banner2 = Singleton<AndroidAdMobController>.instance.CreateAdBanner(TextAnchor.LowerCenter, GADBannerSize.SMART_BANNER);
	}

	private void B2Hide()
	{
		banner2.Hide();
	}

	private void B2Show()
	{
		banner2.Show();
	}

	private void B2Refresh()
	{
		banner2.Refresh();
	}

	private void B2Destrouy()
	{
		Singleton<AndroidAdMobController>.instance.DestroyBanner(banner2.id);
		banner2 = null;
	}

	private void OnGUI()
	{
	}

	private void FixedUpdate()
	{
		if (IsInterstisialsAdReady)
		{
			ShowIntersButton.EnabledButton();
		}
		else
		{
			ShowIntersButton.DisabledButton();
		}
		if (banner1 != null)
		{
			DefaultPreviewButton[] array = b1CreateButtons;
			foreach (DefaultPreviewButton defaultPreviewButton in array)
			{
				defaultPreviewButton.DisabledButton();
			}
			b1Destroy.EnabledButton();
			if (banner1.IsLoaded)
			{
				b1Refresh.EnabledButton();
				if (banner1.IsOnScreen)
				{
					b1Hide.EnabledButton();
					b1Show.DisabledButton();
				}
				else
				{
					b1Hide.DisabledButton();
					b1Show.EnabledButton();
				}
			}
			else
			{
				b1Refresh.DisabledButton();
				b1Hide.DisabledButton();
				b1Show.DisabledButton();
			}
		}
		else
		{
			DefaultPreviewButton[] array2 = b1CreateButtons;
			foreach (DefaultPreviewButton defaultPreviewButton2 in array2)
			{
				defaultPreviewButton2.EnabledButton();
			}
			b1Hide.DisabledButton();
			b1Show.DisabledButton();
			b1Refresh.DisabledButton();
			b1Destroy.DisabledButton();
		}
		if (banner2 != null)
		{
			DefaultPreviewButton[] array3 = b2CreateButtons;
			foreach (DefaultPreviewButton defaultPreviewButton3 in array3)
			{
				defaultPreviewButton3.DisabledButton();
			}
			b2Destroy.EnabledButton();
			if (banner2.IsLoaded)
			{
				b2Refresh.EnabledButton();
				if (banner2.IsOnScreen)
				{
					b2Hide.EnabledButton();
					b2Show.DisabledButton();
				}
				else
				{
					b2Hide.DisabledButton();
					b2Show.EnabledButton();
				}
			}
			else
			{
				b2Refresh.DisabledButton();
				b2Hide.DisabledButton();
				b2Show.DisabledButton();
			}
		}
		else
		{
			DefaultPreviewButton[] array4 = b2CreateButtons;
			foreach (DefaultPreviewButton defaultPreviewButton4 in array4)
			{
				defaultPreviewButton4.EnabledButton();
			}
			b2Hide.DisabledButton();
			b2Show.DisabledButton();
			b2Refresh.DisabledButton();
			b2Destroy.DisabledButton();
		}
	}

	private void OnInterstisialsLoaded()
	{
		IsInterstisialsAdReady = true;
	}

	private void OnInterstisialsOpen()
	{
		IsInterstisialsAdReady = false;
	}

	private void OnInAppRequest(CEvent e)
	{
		string text = (string)e.data;
		AndroidNative.showMessage("In App Request", "In App Request for product Id: " + text + " received");
		Singleton<AndroidAdMobController>.instance.RecordInAppResolution(GADInAppResolution.RESOLUTION_SUCCESS);
	}
}
