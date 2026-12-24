using UnityEngine;

public class IOSNativePreviewBackButton : BaseIOSFeaturePreview
{
	private string initalSceneName = "scene";

	public static IOSNativePreviewBackButton Create()
	{
		return new GameObject("BackButton").AddComponent<IOSNativePreviewBackButton>();
	}

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		initalSceneName = Application.loadedLevelName;
	}

	private void OnGUI()
	{
		float num = 120f;
		float left = (float)Screen.width - num * 1.2f;
		float top = num * 0.2f;
		if (!Application.loadedLevelName.Equals(initalSceneName))
		{
			Color color = GUI.color;
			GUI.color = Color.green;
			if (GUI.Button(new Rect(left, top, num, num * 0.4f), "Back"))
			{
				Application.LoadLevel(initalSceneName);
			}
			GUI.color = color;
		}
	}
}
