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
	BiomeLoading,
	ObjectToggling,
	CutsceneStarting,
	BiomeDetection,
	ArenaLoading,
	EventStarter,
	BossFight
}

public class Trigger : MonoBehaviour
{
	public TriggerType triggerType;
	public Collider2D collider2d;
	public SceneAsset sceneToLoad, sceneToUnload;
	public GameObject objectToToggle;
	public Vector3 newPlayerPos;

	public void Load()
	{
		if ((triggerType == TriggerType.BiomeLoading || triggerType == TriggerType.ArenaLoading || triggerType == TriggerType.EventStarter) && sceneToLoad != null)
		{
			Debug.Log($"Loading {sceneToLoad.name}");
			bool sceneloaded = false;
			for (int j = 0; j < SceneManager.sceneCount; j++)
			{
				Scene loadedScene = SceneManager.GetSceneAt(j);
				if (loadedScene.name == sceneToLoad.name)
				{
					sceneloaded = true;
					break;
				}
			}
			if (!sceneloaded)
			{
				SceneManager.LoadSceneAsync(sceneToLoad.name, LoadSceneMode.Additive);
			}
			if (triggerType == TriggerType.ArenaLoading)
			{
				PlayerScript.instance.transform.position = newPlayerPos;
			}
		}
	}
	
	public void Unload()
	{
		if ((triggerType == TriggerType.BiomeLoading || triggerType == TriggerType.ArenaLoading || triggerType == TriggerType.EventStarter) && sceneToUnload != null)
		{
			Debug.Log($"Unloading {sceneToUnload.name}");
			for (int j = 0; j < SceneManager.sceneCount; j++)
			{
				Scene loadedScene = SceneManager.GetSceneAt(j);
				if (loadedScene.name == sceneToUnload.name)
				{
					SceneManager.UnloadSceneAsync(sceneToUnload.name);
					break;
				}
			}
		}
	}

	public void ToggleObj()
	{
		objectToToggle.SetActive(!objectToToggle.activeSelf);
	}

	public void TriggerEnter2D(Collider2D collision)
	{
		if (triggerType == TriggerType.ObjectToggling)
		{
			ToggleObj();
		}
		Unload();
		Load();
	}

	public void TriggerExit2D(Collider2D collision)
	{
		if (triggerType == TriggerType.ObjectToggling)
		{
			ToggleObj();
		}
	}

	public void TriggerStay2D(Collider2D collision) {}
}
