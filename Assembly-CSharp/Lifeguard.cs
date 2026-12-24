using System.Collections;
using UnityEngine;

public class Lifeguard : MonoBehaviour
{
	private float distanMaxAllow = -50f;

	private Transform myTransform;

	private Rigidbody myRigidbody;

	private bool isLifeguardActive;

	private void OnEnable()
	{
		myRigidbody = base.rigidbody;
		myTransform = base.transform;
		isLifeguardActive = true;
		StartCoroutine(CheckYPosition());
	}

	private void OnDisable()
	{
		isLifeguardActive = false;
		StopCoroutine(CheckYPosition());
	}

	private IEnumerator CheckYPosition()
	{
		if (myTransform.position.y < distanMaxAllow)
		{
			myRigidbody.velocity = Vector3.zero;
			myRigidbody.angularVelocity = Vector3.zero;
			LevelZone levelZone = MySingleton<Manager>.Instance.levelZone;
			yield return null;
			yield return null;
			LevelZone.UnloadAllZones(MySingleton<Manager>.Instance.gameLogic.allZones);
			yield return null;
			yield return null;
			yield return null;
			levelZone.ForceLoadLevel();
			yield return null;
			myTransform.position = levelZone.spawnTransformZone.position;
			myTransform.rotation = Quaternion.identity;
		}
		yield return new WaitForSeconds(1f);
		if (isLifeguardActive)
		{
			StartCoroutine(CheckYPosition());
		}
	}
}
