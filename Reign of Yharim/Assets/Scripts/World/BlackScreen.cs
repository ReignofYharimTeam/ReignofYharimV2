using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;
using FMODUnity;
using FMOD.Studio;
using Discord;

public class BlackScreen : MonoBehaviour 
{
	public static BlackScreen instance;
	public bool doing;
	public SpriteRenderer sprite;
	public float fadeTimeScale;
	public SceneTrigger currentAccessingScript;
	
	void Awake()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;
	}

	public void FixedUpdate()
	{
		if (doing)
		{
			sprite.color = new Color(0, 0, 0, Mathf.Lerp(0, 1, sprite.color.a+(Time.fixedDeltaTime*fadeTimeScale)));
			if (sprite.color.a >= 1)
			{
				doing = false;
			}
		}

		else
		{
			if (sprite.color == new Color(0, 0, 0, 1))
			{
				if (currentAccessingScript.toggleScene && currentAccessingScript.SceneIsActive(currentAccessingScript.sceneToUnload.SceneName))
				{
					currentAccessingScript.ToggleScene(currentAccessingScript.sceneToUnload.SceneName, false);
				}
				else if (currentAccessingScript.sceneToUnload.SceneName != "No Scene")
					currentAccessingScript.Unload(currentAccessingScript.sceneToUnload.SceneName);

				if (currentAccessingScript.toggleScene && currentAccessingScript.SceneIsActive(currentAccessingScript.sceneToLoad.SceneName))
				{
					currentAccessingScript.ToggleScene(currentAccessingScript.sceneToLoad.SceneName, true);
				}
				else if (currentAccessingScript.sceneToLoad.SceneName != "No Scene")
					currentAccessingScript.Load(currentAccessingScript.sceneToLoad.SceneName);

				if (currentAccessingScript.newPlayerPos != new Vector2(0, 0))
				{
					PlayerScript.instance.gameObject.transform.position = currentAccessingScript.newPlayerPos;
				}
			}
			sprite.color = new Color(0, 0, 0, Mathf.Lerp(0, 1, sprite.color.a-(Time.fixedDeltaTime*fadeTimeScale)));
		}
	}
}