using UnityEngine;

public class AnalyticsManager : MonoBehaviour
{
	private const string EVENT_CATEGORY_GAME = "Game";

	private const string EVENT_CATEGORY_MODE = "Game Mode";

	private const string EVENT_ACTION_START = "Start";

	private const string EVENT_ACTION_FINISHED = "Finished";

	private const int INDEX_DIM_CONTROL = 1;

	private const int INDEX_DIM_PLATFORM = 2;

	private string platform;

	[SerializeField]
	private GoogleAnalyticsV3 _analytics;

	private float gameModeStartTime;

	public GoogleAnalyticsV3 analytics
	{
		get
		{
			if (_analytics == null && Debug.isDebugBuild)
			{
				Debug.LogError("Analytics not setup");
				return null;
			}
			return _analytics;
		}
	}

	private void Start()
	{
		if (analytics == null)
		{
			_analytics = base.gameObject.GetComponentInChildren<GoogleAnalyticsV3>();
		}
		PopulateData();
		NotifyGameStarted();
	}

	private void OnApplicationQuit()
	{
		NotifyGameFinished();
	}

	private void NotifyGameStarted()
	{
		EventHitBuilder builder = new EventHitBuilder().SetEventCategory("Game").SetEventAction("Start").SetCustomDimension(2, platform);
		analytics.LogEvent(builder);
	}

	private void NotifyGameFinished()
	{
		EventHitBuilder builder = new EventHitBuilder().SetEventCategory("Game").SetEventAction("Finished").SetCustomDimension(1, MySingleton<Manager>.Instance.controls.ToString());
		analytics.LogEvent(builder);
	}

	public void NotifyGameModeStarted()
	{
		gameModeStartTime = Time.fixedTime;
		analytics.LogEvent("Game Mode", "Start", MySingleton<Manager>.Instance.gameMode.ToString(), 0L);
	}

	public void NotifyGameModeFinished()
	{
		long value = (long)(Time.fixedTime - gameModeStartTime);
		analytics.LogEvent("Game Mode", "Finished", MySingleton<Manager>.Instance.gameMode.ToString(), value);
	}

	public void NotifyMoreGamesPressed()
	{
	}

	public void LogScreen(string screenName)
	{
		analytics.LogScreen(screenName);
	}

	public void ConfigureFields(string productName, string bundleId, string bundleVersion, string trackingCode)
	{
		analytics.productName = productName;
		analytics.bundleIdentifier = bundleId;
		analytics.bundleVersion = bundleVersion;
		analytics.androidTrackingCode = trackingCode;
		analytics.IOSTrackingCode = trackingCode;
		analytics.otherTrackingCode = trackingCode;
	}

	private void PopulateData()
	{
		platform = MySingleton<Manager>.Instance.platform.ToString();
	}
}
