public static class PlayServiceUtil
{
	public static GooglePlayResponceCode GetGPCodeFromInt(int code)
	{
		return code switch
		{
			0 => GooglePlayResponceCode.STATUS_OK, 
			1 => GooglePlayResponceCode.STATUS_INTERNAL_ERROR, 
			2 => GooglePlayResponceCode.STATUS_CLIENT_RECONNECT_REQUIRED, 
			3 => GooglePlayResponceCode.STATUS_NETWORK_ERROR_STALE_DATA, 
			4 => GooglePlayResponceCode.STATUS_NETWORK_ERROR_NO_DATA, 
			5 => GooglePlayResponceCode.STATUS_NETWORK_ERROR_OPERATION_DEFERRED, 
			6 => GooglePlayResponceCode.STATUS_NETWORK_ERROR_OPERATION_FAILED, 
			7 => GooglePlayResponceCode.STATUS_LICENSE_CHECK_FAILED, 
			8 => GooglePlayResponceCode.STATUS_APP_MISCONFIGURED, 
			2002 => GooglePlayResponceCode.STATUS_STATE_KEY_NOT_FOUND, 
			2003 => GooglePlayResponceCode.STATUS_STATE_KEY_LIMIT_EXCEEDED, 
			3000 => GooglePlayResponceCode.STATUS_ACHIEVEMENT_UNLOCK_FAILURE, 
			3001 => GooglePlayResponceCode.STATUS_ACHIEVEMENT_UNKNOWN, 
			3002 => GooglePlayResponceCode.STATUS_ACHIEVEMENT_NOT_INCREMENTAL, 
			3003 => GooglePlayResponceCode.STATUS_ACHIEVEMENT_UNLOCKED, 
			_ => GooglePlayResponceCode.UNKNOWN_ERROR, 
		};
	}

	public static GPAchievementState GetAchievementStateById(int code)
	{
		return code switch
		{
			0 => GPAchievementState.STATE_UNLOCKED, 
			1 => GPAchievementState.STATE_REVEALED, 
			_ => GPAchievementState.STATE_HIDDEN, 
		};
	}

	public static GPAchievementType GetAchievementTypeById(int code)
	{
		if (code == 0)
		{
			return GPAchievementType.TYPE_STANDARD;
		}
		return GPAchievementType.TYPE_INCREMENTAL;
	}
}
