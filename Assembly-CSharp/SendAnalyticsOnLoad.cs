using UnityEngine;

public class SendAnalyticsOnLoad : MonoBehaviour
{
	[SerializeField]
	private string zoneName;

	public void TrackEnvironment()
	{
		MySingleton<Manager>.Instance.analytics.LogScreen(zoneName);
	}
}
