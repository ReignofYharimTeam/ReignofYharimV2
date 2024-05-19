using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldTime : MonoBehaviour
{
	public static bool APRILFOOLS = (DateTime.Now.Day == 1 && DateTime.Now.Month == 4);
	public static WorldTime instance;
	public float count = 270f;
	public Camera cam;
	public bool day = true, wasDay = false, showSun = true;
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
			cam.backgroundColor = BiomeSystem.instance.currentBiomeData.dayBg.Evaluate((count-dayStart)/(nightStart-dayStart));
		else
		{
			float lerpcount = (count > midDay) ? count : count + 1440;
			//Debug.Log(lerpcount);
			cam.backgroundColor = BiomeSystem.instance.currentBiomeData.nightBg.Evaluate((lerpcount-nightStart)/(dayStart+1440-nightStart));
		}
	}
}