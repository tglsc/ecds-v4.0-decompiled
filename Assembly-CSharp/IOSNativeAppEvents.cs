using UnityEngine;

public class IOSNativeAppEvents : EventDispatcher
{
	public const string APPLICATION_DID_ENTER_BACKGROUND = "applicationDidEnterBackground";

	public const string APPLICATION_DID_BECOME_ACTIVE = "applicationDidBecomeActive";

	public const string APPLICATION_DID_RECEIVE_MEMORY_WARNING = "applicationDidReceiveMemoryWarning";

	public const string APPLICATION_WILL_RESIGN_ACTIVE = "applicationWillResignActive";

	public const string APPLICATION_WILL_TERMINATE = "applicationWillTerminate";

	public static IOSNativeAppEvents _instance;

	public static IOSNativeAppEvents instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("IOSNativeAppEvents");
				Object.DontDestroyOnLoad(gameObject);
				_instance = gameObject.AddComponent<IOSNativeAppEvents>();
			}
			return _instance;
		}
	}

	private void Awake()
	{
	}

	private void applicationDidEnterBackground()
	{
		dispatch("applicationDidEnterBackground");
	}

	private void applicationDidBecomeActive()
	{
		dispatch("applicationDidBecomeActive");
	}

	private void applicationDidReceiveMemoryWarning()
	{
		dispatch("applicationDidReceiveMemoryWarning");
	}

	private void applicationWillResignActive()
	{
		dispatch("applicationWillResignActive");
	}

	private void applicationWillTerminate()
	{
		dispatch("applicationWillTerminate");
	}
}
