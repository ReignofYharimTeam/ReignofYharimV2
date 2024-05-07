using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BiomeSystem : MonoBehaviour
{
	public static BiomeSystem instance;
	public string currentBiome, prevBiome;
	public int daythemenum = 0;

	void Awake()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;
	}

	void FixedUpdate()
	{
		if (currentBiome == "Forest" && WorldTime.instance.day)
		{
			var newdaythemenum = daythemenum;
			var eventref = FMODEvents.instance.FullDay; // the eventref to use
			int count = WorldTime.instance.count;
			if (count >= 4.5*60 && count < 7.5*60)
			{
				daythemenum = 1;
				eventref = FMODEvents.instance.Day1;
			}
			else if (count >= 7.5*60 && count < 12*60)
			{
				daythemenum = 2;
				eventref = FMODEvents.instance.Day2;
			}
			else if (count >= 12*60 && count < 16.5*60)
			{
				daythemenum = 3;
				eventref = FMODEvents.instance.Day3;
			}
			else
			{
				daythemenum = 4;
				eventref = FMODEvents.instance.Day4;
			}
			if (daythemenum != newdaythemenum) // if the previous day theme isnt the same
			{
				AudioManager.instance.PlayForestTheme(eventref);
			}
		}

		if (currentBiome != prevBiome || WorldTime.instance.day != WorldTime.instance.wasDay)
		{
			prevBiome = currentBiome;
			if (currentBiome == "Forest")
			{
				// Spawn plains/Forest
				WorldTime.instance.dayBg = new Color(0.701f, 0.9691256f, 1f);
				WorldTime.instance.nightBg = new Color(0.11f, 0.17f, 0.28f);
				if (!WorldTime.instance.day)
				{
					AudioManager.instance.PlayMainTheme(FMODEvents.instance.Night);
				}
				WorldTime.instance.showSun = true;
			}
		}
	}
}
