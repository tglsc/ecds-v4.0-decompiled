using UnityEngine;

public class iCloudManager : EventDispatcher
{
	public const string CLOUD_INITIALIZED = "cloud_initialized";

	public const string CLOUD_INITIALIZE_FAILED = "cloud_initialize_failed";

	public const string CLOUD_DATA_CHANGED = "cloud_data_changed";

	public const string CLOUD_DATA_RECEIVE = "cloud_data_receive";

	private static iCloudManager _instance;

	public static iCloudManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindObjectOfType(typeof(iCloudManager)) as iCloudManager;
				if (_instance == null)
				{
					_instance = new GameObject("iCloudManager").AddComponent<iCloudManager>();
				}
			}
			return _instance;
		}
	}

	public void init()
	{
	}

	public void setString(string key, string val)
	{
	}

	public void setFloat(string key, float val)
	{
	}

	public void setData(string key, byte[] val)
	{
	}

	public void requestDataForKey(string key)
	{
	}

	private void OnCloudInit()
	{
		dispatch("cloud_initialized");
	}

	private void OnCloudInitFail()
	{
		dispatch("cloud_initialize_failed");
	}

	private void OnCloudDataChanged()
	{
		dispatch("cloud_data_changed");
	}

	private void OnCloudData(string array)
	{
		string[] array2 = array.Split("|"[0]);
		iCloudData data = new iCloudData(array2[0], array2[1]);
		dispatch("cloud_data_receive", data);
	}

	private void OnCloudDataEmpty(string array)
	{
		string[] array2 = array.Split("|"[0]);
		iCloudData data = new iCloudData(array2[0], "null");
		dispatch("cloud_data_receive", data);
	}
}
