using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCloner : EventTrigger
{
	public GameObject trigger;
	public string triggerName;
	public Vector2 position;
	public bool selfDestruct = true;

	public override void TriggerEnter()
	{
		GameObject newtrigger = Instantiate(trigger, position, Quaternion.Euler(0, 0, 0));
		newtrigger.name = triggerName;
		if (selfDestruct)
			Destroy(gameObject);
	}
}
