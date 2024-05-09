using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lighting : MonoBehaviour
{
	private Light2D lighting;
	public float maxLight = 1f, minLight = 0.1f;
	public const float nightStart = 1170f, noonEnd = 1000f, noonStart = 472f, dayStart = 270f, midNight = 1440f, dawnSunsetStart = 244.8f, dawnSunsetEnd = 360f, duskSunsetStart = 1008f, duskSunsetEnd = 1202.4f;

	void Start()
	{
		lighting = GetComponent<Light2D>();
	}

	void Update()
	{
		float count = WorldTime.instance.count;
		// formula is (count-start)/(end-start)
		bool showSun = WorldTime.instance.showSun;

		if (showSun)
		{
			if (count > duskSunsetEnd || count < dawnSunsetStart)
			{
				lighting.intensity = minLight;
			}
			else 
			{
				if (count > duskSunsetStart && count < duskSunsetEnd)
				{
					lighting.intensity = Mathf.Lerp(maxLight, minLight, (count-duskSunsetStart)/(duskSunsetEnd-duskSunsetStart));
				}

				if (count > dawnSunsetStart && count < dawnSunsetEnd)
				{
					lighting.intensity = Mathf.Lerp(minLight, maxLight, (count-dawnSunsetStart)/(dawnSunsetEnd-dawnSunsetStart));
				}

				if (count > dawnSunsetEnd && count < duskSunsetStart)
				{
					lighting.intensity = maxLight;
				}
			}
		}
		else
		{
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
}
