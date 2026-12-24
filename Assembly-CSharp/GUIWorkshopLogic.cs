using UnityEngine;

public class GUIWorkshopLogic : GUILogic
{
	private enum WorkshopConfimationMessage
	{
		None,
		DeletePaintJob,
		UnappliedPaintJob
	}

	[HideInInspector]
	public BackButtonWorkshop backButton;

	[SerializeField]
	private UIPanel pnConfirmation;

	[SerializeField]
	private UIPanel pnNoVideoInfo;

	[SerializeField]
	private UILabel lbConfirmationTitle;

	[SerializeField]
	private UILabel lbConfirmationText;

	[SerializeField]
	private UILabel lbDistance;

	[SerializeField]
	private UILabel lbDistanceUnit;

	[SerializeField]
	private UILabel lbCredits;

	[SerializeField]
	private GUIWorkshopButton btYes;

	[SerializeField]
	private GUIWorkshopButton btVideoRewardForJob;

	[SerializeField]
	private Color defaultColor;

	[SerializeField]
	private Color currentColor;

	public Color pickerColor;

	private InfoCar infoCar;

	private GameObject currentCar;

	[SerializeField]
	private Transform carContainer;

	private bool firstTime = true;

	private void Awake()
	{
		MySingleton<Manager>.Instance.guiWorkshopLogic = this;
		MySingleton<Manager>.Instance.returningFromWorkshop = true;
		if (backButton == null)
		{
			backButton = base.gameObject.AddComponent<BackButtonWorkshop>();
		}
		UpdateLabels();
		LoadCar();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		UpdateLabels();
		OnVideoRewardsAvailabilityChanged(MySingleton<Manager>.Instance.ads.IsVideoRewardAvailable());
	}

	private void UpdateLabels()
	{
		lbDistance.text = Converter.MetersToCurrentUnits(MySingleton<Manager>.Instance.stats.metersDrove, includeUnits: false);
		lbDistanceUnit.text = Converter.GetDistanceUnit();
		lbCredits.text = Unibiller.GetCurrencyBalance("credits").ToString();
	}

	public override void UpdateLocalizeLabels()
	{
	}

	public void LoadCar()
	{
		this.infoCar = MySingleton<Manager>.Instance.carsInfoPrefabs[MySingleton<Manager>.Instance.GetIndexArrayPosFromId(MySingleton<Manager>.Instance.indexCurrentCarId)];
		GameObject original = Resources.Load(this.infoCar.idName) as GameObject;
		currentCar = Object.Instantiate(original, carContainer.position, carContainer.rotation) as GameObject;
		InfoCar infoCar = currentCar.AddMissingComponent<InfoCar>();
		infoCar.Initialize(this.infoCar);
		currentCar.rigidbody.constraints = (RigidbodyConstraints)10;
		Camera[] componentsInChildren = currentCar.GetComponentsInChildren<Camera>();
		Camera[] array = componentsInChildren;
		foreach (Camera camera in array)
		{
			camera.gameObject.SetActive(value: false);
		}
		LoadColor();
	}

	public void LoadColor()
	{
		defaultColor = infoCar.defaultColor;
		currentColor = SettingsManager.GetCarColor(infoCar.id, defaultColor);
		SetCarMaterialColor(currentColor);
		pickerColor = currentColor;
	}

	public void SaveColor()
	{
		currentColor = pickerColor;
		SetCarMaterialColor(currentColor);
		SettingsManager.SetCarColor(infoCar.id, currentColor);
	}

	public void DeletePaintJob()
	{
		pickerColor = defaultColor;
		currentColor = defaultColor;
		SetCarMaterialColor(defaultColor);
		SettingsManager.SetCarColor(infoCar.id, defaultColor);
		DismissConfirmation();
	}

	public void BackToDriving()
	{
		ShowLoading();
		SetCarMaterialColor(currentColor);
		Invoke("BackToSceneGame", 0.7f);
	}

	private void BackToSceneGame()
	{
		Application.LoadLevel(2);
	}

	private void ShowLoading()
	{
		Object.Instantiate(MySingleton<Manager>.Instance.UIRootLoading);
	}

	public void ShowVideoNotAvailableInfo()
	{
		NGUITools.SetActive(pnNoVideoInfo.gameObject, state: true);
		backButton.function = GUIWorkshopButton.WorkshopButtonFunction.DismissInfoNoVideoRewards;
	}

