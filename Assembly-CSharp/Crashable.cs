using UnityEngine;

public class Crashable : MonoBehaviour
{
	private const float TIME_FOR_CHECK_CAN_REPOSITION = 1f;

	private const float MAX_DISTANCE_ALLOW = 27f;

	private Vector3 startPosition;

	private Quaternion startRotation;

	private Transform actualTarget;

	public bool useConvexCollider;

	public bool isCrashableActive;

	public float massRigidbody = 1f;

	private int oldLayer;

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.CompareTag("Car") || collision.gameObject.CompareTag("Player") || collision.gameObject.layer == 17)
		{
			ProcessCrashableActive();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag("Car") || other.gameObject.CompareTag("Player") || other.gameObject.layer == 17)
		{
			ProcessCrashableInactive(other.transform);
		}
	}

	private void ProcessCrashableInactive(Transform hitter)
	{
		Transform transform = base.transform;
		if (!isCrashableActive)
		{
			Init(transform.position, transform.rotation, hitter);
			transform.gameObject.AddComponent<Rigidbody>();
			transform.rigidbody.mass = massRigidbody;
			MeshCollider meshCollider = transform.gameObject.AddComponent<MeshCollider>();
			meshCollider.convex = useConvexCollider;
			oldLayer = base.gameObject.layer;
			base.gameObject.layer = 17;
		}
	}

	private void ProcessCrashableActive(float massRigidbody = 1f)
	{
		Transform transform = base.transform;
		if (transform.rigidbody.mass != massRigidbody)
		{
			transform.rigidbody.mass = massRigidbody;
		}
		base.gameObject.layer = 17;
	}

	public void Init(Vector3 position, Quaternion rotation, Transform target)
	{
		isCrashableActive = true;
		startPosition = position;
		startRotation = rotation;
		actualTarget = target;
		InvokeRepeating("CanReposition", 0f, 1f);
	}

	private void CanReposition()
	{
		Vector3 position = base.transform.position;
		Vector3 position2 = actualTarget.position;
		if (Vector3.Distance(position, position2) > 27f)
		{
			Reposition();
		}
	}

	private void Reposition()
	{
		CancelInvoke("CanReposition");
		base.transform.position = startPosition;
		base.transform.rotation = startRotation;
		Object.Destroy(base.transform.gameObject.GetComponent<Rigidbody>());
		Object.Destroy(base.transform.gameObject.GetComponent<MeshCollider>());
		isCrashableActive = false;
	}
}
