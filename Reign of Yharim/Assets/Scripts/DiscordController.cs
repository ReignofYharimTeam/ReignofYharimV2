using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Discord;

public class DiscordController : MonoBehaviour {

	public Discord.Discord discord;
	public string state, details;

	void OnEnable() 
	{
		DontDestroyOnLoad(gameObject);
		discord = new Discord.Discord(1206833634603044864, (System.UInt64)Discord.CreateFlags.Default);
		var activityManager = discord.GetActivityManager();
		var activity = new Discord.Activity
		{
			State = state,
			Details = details
		};
		activityManager.UpdateActivity(activity, (res) =>
		{
			if (res == Discord.Result.Ok)
			{
				Debug.Log("Everything is fine!");
			}
		});
	}

	void Update() 
	{
		discord.RunCallbacks();
	}

	void OnDisable()
	{
		var activityManager = discord.GetActivityManager();
		activityManager.ClearActivity((result) => {});
	}
}
