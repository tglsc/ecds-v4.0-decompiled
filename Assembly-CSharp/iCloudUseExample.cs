using System.Text;
using UnityEngine;

public class iCloudUseExample : MonoBehaviour
{
	private float v = 1.1f;

	private void Awake()
	{
		iCloudManager.instance.init();
		iCloudManager.instance.addEventListener("cloud_initialized", OnInit);
		iCloudManager.instance.addEventListener("cloud_initialize_failed", OnInitFailed);
		iCloudManager.instance.addEventListener("cloud_data_changed", OnDataChanged);
		iCloudManager.instance.addEventListener("cloud_data_receive", OnDataReceive);
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(170f, 70f, 150f, 50f), "Set String"))
		{
			iCloudManager.instance.setString("TestStringKey", "Hello World");
		}
		if (GUI.Button(new Rect(170f, 130f, 150f, 50f), "Get String"))
		{
			iCloudManager.instance.requestDataForKey("TestStringKey");
		}
		if (GUI.Button(new Rect(330f, 70f, 150f, 50f), "Set Float"))
		{
			v += 1.1f;
			iCloudManager.instance.setFloat("TestFloatKey", v);
		}
		if (GUI.Button(new Rect(330f, 130f, 150f, 50f), "Get Float"))
		{
			iCloudManager.instance.requestDataForKey("TestFloatKey");
		}
		if (GUI.Button(new Rect(490f, 70f, 150f, 50f), "Set Bytes"))
		{
			string s = "hello world";
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			byte[] bytes = uTF8Encoding.GetBytes(s);
			iCloudManager.instance.setData("TestByteKey", bytes);
		}
		if (GUI.Button(new Rect(490f, 130f, 150f, 50f), "Get Bytes"))
		{
			iCloudManager.instance.requestDataForKey("TestByteKey");
		}
		if (GUI.Button(new Rect(170f, 500f, 150f, 50f), "TestConnection"))
		{
			Application.LoadLevel("Pear-To-Pear example game");
		}
	}

	private void OnInit()
	{
		IOSNativePopUpManager.showMessage("iCloud", "Initialization Sucsess!");
	}

	private void OnInitFailed()
	{
		IOSNativePopUpManager.showMessage("iCloud", "Initialization Failed!");
	}

	private void OnDataChanged()
	{
		IOSNativePopUpManager.showMessage("iCloud", "Cloud Data Was Changed On Other Device");
	}

	private void OnDataReceive(CEvent e)
	{
		iCloudData iCloudData2 = e.data as iCloudData;
		if (iCloudData2.IsEmpty)
		{
			IOSNativePopUpManager.showMessage(iCloudData2.key, "data is empty");
		}
		else
		{
			IOSNativePopUpManager.showMessage(iCloudData2.key, iCloudData2.stringValue);
		}
	}
}
