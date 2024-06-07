using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Serialization;
using TMPro;
using FMODUnity;
using FMOD.Studio;
using Discord;

public class DiscordTrigger : EventTrigger
{
	public string state, details;
	public override void TriggerEnter()
	{
		var activityManager = DiscordController.instance.discord.GetActivityManager();
		var activity = new Discord.Activity
		{
			State = state,
			Details = details
		};
		activityManager.UpdateActivity(activity, (res) =>
		{
			if (res == Discord.Result.Ok)
			{
				Debug.Log("Discord Status Updated");
			}
		});
	}
}