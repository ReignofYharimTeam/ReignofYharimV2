using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lighting : MonoBehaviour
{
	private Light2D lighting;
	public float maxLight = 1f, minLight = 0.1f;

	void Start()
	{
		lighting = GetComponent<Light2D>();
	}

	void Update()
	{
		int count = WorldTime.instance.count;
		// formula is (count-start)/(end-start)
		bool day = WorldTime.instance.day;

		if (!day)
		{
			lighting.intensity = minLight;
		}

		if (count >= 1000 && day)
		{
			lighting.intensity = Mathf.Lerp(minLight, maxLight, (count-1000f)/(19.5f*60f-1000f));
		}

		if (count < 472 && day)
		{
			lighting.intensity = Mathf.Lerp(minLight, maxLight, (count-4.5f*60f)/(472f-4.5f*60f));
		}

		if (count < 1000 && count >= 472)
		{
			lighting.intensity = maxLight;
		}
	}
}
