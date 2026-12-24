using UnityEngine;

public class LevelZoneTrigger : MonoBehaviour
{
	public enum TriggerMode
	{
		None,
		TriggerForLoad,
		TriggerForUnload,
		TriggerLimitLoadingZone
	}

	public TriggerMode triggerMode;

	public bool isTriggerForLoad => triggerMode == TriggerMode.TriggerForLoad;

	public bool isTriggerForUnload => triggerMode == TriggerMode.TriggerForUnload;

	public bool isTriggerForLimitLoadingZone => triggerMode == TriggerMode.TriggerLimitLoadingZone;

	private void OnTriggerEnter(Collider other)
	{
		base.transform.parent.GetComponent<LevelZone>().ProcessTriggerEvent(this, other, isTriggerEnter: true);
	}

	private void OnTriggerExit(Collider other)
	{
		base.transform.parent.GetComponent<LevelZone>().ProcessTriggerEvent(this, other, isTriggerEnter: false);
	}
}
