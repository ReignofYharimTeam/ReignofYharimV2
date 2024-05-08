using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BiomeSystem : MonoBehaviour
{
	public static BiomeSystem instance;
	public string currentBiome, prevBiome;
	public const int strife1 = 270, strife2 = 450, strife3 = 720, strife4 = 990;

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
		float count = WorldTime.instance.count;
		bool day = WorldTime.instance.day;
		if (currentBiome == "Forest" && day)
		{
			var eventref = FMODEvents.instance.FullDay; // the eventref to use
			if (count >= strife1 && count < strife2)
			{
				eventref = FMODEvents.instance.Day1;
			}
			else if (count >= strife2 && count < strife3)
			{
				eventref = FMODEvents.instance.Day2;
			}
			else if (count >= strife3 && count < strife4)
			{
				eventref = FMODEvents.instance.Day3;
			}
			else
			{
				eventref = FMODEvents.instance.Day4;
			}
			AudioManager.instance.PlayForestTheme(eventref);
		}

		if (currentBiome == "Forest")
		{
			// Spawn plains/Forest
			WorldTime.instance.dayBg = new Color(0.701f, 0.9691256f, 1f);
			WorldTime.instance.nightBg = new Color(0.11f, 0.17f, 0.28f);
			if (!day)
			{
				AudioManager.instance.PlayMainTheme(FMODEvents.instance.Night);
			}
			WorldTime.instance.showSun = true;
		}
	}
}
