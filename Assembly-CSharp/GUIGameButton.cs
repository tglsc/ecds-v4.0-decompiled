using UnityEngine;

public class GUIGameButton : MonoBehaviour
{
	public enum GameButtonFunction
	{
		None = 0,
		BackToMenu_NoAd = 1,
		Pause = 2,
		Resume = 3,
		Restart = 4,
		Back = 5,
		Reset = 6,
		Leaderboard = 7,
		BackWithAd = 8,
		Abs = 9,
		Esp = 10,
		Tc = 11,
		NextCamera = 12,
		ResetCar = 13,
		Gas = 14,
		Brake = 15,
		Handbrake = 16,
		Repair = 17,
		SettingControl = 18,
		SettingUnits = 19,
		SettingMusic = 20,
		Settings = 21,
		DirLeft = 22,
		DirRight = 23,
		MoreCars = 24,
		HideInfoPanel = 25,
		ControlArrows = 30,
		ControlSteeringWheel = 31,
		ControlAccelerometer = 32,
		UnitsKMH = 33,
		UnitsMPH = 34,
		NewCar = 35,
		GoToIsland = 36,
		BillingRemoveAds = 40,
		BillingRestorePurchases = 41,
		MusicVolumeSlider = 42,
		OpenStore = 43,
		OpenCompleteTask = 44
	}

	private GUIGameLogic _logic;

	public GameButtonFunction function;

	private GUIGameLogic logic
	{
		get
		{
			if (_logic == null)
			{
				_logic = MySingleton<Manager>.Instance.guiGameLogic;
			}
			return _logic;
		}
	}

	public void OnClick()
	{
		switch (function)
		{
		case GameButtonFunction.Pause:
			logic.PauseMode();
			break;
		case GameButtonFunction.Resume:
			logic.Resume();
			break;
		case GameButtonFunction.Restart:
			logic.Restart();
			break;
		case GameButtonFunction.Back:
			logic.BackToMenu();
			break;
		case GameButtonFunction.BackWithAd:
			logic.BackToMenuWithAd();
			break;
		case GameButtonFunction.Reset:
			logic.Reset();
			break;
		case GameButtonFunction.Abs:
			logic.ChangeAbs();
			break;
		case GameButtonFunction.Esp:
			logic.ChangeEsp();
			break;
		case GameButtonFunction.Tc:
			logic.ChangeTc();
			break;
		case GameButtonFunction.NextCamera:
			logic.NextCamera();
			break;
		case GameButtonFunction.ResetCar:
			logic.Reset();
			break;
		case GameButtonFunction.Repair:
			logic.Repair();
			break;
		case GameButtonFunction.Settings:
			break;
		case GameButtonFunction.SettingControl:
			SettingsManager.ToggleControl();
			logic.ReloadSettings();
			break;
		case GameButtonFunction.MoreCars:
			MySingleton<Manager>.Instance.MoreCars();
			break;
		case GameButtonFunction.HideInfoPanel:
			logic.HidePanelInfo();
			break;
		case GameButtonFunction.ControlAccelerometer:
			SettingsManager.SetControl(Manager.Controls.Acelerometer);
			logic.ReloadSettings();
			break;
		case GameButtonFunction.ControlArrows:
			SettingsManager.SetControl(Manager.Controls.Buttons);
			logic.ReloadSettings();
			break;
		case GameButtonFunction.ControlSteeringWheel:
			SettingsManager.SetControl(Manager.Controls.Wheel);
			logic.ReloadSettings();
			break;
		case GameButtonFunction.UnitsKMH:
			logic.SetUnits(SettingsManager.Units.KMH);
			break;
		case GameButtonFunction.UnitsMPH:
			logic.SetUnits(SettingsManager.Units.MPH);
			break;
		case GameButtonFunction.NewCar:
			logic.GoToGaraje();
			break;
		case GameButtonFunction.GoToIsland:
			logic.GoToIsland();
			break;
		case GameButtonFunction.BillingRemoveAds:
			logic.RemoveAds();
			break;
		case GameButtonFunction.BillingRestorePurchases:
			MySingleton<Manager>.Instance.unibill.RestorePurchases();
			break;
		case GameButtonFunction.OpenStore:
			logic.OpenStore();
			break;
		case GameButtonFunction.OpenCompleteTask:
			logic.OpenCompleteTask();
			break;
		case GameButtonFunction.Leaderboard:
		case GameButtonFunction.Gas:
		case GameButtonFunction.Brake:
		case GameButtonFunction.Handbrake:
		case GameButtonFunction.SettingUnits:
		case GameButtonFunction.SettingMusic:
		case GameButtonFunction.DirLeft:
		case GameButtonFunction.DirRight:
		case (GameButtonFunction)26:
		case (GameButtonFunction)27:
		case (GameButtonFunction)28:
		case (GameButtonFunction)29:
		case (GameButtonFunction)37:
		case (GameButtonFunction)38:
		case (GameButtonFunction)39:
		case GameButtonFunction.MusicVolumeSlider:
			break;
		}
	}

	private void OnPress(bool isPressed)
	{
		if (!base.enabled)
		{
			return;
		}
		if (function == GameButtonFunction.Gas)
		{
			logic.Gas(isPressed);
		}
		if (function == GameButtonFunction.Brake)
		{
			logic.Brake(isPressed);
		}
		if (function == GameButtonFunction.Handbrake)
		{
			logic.HandBrake(isPressed);
		}
		if (function == GameButtonFunction.DirLeft)
		{
			logic.DirLeft(isPressed);
		}
		if (function == GameButtonFunction.DirRight)
		{
			logic.DirRight(isPressed);
		}
		if (base.enabled && !isPressed)
		{
			GameButtonFunction gameButtonFunction = function;
			if (gameButtonFunction == GameButtonFunction.MusicVolumeSlider)
			{
				logic.VolumeChanged(NGUITools.FindInParents<UISlider>(base.transform).value);
			}
		}
	}
}
