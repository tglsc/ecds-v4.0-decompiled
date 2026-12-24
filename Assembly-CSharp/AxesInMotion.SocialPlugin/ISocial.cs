namespace AxesInMotion.SocialPlugin;

public interface ISocial
{
	bool Requesting { get; set; }

	string Id();

	bool IsLoggedIn();

	void Init(SocialInitializedCallbackDelegate initializedCallback);

	void Login(SocialLoginCallbackDelegate successCallback = null, SocialScope[] scopes = null);

	void Logout();
}
