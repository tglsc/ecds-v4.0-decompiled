using UnityEngine;

public class PopUpExamples : BaseIOSFeaturePreview
{
	private void OnGUI()
	{
		UpdateToStartPos();
		GUI.Label(new Rect(StartX, StartY, Screen.width, 40f), "Native Pop Ups", style);
		StartY += YLableStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Rate PopUp with events"))
		{
			IOSRateUsPopUp iOSRateUsPopUp = IOSRateUsPopUp.Create("Like this game?", "Please rate to support future updates!");
			iOSRateUsPopUp.addEventListener("complete", onRatePopUpClose);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Dialog PopUp"))
		{
			IOSDialog iOSDialog = IOSDialog.Create("Dialog Titile", "Dialog message");
			iOSDialog.addEventListener("complete", onDialogClose);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Message PopUp"))
		{
			IOSMessage iOSMessage = IOSMessage.Create("Message Titile", "Message message");
			iOSMessage.addEventListener("complete", onMessageClose);
		}
		StartX = XStartPos;
		StartY += YButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Dismissed PopUp"))
		{
			Invoke("dismissAler", 2f);
			IOSMessage.Create("Hello", "I will die in 2 sec");
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Open App Store"))
		{
			IOSNativeUtility.RedirectToAppStoreRatingPage();
		}
		StartX = XStartPos;
		StartY += YButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Show Preloader "))
		{
			IOSNativeUtility.ShowPreloader();
			Invoke("HidePreloader", 3f);
		}
		StartX += XButtonStep;
		if (GUI.Button(new Rect(StartX, StartY, buttonWidth, buttonHeight), "Hide Preloader"))
		{
			HidePreloader();
		}
	}

	private void HidePreloader()
	{
		IOSNativeUtility.HidePreloader();
	}

	private void dismissAler()
	{
		IOSNativePopUpManager.dismissCurrentAlert();
	}

	private void onRatePopUpClose(CEvent e)
	{
		(e.dispatcher as IOSRateUsPopUp).removeEventListener("complete", onRatePopUpClose);
		string text = e.data.ToString();
		IOSNativePopUpManager.showMessage("Result", text + " button pressed");
	}

	private void onDialogClose(CEvent e)
	{
		(e.dispatcher as IOSDialog).removeEventListener("complete", onDialogClose);
		switch ((IOSDialogResult)(int)e.data)
		{
		case IOSDialogResult.YES:
			Debug.Log("Yes button pressed");
			break;
		case IOSDialogResult.NO:
			Debug.Log("No button pressed");
			break;
		}
		string text = e.data.ToString();
		IOSNativePopUpManager.showMessage("Result", text + " button pressed");
	}

	private void onMessageClose(CEvent e)
	{
		(e.dispatcher as IOSMessage).removeEventListener("complete", onMessageClose);
		IOSNativePopUpManager.showMessage("Result", "Message Closed");
	}
}
