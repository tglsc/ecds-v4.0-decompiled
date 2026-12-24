using System.Collections.Generic;
using UnityEngine;

public class IOSNativeSettings : ScriptableObject
{
	public const string VERSION_NUMBER = "4.3";

	private const string ISNSettingsAssetName = "IOSNativeSettings";

	private const string ISNSettingsPath = "Extensions/IOSNative/Resources";

	private const string ISNSettingsAssetExtension = ".asset";

	public string AppleId = "XXXXXXXXX";

	public List<string> InAppProducts = new List<string>();

	public List<string> DefaultStoreProductsView = new List<string>();

	private static IOSNativeSettings instance;

	public static IOSNativeSettings Instance
	{
		get
		{
			if (instance == null)
			{
				instance = Resources.Load("IOSNativeSettings") as IOSNativeSettings;
				if (instance == null)
				{
					instance = ScriptableObject.CreateInstance<IOSNativeSettings>();
				}
			}
			return instance;
		}
	}
}
