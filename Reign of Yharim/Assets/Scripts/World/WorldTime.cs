using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldTime : MonoBehaviour
{
	public static WorldTime instance;
	public float count = 270f;
	public bool day = true, wasDay = false, showSun = true;
	public Color dayBg, nightBg;
	// public Color oldDayBg, oldNightBg, dayBg, nightBg;
	public Camera cam;
	public Transform orbitPoint;
	public const int nightStart = 1170, noonEnd = 1000, noonStart = 472, dayStart = 270, midNight = 1440, midDay = 720;
	public Color sunset = new Color(1, 0.5f, 0, 1);

	IEnumerator Start()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;
		while (true)
		{
			day = (count >= dayStart && count < nightStart);
			if (count >= midNight)
			{
				count = 0f;
			}

			yield return new WaitForSeconds(.1f);
			count = (float)Math.Round(count+.1f, 1);
		}
	}

	public void FixedUpdate()
	{
		// (count-start)/(end-start)
		orbitPoint.gameObject.SetActive(showSun);
		if (showSun)
		{
			var gradient = new Gradient();

			var colors = new GradientColorKey[8];
			colors[0] = new GradientColorKey(nightBg, 0.0f);
			colors[1] = new GradientColorKey(nightBg, 0.17f);
			colors[2] = new GradientColorKey(sunset, 0.1875f);	
			colors[3] = new GradientColorKey(dayBg, 0.25f);
			colors[4] = new GradientColorKey(dayBg, 0.7f);
			colors[5] = new GradientColorKey(sunset, 0.725f);
			colors[6] = new GradientColorKey(sunset, 0.8125f);
			colors[6] = new GradientColorKey(nightBg, 0.835f);
			colors[7] = new GradientColorKey(nightBg, 1f);

			var alphas = new GradientAlphaKey[2];
			alphas[0] = new GradientAlphaKey(1.0f, 0.0f);
			alphas[1] = new GradientAlphaKey(1.0f, 1.0f);

			gradient.SetKeys(colors, alphas);
			
			if (count <= dayStart)
			{
				orbitPoint.rotation = Quaternion.Lerp(Quaternion.Euler(0, 0, 90), Quaternion.Euler(0, 0, 0), (count-0)/(dayStart-0));
			}
			else if (count <= midDay)
			{
				orbitPoint.rotation = Quaternion.Lerp(Quaternion.Euler(0, 0, 0), Quaternion.Euler(0, 0, -90f), (count-dayStart)/(midDay-dayStart));
			}
			else if (count <= nightStart)
			{
				orbitPoint.rotation = Quaternion.Lerp(Quaternion.Euler(0, 0, -90f), Quaternion.Euler(0, 0, -180f), (count-midDay)/(nightStart-midDay));
			}
			else
			{
				orbitPoint.rotation = Quaternion.Lerp(Quaternion.Euler(0, 0, -180f), Quaternion.Euler(0, 0, -270f), (count-nightStart)/(midNight-nightStart));
			}
			cam.backgroundColor = gradient.Evaluate(count/midNight);
		}
		else
		{
			if (day)
			{
				if (count < noonStart)
				{	
					cam.backgroundColor = Color.Lerp(nightBg, dayBg, ((count-dayStart)/(noonStart-dayStart)));
				}
				if (count >= noonEnd)
				{
					cam.backgroundColor = Color.Lerp(dayBg, nightBg, ((count-noonEnd)/(nightStart-noonEnd)));
				}
				if (count < noonEnd && count >= noonStart)
				{
					cam.backgroundColor = dayBg;
				}
			}
			else
			{
				cam.backgroundColor = nightBg;
			}
		}
	}
}


// moon orbit is 90 at nightStart, moon orbit is -90 at dayStart

// sun should be the same, 90 at dayStart, -90 at nightStart