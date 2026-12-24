using System.Collections.Generic;

namespace Unibill.Impl;

public class HelpCentre
{
	private Dictionary<string, object> helpMap;

	public HelpCentre(string json)
	{
		helpMap = (Dictionary<string, object>)MiniJSON.jsonDecode(json);
	}

	public string getMessage(UnibillError error)
	{
		string arg = $"http://www.outlinegames.com/unibillerrors#{error}";
		return $"{helpMap[error.ToString()]}.\nSee {arg}";
	}
}
