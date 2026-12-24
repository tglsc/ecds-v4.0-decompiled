using UnityEngine;

public class AdmobAdListener : MonoBehaviour
{
	private bool debug = true;

	private static bool _instanceFound;

	[SerializeField]
	private Ads ads;

	private void Awake()
	{
		debug = Debug.isDebugBuild;
		AdmobAdAgent.RetainGameObject(ref _instanceFound, base.gameObject, null);
		AdmobAd.Instance();
	}

	private void OnEnable()
	{
		AdmobAdAgent.OnReceiveAd += OnReceiveAd;
		AdmobAdAgent.OnFailedToReceiveAd += OnFailedToReceiveAd;
		AdmobAdAgent.OnPresentScreen += OnPresentScreen;
		AdmobAdAgent.OnDismissScreen += OnDismissScreen;
		AdmobAdAgent.OnLeaveApplication += OnLeaveApplication;
		AdmobAdAgent.OnReceiveAdInterstitial += OnReceiveAdInterstitial;
		AdmobAdAgent.OnFailedToReceiveAdInterstitial += OnFailedToReceiveAdInterstitial;
		AdmobAdAgent.OnPresentScreenInterstitial += OnPresentScreenInterstitial;
		AdmobAdAgent.OnDismissScreenInterstitial += OnDismissScreenInterstitial;
		AdmobAdAgent.OnLeaveApplicationInterstitial += OnLeaveApplicationInterstitial;
		AdmobAdAgent.OnAdShown += OnAdShown;
		AdmobAdAgent.OnAdHidden += OnAdHidden;
	}

	private void OnDisable()
	{
		AdmobAdAgent.OnReceiveAd -= OnReceiveAd;
		AdmobAdAgent.OnFailedToReceiveAd -= OnFailedToReceiveAd;
		AdmobAdAgent.OnPresentScreen -= OnPresentScreen;
		AdmobAdAgent.OnDismissScreen -= OnDismissScreen;
		AdmobAdAgent.OnLeaveApplication -= OnLeaveApplication;
		AdmobAdAgent.OnReceiveAdInterstitial -= OnReceiveAdInterstitial;
		AdmobAdAgent.OnFailedToReceiveAdInterstitial -= OnFailedToReceiveAdInterstitial;
		AdmobAdAgent.OnPresentScreenInterstitial -= OnPresentScreenInterstitial;
		AdmobAdAgent.OnDismissScreenInterstitial -= OnDismissScreenInterstitial;
		AdmobAdAgent.OnLeaveApplicationInterstitial -= OnLeaveApplicationInterstitial;
		AdmobAdAgent.OnAdShown -= OnAdShown;
		AdmobAdAgent.OnAdHidden -= OnAdHidden;
	}

	private void OnReceiveAd()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnReceiveAd() Fired.");
		}
	}

	private void OnFailedToReceiveAd(string err)
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnFailedToReceiveAd() Fired. Error: " + err);
		}
		ads.OnBannerAdFailed(err);
	}

	private void OnPresentScreen()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnPresentScreen() Fired.");
		}
	}

	private void OnDismissScreen()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnDismissScreen() Fired.");
		}
	}

	private void OnLeaveApplication()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnLeaveApplication() Fired.");
		}
	}

	private void OnReceiveAdInterstitial()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnReceiveAdInterstitial() Fired.");
		}
	}

	private void OnFailedToReceiveAdInterstitial(string err)
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnFailedToReceiveAdInterstitial() Fired. Error: " + err);
		}
	}

	private void OnPresentScreenInterstitial()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnPresentScreenInterstitial() Fired.");
		}
	}

	private void OnDismissScreenInterstitial()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnDismissScreenInterstitial() Fired.");
		}
		MySingleton<Manager>.Instance.AdsEnded();
	}

	private void OnLeaveApplicationInterstitial()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnLeaveApplicationInterstitial() Fired.");
		}
	}

	private void OnAdShown()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnAdShown() Fired.");
		}
	}

	private void OnAdHidden()
	{
		if (debug)
		{
			Debug.Log(GetType().ToString() + " - OnAdHidden() Fired.");
		}
	}
}
