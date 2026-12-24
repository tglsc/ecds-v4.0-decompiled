using UnityEngine;

public class InfoCar : MonoBehaviour
{
	public enum PurchasablePack
	{
		none,
		pack1,
		pack2
	}

	public string idName;

	public int id;

	public Color defaultColor;

	public bool paintable;

	public bool purchasable;

	public PurchasablePack purchasablePack;

	public float price;

	public Collectables.CollectableType collectableType;

	public int quantity;

	public bool mustBeLoggedInFacebook;

	public string iconName;

	[HideInInspector]
	public string keyCarForSettingsManager => "keyCar" + id;

	[HideInInspector]
	public bool isCollectable => collectableType != Collectables.CollectableType.None;

	public bool isBought
	{
		get
		{
			return price <= 0f || SettingsManager.IsCarBought(keyCarForSettingsManager);
		}
		set
		{
			SettingsManager.SetCarBought(keyCarForSettingsManager, value);
		}
	}

	public void Initialize(InfoCar info)
	{
		id = info.id;
		price = info.price;
		collectableType = info.collectableType;
		quantity = info.quantity;
		mustBeLoggedInFacebook = info.mustBeLoggedInFacebook;
		idName = info.idName;
		defaultColor = info.defaultColor;
		paintable = info.paintable;
		iconName = info.iconName;
		purchasable = info.purchasable;
		purchasablePack = info.purchasablePack;
		if (paintable)
		{
			base.gameObject.GetComponent<CarVisuals>().Body.renderer.material.color = SettingsManager.GetCarColor(id, defaultColor);
		}
	}
}
