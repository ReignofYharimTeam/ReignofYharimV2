using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;
using FMODUnity;
using FMOD.Studio;

[System.Serializable]
public class BiomeData
{
	public string biomeName, biomeDisplayName;
	public Gradient dayBg, nightBg;
	public EventReference dayTheme, nightTheme;
	public bool showSun = true;
}

public class BiomeSystem : MonoBehaviour
{
	public static BiomeSystem instance;
	public string currentBiome, prevBiome;
	public const float strife1 = 270, strife2 = 442.2f, strife3 = 697f, strife4 = 955.7f;
	public BiomeData[] biomeDatas;
	public BiomeData currentBiomeData;
	public bool inMusicTrigger;
	public SceneField currentScene;
	
	public BiomeData GetData(string name)
	{
		foreach (BiomeData data in biomeDatas)
		{
			if (data.biomeName == name)
			{
				return data;
			}
		}
		return currentBiomeData;
	}

	void Awake()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;
		if (currentBiome != prevBiome)
		{	
			currentBiomeData = GetData(currentBiome);
		}
	}

	void FixedUpdate()
	{
		if (currentBiome != prevBiome)
		{
			prevBiome = currentBiome;
			currentBiomeData = GetData(currentBiome);
		}
		float count = WorldTime.instance.count;
		bool day = WorldTime.instance.day;

		if (currentBiomeData.dayTheme.ToString() == FMODEvents.instance.FullDay.ToString() && day && !inMusicTrigger)
		{
			var eventref = FMODEvents.instance.FullDay; // the eventref to use
			if (count > strife1 && count <= strife2)
			{
				eventref = FMODEvents.instance.Day1;
			}
			else if (count > strife2 && count <= strife3)
			{
				eventref = FMODEvents.instance.Day2;
			}
			else if (count > strife3 && count <= strife4)
			{
				eventref = FMODEvents.instance.Day3;
			}
			else
			{
				eventref = FMODEvents.instance.Day4;
			}
			AudioManager.instance.PlayForestTheme(eventref);
		}

		if (day && currentBiomeData.dayTheme.ToString() != FMODEvents.instance.FullDay.ToString() && !inMusicTrigger)
		{
			AudioManager.instance.PlayMainTheme(currentBiomeData.dayTheme, AudioPriority.Biome);
		}
		else if (!day && !inMusicTrigger)
		{
			AudioManager.instance.PlayMainTheme(currentBiomeData.nightTheme, AudioPriority.Biome);
		}
		WorldTime.instance.showSun = currentBiomeData.showSun;
	}
}