using System;
using UnityEngine;

public class LanguageButton : MonoBehaviour
{
	private const string PREFIX_SPRITE = "flag_";

	public UISprite spLanguage;

	private string[] languagesSupported;

	private int currentIndex;

	private void OnEnable()
	{
		languagesSupported = Enum.GetNames(typeof(SettingsManager.Language));
		string text = MySingleton<Manager>.Instance.language.ToString();
		int num = languagesSupported.Length;
		for (int i = 0; i != num; i++)
		{
			if (text == languagesSupported[i])
			{
				currentIndex = i;
				break;
			}
		}
		UpdateGUI();
	}

	private void OnClick()
	{
		UpdateLogic();
		UpdateGUI();
		MySingleton<Manager>.Instance.guiCurrentLogic.UpdateLocalizeLabels();
		if (MySingleton<Manager>.Instance.timeManager.HasTimeFromInternet())
		{
			MonoBehaviour.print(MySingleton<Manager>.Instance.timeManager.GetTimeFromInternet());
		}
	}

	private void UpdateLogic()
	{
		currentIndex++;
		string text = languagesSupported[currentIndex % languagesSupported.Length];
		SettingsManager.Language language = (SettingsManager.Language)(int)Enum.Parse(typeof(SettingsManager.Language), text, ignoreCase: true);
		SettingsManager.SetLanguage(language);
		Localization.language = text;
	}

	private void UpdateGUI()
	{
		string spriteName = "flag_" + languagesSupported[currentIndex % languagesSupported.Length].ToLower();
		spLanguage.spriteName = spriteName;
	}
}
