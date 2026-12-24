using System.Collections.Generic;
using UnityEngine;

public class iAdIOSBanner : MonoBehaviour
{
	public TextAnchor anchor = TextAnchor.LowerCenter;

	private static Dictionary<string, iAdBanner> _registerdBanners;

	public static Dictionary<string, iAdBanner> registerdBanners
	{
		get
		{
			if (_registerdBanners == null)
			{
				_registerdBanners = new Dictionary<string, iAdBanner>();
			}
			return _registerdBanners;
		}
	}

	public string sceneBannerId => Application.loadedLevelName + "_" + base.gameObject.name;

	private void Start()
	{
		ShowBanner();
	}

	private void OnDestroy()
	{
		HideBanner();
	}

	public void ShowBanner()
	{
		iAdBanner iAdBanner2;
		if (registerdBanners.ContainsKey(sceneBannerId))
		{
			iAdBanner2 = registerdBanners[sceneBannerId];
		}
		else
		{
			iAdBanner2 = iAdBannerController.instance.CreateAdBanner(anchor);
			registerdBanners.Add(sceneBannerId, iAdBanner2);
		}
		if (iAdBanner2.IsLoaded && !iAdBanner2.IsOnScreen)
		{
			iAdBanner2.Show();
		}
	}

	public void HideBanner()
	{
		if (!registerdBanners.ContainsKey(sceneBannerId))
		{
			return;
		}
		iAdBanner iAdBanner2 = registerdBanners[sceneBannerId];
		if (iAdBanner2.IsLoaded)
		{
			if (iAdBanner2.IsOnScreen)
			{
				iAdBanner2.Hide();
			}
		}
		else
		{
			iAdBanner2.ShowOnLoad = false;
		}
	}
}
