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
	ObjectToggling,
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
	public GameObject[] objectsToToggle;
	public Vector2 newPlayerPos;
	public bool toggleOnExit = true;

	public void Load(string scenetoload = "")
	{
		if (scenetoload == "")
		{
			scenetoload = sceneToLoad.name;
		}
		Debug.Log($"Loading {scenetoload}");
		bool sceneloaded = false;
		for (int j = 0; j < SceneManager.sceneCount; j++)
		{
			Scene loadedScene = SceneManager.GetSceneAt(j);
			if (loadedScene.name == scenetoload)
			{
				sceneloaded = true;
				break;
			}
		}
		if (!sceneloaded)
		{
			SceneManager.LoadSceneAsync(scenetoload, LoadSceneMode.Additive);
		}
		if (newPlayerPos != new Vector2())
		{
			PlayerScript.instance.gameObject.transform.position = newPlayerPos;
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

	/* 
	public bool disabledd = true;
	public void ToggleObj(bool toggle)
	{
		for (int i = 0; i < objectsToToggle.Length; i++)
		{
			if (objectsToToggle[i].TryGetComponent<SpriteRenderer>(out SpriteRenderer rend))
			{
				if (disabledd && toggle)
				{
					while (rend.color.a > 0)
					{	
						rend.color -= new Color(0, 0, 0, .01f);
					}
					disabledd = true;
				}
	
				else if (!disabledd && !toggle)
				{
					while (rend.color.a < 1)
					{	
						rend.color += new Color(0, 0, 0, .01f);
					}
					disabledd = false;
				}
			}
		}
	}
	*/

	public void TriggerEnter(Collider2D collision) 
	{
		if (triggerType == TriggerType.ObjectToggling)
		{
			//ToggleObj(false);
		}
		if (triggerType == TriggerType.SceneLoading || triggerType == TriggerType.EventStarter) 
		{
			Unload(sceneToUnload.name);
			Load(sceneToLoad.name);
		}
	}

	public void TriggerExit(Collider2D collision)
	{
		if (triggerType == TriggerType.ObjectToggling && toggleOnExit)
		{
			//ToggleObj(true);
		}
	}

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
}
