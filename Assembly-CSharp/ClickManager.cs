using UnityEngine;

public class ClickManager : MonoBehaviour
{
	private void Awake()
	{
		GameCenterMultiplayer.instance.addEventListener("data_received", OnData);
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			pos.z = 1f;
			PTPGameController.instance.createGreenSphere(pos);
			ObjectCreatePackage objectCreatePackage = new ObjectCreatePackage(pos.x, pos.y);
			objectCreatePackage.send();
		}
	}

	private void OnData(CEvent e)
	{
		GameCenterDataPackage gameCenterDataPackage = e.data as GameCenterDataPackage;
		ByteByffer byteByffer = new ByteByffer(gameCenterDataPackage.buffer);
		Vector3 pos = new Vector3(0f, 0f, 1f);
		pos.x = byteByffer.readFloat();
		pos.y = byteByffer.readFloat();
		PTPGameController.instance.createRedSphere(pos);
	}
}
