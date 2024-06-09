using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Discord;

public class DiscordController : MonoBehaviour 
{
	public static DiscordController instance;
	public Discord.Discord discord;
	public string state, details;

	void OnEnable() 
	{
		instance = this;
		discord = new Discord.Discord(1206833634603044864, (int)Discord.CreateFlags.NoRequireDiscord);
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
				Debug.Log("Discord Running");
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