	public void HideVideoNotAvailableInfo()
	{
		NGUITools.SetActive(pnNoVideoInfo.gameObject, state: false);
		backButton.function = GUIWorkshopButton.WorkshopButtonFunction.BackToDrivingConfirmation;
	}

	public void OnColorChange()
	{
		if (!firstTime)
		{
			pickerColor = UIColorPicker.current.value;
			SetCarMaterialColor(pickerColor);
		}
		firstTime = false;
	}

	private void SetCarMaterialColor(Color color)
	{
		currentCar.GetComponent<CarVisuals>().Body.renderer.material.color = color;
		Resources.UnloadUnusedAssets();
	}

	public void ApplyPaintJobForCurrency()
	{
		if (Unibiller.GetCurrencyBalance("credits") >= 100m)
		{
			Unibiller.DebitBalance("credits", 100m);
			SaveColor();
			BackToDriving();
		}
		else
		{
			OpenStore();
		}
	}

	public void ShowVideoRewardForPaintJob()
	{
		if (MySingleton<Manager>.Instance.ads.IsVideoRewardAvailable())
		{
			MySingleton<Manager>.Instance.ads.ShowVideoReward(new Task(TaskManager.TaskId.WatchVideoForPaintjob.ToString(), new RewardPaintjob()));
		}
	}

	private void ShowConfirmation(WorkshopConfimationMessage message)
	{
		switch (message)
		{
		case WorkshopConfimationMessage.DeletePaintJob:
			lbConfirmationTitle.text = Localization.Get("workshop_delete_paintjob_confirmation_title");
			lbConfirmationText.text = Localization.Get("workshop_delete_paintjob_confirmation_text");
			btYes.function = GUIWorkshopButton.WorkshopButtonFunction.DeletePaintJob;
			break;
		case WorkshopConfimationMessage.UnappliedPaintJob:
			lbConfirmationTitle.text = Localization.Get("workshop_unapplied_paintjob_confirmation_title");
			lbConfirmationText.text = Localization.Get("workshop_unapplied_paintjob_confirmation_text");
			btYes.function = GUIWorkshopButton.WorkshopButtonFunction.BackToDriving;
			break;
		}
		backButton.function = GUIWorkshopButton.WorkshopButtonFunction.DismissConfirmation;
		NGUITools.SetActive(pnConfirmation.gameObject, state: true);
	}

	public void DismissConfirmation()
	{
		backButton.function = GUIWorkshopButton.WorkshopButtonFunction.BackToDrivingConfirmation;
		NGUITools.SetActive(pnConfirmation.gameObject, state: false);
	}

	public void BackToDrivingConfirmation()
	{
		if (HasChangesForApply())
		{
			ShowConfirmation(WorkshopConfimationMessage.UnappliedPaintJob);
		}
		else
		{
			BackToDriving();
		}
	}

	private bool HasChangesForApply()
	{
		return currentColor != pickerColor;
	}

	public void DeletePaintJobConfirmation()
	{
		ShowConfirmation(WorkshopConfimationMessage.DeletePaintJob);
	}

	public override void PurchasesRestored(bool success)
	{
	}

	public override void PurchaseCompleted(PurchaseEvent purchase)
	{
	}

	public override void PurchaseCanceled(PurchasableItem item)
	{
	}

	public override void PurchaseFailed(PurchasableItem item)
	{
	}

	public override void BillerInitialized(UnibillState state)
	{
	}

	public override void OnVideoRewardsFinished(Task task)
	{
		if (task.IsComplete())
		{
			task.reward.GiveReward();
		}
		OnVideoRewardsAvailabilityChanged(isAvailable: false);
		MySingleton<Manager>.Instance.ads.currentVideoAvailableStatus = false;
	}

	public override void OnVideoRewardsAvailabilityChanged(bool isAvailable)
	{
		SetBtVideoRewardActive(isAvailable);
	}

	private void SetBtVideoRewardActive(bool isVideoAvailable)
	{
		if (isVideoAvailable)
		{
			btVideoRewardForJob.function = GUIWorkshopButton.WorkshopButtonFunction.HasVideoRewardPaintJob;
		}
		else
		{
			btVideoRewardForJob.function = GUIWorkshopButton.WorkshopButtonFunction.HasNotVideoRewardPaintJob;
		}
	}
}
