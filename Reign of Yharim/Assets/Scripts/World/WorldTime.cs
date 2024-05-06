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
	public Camera cam;
	public const int nightStart = 1170, noonEnd = 1000, noonStart = 472, dayStart = 270, midNight = 1440;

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
		/*
		if (dayBg != oldDayBg)
		{
			Color start = oldDayBg;
			Color end = dayBg;
			if ((count-(int)count) < .8f)
			{	
				intDay = Color.Lerp(start, end, count-(int)count);
			}
			else
			{
				intDay = dayBg;
			}
		}
		if (nightBg != oldNightBg)
		{
			Color start = oldNightBg;
			Color end = nightBg;
			if ((count-(int)count) < .8f)
			{	
				intNight = Color.Lerp(start, end, count-(int)count);
			}
			else
			{
				intNight = nightBg;
			}
		}
		if (intNight == nightBg && intDay == dayBg)
		{
			oldDayBg = dayBg;
			oldNightBg = nightBg;
		}
		*/
		// (count-start)/(end-start)
		Color intDay = dayBg;
		Color intNight = nightBg;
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
