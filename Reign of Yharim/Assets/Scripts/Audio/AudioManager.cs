using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.UI;
using TMPro;

public class AudioManager : MonoBehaviour
{
	private List<EventInstance> eventInstances = new List<EventInstance>(); //
	public static AudioManager instance { get; private set; } //

	[Header("Volume")]
	[Range(0, 1)]
	public float musicVolume = 1; // the volume of music
	[Range(0, 1)]
	public float SFXVolume = 1; // the volume of sfx

	private Bus musicBus; // the music group set in the mixer
	private Bus SFXBus; // the sfx group set in the mixer
	public EventInstance mainTheme, forestTheme;

	private void Awake()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;

		forestTheme = CreateEventInstance(FMODEvents.instance.FullDay);
		forestTheme.start();
		mainTheme = CreateEventInstance(FMODEvents.instance.Credits);
		mainTheme.start();

		GameObject settingsobj = GameObject.Find("[Settings]");
		if (settingsobj == null)
		{
			settingsobj = new GameObject { name = "[Settings]" };
			settingsobj.AddComponent<Settings>();
			DontDestroyOnLoad(settingsobj);
		}

		eventInstances = new List<EventInstance>();

		musicBus = RuntimeManager.GetBus("bus:/Music");
		SFXBus = RuntimeManager.GetBus("bus:/SFX");

		musicVolume = Settings.instance.musicVolume;
		SFXVolume = Settings.instance.SFXVolume;
	}

	private void Update()
	{
		musicVolume = Settings.instance.musicVolume;
		SFXVolume = Settings.instance.SFXVolume;
		musicBus.setVolume(musicVolume);
		SFXBus.setVolume(SFXVolume);
	}

	public void PlayOneShot(EventReference sound, Vector3 worldPos = new Vector3())
	{
		RuntimeManager.PlayOneShot(sound, worldPos);
	}

	public EventInstance CreateEventInstance(EventReference eventReference)
	{
		EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
		eventInstances.Add(eventInstance);

		return eventInstance;
	}

	private void OnDestroy()
	{
		foreach (EventInstance eventInstance in eventInstances)
		{
			eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
			eventInstance.release();
		}
	}

	public void PlayMainTheme(EventReference eventReference)
	{
		mainTheme.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // stop the main theme
		float forvol = 1f;
		while (forvol >= .01f) // if its not almost muted...
		{
			forestTheme.setVolume(forvol - .01f); // ...decrease the volume slowly
			forestTheme.getVolume(out forvol); // get the forest theme volume
		}
		forestTheme.setVolume(0f); // if it is almost muted, then just set it to 0; this avoids a previous error caused by it going below zero volume
		mainTheme = CreateEventInstance(eventReference); // set the new main theme
		mainTheme.start(); // play the new main theme
		
	}

	public void PlayForestTheme(EventReference eventReference)
	{
		mainTheme.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // stop the main theme
		float forvol = 0f;
		while (forvol < 1f) // if its not at full volume...
		{
			forestTheme.setVolume(forvol + .01f); // ...increase it slowly
			forestTheme.getVolume(out forvol); // get the forest theme volume
		}
		forestTheme.setVolume(1f);
		forestTheme = CreateEventInstance(eventReference);
		forestTheme.start();
	}

	public bool musicPaused = false;
	public void PauseAll(int pauseStatus = 2) // 0 is playing, 1 is paused, 2 is toggle
	{
		if (pauseStatus == 1)
		{
			FMODUnity.RuntimeManager.PauseAllEvents(true);
			musicPaused = true;
		}
		else if (pauseStatus == 0)
		{
			FMODUnity.RuntimeManager.PauseAllEvents(false);
			musicPaused = false;
		}
		else
		{
			FMODUnity.RuntimeManager.PauseAllEvents(!musicPaused);
			musicPaused = !musicPaused;
		}
	}
}
