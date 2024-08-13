using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.UI;
using TMPro;

public enum AudioPriority
{
	Biome,
	Event,
	Miniboss,
	Boss
}

public class AudioManager : MonoBehaviour
{
	private List<EventInstance> eventInstances = new List<EventInstance>(); //
	public static AudioManager instance { get; private set; } //

	[Header("Volume")]
	[Range(0, 1)]
	public float musicVolume = 1; // the volume of music
	[Range(0, 1)]
	public float SFXVolume = 1; // the volume of sfx
	[Range(0, 1)]
	public float ambienceVolume = 1; // i think you can guess

	private Bus musicBus; // the music group set in the mixer
	private Bus SFXBus; // the sfx group set in the mixer
	private Bus ambientBus; // you get the idea
	public EventInstance mainTheme, forestTheme;
	public string currentTheme, cloudedForestTheme;
	public AudioPriority currentPriority;

	private void Awake()
	{
		instance = this;

		forestTheme = CreateEventInstance(FMODEvents.instance.FullDay);
		forestTheme.start();
		forestTheme.setVolume(0f);
		mainTheme = CreateEventInstance(FMODEvents.instance.Credits);
		currentTheme = FMODEvents.instance.Credits.ToString();
		mainTheme.start();
		mainTheme.setVolume(0f);

		GameObject settingsobj = GameObject.Find("[Game Settings]");
		if (settingsobj == null)
		{
			settingsobj = new GameObject { name = "[Game Settings]" };
			settingsobj.AddComponent<GameSettings>();
			DontDestroyOnLoad(settingsobj);
		}

		eventInstances = new List<EventInstance>();

		musicBus = RuntimeManager.GetBus("bus:/Music");
		SFXBus = RuntimeManager.GetBus("bus:/SFX");
		ambientBus = RuntimeManager.GetBus("bus:/Ambience");

		musicVolume = GameSettings.instance.musicVolume;
		SFXVolume = GameSettings.instance.SFXVolume;
		ambienceVolume = GameSettings.instance.ambienceVolume;
	}

	void Update()
	{
		musicVolume = GameSettings.instance.musicVolume;
		SFXVolume = GameSettings.instance.SFXVolume;
		musicBus.setVolume(musicVolume);
		SFXBus.setVolume(SFXVolume);
		FMODUnity.RuntimeManager.PauseAllEvents(soundPaused);
	}

	public void PlayOneShot(EventReference sound, Vector3 worldPos = new Vector3())
	{
		if (worldPos != new Vector3())
			RuntimeManager.PlayOneShot(sound, worldPos);
		else
			RuntimeManager.PlayOneShot(sound);
	}

	public EventInstance CreateEventInstance(EventReference eventReference)
	{
		EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
		eventInstances.Add(eventInstance);

		return eventInstance;
	}

	void OnDestroy()
	{
		foreach (EventInstance eventInstance in eventInstances)
		{
			eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
			eventInstance.release();
		}
	}

	public void PlayMainTheme(EventReference eventReference, AudioPriority priority = AudioPriority.Biome)
	{
		if (currentTheme != eventReference.ToString() && currentPriority <= priority)
		{
			currentTheme = eventReference.ToString();
			mainTheme.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // stop the main theme
			float forvol = 1f;
			while (forvol > .01f) // if its not almost muted...
			{	
				forestTheme.setVolume(forvol - .01f); // ...decrease the volume slowly
				forestTheme.getVolume(out forvol); // get the forest theme volume
			}
			forestTheme.setVolume(0f); // if it is almost muted, then just set it to 0; this avoids a previous error caused by it going below zero volume
			mainTheme = CreateEventInstance(eventReference); // set the new main theme
			mainTheme.setVolume(1f); // make sure the volume isnt 0 for some reason
			mainTheme.start(); // play the new main theme
		}
	}

	public void PlayForestTheme(EventReference eventReference)
	{
		if (currentTheme != eventReference.ToString())
		{
			currentTheme = eventReference.ToString();
			mainTheme.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // stop the main theme
			if (eventReference.ToString() != cloudedForestTheme)
				forestTheme.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			float forvol = 0f;
			while (forvol < 1f) // if its not at full volume...
			{
				forestTheme.setVolume(forvol + .01f); // ...increase it slowly
				forestTheme.getVolume(out forvol); // get the forest theme volume
			}
			forestTheme.setVolume(1f); // make sure its not too loud
			if (eventReference.ToString() != cloudedForestTheme)
			{
				forestTheme = CreateEventInstance(eventReference); // set the new forest theme
				forestTheme.start(); // start it
			}
			cloudedForestTheme = eventReference.ToString();
		}
	}

	public bool soundPaused = false;
	public void PauseAll(bool pauseStatus = true) // false is playing, true is paused
	{
		soundPaused = pauseStatus;
	}
}
