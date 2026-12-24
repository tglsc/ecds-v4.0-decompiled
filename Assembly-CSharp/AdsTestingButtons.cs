using UnityEngine;

public class AdsTestingButtons : MonoBehaviour
{
	public enum TestingButtonFunction
	{
		AdColony = 1,
		Vungle,
		UnityAds
	}

	public TestingButtonFunction function;

	public void OnClick()
	{
		switch (function)
		{
		case TestingButtonFunction.AdColony:
			MySingleton<Manager>.Instance.ads.TryShowAdColony();
			break;
		case TestingButtonFunction.Vungle:
			MySingleton<Manager>.Instance.ads.TryShowVungle();
			break;
		case TestingButtonFunction.UnityAds:
			MySingleton<Manager>.Instance.ads.TryShowUnityAds();
			break;
		}
	}
}
