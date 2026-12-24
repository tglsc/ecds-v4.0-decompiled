using System;
using System.Collections.Generic;

public class Vungle
{
	public static event Action onAdStartedEvent;

	public static event Action onAdEndedEvent;

	public static event Action onCachedAdAvailableEvent;

	public static event Action<double, double> onAdViewedEvent;

	static Vungle()
	{
		VungleAndroidManager.onAdStartEvent += adStarted;
		VungleAndroidManager.onAdEndEvent += adFinished;
		VungleAndroidManager.onVideoViewEvent += videoViewed;
		VungleAndroidManager.onCachedAdAvailableEvent += onCachedAdAvailable;
	}

	private static void adStarted()
	{
		if (Vungle.onAdStartedEvent != null)
		{
			Vungle.onAdStartedEvent();
		}
	}

	private static void adFinished()
	{
		if (Vungle.onAdEndedEvent != null)
		{
			Vungle.onAdEndedEvent();
		}
	}

	private static void videoViewed(double timeWatched, double totalDuration)
	{
		if (Vungle.onAdViewedEvent != null)
		{
			Vungle.onAdViewedEvent(timeWatched, totalDuration);
		}
	}

	private static void vungleMoviePlayedEvent(Dictionary<string, object> data)
	{
		adFinished();
		bool flag = bool.Parse(data["completedView"].ToString());
		double num = double.Parse(data["playTime"].ToString());
		double arg = ((!flag) ? (num * 2.0) : num);
		if (Vungle.onAdViewedEvent != null)
		{
			Vungle.onAdViewedEvent(num, arg);
		}
	}

	private static void onCachedAdAvailable()
	{
		if (Vungle.onCachedAdAvailableEvent != null)
		{
			Vungle.onCachedAdAvailableEvent();
		}
	}

	public static void init(string androidAppId, string iosAppId)
	{
		VungleAndroid.init(androidAppId);
	}

	public static void setSoundEnabled(bool isEnabled)
	{
		VungleAndroid.setSoundEnabled(isEnabled);
	}

	public static bool isAdvertAvailable()
	{
		return VungleAndroid.isVideoAvailable();
	}

	public static void playAd(bool incentivized = false, string user = "")
	{
		VungleAndroid.playAd(incentivized, user);
	}
}
