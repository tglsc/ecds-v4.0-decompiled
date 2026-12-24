using UnityEngine;

public class WorkshopDoorEventTrigger : MonoBehaviour
{
	public enum WorkshopDoorEventTriggerType
	{
		None,
		OpenDoor,
		CarInside
	}

	public enum TriggerAction
	{
		None,
		Enter,
		Exit
	}

	public WorkshopDoorEventTriggerType eventTriggerType;

	private WorkshopDoorLogic workshopLogic;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Car"))
		{
			if (other.GetComponentInParent<InfoCar>().paintable)
			{
				ProcessEvent(TriggerAction.Enter);
			}
			else
			{
				MySingleton<Manager>.Instance.guiGameLogic.ShowCantPaintPanel();
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Car"))
		{
			ProcessEvent(TriggerAction.Exit);
		}
	}

	private void Init()
	{
		if (!workshopLogic)
		{
			workshopLogic = base.transform.parent.GetComponent<WorkshopDoorLogic>();
		}
	}

	private void ProcessEvent(TriggerAction triggerAction)
	{
		Init();
		workshopLogic.ProcessEvent(triggerAction, eventTriggerType);
	}
}
