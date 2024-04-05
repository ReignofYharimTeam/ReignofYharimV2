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

	void Update() // most of this is based off the old system, but this is easy to understand and can be changed later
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
			lighting.intensity = minLight + ((((count-1000f)/(19.5f*60f-1000f))-maxLight)/(minLight-maxLight)); // why did i say this was easy to understand idfk whats even going on here anymore bruhhh
		}

		if (count < 472 && day)
		{
			lighting.intensity = (minLight*2) + ((((count-4.5f*60f)/(472f-4.5f*60f))-minLight)/(maxLight-minLight));
		}

		if (count < 1000 && count >= 472)
		{
			lighting.intensity = maxLight;
		}
	}
}
