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
	// public Color oldDayBg, oldNightBg, intDay, intNight;
	public Gradient dayBackground;
	public Camera cam;
	public Transform orbitPoint;
	public const int nightStart = 1170, noonEnd = 1000, noonStart = 472, dayStart = 270, midNight = 1440, midDay = 720;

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
		Color intDay = dayBg;
		Color intNight = nightBg;
		orbitPoint.gameObject.SetActive(showSun);
		if (showSun)
		{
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
		}
		if (day)
		{
			if (count < noonStart)
			{	
				cam.backgroundColor = Color.Lerp(intNight, intDay, ((count-dayStart)/(noonStart-dayStart)));
			}
			if (count >= noonEnd)
			{
				cam.backgroundColor = Color.Lerp(intDay, intNight, ((count-noonEnd)/(nightStart-noonEnd)));
			}
			if (count < noonEnd && count >= noonStart)
			{
				cam.backgroundColor = intDay;
			}
		}
		else
		{
			cam.backgroundColor = intNight;
		}
	}
}


// moon orbit is 90 at nightStart, moon orbit is -90 at dayStart

// sun should be the same, 90 at dayStart, -90 at nightStart