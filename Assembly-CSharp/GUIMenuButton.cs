using UnityEngine;

public class GUIMenuButton : MonoBehaviour
{
	public enum MenuButtonFunction
	{
		GoToGame = 0,
		Endless = 1,
		MoreGames = 2,
		Close = 3,
		RateYes = 4,
		RateNo = 5,
		ExitYes = 6,
		ShowMenuPanel = 7,
		Airplane = 8,
		Leaderboard = 9,
		RatePanel = 10,
		GameModePanel = 11,
		GoToCheckpointGame = 12,
		GoToTrafficGame = 13,
		SelectCar = 14,
		SelectThisCar = 15,
		PreviousCar = 16,
		NextCar = 17,
		BuyThisCar = 18,
		RemoveAds = 20,
		RestorePurchases = 21,
		FacebookLogin = 22,
		ShowCar = 23,
		FacebookInvite = 24,
		FacebookLoginLock = 25,
		ShowExit = 30,
		GoToMenuFromGarage = 31,
		OpenStore = 32,
		PurchaseCar = 33,
		HidePurchaseInfo = 34,
		OpenCompleteTask = 35,
		OpenPackStore = 36
	}

	private GUIMenuLogic _logic;

	public MenuButtonFunction function;

	public GUIMenuLogic logic
	{
		get
		{
			if (_logic == null)
			{
				_logic = MySingleton<Manager>.Instance.guiMenuLogic;
			}
			return _logic;
		}
	}

	public void OnClick()
	{
		switch (function)
		{
		case MenuButtonFunction.GoToGame:
			logic.GoToGame();
			break;
		case MenuButtonFunction.MoreGames:
			logic.ShowMoreGames();
			break;
		case MenuButtonFunction.Close:
			logic.CloseMoreGames();
			break;
		case MenuButtonFunction.Airplane:
			break;
		case MenuButtonFunction.RateYes:
			logic.RateYes();
			break;
		case MenuButtonFunction.RateNo:
			logic.RateNo();
			break;
		case MenuButtonFunction.ExitYes:
			logic.ExitYes();
			break;
		case MenuButtonFunction.ShowMenuPanel:
			logic.ShowMenu();
			break;
		case MenuButtonFunction.RatePanel:
			logic.ShowRateMe();
			break;
		case MenuButtonFunction.GameModePanel:
			logic.ShowGameMode();
			break;
		case MenuButtonFunction.GoToCheckpointGame:
			logic.GoToCheckpointGame();
			break;
		case MenuButtonFunction.GoToTrafficGame:
			logic.GoToTrafficGame();
			break;
		case MenuButtonFunction.ShowCar:
		{
			CarButtonInfo component = base.transform.gameObject.GetComponent<CarButtonInfo>();
			logic.ShowCar(component.arrayPos);
			component.newCarUnlocked.SetActive(value: false);
			break;
		}
		case MenuButtonFunction.PreviousCar:
			logic.ShowPreviousCar();
			break;
		case MenuButtonFunction.NextCar:
			logic.ShowNextCar();
			break;
		case MenuButtonFunction.SelectCar:
			logic.ShowSelectCar(state: true, showOnly: true);
			break;
		case MenuButtonFunction.SelectThisCar:
			logic.SelectThisCar();
			break;
		case MenuButtonFunction.BuyThisCar:
			logic.ShowConfirmationBuyCar(state: true, showOnly: true);
			break;
		case MenuButtonFunction.RemoveAds:
			logic.RemoveAds();
			break;
		case MenuButtonFunction.RestorePurchases:
			MySingleton<Manager>.Instance.unibill.RestorePurchases();
			break;
		case MenuButtonFunction.FacebookLogin:
		case MenuButtonFunction.FacebookInvite:
			logic.FacebookOnButtonClick();
			break;
		case MenuButtonFunction.FacebookLoginLock:
			logic.FacebookLoginLockOnButtonClick();
			break;
		case MenuButtonFunction.ShowExit:
			logic.ShowExit();
			break;
		case MenuButtonFunction.GoToMenuFromGarage:
			logic.GoMenuFromGarage();
			break;
		case MenuButtonFunction.OpenStore:
			logic.HidePurchaseInfoPanel();
			logic.OpenStore();
			break;
		case MenuButtonFunction.PurchaseCar:
			logic.PurchaseCar();
			break;
		case MenuButtonFunction.HidePurchaseInfo:
			logic.HidePurchaseInfoPanel();
			break;
		case MenuButtonFunction.OpenCompleteTask:
			logic.OpenCompleteTask();
			break;
		case MenuButtonFunction.OpenPackStore:
			logic.OpenPackStore();
			break;
		case MenuButtonFunction.Endless:
		case MenuButtonFunction.Leaderboard:
		case (MenuButtonFunction)19:
		case (MenuButtonFunction)26:
		case (MenuButtonFunction)27:
		case (MenuButtonFunction)28:
		case (MenuButtonFunction)29:
			break;
		}
	}
}
