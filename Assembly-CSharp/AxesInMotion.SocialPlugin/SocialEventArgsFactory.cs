using System;

namespace AxesInMotion.SocialPlugin;

public class SocialEventArgsFactory
{
	public static ISocialEventArgs Create(SocialEventType type)
	{
		return type switch
		{
			SocialEventType.Initialized => new SocialEventArgs(SocialEventType.Initialized), 
			SocialEventType.LoginSuccess => new SocialEventArgs(SocialEventType.LoginSuccess), 
			SocialEventType.LoginFailed => new SocialEventArgs(SocialEventType.LoginSuccess), 
			SocialEventType.InviteSuccess => new InviteSocialEventArgs(), 
			_ => throw new NotImplementedException(), 
		};
	}
}
