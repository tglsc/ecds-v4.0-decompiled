using UnityEngine;

public class Billboard : MonoBehaviour
{
	public enum PlayMode
	{
		Linear,
		PingPong,
		RandomSprite,
		NoAnimation
	}

	public enum BillboardingMode
	{
		Billboard,
		Horizontal,
		Vertical,
		None
	}

	public Material material;

	public BillboardingMode billboardingMode;

	public PlayMode playMode;

	public bool loop;

	public Vector3 size = Vector3.one;

	public int rows;

	public int columns;

	public int spriteCount;

	public int framesPerSecond;

	public bool randomRotation;

	public bool saveStateOnDisable;

	private int index;

	private float randomZAngle;

	private Mesh mesh;

	private MeshRenderer meshRender;

	private Camera mainCamera;

	private bool isPing = true;

	private void Awake()
	{
		CreateParticle();
		base.renderer.enabled = false;
	}

	private void OnEnable()
	{
		mainCamera = Camera.main;
		if (!saveStateOnDisable)
		{
			index = 0;
			isPing = true;
		}
		InvokeRepeating("UpdateParticle", 0f, 1f / (float)framesPerSecond);
	}

	private void OnDisable()
	{
		CancelInvoke("UpdateParticle");
	}

	private void Start()
	{
		base.transform.localScale = size;
		if (randomRotation)
		{
			randomZAngle = Random.Range(-180f, 180f);
		}
		else
		{
			randomZAngle = 0f;
		}
		if (playMode == PlayMode.NoAnimation)
		{
			base.renderer.enabled = true;
		}
		InvokeRepeating("UpdateParticle", 0f, 1f / (float)framesPerSecond);
	}

	private void UpdateParticle()
	{
		Camera_BillboardingMode();
		if (playMode == PlayMode.NoAnimation)
		{
			return;
		}
		if (playMode == PlayMode.Linear)
		{
			if (++index == spriteCount)
			{
				if (!loop)
				{
					base.gameObject.SetActive(value: false);
					return;
				}
				index = 0;
			}
		}
		else if (playMode == PlayMode.PingPong)
		{
			if (isPing)
			{
				if (++index == spriteCount)
				{
					index--;
					isPing = false;
				}
			}
			else if (--index == 0)
			{
				if (!loop)
				{
					base.gameObject.SetActive(value: false);
					return;
				}
				index++;
				isPing = true;
			}
		}
		else if (playMode == PlayMode.RandomSprite)
		{
			index = Random.Range(0, spriteCount);
		}
		Vector2 scale = new Vector2(1f / (float)columns, 1f / (float)rows);
		float num = Mathf.Floor(index % columns);
		float num2 = Mathf.Floor(index / columns);
		Vector2 offset = new Vector2(num * scale.x, 1f - scale.y - num2 * scale.y);
		base.renderer.material.SetTextureOffset("_MainTex", offset);
		base.renderer.material.SetTextureScale("_MainTex", scale);
		base.renderer.enabled = true;
	}

	private void CreateParticle()
	{
		mesh = base.gameObject.AddComponent<MeshFilter>().mesh;
		meshRender = base.gameObject.AddComponent<MeshRenderer>();
		mesh.vertices = new Vector3[4]
		{
			new Vector3(-0.5f, -0.5f, 0f),
			new Vector3(-0.5f, 0.5f, 0f),
			new Vector3(0.5f, 0.5f, 0f),
			new Vector3(0.5f, -0.5f, 0f)
		};
		mesh.triangles = new int[6] { 0, 1, 2, 2, 3, 0 };
		mesh.uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f),
			new Vector2(1f, 0f)
		};
		meshRender.castShadows = false;
		meshRender.receiveShadows = false;
		mesh.RecalculateNormals();
		base.renderer.material = material;
	}

	private void Camera_BillboardingMode()
	{
		Vector3 vector = mainCamera.transform.position - base.transform.position;
		switch (billboardingMode)
		{
		case BillboardingMode.Billboard:
			base.transform.LookAt(mainCamera.transform.position);
			break;
		case BillboardingMode.Horizontal:
			vector.x = (vector.z = 0f);
			base.transform.LookAt(mainCamera.transform.position - vector);
			break;
		case BillboardingMode.Vertical:
			vector.y = (vector.z = 0f);
			base.transform.LookAt(mainCamera.transform.position - vector);
			break;
		}
		base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, base.transform.eulerAngles.y, randomZAngle);
	}
}
