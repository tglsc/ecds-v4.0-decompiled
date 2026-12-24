using System;
using UnityEngine;

public class AdmobAdTest : MonoBehaviour
{
	private float _buttonWidth = ((float)Mathf.Min(Screen.height, Screen.width) - 40f) / 3f;

	private float _buttonHeight = 60f;

	private float _topMargin = 30f;

	private void Awake()
	{
		GameObject gameObject = GameObject.Find("AdmobAdAgent");
		if (gameObject == null)
		{
			string loadedLevelName = Application.loadedLevelName;
			if (!loadedLevelName.Equals("SampleScene", StringComparison.InvariantCultureIgnoreCase))
			{
				Application.LoadLevel("SampleScene");
			}
		}
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(10f, 10f, (float)Screen.width * 0.5f, _buttonHeight), Application.loadedLevelName);
		if (GUI.Button(new Rect(10f, 100f + _topMargin, _buttonWidth, _buttonHeight), "Hide Banner"))
		{
			AdmobAd.Instance().HideBannerAd();
		}
		if (GUI.Button(new Rect(20f + _buttonWidth, 100f + _topMargin, _buttonWidth, _buttonHeight), "Show Banner"))
		{
			AdmobAd.Instance().ShowBannerAd();
		}
		if (GUI.Button(new Rect(30f + 2f * _buttonWidth, 100f + _topMargin, _buttonWidth, _buttonHeight), "Destroy Banner"))
		{
			AdmobAd.Instance().DestroyBannerAd();
		}
		if (GUI.Button(new Rect(10f, 170f + _topMargin, _buttonWidth, _buttonHeight), "Load Banner (Bottom)"))
		{
			AdmobAd.Instance().LoadBannerAd(AdmobAd.BannerAdType.Universal_SmartBanner, AdmobAd.AdLayout.Bottom_Centered);
		}
		if (GUI.Button(new Rect(20f + _buttonWidth, 170f + _topMargin, _buttonWidth, _buttonHeight), "Load Banner (Top)"))
		{
			AdmobAd.Instance().LoadBannerAd(AdmobAd.BannerAdType.Universal_SmartBanner, AdmobAd.AdLayout.Top_Centered);
		}
		if (GUI.Button(new Rect(30f + 2f * _buttonWidth, 170f + _topMargin, _buttonWidth, _buttonHeight), "Load Banner\n(MRect Center)"))
		{
			AdmobAd.Instance().LoadBannerAd(AdmobAd.BannerAdType.Tablets_IAB_MRect_300x250, AdmobAd.AdLayout.Middle_Centered);
		}
		if (GUI.Button(new Rect(10f, 240f + _topMargin, _buttonWidth, _buttonHeight), "Load Banner (Bottom)\nWith Offset (0, 100)"))
		{
			AdmobAd.Instance().LoadBannerAd(AdmobAd.BannerAdType.Universal_SmartBanner, AdmobAd.AdLayout.Bottom_Centered, new Vector2(0f, 100f), hide: false);
		}
		if (GUI.Button(new Rect(20f + _buttonWidth, 240f + _topMargin, _buttonWidth, _buttonHeight), "Load Banner (Top)\nWith Offset (0, 100)"))
		{
			AdmobAd.Instance().LoadBannerAd(AdmobAd.BannerAdType.Universal_SmartBanner, AdmobAd.AdLayout.Top_Centered, new Vector2(0f, 100f), hide: false);
		}
		if (GUI.Button(new Rect(30f + 2f * _buttonWidth, 240f + _topMargin, _buttonWidth, _buttonHeight), "Move to Top"))
		{
			AdmobAd.Instance().RepositionBannerAd(AdmobAd.AdLayout.Top_Centered);
		}
		if (GUI.Button(new Rect(10f, 310f + _topMargin, _buttonWidth, _buttonHeight), "Load Banner\n(Custom Size)"))
		{
			AdmobAd.Instance().LoadBannerAd(new Vector2((float)Screen.width * 0.8f, (float)Screen.height * 0.1f), AdmobAd.AdLayout.Top_Centered);
		}
		if (GUI.Button(new Rect(10f, 380f + _topMargin, _buttonWidth, _buttonHeight), "Load & Show\nInterstitial"))
		{
			AdmobAd.Instance().LoadInterstitialAd(hide: false);
		}
		if (GUI.Button(new Rect(20f + _buttonWidth, 380f + _topMargin, _buttonWidth, _buttonHeight), "Load & Hide\nInterstitial"))
		{
			AdmobAd.Instance().LoadInterstitialAd(hide: true);
		}
		if (GUI.Button(new Rect(30f + 2f * _buttonWidth, 380f + _topMargin, _buttonWidth, _buttonHeight), "Show Interstitial"))
		{
			AdmobAd.Instance().ShowInterstitialAd();
		}
		if (GUI.Button(new Rect(10f, 450f + _topMargin, _buttonWidth, _buttonHeight), "Disable Ad\n(Can be used with IAP)"))
		{
			AdmobAd.Instance().DisableAd();
		}
		if (GUI.Button(new Rect(20f + _buttonWidth, 450f + _topMargin, _buttonWidth, _buttonHeight), "Enable Ad\n(Re-enable the Ads)"))
		{
			AdmobAd.Instance().EnableAd();
		}
		if (GUI.Button(new Rect(30f + 2f * _buttonWidth, 450f + _topMargin, _buttonWidth, _buttonHeight), "Is Ad Enabled?"))
		{
			Debug.Log("Is Ad Enabled? : " + AdmobAd.Instance().IsAdEnabled());
		}
		if (GUI.Button(new Rect(10f, 520f + _topMargin, _buttonWidth, _buttonHeight), "Load Next Scene"))
		{
			string loadedLevelName = Application.loadedLevelName;
			string text = null;
			if (loadedLevelName.Equals("SampleScene", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "SampleSceneNext1";
			}
			else if (loadedLevelName.Equals("SampleSceneNext1", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "SampleSceneNext2";
			}
			else if (loadedLevelName.Equals("SampleSceneNext2", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "SampleScene";
			}
			if (text != null)
			{
				Application.LoadLevel(text);
			}
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Application.Quit();
		}
	}
}
