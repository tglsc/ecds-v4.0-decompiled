using UnityEngine;

public class BackButtonStore : MonoBehaviour
{
	private GUIStoreButton _backButton;

	public GUIStoreButton backButton
	{
		get
		{
			if (_backButton == null)
			{
				_backButton = base.gameObject.AddMissingComponent<GUIStoreButton>();
				MySingleton<Manager>.Instance.guiStoreLogic.backButton = this;
				function = GUIStoreButton.StoreButtonFunction.ExitStore;
			}
			return _backButton;
		}
	}

	public GUIStoreButton.StoreButtonFunction function
	{
		get
		{
			return backButton.function;
		}
		set
		{
			backButton.function = value;
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			backButton.OnClick();
		}
	}
}
