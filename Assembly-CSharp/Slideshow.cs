using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(UIGrid))]
public class Slideshow : MonoBehaviour
{
	public float slideTime = 1f;

	private UICenterOnChild centerer;

	private List<Transform> gridElements = new List<Transform>();

	private int shownElementIndex;

	private UIDragScrollView dragScrollView;

	[SerializeField]
	private UIGrid bulletsGrid;

	public GameObject bulletPrefab;

	private bool justReleased;

	private void OnEnable()
	{
		UIGrid component = GetComponent<UIGrid>();
		component.Reposition();
		gridElements = component.GetChildList();
		SetupBullets();
		centerer = base.gameObject.AddMissingComponent<UICenterOnChild>();
		UICenterOnChild uICenterOnChild = centerer;
		uICenterOnChild.onCenter = (UICenterOnChild.OnCenterCallback)Delegate.Combine(uICenterOnChild.onCenter, new UICenterOnChild.OnCenterCallback(OnCentered));
		InvokeRepeating("DoSlide", slideTime, slideTime);
	}

	private void OnDisable()
	{
		CancelInvoke("DoSlide");
		UICenterOnChild uICenterOnChild = centerer;
		uICenterOnChild.onCenter = (UICenterOnChild.OnCenterCallback)Delegate.Remove(uICenterOnChild.onCenter, new UICenterOnChild.OnCenterCallback(OnCentered));
	}

	private void DoSlide()
	{
		shownElementIndex = ++shownElementIndex % gridElements.Count;
		Transform target = gridElements[shownElementIndex];
		centerer.CenterOn(target);
	}

	public void OnElementPress()
	{
		CancelInvoke("DoSlide");
	}

	public void OnElementRelease()
	{
		InvokeRepeating("DoSlide", 3f * slideTime, slideTime);
		justReleased = true;
	}

	private void OnCentered(GameObject element)
	{
		if (justReleased)
		{
			justReleased = false;
			shownElementIndex = gridElements.IndexOf(element.transform);
		}
		UpdateBullets();
	}

	private void SetupBullets()
	{
		while (bulletsGrid.GetChildList().Count < gridElements.Count)
		{
			NGUITools.AddChild(bulletsGrid.gameObject, bulletPrefab);
		}
	}

	private void UpdateBullets()
	{
		foreach (Transform child in bulletsGrid.GetChildList())
		{
			TweenAlpha.Begin(child.gameObject, 0.2f, 0.5f);
		}
		TweenAlpha.Begin(bulletsGrid.GetChild(shownElementIndex).gameObject, 0.2f, 1f);
	}
}
