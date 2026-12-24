using UnityEngine;

public class UIDailyRewardSpriteLogic : MonoBehaviour
{
	public UISprite spToday;

	public UISprite spDone;

	public UISprite spTomorrow;

	public Color doneColor = Color.green;

	public void ShowToday()
	{
		HideAll();
		NGUITools.SetActive(spToday.gameObject, state: true);
		GetComponent<TweenColor>().enabled = true;
	}

	public void ShowDone()
	{
		HideAll();
		NGUITools.SetActive(spDone.gameObject, state: true);
		GetComponent<UISprite>().color = doneColor;
	}

	public void ShowTomorrow()
	{
		HideAll();
		NGUITools.SetActive(spTomorrow.gameObject, state: true);
	}

	public void HideAll()
	{
		NGUITools.SetActive(spToday.gameObject, state: false);
		NGUITools.SetActive(spDone.gameObject, state: false);
		NGUITools.SetActive(spTomorrow.gameObject, state: false);
		GetComponent<UISprite>().color = Color.white;
		GetComponent<TweenColor>().enabled = false;
	}
}
