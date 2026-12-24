using System.Collections;
using UnityEngine;

public class IOSSocialUseExample : MonoBehaviour
{
	private GUIStyle style;

	private GUIStyle style2;

	private void Awake()
	{
		IOSSocialManager.instance.addEventListener("facebook_post_success", OnPostSuccses);
		IOSSocialManager.instance.addEventListener("twitter_post_success", OnPostSuccses);
		IOSSocialManager.instance.addEventListener("facebook_post_failed", OnPostFailed);
		IOSSocialManager.instance.addEventListener("twitter_post_failed", OnPostFailed);
		InitStyles();
	}

	private void InitStyles()
	{
		style = new GUIStyle();
		style.normal.textColor = Color.white;
		style.fontSize = 16;
		style.fontStyle = FontStyle.BoldAndItalic;
		style.alignment = TextAnchor.UpperLeft;
		style.wordWrap = true;
		style2 = new GUIStyle();
		style2.normal.textColor = Color.white;
		style2.fontSize = 12;
		style2.fontStyle = FontStyle.Italic;
		style2.alignment = TextAnchor.UpperLeft;
		style2.wordWrap = true;
	}

	private void OnGUI()
	{
		float num = 20f;
		float num2 = 10f;
		GUI.Label(new Rect(num2, num, Screen.width, 40f), "Twitter", style);
		num += 40f;
		if (GUI.Button(new Rect(num2, num, 150f, 50f), "Post"))
		{
			IOSSocialManager.instance.TwitterPost("Titter posting test");
		}
		num2 += 170f;
		if (GUI.Button(new Rect(num2, num, 150f, 50f), "Post Screehshot"))
		{
			StartCoroutine(PostTwitterScreenshot());
		}
		num += 80f;
		num2 = 10f;
		GUI.Label(new Rect(num2, num, Screen.width, 40f), "Facebook", style);
		num += 40f;
		if (GUI.Button(new Rect(num2, num, 150f, 50f), "Post"))
		{
			IOSSocialManager.instance.FacebookPost("Facebook posting test");
		}
		num2 += 170f;
		if (GUI.Button(new Rect(num2, num, 150f, 50f), "Post Screehshot"))
		{
			StartCoroutine(PostFBScreenshot());
		}
		num += 80f;
		num2 = 10f;
		GUI.Label(new Rect(num2, num, Screen.width, 40f), "Native Sharing", style);
		num += 40f;
		if (GUI.Button(new Rect(num2, num, 150f, 50f), "Text"))
		{
			IOSSocialManager.instance.ShareMedia("Some text to share");
		}
		num2 += 170f;
		if (GUI.Button(new Rect(num2, num, 150f, 50f), "Screehshot"))
		{
			StartCoroutine(PostScreenshot());
		}
		num2 += 170f;
		if (GUI.Button(new Rect(num2, num, 250f, 50f), "Save Screenshot to Camera Roll"))
		{
			ISN_Singleton<IOSCamera>.instance.SaveScreenshotToCameraRoll();
			IOSMessage.Create("Completed", "Screenshhot is Saved");
		}
	}

	private IEnumerator PostScreenshot()
	{
		yield return new WaitForEndOfFrame();
		int width = Screen.width;
		int height = Screen.height;
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, mipmap: false);
		tex.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		tex.Apply();
		IOSSocialManager.instance.ShareMedia("Some text to share", tex);
		Object.Destroy(tex);
	}

	private IEnumerator PostTwitterScreenshot()
	{
		yield return new WaitForEndOfFrame();
		int width = Screen.width;
		int height = Screen.height;
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, mipmap: false);
		tex.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		tex.Apply();
		IOSSocialManager.instance.TwitterPost("My app ScreehShot", tex);
		Object.Destroy(tex);
	}

	private IEnumerator PostFBScreenshot()
	{
		yield return new WaitForEndOfFrame();
		int width = Screen.width;
		int height = Screen.height;
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, mipmap: false);
		tex.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		tex.Apply();
		IOSSocialManager.instance.FacebookPost("My app ScreehShot", tex);
		Object.Destroy(tex);
	}

	private void OnPostFailed()
	{
		IOSNativePopUpManager.showMessage("Positng example", "Post Failed :(");
	}

	private void OnPostSuccses()
	{
		IOSNativePopUpManager.showMessage("Positng example", "Posy Succses!");
	}
}
