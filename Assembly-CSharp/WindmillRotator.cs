using UnityEngine;

public class WindmillRotator : MonoBehaviour
{
	private const float TIME_FOR_UPDATE_ROTATE = 0.06f;

	public float speed;

	public Vector3 axes = Vector3.up;

	private void OnBecameVisible()
	{
		InvokeRepeating("RotateBlades", 0f, 0.06f);
	}

	private void OnBecameInvisible()
	{
		CancelInvoke("RotateBlades");
	}

	private void RotateBlades()
	{
		base.transform.Rotate(axes * speed, Space.Self);
	}
}
