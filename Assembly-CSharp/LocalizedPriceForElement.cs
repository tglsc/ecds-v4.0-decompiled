using UnityEngine;

public class LocalizedPriceForElement : MonoBehaviour
{
	public GameObject container;

	public BillingManager.InAppProduct product;

	private void Start()
	{
		LocalizeLabel();
	}

	public void LocalizeLabel()
	{
		UILabel component = GetComponent<UILabel>();
		PurchasableItem unibillItem = BillingManager.GetUnibillItem(product);
		if (container == null)
		{
			container = base.gameObject;
		}
		if (unibillItem != null && component != null)
		{
			component.text = unibillItem.localizedPriceString;
			container.SetActive(value: true);
		}
		else
		{
			container.SetActive(value: false);
		}
	}
}
