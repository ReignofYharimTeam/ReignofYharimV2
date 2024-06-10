using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Discord;

public class DiscordController : MonoBehaviour 
{
	public static Discord.Discord discord;

	void OnEnable() 
	{
		discord = new Discord.Discord(1206833634603044864, (int)Discord.CreateFlags.NoRequireDiscord);
		var activityManager = discord.GetActivityManager();
		var activity = new Discord.Activity {};
		if (!EventTrigger.devDebugMode)
			activity = new Discord.Activity
			{
				Details = $"You have been a Calamity to my reign",
				State = $"In the game",
				Assets = new Discord.ActivityAssets { LargeImage = "logo" }
			};
		else
			activity = new Discord.Activity
			{
				Details = $"Debug mode",
				State = $"Debugging game",
				Assets = new Discord.ActivityAssets { LargeImage = "debug", SmallImage = "logocircle", SmallText = "Debugging"}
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
