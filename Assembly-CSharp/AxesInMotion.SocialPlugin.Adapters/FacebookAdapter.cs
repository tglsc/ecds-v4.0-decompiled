using System.Collections;
using System.Collections.Generic;
using Facebook;
using Facebook.MiniJSON;
using UnityEngine;

namespace AxesInMotion.SocialPlugin.Adapters;

public class FacebookAdapter : ISocial, ISocialFeed, ISocialInvite
{
	private Dictionary<SocialScope, string> _scopes;

	private SocialInitializedCallbackDelegate _socialInitializedCallback;

	private SocialInviteCallbackDelegate _socialInviteCallback;

	private SocialLoginCallbackDelegate _socialLoginCallback;

	public bool Requesting { get; set; }

	public FacebookAdapter()
	{
		Requesting = false;
		FillScopesDictionaty();
	}

	public void Init(SocialInitializedCallbackDelegate initializedCallback)
	{
		_socialInitializedCallback = initializedCallback;
		Requesting = true;
		FB.Init(OnInitCompleteCallback, OnHideUnityCallback);
	}

	public bool IsLoggedIn()
	{
		return FB.IsLoggedIn;
	}

	public void Login(SocialLoginCallbackDelegate callback = null, SocialScope[] scopes = null)
	{
		Requesting = true;
		_socialLoginCallback = callback;
		FB.Login(PerformScopesString(scopes), OnLoginCallback);
	}

	public void Logout()
	{
		FB.Logout();
	}

	public string Id()
	{
		return FB.UserId;
	}

	public void Invite(string title, string message, int maxRecipients, SocialInviteCallbackDelegate callback)
	{
		Requesting = true;
		_socialInviteCallback = callback;
		FB.AppRequest(message, null, null, null, maxRecipients, string.Empty, title, OnAppRequestCallback);
	}

	public void FeedImage(byte[] imageBytes, string message, WWWForm wwwForm, string mimetype = "")
	{
		if (mimetype == string.Empty)
		{
			wwwForm.AddBinaryData("image", imageBytes, "image.png");
		}
		else
		{
			wwwForm.AddBinaryData("image", imageBytes, "image.png", mimetype);
		}
		wwwForm.AddField("message", message);
		Requesting = true;
		FB.API("me/photos", HttpMethod.POST, OnAPICallback, wwwForm);
	}

	private string PerformScopesString(SocialScope[] scopes)
	{
		string text = string.Empty;
		foreach (SocialScope key in scopes)
		{
			text = text + _scopes[key] + ",";
		}
		return text.Remove(text.Length - 1, 1);
	}

	private void FillScopesDictionaty()
	{
		_scopes = new Dictionary<SocialScope, string>();
		_scopes.Add(SocialScope.Email, "email");
		_scopes.Add(SocialScope.Publish, "publish_actions");
		_scopes.Add(SocialScope.Friends, "user_friends");
	}

	private void OnInitCompleteCallback()
	{
		Requesting = false;
		ISocialEventArgs args = SocialEventArgsFactory.Create(SocialEventType.Initialized);
		_socialInitializedCallback(args);
	}

	private void OnHideUnityCallback(bool isGameShown)
	{
		Requesting = false;
	}

	private void OnLoginCallback(FBResult result)
	{
		ISocialEventArgs socialEventArgs;
		if (IsLoggedIn())
		{
			socialEventArgs = SocialEventArgsFactory.Create(SocialEventType.LoginSuccess);
		}
		else
		{
			socialEventArgs = SocialEventArgsFactory.Create(SocialEventType.LoginFailed);
			socialEventArgs.Error = true;
			socialEventArgs.Message = "Login Failed";
		}
		_socialLoginCallback(socialEventArgs);
		Requesting = false;
	}

	private void OnAppRequestCallback(FBResult result)
	{
		ISocialEventArgs socialEventArgs = SocialEventArgsFactory.Create(SocialEventType.InviteSuccess);
		if (result != null)
		{
			Dictionary<string, object> dictionary = Json.Deserialize(result.Text) as Dictionary<string, object>;
			object value = 0;
			if (dictionary.TryGetValue("cancelled", out value))
			{
				socialEventArgs.Error = true;
				socialEventArgs.Message = "The application request was cancelled.";
			}
			else if (dictionary.TryGetValue("request", out value))
			{
				dictionary.TryGetValue("to", out var value2);
				((InviteSocialEventArgs)socialEventArgs).Recipients = value2 as ICollection;
			}
			_socialInviteCallback(socialEventArgs);
		}
		else
		{
			socialEventArgs.Error = true;
			socialEventArgs.Message = "The application request result returns null.";
		}
		Requesting = false;
	}

	private void OnAPICallback(FBResult result)
	{
		Requesting = false;
	}
}
