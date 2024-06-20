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

public class SceneTrigger : EventTrigger
{
	public SceneField sceneToLoad, sceneToUnload;
	public bool toggleScene = true, blackFade = true, purgeDisabled = false;
	public Vector2 newPlayerPos;
	public float triggerCooldown = 2;
	public static float lastcount;
	public List<SceneField> additionalScenesToLoad = new List<SceneField>();
	//public bool disableAdditional = true;

	public override void TriggerEnter()
	{
		if ((WorldTime.instance.count-lastcount) >= triggerCooldown)
		{
			lastcount = WorldTime.instance.count;
			if (purgeDisabled)
				PurgeDisabled();
			if (additionalScenesToLoad.Count > 0)
				foreach (SceneField additionalScene in additionalScenesToLoad)
				{
					Load(additionalScene.SceneName);
					//if (disableAdditional) 
						//ToggleScene(additionalScene.SceneName, false);
				}
			if (blackFade)
			{
				BlackScreen.instance.currentAccessingScript = this;
				BlackScreen.instance.doing = true;
			}
			if (!blackFade)
			{
				if (toggleScene && SceneIsActive(sceneToUnload.SceneName))
				{
					ToggleScene(sceneToUnload.SceneName, false);
				}
				else if (sceneToUnload.SceneName != "No Scene")
					Unload(sceneToUnload.SceneName);

				if (toggleScene && SceneIsActive(sceneToLoad.SceneName))
				{
					ToggleScene(sceneToLoad.SceneName, true);
				}
				else if (sceneToLoad.SceneName != "No Scene")
					Load(sceneToLoad.SceneName);

				if (newPlayerPos != new Vector2(0, 0))
				{
					PlayerScript.instance.gameObject.transform.position = newPlayerPos;
				}
			}
			BiomeSystem.instance.currentScene = sceneToLoad;
		}
	}	
}