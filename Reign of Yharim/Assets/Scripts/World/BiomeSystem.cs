using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;
using FMODUnity;
using FMOD.Studio;
using Discord;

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
			currentBiomeData = GetData(currentBiome);
			var activityManager = DiscordController.discord.GetActivityManager();
			var activity = new Discord.Activity {};
			if (!EventTrigger.devDebugMode)
				activity = new Discord.Activity
				{
					Details = $"You have been a Calamity to my reign",
					State = $"In the {currentBiomeData.biomeDisplayName}",
					Assets = new Discord.ActivityAssets { LargeImage = "logo" }
				};
			else
				activity = new Discord.Activity
				{
					Details = $"Debug mode",
					State = $"Debugging {currentBiome}",
					Assets = new Discord.ActivityAssets { LargeImage = "debug", SmallImage = "logocircle", SmallText = "Debugging"}
				};
			activityManager.UpdateActivity(activity, (res) =>
			{
				if (res == Discord.Result.Ok)
				{
					Debug.Log($"Discord Status Updated, Debug mode {EventTrigger.devDebugMode}");
				}
			});
			prevBiome = currentBiome;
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
			AudioManager.instance.PlayMainTheme(currentBiomeData.dayTheme);
		}
		else if (!day && !inMusicTrigger)
		{
			AudioManager.instance.PlayMainTheme(currentBiomeData.nightTheme);
		}
		WorldTime.instance.showSun = currentBiomeData.showSun;
	}
}