using AxesInMotion.SocialPlugin;

public class GooglePlayViewModel
{
	private ISocial _social;

	private static GooglePlayViewModel _model;

	private UISprite _loginButton;

	private UISprite _logoutButton;

	private UISprite _progressButton;

	private UISprite _leaderboardButton;

	public static GooglePlayViewModel Instance
	{
		get
		{
			if (_model == null)
			{
				_model = new GooglePlayViewModel();
			}
			return _model;
		}
	}

	public void Start(UISprite loginButton, UISprite logoutButton, UISprite progressButton, UISprite leaderboardButton)
	{
		_social = SocialFactory.Create(SocialType.GooglePlay);
		_loginButton = loginButton;
		_logoutButton = logoutButton;
		_progressButton = progressButton;
		_leaderboardButton = leaderboardButton;
		SetButtonVisible(visible: false);
		_social.Init(InitializeCallback);
	}

	private void InitializeCallback(ISocialEventArgs args)
	{
		SetButtonVisible(visible: true);
		SetButtonEnabled(enable: false);
		if (!args.Error && _social.IsLoggedIn())
		{
			SetButtonEnabled(enable: true);
			_loginButton.enabled = false;
		}
		else
		{
			_loginButton.enabled = true;
		}
	}

	public void Login()
	{
		SetButtonEnabled(enable: false);
		_social.Login(LoginCallback);
	}

	public void Logout()
	{
		_social.Logout();
		SetButtonEnabled(enable: false);
		_loginButton.enabled = true;
	}

	public void ReportScore(string leaderboard, long score)
	{
		((ISocialLeaderboard)_social).ReportScore(leaderboard, score);
	}

	public void ShowLeaderboard(string leaderboard)
	{
		((ISocialLeaderboard)_social).ShowLeaderboard(leaderboard);
	}

	private void LoginCallback(ISocialEventArgs args)
	{
		if (!args.Error && _social.IsLoggedIn())
		{
			SetButtonEnabled(enable: true);
			_loginButton.enabled = false;
		}
		else
		{
			_loginButton.enabled = true;
		}
	}

	private void SetButtonEnabled(bool enable)
	{
		_loginButton.enabled = enable;
		_logoutButton.enabled = enable;
		_progressButton.enabled = enable;
		_leaderboardButton.enabled = enable;
	}

	private void SetButtonVisible(bool visible)
	{
		_loginButton.gameObject.SetActive(visible);
		_logoutButton.gameObject.SetActive(visible);
		_progressButton.gameObject.SetActive(visible);
		_leaderboardButton.gameObject.SetActive(visible);
	}
}
