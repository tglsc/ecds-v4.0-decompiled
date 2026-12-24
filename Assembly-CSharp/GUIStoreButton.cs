using UnityEngine;

public class GUIStoreButton : MonoBehaviour
{
	public enum StoreButtonFunction
	{
		None = -1,
		ExitStore,
		HideInfoPanel,
		VideoRewardForCredits,
		HideInfoPurchaseFailed,
		ShowThisPack,
		BuyThisPack,
		BuyThisCar,
		HideOffersPanel,
		ShowStore,
		HideStore,
		ClaimReward,
		TestAlmostADay,
		TestMoreThanADay,
		HideInternetFailPanel,
		ShowDailyRewardsPanel,
		HideDailyRewardsPanel,
		ShowEarnedCar
	}

	private GUIStoreLogic _logic;

	public InfoCar.PurchasablePack pack;

	public StoreButtonFunction function;

	public GUIStoreLogic logic
	{
		get
		{
			if (_logic == null)
			{
				_logic = MySingleton<Manager>.Instance.guiStoreLogic;
			}
			return _logic;
		}
	}

	public void OnClick()
	{
		switch (function)
		{
		case StoreButtonFunction.ExitStore:
			logic.ExitStore();
			break;
		case StoreButtonFunction.HideInfoPanel:
			logic.HideInfoPanel();
			break;
		case StoreButtonFunction.VideoRewardForCredits:
			logic.ShowVideoRewardForCredits();
			break;
		case StoreButtonFunction.HideInfoPurchaseFailed:
			logic.HideInfoPurchaseFailedPanel();
			break;
		case StoreButtonFunction.ShowThisPack:
			logic.ShowThisPack(pack);
			break;
		case StoreButtonFunction.BuyThisPack:
			logic.BuyThisPack();
			break;
		case StoreButtonFunction.BuyThisCar:
			logic.BuyThisCar();
			break;
		case StoreButtonFunction.HideOffersPanel:
			logic.ShowOffersPanel(show: false);
			break;
		case StoreButtonFunction.ShowStore:
			logic.ShowOrHideStore(show: true);
			break;
		case StoreButtonFunction.HideStore:
			logic.ShowOrHideStore(show: false);
			break;
		case StoreButtonFunction.ClaimReward:
			logic.ClaimReward();
			break;
		case StoreButtonFunction.TestAlmostADay:
			logic.TestAlmostADay();
			break;
		case StoreButtonFunction.TestMoreThanADay:
			logic.TestMoreThanADay();
			break;
		case StoreButtonFunction.HideInternetFailPanel:
			logic.ShowInternetFailedPanel(show: false);
			break;
		case StoreButtonFunction.ShowDailyRewardsPanel:
			logic.ShowDailyRewardsPanel(show: true);
			break;
		case StoreButtonFunction.HideDailyRewardsPanel:
			logic.ShowDailyRewardsPanel(show: false);
			break;
		case StoreButtonFunction.ShowEarnedCar:
			logic.ShowEarnedCar();
			break;
		}
	}
}
