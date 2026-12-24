using UnityEngine;

public class iAdIOSInterstitial : MonoBehaviour
{
	public string sceneBannerId => Application.loadedLevelName + "_" + base.gameObject.name;

	private void Start()
	{
		ShowBanner();
	}

	public void ShowBanner()
	{
		iAdBannerController.instance.StartInterstitialAd();
	}
}
