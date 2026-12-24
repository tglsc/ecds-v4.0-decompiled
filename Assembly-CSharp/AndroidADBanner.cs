using UnityEngine;

public class AndroidADBanner : EventDispatcherBase, GoogleMobileAdBanner
{
	private int _id;

	private GADBannerSize _size;

	private TextAnchor _anchor;

	private bool _IsLoaded;

	private bool _IsOnScreen;

	private bool firstLoad = true;

	private bool destroyOnLoad;

	private bool _ShowOnLoad = true;

	private int _width;

	private int _height;

	public int id => _id;

	public int width => _width;

	public int height => _height;

	public GADBannerSize size => _size;

	public bool IsLoaded => _IsLoaded;

	public bool IsOnScreen => _IsOnScreen;

	public bool ShowOnLoad
	{
		get
		{
			return _ShowOnLoad;
		}
		set
		{
			_ShowOnLoad = value;
		}
	}

	public TextAnchor anchor => _anchor;

	public int gravity => _anchor switch
	{
		TextAnchor.LowerCenter => 81, 
		TextAnchor.LowerLeft => 83, 
		TextAnchor.LowerRight => 85, 
		TextAnchor.MiddleCenter => 17, 
		TextAnchor.MiddleLeft => 19, 
		TextAnchor.MiddleRight => 21, 
		TextAnchor.UpperCenter => 49, 
		TextAnchor.UpperLeft => 51, 
		TextAnchor.UpperRight => 53, 
		_ => 48, 
	};

	public AndroidADBanner(TextAnchor anchor, GADBannerSize size, int id)
	{
		_id = id;
		_size = size;
		_anchor = anchor;
		AndroidNative.CreateBannerAd(gravity, (int)_size, _id);
	}

	public AndroidADBanner(int x, int y, GADBannerSize size, int id)
	{
		_id = id;
		_size = size;
		AndroidNative.CreateBannerAdPos(x, y, (int)_size, _id);
	}

	public void Hide()
	{
		if (_IsOnScreen)
		{
			_IsOnScreen = false;
			AndroidNative.HideAd(_id);
		}
	}

	public void Show()
	{
		if (!_IsOnScreen)
		{
			_IsOnScreen = true;
			AndroidNative.ShowAd(_id);
		}
	}

	public void Refresh()
	{
		if (_IsLoaded)
		{
			AndroidNative.RefreshAd(_id);
		}
	}

	public void DestroyAfterLoad()
	{
		destroyOnLoad = true;
		ShowOnLoad = false;
	}

	public void SetDimentions(int w, int h)
	{
		_width = w;
		_height = h;
	}

	public void OnBannerAdLoaded()
	{
		if (destroyOnLoad)
		{
			AndroidNative.DestroyBanner(id);
			return;
		}
		_IsLoaded = true;
		if (ShowOnLoad && firstLoad)
		{
			Show();
			firstLoad = false;
		}
		dispatch("on_banner_ad_loaded");
	}

	public void OnBannerAdFailedToLoad()
	{
		dispatch("on_banner_ad_failed_loading");
	}

	public void OnBannerAdOpened()
	{
		dispatch("on_banner_ad_opened");
	}

	public void OnBannerAdClosed()
	{
		dispatch("on_banner_ad_closed");
	}

	public void OnBannerAdLeftApplication()
	{
		dispatch("on_banner_ad_left_application");
	}
}
