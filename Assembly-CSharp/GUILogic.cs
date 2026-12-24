using UnityEngine;

public abstract class GUILogic : MonoBehaviour
{
	protected virtual void OnEnable()
	{
		MySingleton<Manager>.Instance.guiCurrentLogic = this;
		Resources.UnloadUnusedAssets();
	}

	public virtual void OnTaskFinished(Task finishedTask)
	{
	}

	public virtual void OnRewardClaimed(RewardItem reward)
	{
	}

	public virtual void OnVideoRewardsAvailabilityChanged(bool isAvailable)
	{
	}

	public virtual void OnVideoRewardsFinished(Task task)
	{
	}

	public virtual void BillerInitialized(UnibillState state)
	{
	}

	public virtual void UpdateLocalizeLabels()
	{
	}

	public virtual void PurchasesRestored(bool success)
	{
	}

	public virtual void PurchaseCompleted(PurchaseEvent purchase)
	{
	}

	public virtual void PurchaseCanceled(PurchasableItem item)
	{
	}

	public virtual void PurchaseFailed(PurchasableItem item)
	{
	}

	public void OpenStore(PurchaseEvent purchase = null)
	{
		if (purchase != null)
		{
			decimal creditsAmount = BillingManager.GetCreditsAmount(purchase.PurchasedItem.LocalId);
			MySingleton<Manager>.Instance.SetStoreReward((int)creditsAmount);
		}
		MySingleton<Manager>.Instance.storeInitData.lastSceneLoaded = Application.loadedLevel;
		Application.LoadLevelAdditiveAsync(4);
	}

	public void ExitStore()
	{
		if ((bool)MySingleton<Manager>.Instance.guiStoreLogic.mainCamera)
		{
			MySingleton<Manager>.Instance.guiStoreLogic.mainCamera.enabled = true;
			MySingleton<Manager>.Instance.guiStoreLogic.mainCamera = null;
		}
		GameObject gameObject = GameObject.Find("4Store");
		if ((bool)gameObject)
		{
			Object.Destroy(gameObject);
		}
	}
}
