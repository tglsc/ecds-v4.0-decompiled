using System;
using AxesInMotion.SocialPlugin.Adapters;

namespace AxesInMotion.SocialPlugin;

public class SocialFactory
{
	public static ISocial Create(SocialType socialType)
	{
		if (socialType == SocialType.Facebook)
		{
			return new FacebookAdapter();
		}
		throw new NotImplementedException();
	}
}
