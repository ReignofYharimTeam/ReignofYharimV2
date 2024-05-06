using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lighting : MonoBehaviour
{
	private Light2D lighting;
	public float maxLight = 1f, minLight = 0.1f;
	public const int nightStart = 1170, noonEnd = 1000, noonStart = 472, dayStart = 270, midNight = 1440;

	void Start()
	{
		lighting = GetComponent<Light2D>();
	}

	void Update()
	{
		float count = WorldTime.instance.count;
		// formula is (count-start)/(end-start)
		bool day = WorldTime.instance.day;

		if (!day)
		{
			lighting.intensity = minLight;
		}
		else 
		{
			if (count >= noonEnd)
			{
				lighting.intensity = Mathf.Lerp(maxLight, minLight, (count-noonEnd)/(nightStart-noonEnd));
			}

			if (count < noonStart)
			{
				lighting.intensity = Mathf.Lerp(minLight, maxLight, (count-dayStart)/(noonStart-dayStart));
			}

			if (count < noonEnd && count >= noonStart)
			{
				lighting.intensity = maxLight;
			}
		}
	}
}
