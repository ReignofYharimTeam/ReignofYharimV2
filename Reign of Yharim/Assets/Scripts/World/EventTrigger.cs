using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using FMODUnity;
using FMOD.Studio;
using UnityEditor;

[System.Serializable] public enum TriggerType
{
	SceneLoading,
	CutsceneStarting,
	BiomeDetection,
	EventStarter,
	BossFight
}

public class EventTrigger : MonoBehaviour
{
	public static bool APRILFOOLS = (DateTime.Now.Day == 1 && DateTime.Now.Month == 4);
	public TriggerType triggerType;
	public SceneAsset sceneToLoad, sceneToUnload;
	public Vector2 newPlayerPos;
	public bool toggleOnExit = true, fadeBlack;
	

	public void Load(string scenetoload = "")
	{
		if (scenetoload == "") //if load is called without anything, set scenetoload to the variable
		{
			scenetoload = sceneToLoad.name;
		}
		Debug.Log($"Loading {scenetoload}");
		bool sceneloaded = false;
		for (int j = 0; j < SceneManager.sceneCount; j++) //sceneloaded will be true if the scene requested to load is already loaded
		{
			Scene loadedScene = SceneManager.GetSceneAt(j);
			if (loadedScene.name == scenetoload)
			{
				sceneloaded = true;
				break;
			}
		}
		if (fadeBlack)
		{
			FadeBlack(true);
		}
		if (sceneloaded == false)
		{
			SceneManager.LoadSceneAsync(scenetoload, LoadSceneMode.Additive);
		}
		if (newPlayerPos != new Vector2())
		{
			PlayerScript.instance.gameObject.transform.position = newPlayerPos;
		}
		if (fadeBlack)
		{
			FadeBlack(false);
		}
	}
	
	public void Unload(string scenetounload = "")
	{
		if (scenetounload == "")
		{
			scenetounload = sceneToUnload.name;
		}
		Debug.Log($"Unloading {scenetounload}");
		for (int j = 0; j < SceneManager.sceneCount; j++)
		{
			Scene loadedScene = SceneManager.GetSceneAt(j);
			if (loadedScene.name == scenetounload)
			{
				SceneManager.UnloadSceneAsync(scenetounload);
				break;
			}
		}
	}

	public void TriggerEnter(Collider2D collision) 
	{
		if (triggerType == TriggerType.SceneLoading || triggerType == TriggerType.EventStarter) 
		{
			Unload();
			Load();
		}
	}

	public void TriggerExit(Collider2D collision) {}

	public void TriggerStay(Collider2D collision) 
	{
		if (triggerType == TriggerType.BiomeDetection)	
		{
			int index = gameObject.scene.name.IndexOf("_");
			if (index >= 0)
			{
				BiomeSystem.instance.currentBiome = gameObject.scene.name.Substring(0, index);  // cuts everything past the first _ from the scene name to become the biome name, same as the old system
			}
		}
	}

	public static SpriteRenderer blackScreen;
	public void FadeBlack(bool toggle)
	{
		if (blackScreen == null)
		{
			blackScreen = GameObject.Find("Black Screen").GetComponent<SpriteRenderer>();
		}
		if (toggle)
		{
			while (blackScreen.color.a < 1f)
			{
				blackScreen.color += new Color(0, 0, 0, 1f);
			}
		}
		else
		{
			while (blackScreen.color.a > 0f)
			{
				blackScreen.color -= new Color(0, 0, 0, 1f);
			}
		}
	}
}
