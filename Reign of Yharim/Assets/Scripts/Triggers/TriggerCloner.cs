using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCloner : EventTrigger
{
	public MonoBehaviour trigger;
	public string triggerName;
	public Vector2 position;
	public bool selfDestruct = true;

	public override void TriggerEnter()
	{
		MonoBehaviour newtrigger = Instantiate(trigger, position, Quaternion.Euler(0, 0, 0));
		newtrigger.gameObject.name = triggerName;
		if (selfDestruct)
			Destroy(gameObject);
	}
}
