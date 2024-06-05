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
	public Vector2 newPlayerPos;

	public override void TriggerEnter()
	{
		if (sceneToUnload.SceneName != "No Scene")
			Unload(sceneToUnload.SceneName);
		if (sceneToLoad.SceneName != "No Scene")
			Load(sceneToLoad.SceneName);
		if (newPlayerPos != new Vector2(0, 0))
		{
			PlayerScript.instance.gameObject.transform.position = newPlayerPos;
		}
		BiomeSystem.instance.currentScene = sceneToLoad;
	}	
}