using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class IOSCamera : ISN_Singleton<IOSCamera>
{
	[DllImport("__Internal")]
	private static extern void _ISN_SaveToCameraRoll(string encodedMedia);

	public void SaveTextureToCameraRoll(Texture2D texture)
	{
		if (texture != null)
		{
			byte[] inArray = texture.EncodeToPNG();
			string encodedMedia = Convert.ToBase64String(inArray);
			_ISN_SaveToCameraRoll(encodedMedia);
		}
	}

	public void SaveScreenshotToCameraRoll()
	{
		StartCoroutine(SaveScreenshot());
	}

	private IEnumerator SaveScreenshot()
	{
		yield return new WaitForEndOfFrame();
		int width = Screen.width;
		int height = Screen.height;
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, mipmap: false);
		tex.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		tex.Apply();
		SaveTextureToCameraRoll(tex);
		UnityEngine.Object.Destroy(tex);
	}
}
