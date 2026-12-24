using UnityEngine;

public class UIRewardHour : UIRewardRow
{
	public UILabel lbNoConnection;

	public GameObject parentConnection;

	protected override void OnRefresh()
	{
		bool flag = MySingleton<Manager>.Instance.timeManager.HasTimeFromInternet();
		NGUITools.SetActive(parentConnection.gameObject, flag);
		NGUITools.SetActive(lbNoConnection.gameObject, !flag);
	}
}
