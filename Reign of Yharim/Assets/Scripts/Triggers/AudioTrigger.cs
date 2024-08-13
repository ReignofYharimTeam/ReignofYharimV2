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

public class AudioTrigger : EventTrigger
{
	public EventReference eventReference;
	public Vector3 audioLocation;
	public bool disableAfterSfx, musicTrigger;
	public AudioPriority musicPriority;

	public override void TriggerEnter() 
	{
		if (!musicTrigger)
		{
			AudioManager.instance.PlayOneShot(eventReference, (audioLocation == new Vector3(0, 0, 0)) ? default : audioLocation);
			if (disableAfterSfx)
				gameObject.SetActive(false);
		}
	}

	public override void TriggerExit() 
	{
		if (musicTrigger)
			BiomeSystem.instance.inMusicTrigger = false;
	}

	public override void TriggerStay() 
	{
		if (musicTrigger)
		{
			BiomeSystem.instance.inMusicTrigger = true;
			AudioManager.instance.PlayMainTheme(eventReference, musicPriority);
		}
	}
}