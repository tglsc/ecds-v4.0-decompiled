using AxesInMotion.SocialPlugin;
using AxesInMotion.SocialPlugin.Adapters;

public class FacebookModelView
{
	private ISocial _social;

	private static FacebookModelView _model;

	private UISprite _loginButton;

	private UISprite _inviteButton;

	private UISprite _loginLockButton;

	private UISprite _loginLockTick;

	public bool IsLoggedIn => false;

	public ButtonMode ButtonMode { get; set; }

	public static FacebookModelView Instance
	{
		get
		{
			if (_model == null)
			{
				_model = new FacebookModelView();
			}
			return _model;
		}
	}

	public void Start(UISprite loginButton, UISprite inviteButton, UISprite loginLockButton, UISprite loginLockTick)
	{
	}

	public void LoginOrInvite(string title, string message, int max)
	{
		if (!_social.Requesting)
		{
			SetButtonEnabled(enable: false);
			if (ButtonMode == ButtonMode.Login || !_social.IsLoggedIn())
			{
				_social.Login(LoginCallback, new SocialScope[2]
				{
					SocialScope.Publish,
					SocialScope.Friends
				});
			}
			else
			{
				((FacebookAdapter)_social).Invite(title, message, max, InviteCallback);
			}
		}
	}

	public void LoginLock()
	{
		if (!_social.IsLoggedIn())
		{
			_social.Login(LoginLockCallback, new SocialScope[2]
			{
				SocialScope.Publish,
				SocialScope.Friends
			});
		}
	}

	public void SetLoginUnlock(bool unlock)
	{
		if (unlock)
		{
			_loginLockTick.GetComponent<UISprite>().spriteName = "checkbox_marked";
			_loginLockButton.gameObject.SetActive(value: false);
		}
		else
		{
			_loginLockTick.GetComponent<UISprite>().spriteName = "checkbox_not_marked";
			_loginLockButton.gameObject.SetActive(value: true);
		}
	}

	private void InitializeCallback(ISocialEventArgs args)
	{
		SetButtonMode();
		SetButtonEnabled(enable: true);
	}

	private void LoginCallback(ISocialEventArgs args)
	{
		SetButtonMode();
		SetButtonEnabled(enable: true);
	}

	private void InviteCallback(ISocialEventArgs args)
	{
		SetButtonEnabled(enable: true);
	}

	private void LoginLockCallback(ISocialEventArgs args)
	{
		SetLoginUnlock(!args.Error);
	}

	private void SetButtonMode()
	{
		ButtonMode = (_social.IsLoggedIn() ? ButtonMode.Invite : ButtonMode.Login);
	}

	private void SetButtonEnabled(bool enable)
	{
		if (enable)
		{
			_loginButton.enabled = Instance.ButtonMode == ButtonMode.Login;
			_inviteButton.enabled = !_loginButton.enabled;
			_loginButton.gameObject.SetActive(_loginButton.enabled);
			_inviteButton.gameObject.SetActive(_inviteButton.enabled);
		}
		else
		{
			_loginButton.enabled = false;
			_inviteButton.enabled = false;
		}
	}

	private void SetButtonVisible(bool visible)
	{
		_loginButton.gameObject.SetActive(visible);
		_inviteButton.gameObject.SetActive(visible);
	}
}
